Shader "Custom/KantinHighlightXRay"
{
    Properties
    {
        _Color ("Warna Cahaya", Color) = (1, 1, 1, 0.85)
        _RimPower ("Ketajaman Tepi 3D", Range(0.5, 5.0)) = 1.6
        _MinFill ("Isi Tengah Minimum", Range(0.0, 1.0)) = 0.45
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Overlay"
            "RenderType" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            ZWrite Off
            ZTest Always
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;
            half _RimPower;
            half _MinFill;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldViewDir : TEXCOORD1;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldViewDir = UnityWorldSpaceViewDir(worldPos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 v = normalize(i.worldViewDir);
                float ndotv = saturate(abs(dot(n, v)));
                float rim = pow(1.0 - ndotv, _RimPower);
                float faktor = lerp(_MinFill, 1.0, rim);

                fixed4 col = _Color;
                col.a *= faktor;
                return col;
            }
            ENDCG
        }
    }
}