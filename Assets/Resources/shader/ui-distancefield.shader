// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/UI/DistanceField"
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
_OutlineColor ("OutlineColor", Color) = (1,1,1,1)
_OuterFillRatio ("OuterFillRatio", Range(0,1)) = 0
_OutlineSoftness ("Outline Softness", Range(0,1)) = 0.02
_FaceDilate ("Face Dilate", Range(-1,1)) = 0
_Sharpness ("Sharpness", Range(-1,1)) = 0
[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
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
in mediump vec4 in_COLOR0;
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
    vs_COLOR0 = in_COLOR0 * _Color;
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
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
uniform 	float _OuterFillRatio;
uniform 	float _Sharpness;
uniform 	float _OutlineSoftness;
uniform 	float _FaceDilate;
uniform 	mediump vec4 _OutlineColor;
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
layout(location = 1) out mediump vec4 SV_Target1;
layout(location = 2) out mediump vec4 SV_Target2;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec3 u_xlat0;
bvec3 u_xlatb0;
#else
float u_xlat0;
bool u_xlatb0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec3 u_xlat0;
bvec3 u_xlatb0;
#else
float u_xlat0;
bool u_xlatb0;
#endif
#endif
mediump vec3 u_xlat16_1;
vec2 u_xlat2;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
bvec2 u_xlatb2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
bvec2 u_xlatb2;
#endif
#endif
vec2 u_xlat3;
mediump vec2 u_xlat16_3;
bool u_xlatb3;
mediump float u_xlat16_4;
float u_xlat6;
bool u_xlatb6;
mediump float u_xlat16_7;
void main()
{
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = _OutlineSoftness * 0.5;
#else
    u_xlat0 = _OutlineSoftness * 0.5;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = _OutlineSoftness * 0.5;
#else
    u_xlat0 = _OutlineSoftness * 0.5;
#endif
#endif
    u_xlat3.xy = vs_TEXCOORD0.xy + _TextureSampleAdd.xy;
    u_xlat16_3.xy = texture(_MainTex, u_xlat3.xy).xw;
    u_xlat16_1.x = dFdx(u_xlat16_3.x);
    u_xlat16_4 = dFdy(u_xlat16_3.x);
    u_xlat16_1.x = abs(u_xlat16_4) + abs(u_xlat16_1.x);
    u_xlat2.xy = (-vec2(_Sharpness, _OuterFillRatio)) + vec2(1.0, 1.0);
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat16_1.x * u_xlat2.x + u_xlat0.x;
    u_xlat16_1.x = u_xlat0.x + 0.5;
    u_xlat16_4 = (-u_xlat0.x) + 0.5;
#else
    u_xlat0 = u_xlat16_1.x * u_xlat2.x + u_xlat0;
    u_xlat16_1.x = u_xlat0 + 0.5;
    u_xlat16_4 = (-u_xlat0) + 0.5;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat16_1.x * u_xlat2.x + u_xlat0.x;
    u_xlat16_1.x = u_xlat0.x + 0.5;
    u_xlat16_4 = (-u_xlat0.x) + 0.5;
#else
    u_xlat0 = u_xlat16_1.x * u_xlat2.x + u_xlat0;
    u_xlat16_1.x = u_xlat0 + 0.5;
    u_xlat16_4 = (-u_xlat0) + 0.5;
#endif
#endif
    u_xlat16_1.x = (-u_xlat16_4) + u_xlat16_1.x;
    u_xlat16_4 = u_xlat16_3.x + (-u_xlat16_4);
    u_xlat16_1.x = float(1.0) / u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_4 = u_xlat16_1.x * -2.0 + 3.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
    u_xlat16_4 = u_xlat16_3.y * u_xlat16_1.x;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.x = u_xlat16_1.x>=0.899999976;
#else
    u_xlatb0 = u_xlat16_1.x>=0.899999976;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.x = u_xlat16_1.x>=0.899999976;
#else
    u_xlatb0 = u_xlat16_1.x>=0.899999976;
#endif
#endif
    u_xlat16_1.x = u_xlat16_1.x * 0.5 + u_xlat16_3.x;
    u_xlat16_7 = u_xlat16_3.y * _OutlineColor.w;
    u_xlat3.x = _FaceDilate * 0.5 + u_xlat16_1.x;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = (u_xlatb0.x) ? 1.0 : 0.0;
#else
    u_xlat16_1.x = (u_xlatb0) ? 1.0 : 0.0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = (u_xlatb0.x) ? 1.0 : 0.0;
#else
    u_xlat16_1.x = (u_xlatb0) ? 1.0 : 0.0;
#endif
#endif
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_4;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat3.x * 10.0;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.x = u_xlat0.x * u_xlat16_7;
#else
    u_xlat0 = u_xlat3.x * 10.0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat6 = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat16_7;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat3.x * 10.0;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat6 = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat6;
    u_xlat0.x = u_xlat0.x * u_xlat16_7;
#else
    u_xlat0 = u_xlat3.x * 10.0;
    u_xlat0 = clamp(u_xlat0, 0.0, 1.0);
    u_xlat6 = u_xlat0 * -2.0 + 3.0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat6;
    u_xlat0 = u_xlat0 * u_xlat16_7;
#endif
#endif
    u_xlatb6 = u_xlat3.x>=u_xlat2.y;
    u_xlatb3 = u_xlat3.x<1.0;
    u_xlatb3 = u_xlatb6 && u_xlatb3;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = (u_xlatb3) ? u_xlat0.x : u_xlat16_1.x;
    u_xlatb0.xz = greaterThanEqual(vs_TEXCOORD1.xxyx, _ClipRect.xxyx).xz;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat0.xz = u_xlat0.xz * u_xlat2.xy;
    u_xlat0.x = u_xlat0.z * u_xlat0.x;
    u_xlat6 = u_xlat16_1.x * u_xlat0.x + -0.00999999978;
    u_xlat0.x = u_xlat0.x * u_xlat16_1.x;
    SV_Target0.w = u_xlat0.x;
    u_xlatb0.x = u_xlat6<0.0;
    if(u_xlatb0.x){discard;}
#else
    u_xlat16_1.x = (u_xlatb3) ? u_xlat0 : u_xlat16_1.x;
    u_xlat0 = u_xlat16_1.x + -0.00999999978;
    SV_Target0.w = u_xlat16_1.x;
    u_xlatb0 = u_xlat0<0.0;
    if(u_xlatb0){discard;}
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = (u_xlatb3) ? u_xlat0.x : u_xlat16_1.x;
    u_xlatb0.xz = greaterThanEqual(vs_TEXCOORD1.xxyx, _ClipRect.xxyx).xz;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat0.xz = u_xlat0.xz * u_xlat2.xy;
    u_xlat0.x = u_xlat0.z * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_1.x;
    SV_Target0.w = u_xlat0.x;
#else
    SV_Target0.w = (u_xlatb3) ? u_xlat0 : u_xlat16_1.x;
#endif
#endif
    u_xlat16_1.xyz = vs_COLOR0.xyz;
    SV_Target0.xyz = (bool(u_xlatb3)) ? _OutlineColor.xyz : u_xlat16_1.xyz;
    SV_Target1 = vec4(0.0, 0.0, 0.0, 1.0);
    SV_Target2 = vec4(0.0, 0.0, 0.0, 1.0);
    return;
}
#endif
ENDGLSL
}
}
}
