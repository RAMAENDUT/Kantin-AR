using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;

public class KantinARController : MonoBehaviour
{
    [Header("Referensi Utama")]
    public Transform kantinRoot;
    [Tooltip("Model 3D Lantai 1 (Kantin_Lantai1)")]
    public GameObject kantinModel;
    [Tooltip("Model 3D Lantai 2 (Kantin_Lantai2)")]
    public GameObject kantinModelLantai2;
    public Camera arCamera;

    [Header("Posisi Mode Bebas (Portrait 1080x1920)")]
    public float jarakModeBebas = 2.8f;
    public float tinggiModeBebas = 0.2f;
    public float sudutMiringBebas = 28f;
    public float sudutPutarAwalY = 0f;

    [Header("Posisi Mode Fokus Warung (Statis)")]
    public float jarakFokus = 1.8f;
    public float tinggiFokus = 0.15f;
    public float scaleFokus = 1.4f;
    [Tooltip("Sembunyikan Lantai 2 sementara saat fokus ke warung Lantai 1 agar tidak menghalangi")]
    public bool sembunyikanLantai2SaatFokusLantai1 = true;

    [Header("Kontrol Mode Bebas")]
    public float kecepatanGeser = 0.002f;
    public float kecepatanPutar = 0.35f;
    public float kecepatanZoom = 0.6f;
    public float kecepatanTransisi = 8f;
    public float minScaleBebas = 0.4f;
    public float maxScaleBebas = 3.0f;

    [Header("Highlight Putih Kelap-Kelip (Tembus Objek)")]
    public Shader highlightShader;
    public Color warnaHighlight = Color.white;
    public float kecepatanKedip = 6f;
    [Range(0f, 1f)] public float alphaMinimumKedip = 0.15f;
    [Range(0f, 1f)] public float alphaMaksimumKedip = 0.9f;

    private class WarungCache
    {
        public int lantai;
        public string namaNodeFBX;
        public Transform warungTransform;
        public Transform frontAnchor;
        public List<GameObject> overlayObjects = new List<GameObject>();
    }

    private readonly Dictionary<string, WarungCache> cacheWarung =
        new Dictionary<string, WarungCache>(StringComparer.OrdinalIgnoreCase);

    private Material materialHighlightRuntime;
    private bool adaHighlightAktif;
    private bool arAktif;
    private bool sedangFokus;
    private bool sedangTransisi;
    private bool cacheSudahSiap;
    private bool sedangDragDariUI;
    private int filterLantaiAktif = 0; // 0 = Semua, 1 = Lantai 1, 2 = Lantai 2

    private Vector3 targetPos;
    private Quaternion targetRot = Quaternion.identity;
    private Vector3 targetScale = Vector3.one;
    private Vector3 posisiMouseSebelumnya;

    public bool SedangFokus => sedangFokus;

    private void Awake()
    {
        if (kantinRoot == null)
            kantinRoot = transform;

        if (arCamera == null)
            arCamera = Camera.main;

        // Fallback otomatis jika slot Lantai 2 belum di-drag namun sudah jadi child KantinRoot
        if (kantinModelLantai2 == null && kantinRoot != null)
        {
            Transform tL2 = CariChildRekursif(kantinRoot, "Kantin_Lantai2");
            if (tL2 != null)
                kantinModelLantai2 = tL2.gameObject;
        }

        SiapkanMaterialHighlight();
    }

    private void Start()
    {
        SiapkanCacheWarung();
        HentikanAR();
    }

    private void OnDestroy()
    {
        if (materialHighlightRuntime != null)
            Destroy(materialHighlightRuntime);
    }

    private void Update()
    {
        if (!arAktif || kantinRoot == null)
            return;

        if (adaHighlightAktif && materialHighlightRuntime != null)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * kecepatanKedip);
            float alpha = Mathf.Lerp(alphaMinimumKedip, alphaMaksimumKedip, pulse);
            Color c = new Color(warnaHighlight.r, warnaHighlight.g, warnaHighlight.b, alpha);

            if (materialHighlightRuntime.HasProperty("_Color"))
                materialHighlightRuntime.SetColor("_Color", c);
        }

        if (!sedangFokus)
        {
            ProsesInputBebas();
        }

        if (sedangTransisi)
        {
            float t = Mathf.Clamp01(Time.deltaTime * kecepatanTransisi);
            kantinRoot.position = Vector3.Lerp(kantinRoot.position, targetPos, t);
            kantinRoot.rotation = Quaternion.Slerp(kantinRoot.rotation, targetRot, t);
            kantinRoot.localScale = Vector3.Lerp(kantinRoot.localScale, targetScale, t);

            bool posSelesai = Vector3.Distance(kantinRoot.position, targetPos) < 0.001f;
            bool rotSelesai = Quaternion.Angle(kantinRoot.rotation, targetRot) < 0.1f;
            bool scaleSelesai = Vector3.Distance(kantinRoot.localScale, targetScale) < 0.001f;

            if (posSelesai && rotSelesai && scaleSelesai)
            {
                kantinRoot.position = targetPos;
                kantinRoot.rotation = targetRot;
                kantinRoot.localScale = targetScale;
                sedangTransisi = false;
            }
        }
    }

    private void SiapkanMaterialHighlight()
    {
        if (materialHighlightRuntime != null)
            return;

        Shader shaderDipakai = highlightShader != null
            ? highlightShader
            : Shader.Find("Custom/KantinHighlightXRay");

        if (shaderDipakai == null)
        {
            Debug.LogWarning("[KantinARController] Shader 'Custom/KantinHighlightXRay' belum ditemukan. Pastikan file shader sudah dibuat dan di-drag ke slot Highlight Shader.");
            shaderDipakai = Shader.Find("Sprites/Default");
        }

        if (shaderDipakai != null)
        {
            materialHighlightRuntime = new Material(shaderDipakai);
            materialHighlightRuntime.name = "KantinHighlightXRay_Runtime";
        }
    }

    public void SiapkanCacheWarung()
    {
        if (cacheSudahSiap)
            return;

        if (kantinModel == null && kantinModelLantai2 == null)
            return;

        SiapkanMaterialHighlight();

        bool statusAwalL1 = kantinModel != null && kantinModel.activeSelf;
        bool statusAwalL2 = kantinModelLantai2 != null && kantinModelLantai2.activeSelf;

        if (kantinModel != null && !statusAwalL1)
            kantinModel.SetActive(true);
        if (kantinModelLantai2 != null && !statusAwalL2)
            kantinModelLantai2.SetActive(true);

        cacheWarung.Clear();

        foreach (WarungData data in KantinDatabase.DaftarWarung)
        {
            if (string.IsNullOrWhiteSpace(data.namaNodeFBX))
                continue;

            Transform nodeTransform = CariNodeWarung(data);
            if (nodeTransform == null)
            {
                Debug.LogWarning($"[KantinARController] Node warung tidak ditemukan (Lt.{data.lantai}): {data.namaNodeFBX}");
                continue;
            }

            WarungCache item = new WarungCache
            {
                lantai = data.lantai,
                namaNodeFBX = data.namaNodeFBX,
                warungTransform = nodeTransform,
                frontAnchor = CariFrontAnchor(nodeTransform)
            };

            MeshRenderer[] meshRenderers = nodeTransform.GetComponentsInChildren<MeshRenderer>(true);

            foreach (MeshRenderer mr in meshRenderers)
            {
                if (mr == null) continue;

                MeshFilter mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;

                GameObject overlayObj = new GameObject($"HighlightOverlay_{mr.name}");
                overlayObj.transform.SetParent(mr.transform, false);
                overlayObj.transform.localPosition = Vector3.zero;
                overlayObj.transform.localRotation = Quaternion.identity;
                overlayObj.transform.localScale = Vector3.one;

                MeshFilter overlayMF = overlayObj.AddComponent<MeshFilter>();
                overlayMF.sharedMesh = mf.sharedMesh;

                MeshRenderer overlayMR = overlayObj.AddComponent<MeshRenderer>();
                int jumlahSubMesh = Mathf.Max(1, mf.sharedMesh.subMeshCount);
                Material[] mats = new Material[jumlahSubMesh];
                for (int i = 0; i < jumlahSubMesh; i++)
                    mats[i] = materialHighlightRuntime;

                overlayMR.sharedMaterials = mats;
                overlayMR.shadowCastingMode = ShadowCastingMode.Off;
                overlayMR.receiveShadows = false;

                overlayObj.SetActive(false);
                item.overlayObjects.Add(overlayObj);
            }

            cacheWarung[data.namaNodeFBX] = item;
        }

        if (kantinModel != null)
            kantinModel.SetActive(statusAwalL1);
        if (kantinModelLantai2 != null)
            kantinModelLantai2.SetActive(statusAwalL2);

        cacheSudahSiap = true;
    }

    private Transform CariNodeWarung(WarungData data)
    {
        GameObject modelUtama = data.lantai == 2 ? kantinModelLantai2 : kantinModel;
        GameObject modelCadangan = data.lantai == 2 ? kantinModel : kantinModelLantai2;

        if (modelUtama != null)
        {
            Transform hasil = CariChildRekursif(modelUtama.transform, data.namaNodeFBX);
            if (hasil != null) return hasil;
        }

        if (modelCadangan != null)
        {
            Transform hasil = CariChildRekursif(modelCadangan.transform, data.namaNodeFBX);
            if (hasil != null) return hasil;
        }

        return null;
    }

    public void MulaiAR()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        if (!cacheSudahSiap)
            SiapkanCacheWarung();

        arAktif = true;
        filterLantaiAktif = 0;
        TerapkanVisibilitasLantai();

        ResetHighlight();
        ResetKeModeBebas(true);
    }

    public void HentikanAR()
    {
        arAktif = false;
        sedangFokus = false;
        sedangTransisi = false;
        sedangDragDariUI = false;

        ResetHighlight();

        if (kantinModel != null)
            kantinModel.SetActive(false);
        if (kantinModelLantai2 != null)
            kantinModelLantai2.SetActive(false);
    }

    public void AturFilterLantai(int lantai)
    {
        filterLantaiAktif = Mathf.Clamp(lantai, 0, 2);

        if (arAktif && !sedangFokus)
            TerapkanVisibilitasLantai();
    }

    private void TerapkanVisibilitasLantai()
    {
        if (kantinModel != null)
            kantinModel.SetActive(filterLantaiAktif == 0 || filterLantaiAktif == 1);

        if (kantinModelLantai2 != null)
            kantinModelLantai2.SetActive(filterLantaiAktif == 0 || filterLantaiAktif == 2);
    }

    public void ResetKeModeBebas()
    {
        ResetKeModeBebas(false);
    }

    public void ResetKeModeBebas(bool instan)
    {
        if (arCamera == null)
            arCamera = Camera.main;

        if (arCamera == null || kantinRoot == null)
            return;

        sedangFokus = false;
        sedangDragDariUI = false;

        if (arAktif)
            TerapkanVisibilitasLantai();

        targetPos = arCamera.transform.position
                    + arCamera.transform.forward * jarakModeBebas
                    + arCamera.transform.up * tinggiModeBebas;

        targetRot = arCamera.transform.rotation * Quaternion.Euler(-sudutMiringBebas, sudutPutarAwalY, 0f);
        targetScale = Vector3.one;

        if (instan)
        {
            kantinRoot.position = targetPos;
            kantinRoot.rotation = targetRot;
            kantinRoot.localScale = targetScale;
            sedangTransisi = false;
        }
        else
        {
            sedangTransisi = true;
        }
    }

    public void FokusKeWarung(string namaNodeFBX)
    {
        if (arCamera == null)
            arCamera = Camera.main;

        if (!cacheSudahSiap)
            SiapkanCacheWarung();

        if (arCamera == null || kantinRoot == null)
            return;

        if (!cacheWarung.TryGetValue(namaNodeFBX, out WarungCache cache))
        {
            Debug.LogWarning($"[KantinARController] Warung '{namaNodeFBX}' belum ada di cache.");
            return;
        }

        sedangFokus = true;
        sedangDragDariUI = false;

        // Pastikan lantai target terlihat dan tidak terhalang
        if (cache.lantai == 1)
        {
            if (kantinModel != null) kantinModel.SetActive(true);
            if (kantinModelLantai2 != null && sembunyikanLantai2SaatFokusLantai1)
                kantinModelLantai2.SetActive(false);
        }
        else if (cache.lantai == 2)
        {
            if (kantinModelLantai2 != null) kantinModelLantai2.SetActive(true);
            if (kantinModel != null)
                kantinModel.SetActive(filterLantaiAktif != 2);
        }

        Transform anchor = cache.frontAnchor != null ? cache.frontAnchor : cache.warungTransform;

        Quaternion anchorLocalRot = Quaternion.Inverse(kantinRoot.rotation) * anchor.rotation;
        Quaternion desiredAnchorWorldRot = Quaternion.LookRotation(-arCamera.transform.forward, arCamera.transform.up);
        targetRot = desiredAnchorWorldRot * Quaternion.Inverse(anchorLocalRot);

        targetScale = Vector3.one * scaleFokus;

        Vector3 anchorLocalPos = kantinRoot.InverseTransformPoint(anchor.position);
        Vector3 desiredAnchorWorldPos = arCamera.transform.position
                                        + arCamera.transform.forward * jarakFokus
                                        + arCamera.transform.up * tinggiFokus;

        Vector3 scaledWorldOffset = targetRot * Vector3.Scale(anchorLocalPos, targetScale);
        targetPos = desiredAnchorWorldPos - scaledWorldOffset;

        sedangTransisi = true;

        TerapkanHighlight(namaNodeFBX, null);
    }

    public void HighlightPencarian(HashSet<string> nodeCocok)
    {
        if (!cacheSudahSiap)
            SiapkanCacheWarung();

        TerapkanHighlight(null, nodeCocok);
    }

    public void ResetHighlight()
    {
        TerapkanHighlight(null, null);
    }

    private void TerapkanHighlight(string nodeFokus, HashSet<string> nodeCocok)
    {
        adaHighlightAktif = false;

        foreach (KeyValuePair<string, WarungCache> pair in cacheWarung)
        {
            WarungCache item = pair.Value;
            bool nyalakan = false;

            if (!string.IsNullOrEmpty(nodeFokus))
            {
                nyalakan = string.Equals(item.namaNodeFBX, nodeFokus, StringComparison.OrdinalIgnoreCase);
            }
            else if (nodeCocok != null && nodeCocok.Count > 0)
            {
                nyalakan = nodeCocok.Contains(item.namaNodeFBX);
            }

            if (nyalakan)
                adaHighlightAktif = true;

            foreach (GameObject overlay in item.overlayObjects)
            {
                if (overlay != null)
                    overlay.SetActive(nyalakan);
            }
        }
    }

    private void ProsesInputBebas()
    {
        if (arCamera == null)
            return;

        if (Input.touchCount > 0)
        {
            if (Input.touchCount == 1)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    sedangDragDariUI = PointerDiAtasUI(touch.fingerId);
                }
                else if (touch.phase == TouchPhase.Moved && !sedangDragDariUI)
                {
                    PutarModel(touch.deltaPosition);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    sedangDragDariUI = false;
                }
            }
            else if (Input.touchCount == 2)
            {
                Touch t0 = Input.GetTouch(0);
                Touch t1 = Input.GetTouch(1);

                if (t0.phase == TouchPhase.Began || t1.phase == TouchPhase.Began)
                {
                    sedangDragDariUI = PointerDiAtasUI(t0.fingerId) || PointerDiAtasUI(t1.fingerId);
                }

                if (!sedangDragDariUI)
                {
                    Vector2 prevPos0 = t0.position - t0.deltaPosition;
                    Vector2 prevPos1 = t1.position - t1.deltaPosition;
                    float prevMag = (prevPos0 - prevPos1).magnitude;
                    float currMag = (t0.position - t1.position).magnitude;
                    float deltaPinch = (currMag - prevMag) * 0.008f;
                    ZoomModel(deltaPinch);

                    Vector2 avgDelta = (t0.deltaPosition + t1.deltaPosition) * 0.5f;
                    GeserModel(avgDelta);
                }
            }

            return;
        }

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            sedangDragDariUI = PointerDiAtasUI(-1);
            posisiMouseSebelumnya = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
        {
            sedangDragDariUI = false;
        }

        if (!sedangDragDariUI)
        {
            Vector3 delta = Input.mousePosition - posisiMouseSebelumnya;

            if (Input.GetMouseButton(0))
            {
                GeserModel(delta);
            }
            else if (Input.GetMouseButton(1))
            {
                PutarModel(delta);
            }
        }

        posisiMouseSebelumnya = Input.mousePosition;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) < 0.0001f)
            scroll = Input.GetAxis("Mouse ScrollWheel") * 10f;

        if (Mathf.Abs(scroll) > 0.0001f && !PointerDiAtasUI(-1))
        {
            ZoomModel(scroll * 0.25f);
        }
    }

    private void GeserModel(Vector2 delta)
    {
        Vector3 geser = (arCamera.transform.right * delta.x + arCamera.transform.up * delta.y) * kecepatanGeser;
        targetPos += geser;
        sedangTransisi = true;
    }

    private void PutarModel(Vector2 delta)
    {
        Quaternion rotY = Quaternion.AngleAxis(-delta.x * kecepatanPutar, Vector3.up);
        Quaternion rotX = Quaternion.AngleAxis(delta.y * kecepatanPutar, arCamera.transform.right);
        targetRot = rotY * rotX * targetRot;
        sedangTransisi = true;
    }

    private void ZoomModel(float delta)
    {
        float nextScale = Mathf.Clamp(targetScale.x + delta * kecepatanZoom, minScaleBebas, maxScaleBebas);
        targetScale = Vector3.one * nextScale;
        sedangTransisi = true;
    }

    private bool PointerDiAtasUI(int fingerId)
    {
        if (EventSystem.current == null)
            return false;

        return fingerId >= 0
            ? EventSystem.current.IsPointerOverGameObject(fingerId)
            : EventSystem.current.IsPointerOverGameObject();
    }

    private Transform CariFrontAnchor(Transform warungTransform)
    {
        Transform exact = CariChildRekursif(warungTransform, "FrontAnchor");
        if (exact != null)
            return exact;

        foreach (Transform child in warungTransform.GetComponentsInChildren<Transform>(true))
        {
            if (child.name.IndexOf("FrontAnchor", StringComparison.OrdinalIgnoreCase) >= 0)
                return child;
        }

        Debug.LogWarning($"[KantinARController] FrontAnchor tidak ditemukan pada {warungTransform.name}, memakai transform induk.");
        return warungTransform;
    }

    private Transform CariChildRekursif(Transform parent, string targetName)
    {
        if (string.Equals(parent.name, targetName, StringComparison.OrdinalIgnoreCase))
            return parent;

        foreach (Transform child in parent)
        {
            Transform ditemukan = CariChildRekursif(child, targetName);
            if (ditemukan != null)
                return ditemukan;
        }

        return null;
    }
}