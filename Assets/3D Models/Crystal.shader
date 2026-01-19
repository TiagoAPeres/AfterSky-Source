Shader "Custom/BlueShader"
{
    Properties
    {
        _MainColor("Main Color", Color) = (0, 0, 1, 1)
    }

        SubShader
    {
        Tags { "RenderType" = "Opaque" }

        CGPROGRAM
        #pragma surface surf Lambert

        sampler2D _MainTex;
        fixed4 _MainColor;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _MainColor;
            o.Albedo = c.rgb;
            o.Alpha = c.a;
        }
        ENDCG
    }

        FallBack "Diffuse"
}