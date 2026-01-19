Shader "Custom/WhiteTransparentGlow"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Color("Color", Color) = (1, 1, 1, 1)
        _Transparency("Transparency", Range(0, 1)) = 0.5
        _GlowColor("Glow Color", Color) = (1, 1, 1, 1)
        _GlowStrength("Glow Strength", Range(0, 10)) = 1
    }

        SubShader
        {
            Tags {"Queue" = "Transparent" "RenderType" = "Transparent"}
            LOD 200

            CGPROGRAM
            #pragma surface surf Lambert

            sampler2D _MainTex;
            fixed4 _Color;
            half _Transparency;
            fixed4 _GlowColor;
            half _GlowStrength;

            struct Input
            {
                float2 uv_MainTex;
            };

            void surf(Input IN, inout SurfaceOutput o)
            {
                fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
                c.a *= _Transparency;

                fixed4 glow = _GlowColor * _GlowStrength;
                c.rgb += glow.rgb;

                o.Albedo = c.rgb;
                o.Alpha = c.a;
            }
            ENDCG
        }
            FallBack "Diffuse"
}
