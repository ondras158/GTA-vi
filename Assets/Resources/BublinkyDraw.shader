// Draws everything in Bublinky: flat shapes, gradients, text and images, with stencil-based fills and clipping.
Shader "Hidden/BublinkyDraw"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Mode ("Mode", Float) = 0
        _R0 ("Radial inner", Float) = 0
        _SrcBlend ("Src", Float) = 5
        _DstBlend ("Dst", Float) = 10
        _SrcBlendA ("SrcA", Float) = 1
        _DstBlendA ("DstA", Float) = 10
        _ColorMask ("ColorMask", Float) = 15
        _SRef ("Stencil Ref", Float) = 0
        _SRM ("Stencil ReadMask", Float) = 255
        _SWM ("Stencil WriteMask", Float) = 0
        _SComp ("Stencil Comp", Float) = 8
        _SPassF ("Stencil Pass Front", Float) = 0
        _SPassB ("Stencil Pass Back", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always Lighting Off Fog { Mode Off }
        Blend [_SrcBlend] [_DstBlend], [_SrcBlendA] [_DstBlendA]
        ColorMask [_ColorMask]
        Stencil
        {
            Ref [_SRef]
            ReadMask [_SRM]
            WriteMask [_SWM]
            CompFront [_SComp]
            CompBack [_SComp]
            PassFront [_SPassF]
            PassBack [_SPassB]
            FailFront Keep
            FailBack Keep
            ZFailFront Keep
            ZFailBack Keep
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Mode;
            float _R0;
            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }
            float4 frag (v2f i) : SV_Target
            {
                if (_Mode < 0.5) return tex2D(_MainTex, i.uv) * i.color;              // image or flat color
                if (_Mode < 1.5) return float4(i.color.rgb, i.color.a * tex2D(_MainTex, i.uv).a); // text / tinted image
                float t = _Mode < 2.5 ? i.uv.x : (length(i.uv) - _R0) / max(0.0001, 1 - _R0); // gradients
                return tex2D(_MainTex, float2(saturate(t), 0.5)) * i.color;
            }
            ENDCG
        }
    }
}
