// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/Movie/Grid/AndroidSofdecPrimeYuv"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
[HideInInspector] _MovieTexture_ST ("MovieTexture_ST", Vector) = (1,1,0,0)
[HideInInspector] _MovieChromaTexture_ST ("MovieChromaTexture_ST", Vector) = (1,1,0,0)
[HideInInspector] _MovieAlphaTexture_ST ("MovieAlphaTexture_ST", Vector) = (1,1,0,0)
[HideInInspector] _TextureY ("TextureY", 2D) = "white" {}
[HideInInspector] _TextureU ("TextureU", 2D) = "white" {}
[HideInInspector] _TextureV ("TextureV", 2D) = "white" {}
[HideInInspector] _TextureUV ("TextureUV", 2D) = "white" {}
[HideInInspector] _TextureA ("TextureA", 2D) = "white" {}
[HideInInspector] _SrcBlendMode ("SrcBlendMode", Float) = 0
[HideInInspector] _DstBlendMode ("DstBlendMode", Float) = 0
[HideInInspector] _CullMode ("CullMode", Float) = 2
[HideInInspector] _ZWriteMode ("ZWriteMode", Float) = 1
[HideInInspector] _Filter ("Filter", Float) = 0.75
}
SubShader {
Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
LOD 0
Pass {
Tags { "PreviewType"="Plane" "QUEUE"="Transparent" }
Blend [_SrcBlendMode] [_DstBlendMode], [_SrcBlendMode] [_DstBlendMode]
BlendOp Add, Add
ColorMask RGBA
Cull [_CullMode]
ZTest [unity_GUIZTestMode]
ZWrite [_ZWriteMode]
ZClip True
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#pragma multi_compile _ CRI_ALPHA_MOVIE
#pragma multi_compile _ CRI_APPLY_TARGET_ALPHA
#pragma multi_compile _ CRI_LINEAR_COLORSPACE
#pragma multi_compile _ CRI_UV_FORMAT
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
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ScreenParams;
#endif
#endif
#endif
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
#endif
#endif
#endif
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
#endif
#endif
#endif
#endif
#endif
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _MovieTexture_ST;
uniform 	vec4 _MovieChromaTexture_ST;
#if defined(CRI_ALPHA_MOVIE)
uniform 	vec4 _MovieAlphaTexture_ST;
#endif
in highp vec4 in_POSITION0;
in mediump vec2 in_TEXCOORD0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 in_COLOR0;
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 in_COLOR0;
#endif
#endif
out mediump vec2 vs_TEXCOORD0;
mediump  vec4 phase0_Output0_1;
out mediump vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD2;
#if defined(CRI_ALPHA_MOVIE)
out mediump vec2 vs_TEXCOORD3;
#if defined(CRI_APPLY_TARGET_ALPHA)
out highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
out highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
out mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#endif
#endif
vec4 u_xlat0;
vec4 u_xlat1;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat2;
#endif
#endif
#endif
#endif
#endif
void main()
{
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat1.xy = u_xlat1.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat1.xy;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat2.xy = u_xlat1.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat2.zw = u_xlat1.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat2;
#endif
#endif
#endif
#endif
#endif
    vs_TEXCOORD2.xy = u_xlat0.xy;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#endif
    vs_COLOR0 = in_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    u_xlat0.xy = u_xlat0.xy * _MovieAlphaTexture_ST.xy + _MovieAlphaTexture_ST.zw;
    vs_TEXCOORD3.xy = u_xlat0.xy;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#endif
    vs_COLOR0 = in_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-_ClipRect.xy);
    u_xlat0.xy = u_xlat1.xy + (-_ClipRect.zw);
    vs_TEXCOORD4 = u_xlat0;
#else
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _MovieTexture_ST.xy + _MovieTexture_ST.zw;
    u_xlat1.zw = u_xlat0.xy * _MovieChromaTexture_ST.xy + _MovieChromaTexture_ST.zw;
    phase0_Output0_1 = u_xlat1;
#endif
#endif
#endif
#endif
#endif
vs_TEXCOORD0 = phase0_Output0_1.xy;
vs_TEXCOORD1 = phase0_Output0_1.zw;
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
uniform 	vec4 _ScreenParams;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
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
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
uniform 	vec4 _ClipRect;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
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
#endif
uniform 	mediump float _Transparency;
uniform 	float _Filter;
UNITY_LOCATION(0) uniform mediump sampler2D _TextureY;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureA;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
UNITY_LOCATION(3) uniform mediump sampler2D _TextureA;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
#endif
#else
#if defined(CRI_UV_FORMAT)
UNITY_LOCATION(1) uniform mediump sampler2D _TextureUV;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _TextureU;
UNITY_LOCATION(2) uniform mediump sampler2D _TextureV;
#endif
#endif
#endif
#endif
in mediump vec2 vs_TEXCOORD0;
in mediump vec2 vs_TEXCOORD1;
in highp vec2 vs_TEXCOORD2;
#if defined(CRI_ALPHA_MOVIE)
in mediump vec2 vs_TEXCOORD3;
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
in highp vec4 vs_COLOR0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD4;
#endif
#endif
#endif
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
#if defined(CRI_ALPHA_MOVIE)
mediump float u_xlat16_0;
#endif
bool u_xlatb0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
float u_xlat3;
mediump vec3 u_xlat16_3;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
mediump float u_xlat16_4;
#endif
#endif
#endif
#endif
#endif
void main()
{
    u_xlat0.x = vs_TEXCOORD2.x * 0.5 + 0.5;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = u_xlat0.x * _ScreenParams.x;
    u_xlat0.x = u_xlat0.x * 0.25;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlatb0 = 0.5>=u_xlat0.x;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat3 = (-_Filter) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat3 + _Filter;
    u_xlat16_3.x = texture(_TextureY, vs_TEXCOORD0.xy).w;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#else
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#else
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#else
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#else
#if defined(CRI_UV_FORMAT)
    u_xlat16_3.yz = texture(_TextureUV, vs_TEXCOORD1.xy).xy;
#else
    u_xlat16_3.y = texture(_TextureU, vs_TEXCOORD1.xy).w;
    u_xlat16_3.z = texture(_TextureV, vs_TEXCOORD1.xy).w;
#endif
#endif
#endif
#endif
    u_xlat16_1.xyz = u_xlat16_3.xyz + vec3(-0.0627499968, -0.50195998, -0.50195998);
    u_xlat16_2.x = dot(vec2(1.16437995, 1.59603), u_xlat16_1.xz);
    u_xlat16_2.y = dot(vec3(1.16437995, -0.391759992, -0.812969983), u_xlat16_1.xyz);
    u_xlat16_2.z = dot(vec2(1.16437995, 2.01723003), u_xlat16_1.xy);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
#if defined(CRI_ALPHA_MOVIE)
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_1.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#else
    SV_Target0.xyz = u_xlat0.xyz;
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_1.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#endif
#endif
#else
    SV_Target0.xyz = u_xlat0.xyz;
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
#endif
#endif
#endif
#endif
    u_xlat16_0 = texture(_TextureA, vs_TEXCOORD3.xy).w;
#if defined(CRI_APPLY_TARGET_ALPHA)
    u_xlat0.x = u_xlat16_0 * vs_COLOR0.w;
    u_xlat16_1.x = (-_Transparency) + 1.0;
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_4 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_4 * u_xlat16_1.x;
#else
    SV_Target0.w = u_xlat0.x * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_4 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_4 * u_xlat16_1.x;
#else
    SV_Target0.w = u_xlat0.x * u_xlat16_1.x;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_4 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_4 * u_xlat16_1.x;
#else
    SV_Target0.w = u_xlat0.x * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_1.x = u_xlat0.x * u_xlat16_1.x;
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_4 = u_xlat0.y * u_xlat0.x;
    SV_Target0.w = u_xlat16_4 * u_xlat16_1.x;
#else
    SV_Target0.w = u_xlat0.x * u_xlat16_1.x;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_0 * u_xlat16_4;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0 * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_0 * u_xlat16_4;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0 * u_xlat16_1.x;
#endif
#endif
#else
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_0 * u_xlat16_4;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0 * u_xlat16_1.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_0 * u_xlat16_4;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_0 * u_xlat16_1.x;
#endif
#endif
#endif
#endif
#else
#if defined(CRI_APPLY_TARGET_ALPHA)
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_1.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#endif
#else
    SV_Target0.xyz = u_xlat0.xyz;
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    u_xlat16_4 = u_xlat16_4 * vs_COLOR0.w;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    u_xlat16_1.x = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * vs_COLOR0.w;
#endif
#endif
#endif
#else
#if defined(CRI_LINEAR_COLORSPACE)
    u_xlat16_1.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat16_1.xyz = log2(u_xlat16_1.xyz);
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(2.20000005, 2.20000005, 2.20000005);
    SV_Target0.xyz = exp2(u_xlat16_1.xyz);
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
#endif
#else
    SV_Target0.xyz = u_xlat0.xyz;
#if defined(CRI_UV_FORMAT)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat0.xy = u_xlat0.xy + -abs(vs_TEXCOORD4.xy);
    u_xlat0.xy = u_xlat0.xy * vs_TEXCOORD4.zw;
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat16_1.x = u_xlat0.y * u_xlat0.x;
    u_xlat16_4 = (-_Transparency) + 1.0;
    SV_Target0.w = u_xlat16_1.x * u_xlat16_4;
#else
    SV_Target0.w = (-_Transparency) + 1.0;
#endif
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
