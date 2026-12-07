// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/UI/UIFakeFog"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
_FogColor ("FogColor", Color) = (1,1,1,1)
_StencilComp ("Stencil Comparison", Float) = 8
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Name "UIFakeFog"
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask [_ColorMask]
Cull Off
ZTest [unity_GUIZTestMode]
ZWrite Off
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref [_Stencil]
ReadMask [_StencilReadMask]
WriteMask [_StencilWriteMask]
Comp [_StencilComp]
Pass [_StencilOp]
}
GLSLPROGRAM
#pragma multi_compile _ UNITY_UI_ALPHACLIP
#pragma multi_compile _ UNITY_UI_CLIP_RECT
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
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_COLOR0 = in_COLOR0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_POSITION0;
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
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
uniform 	mediump vec4 _FogColor;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat0;
bvec4 u_xlatb0;
mediump vec4 u_xlat16_1;
mediump float u_xlat16_2;
vec3 u_xlat3;
float u_xlat4;
bool u_xlatb13;
#else
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump float u_xlat16_1;
vec3 u_xlat2;
bool u_xlatb2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat0;
bvec4 u_xlatb0;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
float u_xlat3;
#else
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
#endif
#endif
void main()
{
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlatb0.zw = greaterThanEqual(_ClipRect.zzzw, vs_TEXCOORD1.xxxy).zw;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat0.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat0.xy = u_xlat0.zw * u_xlat0.xy;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat4 = u_xlat16_1.w * vs_COLOR0.w;
    u_xlat16_2 = u_xlat4 * u_xlat0.x + -0.00100000005;
    u_xlat0.w = u_xlat0.x * u_xlat4;
    u_xlatb13 = u_xlat16_2<0.0;
    if(u_xlatb13){discard;}
    u_xlat3.xyz = (-u_xlat16_1.xyz) + _FogColor.xyz;
    u_xlat0.xyz = vs_COLOR0.xxx * u_xlat3.xyz + u_xlat16_1.xyz;
    SV_Target0 = u_xlat0;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_1 = u_xlat16_0.w * vs_COLOR0.w + -0.00100000005;
    u_xlatb2 = u_xlat16_1<0.0;
    if(u_xlatb2){discard;}
    u_xlat2.xyz = (-u_xlat16_0.xyz) + _FogColor.xyz;
    u_xlat1.xyz = vs_COLOR0.xxx * u_xlat2.xyz + u_xlat16_0.xyz;
    u_xlat1.w = u_xlat16_0.w * vs_COLOR0.w;
    SV_Target0 = u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlatb0.zw = greaterThanEqual(_ClipRect.zzzw, vs_TEXCOORD1.xxxy).zw;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat0.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat0.xy = u_xlat0.zw * u_xlat0.xy;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat3 = u_xlat16_1.w * vs_COLOR0.w;
    u_xlat0.w = u_xlat0.x * u_xlat3;
    u_xlat2.xyz = (-u_xlat16_1.xyz) + _FogColor.xyz;
    u_xlat0.xyz = vs_COLOR0.xxx * u_xlat2.xyz + u_xlat16_1.xyz;
    SV_Target0 = u_xlat0;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1.xyz = (-u_xlat16_0.xyz) + _FogColor.xyz;
    u_xlat1.xyz = vs_COLOR0.xxx * u_xlat1.xyz + u_xlat16_0.xyz;
    u_xlat1.w = u_xlat16_0.w * vs_COLOR0.w;
    SV_Target0 = u_xlat1;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
