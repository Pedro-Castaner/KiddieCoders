Shader "Custom/DisolverBorde"
{
    Properties
    {
        _MainTex ("Textura Principal", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _AlturaBase ("Altura Base del Modelo", Float) = 0.0
        _AlturaBorde ("Altura donde empieza a desvanecerse", Float) = 0.3
        _Suavidad ("Suavidad del borde", Range(0.01, 2.0)) = 0.3
    }

    SubShader
    {
        Tags { "Queue"="Transparent+1" "RenderType"="Transparent" }
        LOD 200

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float4 _Color;
            float _AlturaBase;
            float _AlturaBorde;
            float _Suavidad;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                // Solo disuelve la parte inferior del modelo
                float alturaRelativa = i.worldPos.y - _AlturaBase;
                float alpha = smoothstep(0, _Suavidad, alturaRelativa - _AlturaBorde);
                col.a *= alpha;

                // Descartar pixels completamente transparentes
                clip(col.a - 0.01);

                return col;
            }
            ENDCG
        }
    }
}