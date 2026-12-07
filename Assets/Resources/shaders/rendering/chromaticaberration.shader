// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/SekaiRP/PostEffect/ChromaticAberration"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
}
SubShader {
Tags { "RenderType"="Opaque" }
LOD 100
Pass {
Name "ChromaticAberration"
Tags { "RenderType"="Opaque" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask RGBA
Cull Off
ZTest Always
ZWrite Off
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
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 _MainTex_ST;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	int _ChromaticAberrationParamType;
uniform 	vec2 _ChromaticAberrationOffsetR;
uniform 	vec2 _ChromaticAberrationOffsetG;
uniform 	vec2 _ChromaticAberrationOffsetB;
uniform 	vec3 _ChromaticAberrationScale;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump float u_xlat16_0;
vec4 u_xlat1;
vec2 u_xlat4;
mediump float u_xlat16_4;
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat4.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat0.xy = u_xlat4.xx * u_xlat0.xy;
    u_xlat0.xy = u_xlat0.xy * vec2(-0.0333333351, -0.0333333351);
    u_xlat4.x = float(_ChromaticAberrationParamType);
    u_xlat0.xy = u_xlat4.xx * u_xlat0.xy;
    u_xlat4.xy = vs_TEXCOORD0.xy + (-vec2(_ChromaticAberrationOffsetR.x, _ChromaticAberrationOffsetR.y));
    u_xlat4.xy = u_xlat0.xy * _ChromaticAberrationScale.xx + u_xlat4.xy;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_4 = texture(_MainTex, u_xlat4.xy).x;
    SV_Target0.x = u_xlat16_4;
    u_xlat1 = vs_TEXCOORD0.xyxy + (-vec4(_ChromaticAberrationOffsetG.x, _ChromaticAberrationOffsetG.y, _ChromaticAberrationOffsetB.x, _ChromaticAberrationOffsetB.y));
    u_xlat4.xy = u_xlat0.xy * _ChromaticAberrationScale.yy + u_xlat1.xy;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat0.xy = u_xlat0.xy * _ChromaticAberrationScale.zz + u_xlat1.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy).z;
    SV_Target0.z = u_xlat16_0;
    u_xlat16_0 = texture(_MainTex, u_xlat4.xy).y;
    SV_Target0.y = u_xlat16_0;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
}
