// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Transparent-Fallback"
{
Properties {
}
SubShader {
Tags { "RenderType"="Opaque" }
LOD 100
Pass {
Tags { "RenderType"="Opaque" }
Blend Zero Zero, Zero Zero
BlendOp Add, Add
ColorMask 0
Cull Back
ZTest LEqual
ZWrite On
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#ifdef VERTEX
#version 300 es
void main()
{
    gl_Position = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
layout(location = 0) out highp vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}
#endif
ENDGLSL
}
}
}
