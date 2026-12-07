// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "TextMeshPro/Mobile/Distance Field (Surface)"
{
Properties {
_FaceTex ("Fill Texture", 2D) = "white" {}
_FaceColor ("Fill Color", Color) = (1,1,1,1)
_FaceDilate ("Face Dilate", Range(-1,1)) = 0
_OutlineColor ("Outline Color", Color) = (0,0,0,1)
_OutlineTex ("Outline Texture", 2D) = "white" {}
_OutlineWidth ("Outline Thickness", Range(0,1)) = 0
_OutlineSoftness ("Outline Softness", Range(0,1)) = 0
_GlowColor ("Color", Color) = (0,1,0,0.5)
_GlowOffset ("Offset", Range(-1,1)) = 0
_GlowInner ("Inner", Range(0,1)) = 0.05
_GlowOuter ("Outer", Range(0,1)) = 0.05
_GlowPower ("Falloff", Range(1,0)) = 0.75
_WeightNormal ("Weight Normal", Float) = 0
_WeightBold ("Weight Bold", Float) = 0.5
_ShaderFlags ("Flags", Float) = 0
_ScaleRatioA ("Scale RatioA", Float) = 1
_ScaleRatioB ("Scale RatioB", Float) = 1
_ScaleRatioC ("Scale RatioC", Float) = 1
_MainTex ("Font Atlas", 2D) = "white" {}
_TextureWidth ("Texture Width", Float) = 512
_TextureHeight ("Texture Height", Float) = 512
_GradientScale ("Gradient Scale", Float) = 5
_ScaleX ("Scale X", Float) = 1
_ScaleY ("Scale Y", Float) = 1
_PerspectiveFilter ("Perspective Correction", Range(0,1)) = 0.875
_Sharpness ("Sharpness", Range(-1,1)) = 0
_VertexOffsetX ("Vertex OffsetX", Float) = 0
_VertexOffsetY ("Vertex OffsetY", Float) = 0
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 300
Pass {
Name "FORWARD"
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="FORWARDBASE" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGB
Cull [_CullMode]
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
GLSLPROGRAM
#pragma multi_compile _ DIRECTIONAL
#pragma multi_compile _ LIGHTPROBE_SH
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ VERTEXLIGHT_ON
#ifdef VERTEX
#version 300 es
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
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
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
#endif
#else
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
#endif
#else
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_LightColor[8];
#endif
#endif
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
#endif
uniform 	vec4 unity_WorldTransformParams;
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#endif
uniform 	float _FaceDilate;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if defined(LIGHTPROBE_SH)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(LIGHTPROBE_SH)
struct unity_Builtins2Array_Type {
	mediump vec4 unity_SHArArray;
	mediump vec4 unity_SHAgArray;
	mediump vec4 unity_SHAbArray;
	mediump vec4 unity_SHBrArray;
	mediump vec4 unity_SHBgArray;
	mediump vec4 unity_SHBbArray;
	mediump vec4 unity_SHCArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw2 {
#endif
	UNITY_UNIFORM unity_Builtins2Array_Type                unity_Builtins2Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#endif
in highp vec4 in_POSITION0;
in highp vec4 in_TANGENT0;
in highp vec3 in_NORMAL0;
in highp vec4 in_TEXCOORD0;
in highp vec4 in_TEXCOORD1;
in mediump vec4 in_COLOR0;
out highp vec4 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD1;
out highp vec2 vs_TEXCOORD5;
out highp vec4 vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out mediump vec4 vs_COLOR0;
out highp vec3 vs_TEXCOORD6;
out mediump vec3 vs_TEXCOORD7;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
vec4 u_xlat0;
#else
vec3 u_xlat0;
#endif
#else
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
#endif
#else
vec4 u_xlat0;
#if defined(LIGHTPROBE_SH)
#if !defined(VERTEXLIGHT_ON)
mediump vec4 u_xlat16_0;
#endif
#else
mediump vec4 u_xlat16_0;
#endif
#endif
int u_xlati0;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
vec4 u_xlat1;
#else
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
#endif
int u_xlati1;
#else
vec4 u_xlat1;
#endif
#else
vec4 u_xlat1;
#endif
vec4 u_xlat2;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
mediump vec4 u_xlat16_2;
bool u_xlatb2;
#endif
#endif
#else
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
mediump vec4 u_xlat16_2;
#endif
#endif
#endif
vec4 u_xlat3;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
#else
bool u_xlatb3;
vec3 u_xlat4;
mediump float u_xlat16_5;
#endif
#else
vec3 u_xlat4;
mediump float u_xlat16_5;
#endif
#else
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
#else
vec3 u_xlat4;
mediump float u_xlat16_5;
#endif
#else
vec3 u_xlat4;
mediump float u_xlat16_5;
#endif
#endif
mediump vec3 u_xlat16_6;
int u_xlati7;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
vec3 u_xlat8;
#if defined(VERTEXLIGHT_ON)
float u_xlat9;
float u_xlat16;
#else
vec2 u_xlat10;
float u_xlat17;
#endif
#else
vec2 u_xlat9;
float u_xlat16;
float u_xlat21;
#endif
int u_xlati21;
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
float u_xlat23;
#else
float u_xlat24;
#endif
#else
float u_xlat22;
bool u_xlatb22;
float u_xlat23;
#endif
#else
vec3 u_xlat9;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
#endif
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
#if defined(INSTANCING_ON)
    u_xlati21 = gl_InstanceID + unity_BaseInstanceID;
#if defined(LIGHTPROBE_SH)
    u_xlati1 = int(u_xlati21 << (3 & int(0x1F)));
    u_xlati21 = u_xlati21 * 7;
    u_xlat2 = u_xlat0.yyyy * unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat2 = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat2 = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat2;
    u_xlat3 = u_xlat2 + unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat8.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat2.xyz;
    u_xlat2 = u_xlat3.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat3.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat3.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat3.wwww + u_xlat2;
    u_xlat2.x = in_TEXCOORD1.x * 0.000244140625;
    u_xlat2.x = floor(u_xlat2.x);
    u_xlat2.y = (-u_xlat2.x) * 4096.0 + in_TEXCOORD1.x;
    u_xlat2.xy = u_xlat2.xy * vec2(0.001953125, 0.001953125);
    vs_TEXCOORD0.zw = u_xlat2.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat2.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
#else
    u_xlati21 = int(u_xlati21 << (3 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat1.xyz = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    u_xlat22 = in_TEXCOORD1.x * 0.000244140625;
    u_xlat3.x = floor(u_xlat22);
    u_xlat3.y = (-u_xlat3.x) * 4096.0 + in_TEXCOORD1.x;
    u_xlat3.xy = u_xlat3.xy * vec2(0.001953125, 0.001953125);
    vs_TEXCOORD0.zw = u_xlat3.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat3.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
#endif
#else
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    u_xlat21 = in_TEXCOORD1.x * 0.000244140625;
    u_xlat3.x = floor(u_xlat21);
    u_xlat3.y = (-u_xlat3.x) * 4096.0 + in_TEXCOORD1.x;
    u_xlat3.xy = u_xlat3.xy * vec2(0.001953125, 0.001953125);
    vs_TEXCOORD0.zw = u_xlat3.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat3.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
#endif
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlatb2 = 0.0>=in_TEXCOORD1.y;
    u_xlat2.x = u_xlatb2 ? 1.0 : float(0.0);
    u_xlat9 = (-_WeightNormal) + _WeightBold;
    u_xlat2.x = u_xlat2.x * u_xlat9 + _WeightNormal;
    u_xlat2.x = u_xlat2.x * 0.25 + _FaceDilate;
    u_xlat2.x = u_xlat2.x * _ScaleRatioA;
    vs_TEXCOORD5.x = u_xlat2.x * 0.5;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat2.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * vec2(_ScaleX, _ScaleY);
    u_xlat16 = u_xlat3.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
    u_xlat16 = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat3.x + u_xlat16;
    u_xlat16 = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat3.z + u_xlat16;
    u_xlat16 = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat3.w + u_xlat16;
    u_xlat2.xy = vec2(u_xlat16) / u_xlat2.xy;
    u_xlat2.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat9 = abs(in_TEXCOORD1.y) * _GradientScale;
    u_xlat16 = _Sharpness + 1.0;
    u_xlat9 = u_xlat16 * u_xlat9;
    u_xlat16 = u_xlat9 * u_xlat2.x;
    u_xlat23 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat23 * u_xlat16;
    u_xlat2.x = u_xlat2.x * u_xlat9 + (-u_xlat16);
    u_xlat3.xyz = _WorldSpaceCameraPos.yyy * unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat3.xyz;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat3.xyz;
    u_xlat3.xyz = u_xlat3.xyz + unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[3].xyz;
#else
    u_xlat2.xyz = _WorldSpaceCameraPos.yyy * unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[3].xyz;
#endif
#else
    u_xlat3.xyz = _WorldSpaceCameraPos.yyy * unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat3.xyz;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat3.xyz;
    u_xlat3.xyz = u_xlat3.xyz + unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[3].xyz;
#endif
#else
    u_xlatb21 = 0.0>=in_TEXCOORD1.y;
    u_xlat21 = u_xlatb21 ? 1.0 : float(0.0);
    u_xlat22 = (-_WeightNormal) + _WeightBold;
    u_xlat21 = u_xlat21 * u_xlat22 + _WeightNormal;
    u_xlat21 = u_xlat21 * 0.25 + _FaceDilate;
    u_xlat21 = u_xlat21 * _ScaleRatioA;
    vs_TEXCOORD5.x = u_xlat21 * 0.5;
    u_xlat21 = u_xlat2.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
    u_xlat21 = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat2.x + u_xlat21;
    u_xlat21 = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat2.z + u_xlat21;
    u_xlat21 = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat2.w + u_xlat21;
    u_xlat2.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat2.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = vec2(u_xlat21) / u_xlat2.xy;
    u_xlat21 = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat22 = abs(in_TEXCOORD1.y) * _GradientScale;
    u_xlat2.x = _Sharpness + 1.0;
    u_xlat22 = u_xlat22 * u_xlat2.x;
    u_xlat2.x = u_xlat21 * u_xlat22;
    u_xlat9.x = (-_PerspectiveFilter) + 1.0;
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat21 = u_xlat21 * u_xlat22 + (-u_xlat2.x);
    u_xlat9.xyz = _WorldSpaceCameraPos.yyy * hlslcc_mtx4x4unity_WorldToObject[1].xyz;
    u_xlat9.xyz = hlslcc_mtx4x4unity_WorldToObject[0].xyz * _WorldSpaceCameraPos.xxx + u_xlat9.xyz;
    u_xlat9.xyz = hlslcc_mtx4x4unity_WorldToObject[2].xyz * _WorldSpaceCameraPos.zzz + u_xlat9.xyz;
    u_xlat9.xyz = u_xlat9.xyz + hlslcc_mtx4x4unity_WorldToObject[3].xyz;
#endif
    u_xlat0.z = in_POSITION0.z;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat0.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
#else
    u_xlat0.xyz = (-u_xlat0.xyz) + u_xlat2.xyz;
#endif
#else
    u_xlat0.xyz = (-u_xlat0.xyz) + u_xlat3.xyz;
#endif
#else
    u_xlat0.xyz = (-u_xlat0.xyz) + u_xlat9.xyz;
#endif
    u_xlat0.x = dot(in_NORMAL0.xyz, u_xlat0.xyz);
    u_xlati7 = int((0.0<u_xlat0.x) ? 0xFFFFFFFFu : uint(0));
    u_xlati0 = int((u_xlat0.x<0.0) ? 0xFFFFFFFFu : uint(0));
    u_xlati0 = (-u_xlati7) + u_xlati0;
    u_xlat0.x = float(u_xlati0);
    u_xlat0.xyz = u_xlat0.xxx * in_NORMAL0.xyz;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat3.x = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
    u_xlat3.y = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
    u_xlat3.z = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
#else
    u_xlat2.x = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
    u_xlat2.y = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
    u_xlat2.z = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
#endif
#else
    u_xlat3.x = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
    u_xlat3.y = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
    u_xlat3.z = dot(u_xlat0.xyz, unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
#endif
#else
    u_xlat3.x = dot(u_xlat0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(u_xlat0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(u_xlat0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat0.x = dot(u_xlat3.xyz, u_xlat3.xyz);
#endif
    u_xlat0.x = inversesqrt(u_xlat0.x);
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat3 = u_xlat0.xxxx * u_xlat3.xyzz;
#else
    u_xlat2 = u_xlat0.xxxx * u_xlat2.xyzz;
#endif
    u_xlat0.xyz = (-u_xlat8.xyz) + _WorldSpaceCameraPos.xyz;
#if defined(VERTEXLIGHT_ON)
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat4.xyz = u_xlat0.xyz * vec3(u_xlat9);
    u_xlat9 = dot(u_xlat3.xyw, u_xlat4.xyz);
    vs_TEXCOORD5.y = abs(u_xlat9) * u_xlat2.x + u_xlat16;
    u_xlat2.xyz = in_TANGENT0.yyy * unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].yzx;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].yzx * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].yzx * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat1.x = dot(u_xlat2.xyz, u_xlat2.xyz);
#else
    u_xlat4.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat4.x = inversesqrt(u_xlat4.x);
    u_xlat4.xyz = u_xlat0.xyz * u_xlat4.xxx;
    u_xlat4.x = dot(u_xlat2.xyw, u_xlat4.xyz);
    u_xlat10.x = u_xlat3.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
    u_xlat3.x = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat3.x + u_xlat10.x;
    u_xlat3.x = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat3.z + u_xlat3.x;
    u_xlat3.x = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat3.w + u_xlat3.x;
    u_xlat10.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat10.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat10.xy;
    u_xlat10.xy = u_xlat10.xy * vec2(_ScaleX, _ScaleY);
    u_xlat3.xy = u_xlat3.xx / u_xlat10.xy;
    u_xlat3.x = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat10.x = abs(in_TEXCOORD1.y) * _GradientScale;
    u_xlat17 = _Sharpness + 1.0;
    u_xlat10.x = u_xlat17 * u_xlat10.x;
    u_xlat17 = u_xlat10.x * u_xlat3.x;
    u_xlat24 = (-_PerspectiveFilter) + 1.0;
    u_xlat17 = u_xlat24 * u_xlat17;
    u_xlat3.x = u_xlat3.x * u_xlat10.x + (-u_xlat17);
    vs_TEXCOORD5.y = abs(u_xlat4.x) * u_xlat3.x + u_xlat17;
    u_xlatb3 = 0.0>=in_TEXCOORD1.y;
    u_xlat3.x = u_xlatb3 ? 1.0 : float(0.0);
    u_xlat10.x = (-_WeightNormal) + _WeightBold;
    u_xlat3.x = u_xlat3.x * u_xlat10.x + _WeightNormal;
    u_xlat3.x = u_xlat3.x * 0.25 + _FaceDilate;
    u_xlat3.x = u_xlat3.x * _ScaleRatioA;
    vs_TEXCOORD5.x = u_xlat3.x * 0.5;
    u_xlat3.xyz = in_TANGENT0.yyy * unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].yzx;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].yzx * in_TANGENT0.xxx + u_xlat3.xyz;
    u_xlat3.xyz = unity_Builtins0Array[u_xlati1 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].yzx * in_TANGENT0.zzz + u_xlat3.xyz;
    u_xlat1.x = dot(u_xlat3.xyz, u_xlat3.xyz);
#endif
    u_xlat1.x = inversesqrt(u_xlat1.x);
#if defined(VERTEXLIGHT_ON)
    u_xlat2.xyz = u_xlat1.xxx * u_xlat2.xyz;
    vs_TEXCOORD2.x = u_xlat2.z;
    u_xlat4.xyz = u_xlat2.xyz * u_xlat3.wxy;
    u_xlat4.xyz = u_xlat3.ywx * u_xlat2.yzx + (-u_xlat4.xyz);
#else
    u_xlat3.xyz = u_xlat1.xxx * u_xlat3.xyz;
    vs_TEXCOORD2.x = u_xlat3.z;
    u_xlat4.xyz = u_xlat2.wxy * u_xlat3.xyz;
    u_xlat4.xyz = u_xlat2.ywx * u_xlat3.yzx + (-u_xlat4.xyz);
#endif
    u_xlat1.x = in_TANGENT0.w * unity_WorldTransformParams.w;
    u_xlat4.xyz = u_xlat1.xxx * u_xlat4.xyz;
#else
    u_xlat3 = u_xlat0.xxxx * u_xlat3.xyzz;
    u_xlat0.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat22 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat4.xyz = u_xlat0.xyz * vec3(u_xlat22);
    u_xlat22 = dot(u_xlat3.xyw, u_xlat4.xyz);
    u_xlat9.x = u_xlat2.y * hlslcc_mtx4x4unity_MatrixVP[1].w;
    u_xlat2.x = hlslcc_mtx4x4unity_MatrixVP[0].w * u_xlat2.x + u_xlat9.x;
    u_xlat2.x = hlslcc_mtx4x4unity_MatrixVP[2].w * u_xlat2.z + u_xlat2.x;
    u_xlat2.x = hlslcc_mtx4x4unity_MatrixVP[3].w * u_xlat2.w + u_xlat2.x;
    u_xlat9.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat9.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat9.xy;
    u_xlat9.xy = u_xlat9.xy * vec2(_ScaleX, _ScaleY);
    u_xlat2.xy = u_xlat2.xx / u_xlat9.xy;
    u_xlat2.x = dot(u_xlat2.xy, u_xlat2.xy);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat9.x = abs(in_TEXCOORD1.y) * _GradientScale;
    u_xlat16 = _Sharpness + 1.0;
    u_xlat9.x = u_xlat16 * u_xlat9.x;
    u_xlat16 = u_xlat9.x * u_xlat2.x;
    u_xlat23 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat23 * u_xlat16;
    u_xlat2.x = u_xlat2.x * u_xlat9.x + (-u_xlat16);
    vs_TEXCOORD5.y = abs(u_xlat22) * u_xlat2.x + u_xlat16;
    u_xlatb22 = 0.0>=in_TEXCOORD1.y;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.x = (-_WeightNormal) + _WeightBold;
    u_xlat22 = u_xlat22 * u_xlat2.x + _WeightNormal;
    u_xlat22 = u_xlat22 * 0.25 + _FaceDilate;
    u_xlat22 = u_xlat22 * _ScaleRatioA;
    vs_TEXCOORD5.x = u_xlat22 * 0.5;
    u_xlat2.xyz = in_TANGENT0.yyy * unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].yzx;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].yzx * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_Builtins0Array[u_xlati21 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].yzx * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    vs_TEXCOORD2.x = u_xlat2.z;
    u_xlat4.xyz = u_xlat2.xyz * u_xlat3.wxy;
    u_xlat4.xyz = u_xlat3.ywx * u_xlat2.yzx + (-u_xlat4.xyz);
    u_xlat21 = in_TANGENT0.w * unity_WorldTransformParams.w;
    u_xlat4.xyz = vec3(u_xlat21) * u_xlat4.xyz;
#endif
#else
    u_xlat3 = u_xlat0.xxxx * u_xlat3.xyzz;
    u_xlat0.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat22 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat9.xyz = u_xlat0.xyz * vec3(u_xlat22);
    u_xlat22 = dot(u_xlat3.xyw, u_xlat9.xyz);
    vs_TEXCOORD5.y = abs(u_xlat22) * u_xlat21 + u_xlat2.x;
#if defined(LIGHTPROBE_SH)
#if !defined(VERTEXLIGHT_ON)
    vs_TEXCOORD2.w = u_xlat1.x;
#endif
#else
    vs_TEXCOORD2.w = u_xlat1.x;
#endif
    u_xlat2.xyz = in_TANGENT0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].yzx;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].yzx * in_TANGENT0.xxx + u_xlat2.xyz;
    u_xlat2.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].yzx * in_TANGENT0.zzz + u_xlat2.xyz;
    u_xlat21 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat21 = inversesqrt(u_xlat21);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat4.xyz = u_xlat2.xyz * u_xlat3.wxy;
    u_xlat4.xyz = u_xlat3.ywx * u_xlat2.yzx + (-u_xlat4.xyz);
    u_xlat21 = in_TANGENT0.w * unity_WorldTransformParams.w;
    u_xlat4.xyz = vec3(u_xlat21) * u_xlat4.xyz;
#endif
    vs_TEXCOORD2.y = u_xlat4.x;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD2.z = u_xlat3.x;
#else
    vs_TEXCOORD2.z = u_xlat2.x;
#endif
    vs_TEXCOORD2.w = u_xlat8.x;
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD3.x = u_xlat2.x;
    vs_TEXCOORD4.x = u_xlat2.y;
    vs_TEXCOORD3.z = u_xlat3.y;
#else
    vs_TEXCOORD3.x = u_xlat3.x;
    vs_TEXCOORD4.x = u_xlat3.y;
    vs_TEXCOORD3.w = u_xlat8.y;
    vs_TEXCOORD4.w = u_xlat8.z;
    vs_TEXCOORD3.z = u_xlat2.y;
#endif
#else
    vs_TEXCOORD2.z = u_xlat3.x;
    vs_TEXCOORD2.w = u_xlat1.x;
    vs_TEXCOORD3.x = u_xlat2.x;
    vs_TEXCOORD4.x = u_xlat2.y;
    vs_TEXCOORD3.w = u_xlat1.y;
    vs_TEXCOORD4.w = u_xlat1.z;
    vs_TEXCOORD3.z = u_xlat3.y;
#endif
#else
    vs_TEXCOORD2.z = u_xlat3.x;
    vs_TEXCOORD2.x = u_xlat2.z;
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD2.w = u_xlat1.x;
#endif
#endif
    vs_TEXCOORD3.x = u_xlat2.x;
    vs_TEXCOORD4.x = u_xlat2.y;
#if defined(LIGHTPROBE_SH)
#if !defined(VERTEXLIGHT_ON)
    vs_TEXCOORD3.w = u_xlat1.y;
    vs_TEXCOORD4.w = u_xlat1.z;
#endif
#else
    vs_TEXCOORD3.w = u_xlat1.y;
    vs_TEXCOORD4.w = u_xlat1.z;
#endif
    vs_TEXCOORD3.z = u_xlat3.y;
#endif
    vs_TEXCOORD3.y = u_xlat4.y;
    vs_TEXCOORD4.y = u_xlat4.z;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD3.w = u_xlat8.y;
    vs_TEXCOORD4.z = u_xlat3.w;
    vs_TEXCOORD4.w = u_xlat8.z;
#else
    vs_TEXCOORD4.z = u_xlat2.w;
#endif
#else
    vs_TEXCOORD4.z = u_xlat3.w;
#endif
#else
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD3.w = u_xlat1.y;
#endif
#endif
    vs_TEXCOORD4.z = u_xlat3.w;
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    vs_TEXCOORD4.w = u_xlat1.z;
#endif
#endif
#endif
    vs_COLOR0 = in_COLOR0;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat2.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat2.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
    vs_TEXCOORD6.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat2.xyz;
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat3.ywzx * u_xlat3;
    u_xlat16_6.x = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBrArray, u_xlat16_2);
    u_xlat16_6.y = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBgArray, u_xlat16_2);
    u_xlat16_6.z = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBbArray, u_xlat16_2);
    u_xlat16_5.xyz = unity_Builtins2Array[u_xlati21 / 7].unity_SHCArray.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat0 = (-u_xlat8.yyyy) + unity_4LightPosY0;
    u_xlat2 = u_xlat3.yyyy * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat4 = (-u_xlat8.xxxx) + unity_4LightPosX0;
    u_xlat1 = (-u_xlat8.zzzz) + unity_4LightPosZ0;
    u_xlat2 = u_xlat4 * u_xlat3.xxxx + u_xlat2;
    u_xlat2 = u_xlat1 * u_xlat3.wwzw + u_xlat2;
    u_xlat0 = u_xlat4 * u_xlat4 + u_xlat0;
    u_xlat0 = u_xlat1 * u_xlat1 + u_xlat0;
    u_xlat0 = max(u_xlat0, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat1 = inversesqrt(u_xlat0);
    u_xlat0 = u_xlat0 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat0 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat0;
    u_xlat1 = u_xlat1 * u_xlat2;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * u_xlat1;
    u_xlat1.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat1.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.xyz * vec3(0.305306017, 0.305306017, 0.305306017) + vec3(0.682171106, 0.682171106, 0.682171106);
    u_xlat1.xyz = u_xlat0.xyz * u_xlat1.xyz + vec3(0.0125228781, 0.0125228781, 0.0125228781);
    vs_TEXCOORD7.xyz = u_xlat0.xyz * u_xlat1.xyz + u_xlat16_5.xyz;
#else
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD6.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat16_5 = u_xlat2.y * u_xlat2.y;
    u_xlat16_5 = u_xlat2.x * u_xlat2.x + (-u_xlat16_5);
    u_xlat16_1 = u_xlat2.ywzx * u_xlat2;
    u_xlat16_6.x = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBrArray, u_xlat16_1);
    u_xlat16_6.y = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBgArray, u_xlat16_1);
    u_xlat16_6.z = dot(unity_Builtins2Array[u_xlati21 / 7].unity_SHBbArray, u_xlat16_1);
    vs_TEXCOORD7.xyz = unity_Builtins2Array[u_xlati21 / 7].unity_SHCArray.xyz * vec3(u_xlat16_5) + u_xlat16_6.xyz;
#endif
#else
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD6.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    u_xlat16_5 = u_xlat3.y * u_xlat3.y;
    u_xlat16_5 = u_xlat3.x * u_xlat3.x + (-u_xlat16_5);
    u_xlat16_0 = u_xlat3.ywzx * u_xlat3;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_0);
    vs_TEXCOORD7.xyz = unity_SHC.xyz * vec3(u_xlat16_5) + u_xlat16_6.xyz;
#endif
    vs_SV_InstanceID0 =  uint(gl_InstanceID);
#else
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat2.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat2.xyz;
#else
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
#endif
#else
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
#endif
    vs_TEXCOORD6.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
#if defined(LIGHTPROBE_SH)
#if defined(VERTEXLIGHT_ON)
    u_xlat0 = (-u_xlat1.yyyy) + unity_4LightPosY0;
    u_xlat2 = u_xlat3.yyyy * u_xlat0;
    u_xlat0 = u_xlat0 * u_xlat0;
    u_xlat4 = (-u_xlat1.xxxx) + unity_4LightPosX0;
    u_xlat1 = (-u_xlat1.zzzz) + unity_4LightPosZ0;
    u_xlat2 = u_xlat4 * u_xlat3.xxxx + u_xlat2;
    u_xlat0 = u_xlat4 * u_xlat4 + u_xlat0;
    u_xlat0 = u_xlat1 * u_xlat1 + u_xlat0;
    u_xlat1 = u_xlat1 * u_xlat3.wwzw + u_xlat2;
    u_xlat0 = max(u_xlat0, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat2 = inversesqrt(u_xlat0);
    u_xlat0 = u_xlat0 * unity_4LightAtten0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat0 = vec4(1.0, 1.0, 1.0, 1.0) / u_xlat0;
    u_xlat1 = u_xlat1 * u_xlat2;
    u_xlat1 = max(u_xlat1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat0 = u_xlat0 * u_xlat1;
    u_xlat1.xyz = u_xlat0.yyy * unity_LightColor[1].xyz;
    u_xlat1.xyz = unity_LightColor[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat0.xyz = unity_LightColor[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat0.xyz = unity_LightColor[3].xyz * u_xlat0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.xyz * vec3(0.305306017, 0.305306017, 0.305306017) + vec3(0.682171106, 0.682171106, 0.682171106);
    u_xlat1.xyz = u_xlat0.xyz * u_xlat1.xyz + vec3(0.0125228781, 0.0125228781, 0.0125228781);
    u_xlat16_5.x = u_xlat3.y * u_xlat3.y;
    u_xlat16_5.x = u_xlat3.x * u_xlat3.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat3.ywzx * u_xlat3;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    vs_TEXCOORD7.xyz = u_xlat0.xyz * u_xlat1.xyz + u_xlat16_5.xyz;
#else
    u_xlat16_5 = u_xlat3.y * u_xlat3.y;
    u_xlat16_5 = u_xlat3.x * u_xlat3.x + (-u_xlat16_5);
    u_xlat16_0 = u_xlat3.ywzx * u_xlat3;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_0);
    vs_TEXCOORD7.xyz = unity_SHC.xyz * vec3(u_xlat16_5) + u_xlat16_6.xyz;
#endif
#else
    u_xlat16_5 = u_xlat3.y * u_xlat3.y;
    u_xlat16_5 = u_xlat3.x * u_xlat3.x + (-u_xlat16_5);
    u_xlat16_0 = u_xlat3.ywzx * u_xlat3;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_0);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_0);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_0);
    vs_TEXCOORD7.xyz = unity_SHC.xyz * vec3(u_xlat16_5) + u_xlat16_6.xyz;
#endif
#endif
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
#endif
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
uniform 	vec4 _Time;
uniform 	mediump vec4 _WorldSpaceLightPos0;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
uniform 	int unity_BaseInstanceID;
#else
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
#endif
#else
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
#endif
uniform 	mediump vec4 _LightColor0;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
struct unity_Builtins2Array_Type {
	mediump vec4 unity_SHArArray;
	mediump vec4 unity_SHAgArray;
	mediump vec4 unity_SHAbArray;
	mediump vec4 unity_SHBrArray;
	mediump vec4 unity_SHBgArray;
	mediump vec4 unity_SHBbArray;
	mediump vec4 unity_SHCArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw2 {
#endif
	UNITY_UNIFORM unity_Builtins2Array_Type                unity_Builtins2Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in highp vec4 vs_TEXCOORD0;
in highp vec2 vs_TEXCOORD1;
in highp vec2 vs_TEXCOORD5;
in highp vec4 vs_TEXCOORD2;
in highp vec4 vs_TEXCOORD3;
in highp vec4 vs_TEXCOORD4;
in mediump vec4 vs_COLOR0;
in mediump vec3 vs_TEXCOORD7;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
flat in highp uint vs_SV_InstanceID0;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
mediump float u_xlat16_1;
#else
mediump vec4 u_xlat16_1;
#endif
#else
mediump vec4 u_xlat16_1;
#endif
float u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
vec4 u_xlat5;
mediump vec4 u_xlat16_6;
float u_xlat7;
mediump vec3 u_xlat16_8;
float u_xlat9;
float u_xlat10;
mediump float u_xlat16_15;
vec2 u_xlat16;
float u_xlat24;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
int u_xlati24;
#endif
#endif
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat0.x = (-u_xlat16_0.x) + 0.5;
    u_xlat0.x = u_xlat0.x + (-vs_TEXCOORD5.x);
    u_xlat0.x = u_xlat0.x * vs_TEXCOORD5.y + 0.5;
    u_xlat7 = _OutlineWidth * _ScaleRatioA;
    u_xlat7 = u_xlat7 * vs_TEXCOORD5.y;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_1 = u_xlat7 * 0.5 + u_xlat0.x;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
#else
    u_xlat16_1.x = u_xlat7 * 0.5 + u_xlat0.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
#endif
#else
    u_xlat16_1.x = u_xlat7 * 0.5 + u_xlat0.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
#endif
    u_xlat16_8.x = (-u_xlat7) * 0.5 + u_xlat0.x;
    u_xlat16_15 = min(u_xlat7, 1.0);
    u_xlat16_15 = sqrt(u_xlat16_15);
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_1 = u_xlat16_15 * u_xlat16_1;
#else
    u_xlat16_1.x = u_xlat16_15 * u_xlat16_1.x;
#endif
#else
    u_xlat16_1.x = u_xlat16_15 * u_xlat16_1.x;
#endif
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD1.xy;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_0.xyz * _OutlineColor.xyz;
    u_xlat2 = vs_COLOR0.w * _OutlineColor.w;
    u_xlat9 = u_xlat16_0.w * u_xlat2;
    u_xlat16.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD0.zw;
    u_xlat16_3 = texture(_FaceTex, u_xlat16.xy);
    u_xlat4 = vs_COLOR0 * _FaceColor;
    u_xlat5 = u_xlat16_3 * u_xlat4;
    u_xlat16_6.xyz = u_xlat5.www * u_xlat5.xyz;
    u_xlat16_6.xyz = u_xlat0.xyz * vec3(u_xlat9) + (-u_xlat16_6.xyz);
    u_xlat16_6.w = u_xlat2 * u_xlat16_0.w + (-u_xlat5.w);
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_6;
#else
    u_xlat16_0 = u_xlat16_1.xxxx * u_xlat16_6;
#endif
#else
    u_xlat16_0 = u_xlat16_1.xxxx * u_xlat16_6;
#endif
    u_xlat16_2.w = u_xlat4.w * u_xlat16_3.w + u_xlat16_0.w;
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat5.www + u_xlat16_0.xyz;
    u_xlat3.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat10 = u_xlat3.x * vs_TEXCOORD5.y;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_1 = u_xlat3.x * vs_TEXCOORD5.y + 1.0;
#else
    u_xlat16_1.x = u_xlat3.x * vs_TEXCOORD5.y + 1.0;
#endif
#else
    u_xlat16_1.x = u_xlat3.x * vs_TEXCOORD5.y + 1.0;
#endif
    u_xlat16_8.x = u_xlat10 * 0.5 + u_xlat16_8.x;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_1 = u_xlat16_8.x / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_2;
#else
    u_xlat16_1.x = u_xlat16_8.x / u_xlat16_1.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_1.x = (-u_xlat16_1.x) + 1.0;
    u_xlat16_0 = u_xlat16_1.xxxx * u_xlat16_2;
#endif
#else
    u_xlat16_1.x = u_xlat16_8.x / u_xlat16_1.x;
    u_xlat16_1.x = clamp(u_xlat16_1.x, 0.0, 1.0);
    u_xlat16_1.x = (-u_xlat16_1.x) + 1.0;
    u_xlat16_0 = u_xlat16_1.xxxx * u_xlat16_2;
#endif
    u_xlat3.x = max(u_xlat16_0.w, 9.99999975e-05);
    u_xlat3.xyz = u_xlat16_0.xyz / u_xlat3.xxx;
    SV_Target0.w = u_xlat16_0.w;
    u_xlat4.x = vs_TEXCOORD2.z;
    u_xlat4.y = vs_TEXCOORD3.z;
    u_xlat4.z = vs_TEXCOORD4.z;
    u_xlat24 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat0.xyz = vec3(u_xlat24) * u_xlat4.xyz;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_1 = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat16_1 = max(u_xlat16_1, 0.0);
    u_xlati24 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlati24 = u_xlati24 * 7;
#else
    u_xlat16_1.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
#endif
#else
    u_xlat16_1.x = dot(u_xlat0.xyz, _WorldSpaceLightPos0.xyz);
#endif
    u_xlat0.w = 1.0;
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_6.x = dot(unity_Builtins2Array[u_xlati24 / 7].unity_SHArArray, u_xlat0);
    u_xlat16_6.y = dot(unity_Builtins2Array[u_xlati24 / 7].unity_SHAgArray, u_xlat0);
    u_xlat16_6.z = dot(unity_Builtins2Array[u_xlati24 / 7].unity_SHAbArray, u_xlat0);
    u_xlat16_8.xyz = _LightColor0.xyz * unity_Builtins2Array[u_xlati24 / 7].unity_SHCArray.www;
    u_xlat16_8.xyz = u_xlat16_8.xyz * u_xlat3.xyz;
    u_xlat16_6.xyz = u_xlat16_6.xyz + vs_TEXCOORD7.xyz;
    u_xlat16_6.xyz = max(u_xlat16_6.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat4.xyz = log2(u_xlat16_6.xyz);
#else
    u_xlat16_6.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat0);
    u_xlat16_1.yzw = u_xlat16_6.xyz + vs_TEXCOORD7.xyz;
    u_xlat16_1 = max(u_xlat16_1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat4.xyz = log2(u_xlat16_1.yzw);
#endif
#else
    u_xlat16_6.x = dot(unity_SHAr, u_xlat0);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat0);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat0);
    u_xlat16_1.yzw = u_xlat16_6.xyz + vs_TEXCOORD7.xyz;
    u_xlat16_1 = max(u_xlat16_1, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat4.xyz = log2(u_xlat16_1.yzw);
#endif
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat4.xyz = max(u_xlat4.xyz, vec3(0.0, 0.0, 0.0));
#if defined(INSTANCING_ON)
#if defined(LIGHTPROBE_SH)
    u_xlat16_6.xyz = u_xlat3.xyz * u_xlat4.xyz;
    SV_Target0.xyz = u_xlat16_8.xyz * vec3(u_xlat16_1) + u_xlat16_6.xyz;
#else
    u_xlat16_8.xyz = u_xlat3.xyz * u_xlat4.xyz;
    u_xlat16_6.xyz = u_xlat3.xyz * _LightColor0.xyz;
    SV_Target0.xyz = u_xlat16_6.xyz * u_xlat16_1.xxx + u_xlat16_8.xyz;
#endif
#else
    u_xlat16_8.xyz = u_xlat3.xyz * u_xlat4.xyz;
    u_xlat16_6.xyz = u_xlat3.xyz * _LightColor0.xyz;
    SV_Target0.xyz = u_xlat16_6.xyz * u_xlat16_1.xxx + u_xlat16_8.xyz;
#endif
    return;
}
#endif
ENDGLSL
}
}
}
