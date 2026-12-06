Shader "Custom/SelectionBoxOverlay"
{
    Properties
    {
        _Color ("Visible Color", Color) = (0, 1, 0, 0.25)
        _OccludedColor ("Behind Terrain Color", Color) = (0.35, 0.55, 0.35, 0.12)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10" "RenderType"="Transparent" "IgnoreProjector"="True" }
        
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        // visible box
        Pass
        {
            Name "SelectionBoxVisible"
            Tags { "LightMode" = "SelectionBoxVisible" }
            ZTest LEqual

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _Color;
            }
            ENDCG
        }

        // usually blocked parts of the box
        Pass
        {
            Name "SelectionBoxOccluded"
            Tags { "LightMode" = "SelectionBoxOccluded" }
            ZTest Greater

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _OccludedColor;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                return _OccludedColor;
            }
            ENDCG
        }
    }
}