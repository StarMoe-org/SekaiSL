// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Shader Forge/TintMaskShader"
{
Properties {
_MainTex ("MainTexture", 2D) = "white" {}
_MaskTexture ("MaskTexture", 2D) = "white" {}
_UV_rotate ("UV_rotate", Range(-10,10)) = 0
_UV_panner ("UV_panner", Range(-1,1)) = 0
_Tint ("Tint", Color) = (1,1,1,1)
_BlackColor ("BlackColor", Color) = (0,0,0,1)
_WhiteColor ("WhiteColor", Color) = (1,1,1,1)
_monocolor ("mono <=> color", Range(0,1)) = 1
[HideInInspector] _Cutoff ("Alpha cutoff", Range(0,1)) = 0.5
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Name "FORWARD"
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="FORWARDBASE" "QUEUE"="Transparent" "RenderType"="Transparent" "SHADOWSUPPORT"="true" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Back
ZTest LEqual
ZWrite Off
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
// 此 Pass 的程序未恢复。
}
}
Fallback "Diffuse"
}
