// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Universal Render Pipeline/XR/XROcclusionMesh"
{
Properties {
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" }
LOD 0
Pass {
Tags { "RenderPipeline"="UniversalPipeline" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask 0
Cull Off
ZTest Always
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
in highp vec4 in_POSITION0;
void main()
{
    gl_Position.xy = in_POSITION0.xy * vec2(2.0, -2.0) + vec2(-1.0, 1.0);
    gl_Position.zw = vec2(-1.0, 1.0);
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
