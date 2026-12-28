using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KantinAppUI : MonoBehaviour
{
    [Header("Controller 3D")]
    public KantinARController arController;

    [Header("Panel Utama")]
    public GameObject mainMenuPanel;
    public GameObject arHudPanel;

    [Header("TopBar & Pencarian")]
    public TMP_InputField searchInput;
    public TMP_Text statusSearchText;

    [Header("List Drawer Warung")]
    public GameObject listDrawerPanel;
    public Transform listContentContainer;
    public GameObject warungItemPrefab;

    [Header("Kartu Detail Warung (Statis)")]
    public GameObject detailCardPanel;
    public TMP_Text detailNamaText;
    public TMP_Text detailMenuText;

    private int filterLantaiAktif = 0; // 0 = Semua, 1 = Lantai 1, 2 = Lantai 2

    private void Start()
    {
        if (searchInput != null)
        {
            searchInput.onValueChanged.RemoveListener(SaatPencarianBerubah);
            searchInput.onValueChanged.AddListener(SaatPencarianBerubah);
        }

        BukaMainMenu();
    }

    public void MulaiModeAR()
    {
        filterLantaiAktif = 0;

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (arHudPanel != null) arHudPanel.SetActive(true);
        if (detailCardPanel != null) detailCardPanel.SetActive(false);
        if (listDrawerPanel != null) listDrawerPanel.SetActive(false);

        if (searchInput != null)
            searchInput.SetTextWithoutNotify(string.Empty);

        TampilkanDaftarWarung(FilterWarung(string.Empty));
        AturStatus($"Menampilkan semua {KantinDatabase.DaftarWarung.Count} warung (Lt. 1 & Lt. 2)");

        if (arController != null)
            arController.MulaiAR();
    }

    public void BukaMainMenu()
    {
        if (arHudPanel != null) arHudPanel.SetActive(false);
        if (detailCardPanel != null) detailCardPanel.SetActive(false);
        if (listDrawerPanel != null) listDrawerPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);

        if (arController != null)
            arController.HentikanAR();
    }

    public void ToggleListDrawer()
    {
        if (listDrawerPanel == null)
            return;

        bool buka = !listDrawerPanel.activeSelf;
        listDrawerPanel.SetActive(buka);

        if (buka && detailCardPanel != null)
            detailCardPanel.SetActive(false);
    }

    public void PilihSemuaLantai() => AturFilterLantai(0);
    public void PilihLantai1() => AturFilterLantai(1);
    public void PilihLantai2() => AturFilterLantai(2);

    public void AturFilterLantai(int lantai)
    {
        filterLantaiAktif = Mathf.Clamp(lantai, 0, 2);

        if (arController != null)
        {
            arController.AturFilterLantai(filterLantaiAktif);
            if (arController.SedangFokus)
                arController.ResetKeModeBebas(false);
        }

        if (detailCardPanel != null)
            detailCardPanel.SetActive(false);

        string kata = searchInput != null ? searchInput.text.Trim() : string.Empty;
        List<WarungData> hasil = FilterWarung(kata);
        TampilkanDaftarWarung(hasil);
        PerbaruiStatusDanHighlight(kata, hasil);
    }

    public void BersihkanPencarian()
    {
        if (searchInput != null)
            searchInput.SetTextWithoutNotify(string.Empty);

        List<WarungData> hasil = FilterWarung(string.Empty);
        TampilkanDaftarWarung(hasil);
        AturStatusDefault(hasil.Count);

        if (arController != null && !arController.SedangFokus)
            arController.ResetHighlight();
    }

    public void MasukModeBebas()
    {
        if (detailCardPanel != null) detailCardPanel.SetActive(false);
        if (listDrawerPanel != null) listDrawerPanel.SetActive(false);

        if (arController != null)
        {
            arController.ResetKeModeBebas(false);

            string kata = searchInput != null ? searchInput.text.Trim() : string.Empty;
            if (string.IsNullOrEmpty(kata))
            {
                arController.ResetHighlight();
            }
            else
            {
                List<WarungData> cocok = FilterWarung(kata);
                HashSet<string> nodeCocok = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (WarungData w in cocok)
                    nodeCocok.Add(w.namaNodeFBX);

                arController.HighlightPencarian(nodeCocok);
            }
        }
    }

    private void SaatPencarianBerubah(string kataKunci)
    {
        string bersih = kataKunci != null ? kataKunci.Trim() : string.Empty;

        if (detailCardPanel != null)
            detailCardPanel.SetActive(false);

        if (listDrawerPanel != null)
            listDrawerPanel.SetActive(true);

        if (arController != null && arController.SedangFokus)
            arController.ResetKeModeBebas(false);

        List<WarungData> hasil = FilterWarung(bersih);
        TampilkanDaftarWarung(hasil);
        PerbaruiStatusDanHighlight(bersih, hasil);
    }

    private void PerbaruiStatusDanHighlight(string kataBersih, List<WarungData> hasil)
    {
        if (string.IsNullOrEmpty(kataBersih))
        {
            AturStatusDefault(hasil.Count);

            if (arController != null)
                arController.ResetHighlight();
            return;
        }

        if (hasil.Count > 0)
            AturStatus($"Ditemukan {hasil.Count} warung untuk \"{kataBersih}\"");
        else
            AturStatus($"Tidak ditemukan warung untuk \"{kataBersih}\"");

        if (arController != null)
        {
            HashSet<string> nodeCocok = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (WarungData w in hasil)
                nodeCocok.Add(w.namaNodeFBX);

            arController.HighlightPencarian(nodeCocok);
        }
    }

    private void AturStatusDefault(int jumlah)
    {
        if (filterLantaiAktif == 0)
            AturStatus($"Menampilkan semua {jumlah} warung (Lt. 1 & Lt. 2)");
        else
            AturStatus($"Menampilkan {jumlah} warung di Lantai {filterLantaiAktif}");
    }

    private List<WarungData> FilterWarung(string kataKunci)
    {
        List<WarungData> hasil = new List<WarungData>();

        foreach (WarungData w in KantinDatabase.DaftarWarung)
        {
            if (filterLantaiAktif != 0 && w.lantai != filterLantaiAktif)
                continue;

            if (w.CocokDenganPencarian(kataKunci))
                hasil.Add(w);
        }

        return hasil;
    }

    private void TampilkanDaftarWarung(List<WarungData> daftar)
    {
        if (listContentContainer == null || warungItemPrefab == null)
            return;

        for (int i = listContentContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(listContentContainer.GetChild(i).gameObject);
        }

        foreach (WarungData warung in daftar)
        {
            GameObject itemObj = Instantiate(warungItemPrefab, listContentContainer);
            itemObj.SetActive(true);

            TMP_Text[] texts = itemObj.GetComponentsInChildren<TMP_Text>(true);
            if (texts.Length > 0)
                texts[0].text = warung.NamaTampil();

            if (texts.Length > 1)
                texts[1].text = warung.RingkasanMenu();

            Button btn = itemObj.GetComponent<Button>();
            if (btn != null)
            {
                WarungData warungDipilih = warung;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => PilihWarung(warungDipilih));
            }
        }
    }

    private void PilihWarung(WarungData warung)
    {
        if (listDrawerPanel != null) listDrawerPanel.SetActive(false);
        if (detailCardPanel != null) detailCardPanel.SetActive(true);

        if (detailNamaText != null)
            detailNamaText.text = warung.NamaTampil();

        if (detailMenuText != null)
            detailMenuText.text = warung.FormatDaftarMenuRichText();

        if (arController != null)
            arController.FokusKeWarung(warung.namaNodeFBX);
    }

    private void AturStatus(string pesan)
    {
        if (statusSearchText != null)
            statusSearchText.text = pesan;
    }
}