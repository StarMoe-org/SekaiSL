// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/UI/FadeAlphaVertical"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
_Color ("Tint", Color) = (1,1,1,1)
_StencilComp ("Stencil Comparison", Float) = 8
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
_ContentSize ("_ContentSize", Vector) = (0,0,0,0)
_Border ("_Border", Vector) = (0,0,0,0)
_FadeIntensity ("Fade Intensity", Float) = 0.01
[Toggle(FADE_HEAD)] _UseFadeHead ("Use Fade Head", Float) = 0
[Toggle(FADE_FOOT)] _UseFadeFoot ("Use Fade Foot", Float) = 0
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Name "Default"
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
#pragma multi_compile _ FADE_FOOT
#pragma multi_compile _ FADE_HEAD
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
uniform 	mediump vec4 _Color;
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
    u_xlat0 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat0;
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
uniform 	mediump vec4 _TextureSampleAdd;
#if defined(FADE_FOOT)
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
uniform 	vec4 _ContentSize;
uniform 	vec4 _Border;
uniform 	float _FadeIntensity;
#else
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
uniform 	vec4 _ContentSize;
uniform 	vec4 _Border;
uniform 	float _FadeIntensity;
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
#if defined(FADE_FOOT)
in highp vec4 vs_TEXCOORD1;
#else
#if defined(FADE_HEAD)
in highp vec4 vs_TEXCOORD1;
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in highp vec4 vs_TEXCOORD1;
#endif
#endif
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(FADE_FOOT)
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#else
vec4 u_xlat0;
#endif
bool u_xlatb0;
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat0;
#else
vec4 u_xlat0;
#endif
#endif
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat0;
#else
vec4 u_xlat0;
#endif
bool u_xlatb0;
#else
vec4 u_xlat0;
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
#endif
#endif
#endif
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat2;
bvec2 u_xlatb2;
mediump float u_xlat16_3;
vec2 u_xlat4;
bvec2 u_xlatb4;
vec2 u_xlat8;
#else
mediump float u_xlat16_2;
float u_xlat3;
vec2 u_xlat6;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
bvec2 u_xlatb3;
vec2 u_xlat6;
#else
float u_xlat2;
vec2 u_xlat4;
#endif
#endif
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat2;
bvec2 u_xlatb2;
mediump float u_xlat16_3;
vec2 u_xlat4;
bvec2 u_xlatb4;
#else
mediump float u_xlat16_2;
float u_xlat3;
#endif
#else
float u_xlat2;
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat4;
#endif
#endif
#endif
#else
vec4 u_xlat0;
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
#else
bool u_xlatb0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
#endif
#endif
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
#if defined(UNITY_UI_ALPHACLIP)
mediump float u_xlat16_2;
float u_xlat3;
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat6;
#endif
#else
float u_xlat2;
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat4;
#endif
#endif
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump float u_xlat16_2;
#else
mediump vec4 u_xlat16_0;
bool u_xlatb0;
mediump float u_xlat16_1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
#else
mediump vec4 u_xlat16_0;
#endif
#endif
#endif
#endif
void main()
{
#if defined(FADE_FOOT)
#if defined(FADE_HEAD)
    u_xlat0.x = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat0.xy = u_xlat0.xx + (-_Border.yz);
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat4.x = max(u_xlat0.y, -1.0);
#else
    u_xlat3 = max(u_xlat0.y, -1.0);
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat3.x = max(u_xlat0.y, -1.0);
#else
    u_xlat2 = max(u_xlat0.y, -1.0);
#endif
#endif
    u_xlat0.x = u_xlat0.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat4.x = min(u_xlat4.x, 0.0);
    u_xlat8.xy = (-_Border.yw) + _Border.xz;
    u_xlat8.xy = u_xlat8.xy * vec2(0.5, 0.5);
    u_xlat4.x = (-u_xlat4.x) / u_xlat8.y;
    u_xlat0.x = u_xlat0.x / u_xlat8.x;
    u_xlat0.x = u_xlat4.x + u_xlat0.x;
#else
    u_xlat3 = min(u_xlat3, 0.0);
    u_xlat6.xy = (-_Border.yw) + _Border.xz;
    u_xlat6.xy = u_xlat6.xy * vec2(0.5, 0.5);
    u_xlat3 = (-u_xlat3) / u_xlat6.y;
    u_xlat0.x = u_xlat0.x / u_xlat6.x;
    u_xlat0.x = u_xlat3 + u_xlat0.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat3.x = min(u_xlat3.x, 0.0);
    u_xlat6.xy = (-_Border.yw) + _Border.xz;
    u_xlat6.xy = u_xlat6.xy * vec2(0.5, 0.5);
    u_xlat3.x = (-u_xlat3.x) / u_xlat6.y;
    u_xlat0.x = u_xlat0.x / u_xlat6.x;
    u_xlat0.x = u_xlat3.x + u_xlat0.x;
#else
    u_xlat2 = min(u_xlat2, 0.0);
    u_xlat4.xy = (-_Border.yw) + _Border.xz;
    u_xlat4.xy = u_xlat4.xy * vec2(0.5, 0.5);
    u_xlat2 = (-u_xlat2) / u_xlat4.y;
    u_xlat0.x = u_xlat0.x / u_xlat4.x;
    u_xlat0.x = u_xlat2 + u_xlat0.x;
#endif
#endif
    u_xlat0.x = (-u_xlat0.x) * _FadeIntensity + vs_COLOR0.w;
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat0 = u_xlat0 + (-_Border.z);
    u_xlat0 = max(u_xlat0, -1.0);
    u_xlat0 = min(u_xlat0, 0.0);
    u_xlat4.x = (-_Border.w) + _Border.z;
    u_xlat4.x = u_xlat4.x * 0.5;
    u_xlat0 = (-u_xlat0) / u_xlat4.x;
    u_xlat0 = (-u_xlat0) * _FadeIntensity + vs_COLOR0.w;
#else
    u_xlat0.x = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat0.x = u_xlat0.x + (-_Border.z);
    u_xlat0.x = max(u_xlat0.x, -1.0);
    u_xlat0.x = min(u_xlat0.x, 0.0);
    u_xlat3 = (-_Border.w) + _Border.z;
    u_xlat3 = u_xlat3 * 0.5;
    u_xlat0.x = (-u_xlat0.x) / u_xlat3;
    u_xlat0.x = (-u_xlat0.x) * _FadeIntensity + vs_COLOR0.w;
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
    u_xlat2 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat2 = u_xlat2 + (-_Border.z);
    u_xlat2 = max(u_xlat2, -1.0);
    u_xlat2 = min(u_xlat2, 0.0);
    u_xlat4 = (-_Border.w) + _Border.z;
    u_xlat4 = u_xlat4 * 0.5;
    u_xlat2 = (-u_xlat2) / u_xlat4;
    u_xlat2 = (-u_xlat2) * _FadeIntensity + vs_COLOR0.w;
#else
    u_xlat0.x = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat0.x = u_xlat0.x + (-_Border.z);
    u_xlat0.x = max(u_xlat0.x, -1.0);
    u_xlat0.x = min(u_xlat0.x, 0.0);
    u_xlat2 = (-_Border.w) + _Border.z;
    u_xlat2 = u_xlat2 * 0.5;
    u_xlat0.x = (-u_xlat0.x) / u_xlat2;
    u_xlat0.x = (-u_xlat0.x) * _FadeIntensity + vs_COLOR0.w;
#endif
#endif
#endif
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
#if defined(FADE_HEAD)
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat0.x * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlatb4.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat4.x = u_xlatb4.x ? float(1.0) : 0.0;
    u_xlat4.y = u_xlatb4.y ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat4.xy = u_xlat4.xy * u_xlat2.xy;
    u_xlat4.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_3 = u_xlat0.x * u_xlat4.x + -0.00100000005;
    u_xlat1.w = u_xlat4.x * u_xlat0.x;
    SV_Target0 = u_xlat1;
    u_xlatb0 = u_xlat16_3<0.0;
#else
    u_xlat16_2 = u_xlat1.w * u_xlat0.x + -0.00100000005;
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
    u_xlatb0 = u_xlat16_2<0.0;
#endif
    if(u_xlatb0){discard;}
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat0.x * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlatb3.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat3.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat3.y = u_xlatb3.y ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat3.xy = u_xlat3.xy * u_xlat2.xy;
    u_xlat3.x = u_xlat3.y * u_xlat3.x;
    u_xlat1.w = u_xlat3.x * u_xlat0.x;
    SV_Target0 = u_xlat1;
#else
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
#endif
#endif
#else
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0 = u_xlat0 * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlatb4.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat4.x = u_xlatb4.x ? float(1.0) : 0.0;
    u_xlat4.y = u_xlatb4.y ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat4.xy = u_xlat4.xy * u_xlat2.xy;
    u_xlat4.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_3 = u_xlat0 * u_xlat4.x + -0.00100000005;
    u_xlat1.w = u_xlat4.x * u_xlat0;
    SV_Target0 = u_xlat1;
    u_xlatb0 = u_xlat16_3<0.0;
#else
    u_xlat16_2 = u_xlat1.w * u_xlat0.x + -0.00100000005;
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
    u_xlatb0 = u_xlat16_2<0.0;
#endif
    if(u_xlatb0){discard;}
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat2 = u_xlat2 * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlat1.w = u_xlat0.x * u_xlat2;
    SV_Target0 = u_xlat1;
#else
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
#endif
#endif
#endif
#else
#if defined(FADE_HEAD)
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
    u_xlat3 = (-_Border.y) + _Border.x;
    u_xlat3 = u_xlat3 * 0.5;
    u_xlat6 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat6 = u_xlat6 + (-_Border.y);
    u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
    u_xlat3 = u_xlat6 / u_xlat3;
    u_xlat3 = (-u_xlat3) * _FadeIntensity + vs_COLOR0.w;
#else
    u_xlat0.x = (-_Border.y) + _Border.x;
    u_xlat0.x = u_xlat0.x * 0.5;
    u_xlat3 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat3 = u_xlat3 + (-_Border.y);
    u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
    u_xlat0.x = u_xlat3 / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * _FadeIntensity + vs_COLOR0.w;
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
    u_xlat2 = (-_Border.y) + _Border.x;
    u_xlat2 = u_xlat2 * 0.5;
    u_xlat4 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat4 = u_xlat4 + (-_Border.y);
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    u_xlat2 = u_xlat4 / u_xlat2;
    u_xlat2 = (-u_xlat2) * _FadeIntensity + vs_COLOR0.w;
#else
    u_xlat0.x = (-_Border.y) + _Border.x;
    u_xlat0.x = u_xlat0.x * 0.5;
    u_xlat2 = vs_TEXCOORD1.y / _ContentSize.y;
    u_xlat2 = u_xlat2 + (-_Border.y);
    u_xlat2 = clamp(u_xlat2, 0.0, 1.0);
    u_xlat0.x = u_xlat2 / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * _FadeIntensity + vs_COLOR0.w;
#endif
#endif
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat3 = u_xlat3 * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlat16_2 = u_xlat3 * u_xlat0.x + -0.00100000005;
    u_xlat1.w = u_xlat0.x * u_xlat3;
    SV_Target0 = u_xlat1;
    u_xlatb0.x = u_xlat16_2<0.0;
    if(u_xlatb0.x){discard;}
#else
    u_xlat16_2 = u_xlat1.w * u_xlat0.x + -0.00100000005;
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
    u_xlatb0 = u_xlat16_2<0.0;
    if(u_xlatb0){discard;}
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat2 = u_xlat2 * u_xlat1.w;
    u_xlat1.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    u_xlat1.w = u_xlat0.x * u_xlat2;
    SV_Target0 = u_xlat1;
#else
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat0.xyz = u_xlat1.xyz * vs_COLOR0.xyz;
    SV_Target0 = u_xlat0;
#endif
#endif
#else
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
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat1 = u_xlat1 * vs_COLOR0;
    u_xlat16_2 = u_xlat1.w * u_xlat0.x + -0.00100000005;
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
    SV_Target0 = u_xlat1;
    u_xlatb0.x = u_xlat16_2<0.0;
    if(u_xlatb0.x){discard;}
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat16_1 = u_xlat0.w * vs_COLOR0.w + -0.00100000005;
    u_xlat0 = u_xlat0 * vs_COLOR0;
    SV_Target0 = u_xlat0;
    u_xlatb0 = u_xlat16_1<0.0;
    if(u_xlatb0){discard;}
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
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat1 = u_xlat1 * vs_COLOR0;
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
    SV_Target0 = u_xlat1;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat0 = u_xlat0 * vs_COLOR0;
    SV_Target0 = u_xlat0;
#endif
#endif
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
