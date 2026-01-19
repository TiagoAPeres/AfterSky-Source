Shader "Custom/YellowGlowShader"
{
    Properties
    {
        _MainColor("Main Color", Color) = (1, 1, 0, 1)
        _GlowColor("Glow Color", Color) = (1, 1, 0, 1)
        _GlowStrength("Glow Strength", Range(0, 1)) = 0.5
    }

        SubShader
    {
        Tags { "RenderType" = "Opaque" }

        CGPROGRAM
        #pragma surface surf Lambert

        sampler2D _MainTex;
        fixed4 _MainColor;
        fixed4 _GlowColor;
        float _GlowStrength;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 mainColor = _MainColor;
            fixed4 glowColor = _GlowColor * _GlowStrength;

            o.Albedo = mainColor.rgb;
            o.Emission = mainColor.rgb * glowColor.rgb;
        }
        ENDCG
    }

        FallBack "Diffuse"
}
