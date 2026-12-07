// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Universal Render Pipeline/Lit"
{
Properties {
_WorkflowMode ("WorkflowMode", Float) = 1
[MainTexture] _BaseMap ("Albedo", 2D) = "white" {}
[MainColor] _BaseColor ("Color", Color) = (1,1,1,1)
_Cutoff ("Alpha Cutoff", Range(0,1)) = 0.5
_Smoothness ("Smoothness", Range(0,1)) = 0.5
_SmoothnessTextureChannel ("Smoothness texture channel", Float) = 0
_Metallic ("Metallic", Range(0,1)) = 0
_MetallicGlossMap ("Metallic", 2D) = "white" {}
_SpecColor ("Specular", Color) = (0.2,0.2,0.2,1)
_SpecGlossMap ("Specular", 2D) = "white" {}
[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
[ToggleOff] _EnvironmentReflections ("Environment Reflections", Float) = 1
_BumpScale ("Scale", Float) = 1
_BumpMap ("Normal Map", 2D) = "bump" {}
_Parallax ("Scale", Range(0.005,0.08)) = 0.005
_ParallaxMap ("Height Map", 2D) = "black" {}
_OcclusionStrength ("Strength", Range(0,1)) = 1
_OcclusionMap ("Occlusion", 2D) = "white" {}
[HDR] _EmissionColor ("Color", Color) = (0,0,0,1)
_EmissionMap ("Emission", 2D) = "white" {}
_DetailMask ("Detail Mask", 2D) = "white" {}
_DetailAlbedoMapScale ("Scale", Range(0,2)) = 1
_DetailAlbedoMap ("Detail Albedo x2", 2D) = "linearGrey" {}
_DetailNormalMapScale ("Scale", Range(0,2)) = 1
[Normal] _DetailNormalMap ("Normal Map", 2D) = "bump" {}
[HideInInspector] _ClearCoatMask ("_ClearCoatMask", Float) = 0
[HideInInspector] _ClearCoatSmoothness ("_ClearCoatSmoothness", Float) = 0
_Surface ("__surface", Float) = 0
_Blend ("__blend", Float) = 0
_Cull ("__cull", Float) = 2
[ToggleUI] _AlphaClip ("__clip", Float) = 0
[HideInInspector] _SrcBlend ("__src", Float) = 1
[HideInInspector] _DstBlend ("__dst", Float) = 0
[HideInInspector] _SrcBlendAlpha ("__srcA", Float) = 1
[HideInInspector] _DstBlendAlpha ("__dstA", Float) = 0
[HideInInspector] _ZWrite ("__zw", Float) = 1
[HideInInspector] _BlendModePreserveSpecular ("_BlendModePreserveSpecular", Float) = 1
[HideInInspector] _AlphaToMask ("__alphaToMask", Float) = 0
[ToggleUI] _ReceiveShadows ("Receive Shadows", Float) = 1
_QueueOffset ("Queue offset", Float) = 0
[HideInInspector] _MainTex ("BaseMap", 2D) = "white" {}
[HideInInspector] _Color ("Base Color", Color) = (1,1,1,1)
[HideInInspector] _GlossMapScale ("Smoothness", Float) = 0
[HideInInspector] _Glossiness ("Smoothness", Float) = 0
[HideInInspector] _GlossyReflections ("EnvironmentReflections", Float) = 0
[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "UniversalMaterialType"="Lit" }
LOD 300
Pass {
Name "ForwardLit"
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="UniversalForward" "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "UniversalMaterialType"="Lit" }
Blend [_SrcBlend] [_DstBlend], [_SrcBlendAlpha] [_DstBlendAlpha]
BlendOp Add, Add
ColorMask RGBA
Cull [_Cull]
ZTest LEqual
ZWrite [_ZWrite]
ZClip True
AlphaToMask [_AlphaToMask]
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#pragma multi_compile _ EVALUATE_SH_VERTEX
#pragma multi_compile _ _SURFACE_TYPE_TRANSPARENT
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ LOD_FADE_CROSSFADE
#pragma multi_compile _ _LIGHT_COOKIES
#pragma multi_compile _ _ALPHAPREMULTIPLY_ON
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
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
#if defined(LOD_FADE_CROSSFADE)
	vec2 unity_LODFadeArray;
#endif
	float unity_RenderingLayerArray;
};
#if defined(LOD_FADE_CROSSFADE)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(2) uniform UnityInstancing_PerDraw0 {
#endif
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_WorldToObject[4];
#if defined(LOD_FADE_CROSSFADE)
	UNITY_UNIFORM vec4                unity_LODFade;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
	UNITY_UNIFORM mediump vec4                unity_LightData;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4                unity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
	UNITY_UNIFORM mediump vec4                unity_SHAr;
	UNITY_UNIFORM mediump vec4                unity_SHAg;
	UNITY_UNIFORM mediump vec4                unity_SHAb;
	UNITY_UNIFORM mediump vec4                unity_SHBr;
	UNITY_UNIFORM mediump vec4                unity_SHBg;
	UNITY_UNIFORM mediump vec4                unity_SHBb;
	UNITY_UNIFORM mediump vec4                unity_SHC;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(INSTANCING_ON)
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
UNITY_BINDING(3) uniform UnityInstancing_PerDraw2 {
#endif
	UNITY_UNIFORM unity_Builtins2Array_Type                unity_Builtins2Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _BaseMap_ST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_DetailAlbedoMap_ST;
	UNITY_UNIFORM mediump vec4                _BaseColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_SpecColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_EmissionColor;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Cutoff;
	UNITY_UNIFORM mediump float                _Smoothness;
	UNITY_UNIFORM mediump float                _Metallic;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_BumpScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Parallax;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_OcclusionStrength;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatMask;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatSmoothness;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailAlbedoMapScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailNormalMapScale;
	UNITY_UNIFORM mediump float                _Surface;
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(2) uniform UnityPerMaterial {
#endif
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
#endif
	UNITY_UNIFORM vec4                _BaseMap_ST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_DetailAlbedoMap_ST;
	UNITY_UNIFORM mediump vec4                _BaseColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_SpecColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_EmissionColor;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Cutoff;
	UNITY_UNIFORM mediump float                _Smoothness;
	UNITY_UNIFORM mediump float                _Metallic;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_BumpScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Parallax;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_OcclusionStrength;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatMask;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatSmoothness;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailAlbedoMapScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailNormalMapScale;
	UNITY_UNIFORM mediump float                _Surface;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out mediump float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD8;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#endif
vec4 u_xlat0;
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
bvec3 u_xlatb0;
vec3 u_xlat1;
vec4 u_xlat2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump vec3 u_xlat16_5;
#else
vec4 u_xlat1;
bvec3 u_xlatb1;
mediump vec3 u_xlat16_2;
mediump vec4 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
float u_xlat18;
#endif
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _BaseMap_ST.xy + _BaseMap_ST.zw;
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = u_xlati0.xx * ivec2(9, 7);
    u_xlat1.xyz = in_POSITION0.yyy * unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[1].xyz;
    u_xlat1.xyz = unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xyz * in_POSITION0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz;
    vs_TEXCOORD1.xyz = u_xlat1.xyz;
    u_xlat2.x = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_WorldToObjectArray[0].xyz);
    u_xlat2.y = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_WorldToObjectArray[1].xyz);
    u_xlat2.z = dot(in_NORMAL0.xyz, unity_Builtins0Array[u_xlati0.x / 9].hlslcc_mtx4x4unity_WorldToObjectArray[2].xyz);
    u_xlat0.x = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat0.x = max(u_xlat0.x, 1.17549435e-38);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat2.xyz = u_xlat0.xxx * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
#else
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + hlslcc_mtx4x4unity_ObjectToWorld[3].xyz;
    vs_TEXCOORD1.xyz = u_xlat0.xyz;
    u_xlat1.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat1.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat1.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = max(u_xlat18, 1.17549435e-38);
    u_xlat18 = inversesqrt(u_xlat18);
    u_xlat1.xyz = vec3(u_xlat18) * u_xlat1.xyz;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
#endif
    vs_TEXCOORD5 = 0.0;
#if defined(INSTANCING_ON)
    u_xlat16_3.x = u_xlat2.y * u_xlat2.y;
    u_xlat16_3.x = u_xlat2.x * u_xlat2.x + (-u_xlat16_3.x);
    u_xlat16_4 = u_xlat2.yzzx * u_xlat2.xyzz;
    u_xlat16_5.x = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHBrArray, u_xlat16_4);
    u_xlat16_5.y = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHBgArray, u_xlat16_4);
    u_xlat16_5.z = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHBbArray, u_xlat16_4);
    u_xlat16_3.xyz = unity_Builtins2Array[u_xlati0.y / 7].unity_SHCArray.xyz * u_xlat16_3.xxx + u_xlat16_5.xyz;
    u_xlat2.w = 1.0;
    u_xlat16_4.x = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHArArray, u_xlat2);
    u_xlat16_4.y = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHAgArray, u_xlat2);
    u_xlat16_4.z = dot(unity_Builtins2Array[u_xlati0.y / 7].unity_SHAbArray, u_xlat2);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_3.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat16_3.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat2.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat2.xyz = u_xlat2.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat2.xyz = exp2(u_xlat2.xyz);
    u_xlat2.xyz = u_xlat2.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_4.x : u_xlat2.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_4.y : u_xlat2.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_4.z : u_xlat2.z;
    vs_TEXCOORD8.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat0 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat0;
#else
    u_xlat16_2.x = u_xlat1.y * u_xlat1.y;
    u_xlat16_2.x = u_xlat1.x * u_xlat1.x + (-u_xlat16_2.x);
    u_xlat16_3 = u_xlat1.yzzx * u_xlat1.xyzz;
    u_xlat16_4.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_4.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_4.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_2.xyz = unity_SHC.xyz * u_xlat16_2.xxx + u_xlat16_4.xyz;
    u_xlat1.w = 1.0;
    u_xlat16_3.x = dot(unity_SHAr, u_xlat1);
    u_xlat16_3.y = dot(unity_SHAg, u_xlat1);
    u_xlat16_3.z = dot(unity_SHAb, u_xlat1);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_2.xyzx).xyz;
    u_xlat16_3.xyz = u_xlat16_2.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat5.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat5.xyz = u_xlat5.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat5.xyz = exp2(u_xlat5.xyz);
    u_xlat5.xyz = u_xlat5.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat1.x = (u_xlatb1.x) ? u_xlat16_3.x : u_xlat5.x;
    u_xlat1.y = (u_xlatb1.y) ? u_xlat16_3.y : u_xlat5.y;
    u_xlat1.z = (u_xlatb1.z) ? u_xlat16_3.z : u_xlat5.z;
    vs_TEXCOORD8.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#endif
    gl_Position = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
#if defined(INSTANCING_ON)
    vs_SV_InstanceID0 =  uint(gl_InstanceID);
#endif
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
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
uniform 	vec2 _GlobalMipBias;
uniform 	vec4 _MainLightPosition;
uniform 	mediump vec4 _MainLightColor;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
uniform 	int unity_BaseInstanceID;
#if defined(_LIGHT_COOKIES)
uniform 	vec4 hlslcc_mtx4x4_MainLightWorldToLight[4];
uniform 	float _MainLightCookieTextureFormat;
#endif
uniform 	float _DitheringTextureInvSize;
#else
#if defined(_LIGHT_COOKIES)
uniform 	vec4 hlslcc_mtx4x4_MainLightWorldToLight[4];
uniform 	float _MainLightCookieTextureFormat;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
uniform 	vec4 hlslcc_mtx4x4_MainLightWorldToLight[4];
uniform 	float _MainLightCookieTextureFormat;
#endif
uniform 	float _DitheringTextureInvSize;
#else
#if defined(_LIGHT_COOKIES)
uniform 	vec4 hlslcc_mtx4x4_MainLightWorldToLight[4];
uniform 	float _MainLightCookieTextureFormat;
#endif
#endif
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
#if defined(INSTANCING_ON)
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
#else
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_WorldToObject[4];
#if defined(LOD_FADE_CROSSFADE)
	UNITY_UNIFORM vec4                unity_LODFade;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
#endif
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
	UNITY_UNIFORM mediump vec4                unity_LightData;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4                unity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
#if defined(INSTANCING_ON)
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHC;
#else
	UNITY_UNIFORM mediump vec4                unity_SHAr;
	UNITY_UNIFORM mediump vec4                unity_SHAg;
	UNITY_UNIFORM mediump vec4                unity_SHAb;
	UNITY_UNIFORM mediump vec4                unity_SHBr;
	UNITY_UNIFORM mediump vec4                unity_SHBg;
	UNITY_UNIFORM mediump vec4                unity_SHBb;
	UNITY_UNIFORM mediump vec4                unity_SHC;
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
	vec2 unity_LODFadeArray;
	float unity_RenderingLayerArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _BaseMap_ST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_DetailAlbedoMap_ST;
	UNITY_UNIFORM mediump vec4                _BaseColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_SpecColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_EmissionColor;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Cutoff;
	UNITY_UNIFORM mediump float                _Smoothness;
	UNITY_UNIFORM mediump float                _Metallic;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_BumpScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Parallax;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_OcclusionStrength;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatMask;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatSmoothness;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailAlbedoMapScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailNormalMapScale;
	UNITY_UNIFORM mediump float                _Surface;
#endif
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _BaseMap_ST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_DetailAlbedoMap_ST;
	UNITY_UNIFORM mediump vec4                _BaseColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_SpecColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_EmissionColor;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Cutoff;
	UNITY_UNIFORM mediump float                _Smoothness;
	UNITY_UNIFORM mediump float                _Metallic;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_BumpScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Parallax;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_OcclusionStrength;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatMask;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatSmoothness;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailAlbedoMapScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailNormalMapScale;
	UNITY_UNIFORM mediump float                _Surface;
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(2) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _BaseMap_ST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_DetailAlbedoMap_ST;
	UNITY_UNIFORM mediump vec4                _BaseColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_SpecColor;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_EmissionColor;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Cutoff;
	UNITY_UNIFORM mediump float                _Smoothness;
	UNITY_UNIFORM mediump float                _Metallic;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_BumpScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_Parallax;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_OcclusionStrength;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatMask;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_ClearCoatSmoothness;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailAlbedoMapScale;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_DetailNormalMapScale;
	UNITY_UNIFORM mediump float                _Surface;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#endif
UNITY_LOCATION(0) uniform mediump samplerCube unity_SpecCube0;
UNITY_LOCATION(1) uniform mediump sampler2D _BaseMap;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
UNITY_LOCATION(2) uniform mediump sampler2D _MainLightCookieTexture;
UNITY_LOCATION(3) uniform mediump sampler2D _DitheringTexture;
#else
UNITY_LOCATION(2) uniform mediump sampler2D _DitheringTexture;
#endif
#else
#if defined(_LIGHT_COOKIES)
UNITY_LOCATION(2) uniform mediump sampler2D _MainLightCookieTexture;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
UNITY_LOCATION(2) uniform mediump sampler2D _MainLightCookieTexture;
UNITY_LOCATION(3) uniform mediump sampler2D _DitheringTexture;
#else
UNITY_LOCATION(2) uniform mediump sampler2D _DitheringTexture;
#endif
#else
#if defined(_LIGHT_COOKIES)
UNITY_LOCATION(2) uniform mediump sampler2D _MainLightCookieTexture;
#endif
#endif
#endif
in highp vec2 vs_TEXCOORD0;
in highp vec3 vs_TEXCOORD1;
in highp vec3 vs_TEXCOORD2;
in mediump vec3 vs_TEXCOORD8;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
flat in highp uint vs_SV_InstanceID0;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
vec3 u_xlat0;
#else
#if defined(_LIGHT_COOKIES)
vec3 u_xlat0;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
vec3 u_xlat0;
#else
#if defined(_LIGHT_COOKIES)
vec3 u_xlat0;
#endif
#endif
#endif
mediump vec4 u_xlat16_0;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
int u_xlati0;
#endif
bool u_xlatb0;
#if defined(_LIGHT_COOKIES)
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
bool u_xlatb1;
#else
mediump vec2 u_xlat16_1;
#endif
mediump vec4 u_xlat16_2;
#if defined(_LIGHT_COOKIES)
mediump vec3 u_xlat16_3;
mediump float u_xlat16_4;
#else
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
bool u_xlatb4;
#endif
#else
#if defined(_LIGHT_COOKIES)
bool u_xlatb0;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
bool u_xlatb2;
mediump vec3 u_xlat16_3;
mediump float u_xlat16_4;
#else
vec3 u_xlat1;
bool u_xlatb1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
bool u_xlatb0;
#if defined(_LIGHT_COOKIES)
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
bool u_xlatb2;
mediump vec3 u_xlat16_3;
mediump float u_xlat16_4;
#else
mediump vec2 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
bool u_xlatb4;
#endif
#else
#if defined(_LIGHT_COOKIES)
bool u_xlatb0;
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
bool u_xlatb2;
mediump vec3 u_xlat16_3;
mediump float u_xlat16_4;
#else
vec3 u_xlat1;
bool u_xlatb1;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
vec3 u_xlat4;
#endif
#endif
#endif
mediump vec3 u_xlat16_5;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
mediump float u_xlat16_6;
bvec2 u_xlatb7;
mediump vec3 u_xlat16_8;
#else
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat8;
int u_xlati8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_LIGHT_COOKIES)
mediump vec2 u_xlat16_10;
vec3 u_xlat11;
mediump float u_xlat16_11;
mediump vec3 u_xlat16_15;
#else
mediump float u_xlat16_10;
mediump vec3 u_xlat16_14;
bool u_xlatb16;
#endif
mediump float u_xlat16_17;
#if defined(_LIGHT_COOKIES)
mediump vec3 u_xlat16_21;
bool u_xlatb22;
mediump float u_xlat16_28;
float u_xlat33;
bool u_xlatb33;
float u_xlat34;
mediump float u_xlat16_36;
mediump float u_xlat16_38;
mediump float u_xlat16_39;
#else
mediump float u_xlat16_18;
float u_xlat24;
bool u_xlatb24;
mediump float u_xlat16_26;
mediump float u_xlat16_29;
#endif
#else
#if defined(_LIGHT_COOKIES)
mediump float u_xlat16_6;
bvec2 u_xlatb7;
#else
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
#endif
mediump vec3 u_xlat16_8;
#if defined(_LIGHT_COOKIES)
mediump vec3 u_xlat16_9;
mediump vec2 u_xlat16_10;
float u_xlat11;
mediump vec3 u_xlat16_15;
mediump float u_xlat16_17;
mediump vec3 u_xlat16_21;
mediump float u_xlat16_28;
float u_xlat33;
bool u_xlatb33;
float u_xlat35;
mediump float u_xlat16_36;
mediump float u_xlat16_38;
mediump float u_xlat16_39;
#else
float u_xlat9;
mediump float u_xlat16_10;
mediump vec3 u_xlat16_14;
mediump float u_xlat16_16;
mediump float u_xlat16_18;
float u_xlat25;
bool u_xlatb25;
mediump float u_xlat16_26;
mediump float u_xlat16_29;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
mediump float u_xlat16_6;
bvec2 u_xlatb7;
mediump vec3 u_xlat16_8;
#else
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat8;
bool u_xlatb8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_LIGHT_COOKIES)
mediump vec2 u_xlat16_10;
float u_xlat11;
mediump vec3 u_xlat16_15;
#else
mediump float u_xlat16_10;
mediump vec3 u_xlat16_14;
#endif
mediump float u_xlat16_17;
#if defined(_LIGHT_COOKIES)
mediump vec3 u_xlat16_21;
mediump float u_xlat16_28;
float u_xlat33;
mediump float u_xlat16_33;
bool u_xlatb33;
float u_xlat35;
mediump float u_xlat16_36;
mediump float u_xlat16_38;
mediump float u_xlat16_39;
#else
mediump float u_xlat16_18;
float u_xlat24;
bool u_xlatb24;
mediump float u_xlat16_26;
mediump float u_xlat16_29;
#endif
#else
#if defined(_LIGHT_COOKIES)
mediump float u_xlat16_6;
bvec2 u_xlatb7;
#else
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
#endif
mediump vec3 u_xlat16_8;
#if defined(_LIGHT_COOKIES)
mediump vec3 u_xlat16_9;
mediump vec2 u_xlat16_10;
float u_xlat11;
mediump vec3 u_xlat16_15;
mediump float u_xlat16_17;
mediump vec3 u_xlat16_21;
mediump float u_xlat16_28;
float u_xlat33;
bool u_xlatb33;
float u_xlat35;
mediump float u_xlat16_36;
mediump float u_xlat16_38;
mediump float u_xlat16_39;
#else
float u_xlat9;
mediump float u_xlat16_10;
mediump vec3 u_xlat16_14;
mediump float u_xlat16_16;
mediump float u_xlat16_18;
float u_xlat25;
bool u_xlatb25;
mediump float u_xlat16_26;
mediump float u_xlat16_29;
#endif
#endif
#endif
void main()
{
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
#if defined(_LIGHT_COOKIES)
    u_xlati0 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlat16_1 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2 = u_xlat16_1 * _BaseColor;
    u_xlat11.xy = hlslcc_FragCoord.xy * vec2(vec2(_DitheringTextureInvSize, _DitheringTextureInvSize));
    u_xlat16_11 = texture(_DitheringTexture, u_xlat11.xy, _GlobalMipBias.x).w;
    u_xlati0 = u_xlati0 * 9;
    u_xlatb22 = unity_Builtins0Array[u_xlati0 / 9].unity_LODFadeArray.x>=0.0;
    u_xlat11.x = (u_xlatb22) ? abs(u_xlat16_11) : -abs(u_xlat16_11);
    u_xlat0.x = (-u_xlat11.x) + unity_Builtins0Array[u_xlati0 / 9].unity_LODFadeArray.x;
#else
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(vec2(_DitheringTextureInvSize, _DitheringTextureInvSize));
    u_xlat16_0.x = texture(_DitheringTexture, u_xlat0.xy, _GlobalMipBias.x).w;
    u_xlati8 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlati8 = u_xlati8 * 9;
    u_xlatb16 = unity_Builtins0Array[u_xlati8 / 9].unity_LODFadeArray.x>=0.0;
    u_xlat0.x = (u_xlatb16) ? abs(u_xlat16_0.x) : -abs(u_xlat16_0.x);
    u_xlat0.x = (-u_xlat0.x) + unity_Builtins0Array[u_xlati8 / 9].unity_LODFadeArray.x;
#endif
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
#if defined(_LIGHT_COOKIES)
    u_xlatb0 = unity_OrthoParams.w==0.0;
    u_xlat11.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat34 = dot(u_xlat11.xyz, u_xlat11.xyz);
    u_xlat34 = inversesqrt(u_xlat34);
    u_xlat11.xyz = u_xlat11.xyz * vec3(u_xlat34);
    u_xlat16_3.x = (u_xlatb0) ? u_xlat11.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_3.y = (u_xlatb0) ? u_xlat11.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_3.z = (u_xlatb0) ? u_xlat11.z : hlslcc_mtx4x4unity_MatrixV[2].z;
#else
    u_xlat16_1.x = (-_Smoothness) + 1.0;
    u_xlat16_9.x = (-u_xlat16_1.x) * 0.699999988 + 1.70000005;
    u_xlat16_9.x = u_xlat16_9.x * u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat16_9.x = u_xlat16_9.x * 6.0;
    u_xlat0.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat24 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat0.xyz = vec3(u_xlat24) * u_xlat0.xyz;
    u_xlatb24 = unity_OrthoParams.w==0.0;
    u_xlat16_2.x = (u_xlatb24) ? u_xlat0.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_2.y = (u_xlatb24) ? u_xlat0.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_2.z = (u_xlatb24) ? u_xlat0.z : hlslcc_mtx4x4unity_MatrixV[2].z;
#endif
    u_xlat0.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat0.xyz = u_xlat0.xxx * vs_TEXCOORD2.xyz;
#if defined(_LIGHT_COOKIES)
    u_xlat16_36 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_4 = (-u_xlat16_36) + _Smoothness;
    u_xlat16_15.xyz = u_xlat16_2.xyz * vec3(u_xlat16_36);
    u_xlat16_5.xyz = u_xlat16_1.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
#else
    u_xlat16_17 = dot((-u_xlat16_2.xyz), u_xlat0.xyz);
    u_xlat16_17 = u_xlat16_17 + u_xlat16_17;
    u_xlat16_3.xyz = u_xlat0.xyz * (-vec3(u_xlat16_17)) + (-u_xlat16_2.xyz);
    u_xlat16_3 = textureLod(unity_SpecCube0, u_xlat16_3.xyz, u_xlat16_9.x);
    u_xlat16_9.x = u_xlat16_3.w + -1.0;
    u_xlat16_1.y = unity_SpecCube0_HDR.w * u_xlat16_9.x + 1.0;
    u_xlat16_1.xy = max(u_xlat16_1.xy, vec2(0.0078125, 0.0));
    u_xlat16_9.x = log2(u_xlat16_1.y);
    u_xlat16_9.x = u_xlat16_9.x * unity_SpecCube0_HDR.y;
    u_xlat16_9.x = exp2(u_xlat16_9.x);
    u_xlat16_9.x = u_xlat16_9.x * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_3.xyz * u_xlat16_9.xxx;
    u_xlat16_26 = dot(u_xlat0.xyz, u_xlat16_2.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat4.xyz = u_xlat16_2.xyz + _MainLightPosition.xyz;
    u_xlat16_2.x = (-u_xlat16_26) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_10 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_18 = (-u_xlat16_10) + _Smoothness;
    u_xlat16_18 = u_xlat16_18 + 1.0;
    u_xlat16_18 = clamp(u_xlat16_18, 0.0, 1.0);
    u_xlat16_3 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_3.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
    u_xlat16_3 = u_xlat16_3 * _BaseColor;
#endif
#else
#if defined(_LIGHT_COOKIES)
    u_xlat16_0 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1 = u_xlat16_0 * _BaseColor;
    u_xlatb33 = unity_OrthoParams.w==0.0;
    u_xlat2.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat35 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat35 = inversesqrt(u_xlat35);
    u_xlat2.xyz = vec3(u_xlat35) * u_xlat2.xyz;
    u_xlat16_3.x = (u_xlatb33) ? u_xlat2.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_3.y = (u_xlatb33) ? u_xlat2.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_3.z = (u_xlatb33) ? u_xlat2.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat33 = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat2.xyz = vec3(u_xlat33) * vs_TEXCOORD2.xyz;
    u_xlat16_36 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_4 = (-u_xlat16_36) + _Smoothness;
    u_xlat16_15.xyz = u_xlat16_1.xyz * vec3(u_xlat16_36);
    u_xlat16_5.xyz = u_xlat16_0.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
#else
    u_xlat16_0.x = (-_Smoothness) + 1.0;
    u_xlat16_8.x = (-u_xlat16_0.x) * 0.699999988 + 1.70000005;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_0.x;
    u_xlat16_0.x = u_xlat16_0.x * u_xlat16_0.x;
    u_xlat16_8.x = u_xlat16_8.x * 6.0;
    u_xlat1.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat25 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat25 = inversesqrt(u_xlat25);
    u_xlat1.xyz = vec3(u_xlat25) * u_xlat1.xyz;
    u_xlatb25 = unity_OrthoParams.w==0.0;
    u_xlat16_2.x = (u_xlatb25) ? u_xlat1.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_2.y = (u_xlatb25) ? u_xlat1.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_2.z = (u_xlatb25) ? u_xlat1.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat1.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat1.xyz = u_xlat1.xxx * vs_TEXCOORD2.xyz;
    u_xlat16_16 = dot((-u_xlat16_2.xyz), u_xlat1.xyz);
    u_xlat16_16 = u_xlat16_16 + u_xlat16_16;
    u_xlat16_3.xyz = u_xlat1.xyz * (-vec3(u_xlat16_16)) + (-u_xlat16_2.xyz);
    u_xlat16_3 = textureLod(unity_SpecCube0, u_xlat16_3.xyz, u_xlat16_8.x);
    u_xlat16_8.x = u_xlat16_3.w + -1.0;
    u_xlat16_0.y = unity_SpecCube0_HDR.w * u_xlat16_8.x + 1.0;
    u_xlat16_0.xy = max(u_xlat16_0.xy, vec2(0.0078125, 0.0));
    u_xlat16_8.x = log2(u_xlat16_0.y);
    u_xlat16_8.x = u_xlat16_8.x * unity_SpecCube0_HDR.y;
    u_xlat16_8.x = exp2(u_xlat16_8.x);
    u_xlat16_8.x = u_xlat16_8.x * unity_SpecCube0_HDR.x;
    u_xlat16_8.xyz = u_xlat16_3.xyz * u_xlat16_8.xxx;
    u_xlat16_26 = dot(u_xlat1.xyz, u_xlat16_2.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat4.xyz = u_xlat16_2.xyz + _MainLightPosition.xyz;
    u_xlat16_2.x = (-u_xlat16_26) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_10 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_18 = (-u_xlat16_10) + _Smoothness;
    u_xlat16_18 = u_xlat16_18 + 1.0;
    u_xlat16_18 = clamp(u_xlat16_18, 0.0, 1.0);
    u_xlat16_3 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_3.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
    u_xlat16_3 = u_xlat16_3 * _BaseColor;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
#if defined(_LIGHT_COOKIES)
    u_xlat16_0 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1 = u_xlat16_0 * _BaseColor;
    u_xlat2.xy = hlslcc_FragCoord.xy * vec2(vec2(_DitheringTextureInvSize, _DitheringTextureInvSize));
    u_xlat16_33 = texture(_DitheringTexture, u_xlat2.xy, _GlobalMipBias.x).w;
    u_xlatb2 = unity_LODFade.x>=0.0;
    u_xlat33 = (u_xlatb2) ? abs(u_xlat16_33) : -abs(u_xlat16_33);
    u_xlat33 = (-u_xlat33) + unity_LODFade.x;
    u_xlatb33 = u_xlat33<0.0;
    if(u_xlatb33){discard;}
    u_xlatb33 = unity_OrthoParams.w==0.0;
    u_xlat2.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat35 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat35 = inversesqrt(u_xlat35);
    u_xlat2.xyz = vec3(u_xlat35) * u_xlat2.xyz;
    u_xlat16_3.x = (u_xlatb33) ? u_xlat2.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_3.y = (u_xlatb33) ? u_xlat2.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_3.z = (u_xlatb33) ? u_xlat2.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat33 = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat2.xyz = vec3(u_xlat33) * vs_TEXCOORD2.xyz;
    u_xlat16_36 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_4 = (-u_xlat16_36) + _Smoothness;
    u_xlat16_15.xyz = u_xlat16_1.xyz * vec3(u_xlat16_36);
    u_xlat16_5.xyz = u_xlat16_0.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
#else
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(vec2(_DitheringTextureInvSize, _DitheringTextureInvSize));
    u_xlat16_0.x = texture(_DitheringTexture, u_xlat0.xy, _GlobalMipBias.x).w;
    u_xlatb8 = unity_LODFade.x>=0.0;
    u_xlat0.x = (u_xlatb8) ? abs(u_xlat16_0.x) : -abs(u_xlat16_0.x);
    u_xlat0.x = (-u_xlat0.x) + unity_LODFade.x;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    u_xlat16_1.x = (-_Smoothness) + 1.0;
    u_xlat16_9.x = (-u_xlat16_1.x) * 0.699999988 + 1.70000005;
    u_xlat16_9.x = u_xlat16_9.x * u_xlat16_1.x;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat16_9.x = u_xlat16_9.x * 6.0;
    u_xlat0.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat24 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat0.xyz = vec3(u_xlat24) * u_xlat0.xyz;
    u_xlatb24 = unity_OrthoParams.w==0.0;
    u_xlat16_2.x = (u_xlatb24) ? u_xlat0.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_2.y = (u_xlatb24) ? u_xlat0.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_2.z = (u_xlatb24) ? u_xlat0.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat0.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat0.x = inversesqrt(u_xlat0.x);
    u_xlat0.xyz = u_xlat0.xxx * vs_TEXCOORD2.xyz;
    u_xlat16_17 = dot((-u_xlat16_2.xyz), u_xlat0.xyz);
    u_xlat16_17 = u_xlat16_17 + u_xlat16_17;
    u_xlat16_3.xyz = u_xlat0.xyz * (-vec3(u_xlat16_17)) + (-u_xlat16_2.xyz);
    u_xlat16_3 = textureLod(unity_SpecCube0, u_xlat16_3.xyz, u_xlat16_9.x);
    u_xlat16_9.x = u_xlat16_3.w + -1.0;
    u_xlat16_1.y = unity_SpecCube0_HDR.w * u_xlat16_9.x + 1.0;
    u_xlat16_1.xy = max(u_xlat16_1.xy, vec2(0.0078125, 0.0));
    u_xlat16_9.x = log2(u_xlat16_1.y);
    u_xlat16_9.x = u_xlat16_9.x * unity_SpecCube0_HDR.y;
    u_xlat16_9.x = exp2(u_xlat16_9.x);
    u_xlat16_9.x = u_xlat16_9.x * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_3.xyz * u_xlat16_9.xxx;
    u_xlat16_26 = dot(u_xlat0.xyz, u_xlat16_2.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat4.xyz = u_xlat16_2.xyz + _MainLightPosition.xyz;
    u_xlat16_2.x = (-u_xlat16_26) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_10 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_18 = (-u_xlat16_10) + _Smoothness;
    u_xlat16_18 = u_xlat16_18 + 1.0;
    u_xlat16_18 = clamp(u_xlat16_18, 0.0, 1.0);
    u_xlat16_3 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_3.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
    u_xlat16_3 = u_xlat16_3 * _BaseColor;
#endif
#else
#if defined(_LIGHT_COOKIES)
    u_xlat16_0 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1 = u_xlat16_0 * _BaseColor;
    u_xlatb33 = unity_OrthoParams.w==0.0;
    u_xlat2.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat35 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat35 = inversesqrt(u_xlat35);
    u_xlat2.xyz = vec3(u_xlat35) * u_xlat2.xyz;
    u_xlat16_3.x = (u_xlatb33) ? u_xlat2.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_3.y = (u_xlatb33) ? u_xlat2.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_3.z = (u_xlatb33) ? u_xlat2.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat33 = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat2.xyz = vec3(u_xlat33) * vs_TEXCOORD2.xyz;
    u_xlat16_36 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_4 = (-u_xlat16_36) + _Smoothness;
    u_xlat16_15.xyz = u_xlat16_1.xyz * vec3(u_xlat16_36);
    u_xlat16_5.xyz = u_xlat16_0.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
#else
    u_xlat16_0.x = (-_Smoothness) + 1.0;
    u_xlat16_8.x = (-u_xlat16_0.x) * 0.699999988 + 1.70000005;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_0.x;
    u_xlat16_0.x = u_xlat16_0.x * u_xlat16_0.x;
    u_xlat16_8.x = u_xlat16_8.x * 6.0;
    u_xlat1.xyz = (-vs_TEXCOORD1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat25 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat25 = inversesqrt(u_xlat25);
    u_xlat1.xyz = vec3(u_xlat25) * u_xlat1.xyz;
    u_xlatb25 = unity_OrthoParams.w==0.0;
    u_xlat16_2.x = (u_xlatb25) ? u_xlat1.x : hlslcc_mtx4x4unity_MatrixV[0].z;
    u_xlat16_2.y = (u_xlatb25) ? u_xlat1.y : hlslcc_mtx4x4unity_MatrixV[1].z;
    u_xlat16_2.z = (u_xlatb25) ? u_xlat1.z : hlslcc_mtx4x4unity_MatrixV[2].z;
    u_xlat1.x = dot(vs_TEXCOORD2.xyz, vs_TEXCOORD2.xyz);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat1.xyz = u_xlat1.xxx * vs_TEXCOORD2.xyz;
    u_xlat16_16 = dot((-u_xlat16_2.xyz), u_xlat1.xyz);
    u_xlat16_16 = u_xlat16_16 + u_xlat16_16;
    u_xlat16_3.xyz = u_xlat1.xyz * (-vec3(u_xlat16_16)) + (-u_xlat16_2.xyz);
    u_xlat16_3 = textureLod(unity_SpecCube0, u_xlat16_3.xyz, u_xlat16_8.x);
    u_xlat16_8.x = u_xlat16_3.w + -1.0;
    u_xlat16_0.y = unity_SpecCube0_HDR.w * u_xlat16_8.x + 1.0;
    u_xlat16_0.xy = max(u_xlat16_0.xy, vec2(0.0078125, 0.0));
    u_xlat16_8.x = log2(u_xlat16_0.y);
    u_xlat16_8.x = u_xlat16_8.x * unity_SpecCube0_HDR.y;
    u_xlat16_8.x = exp2(u_xlat16_8.x);
    u_xlat16_8.x = u_xlat16_8.x * unity_SpecCube0_HDR.x;
    u_xlat16_8.xyz = u_xlat16_3.xyz * u_xlat16_8.xxx;
    u_xlat16_26 = dot(u_xlat1.xyz, u_xlat16_2.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat4.xyz = u_xlat16_2.xyz + _MainLightPosition.xyz;
    u_xlat16_2.x = (-u_xlat16_26) + 1.0;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_2.x = u_xlat16_2.x * u_xlat16_2.x;
    u_xlat16_10 = (-_Metallic) * 0.959999979 + 0.959999979;
    u_xlat16_18 = (-u_xlat16_10) + _Smoothness;
    u_xlat16_18 = u_xlat16_18 + 1.0;
    u_xlat16_18 = clamp(u_xlat16_18, 0.0, 1.0);
    u_xlat16_3 = texture(_BaseMap, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_3.xyz * _BaseColor.xyz + vec3(-0.0399999991, -0.0399999991, -0.0399999991);
    u_xlat16_3 = u_xlat16_3 * _BaseColor;
#endif
#endif
#endif
    u_xlat16_5.xyz = vec3(vec3(_Metallic, _Metallic, _Metallic)) * u_xlat16_5.xyz + vec3(0.0399999991, 0.0399999991, 0.0399999991);
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
    u_xlat16_36 = (-_Smoothness) + 1.0;
    u_xlat16_38 = u_xlat16_36 * u_xlat16_36;
    u_xlat16_38 = max(u_xlat16_38, 0.0078125);
    u_xlat16_6 = u_xlat16_38 * u_xlat16_38;
    u_xlat16_4 = u_xlat16_4 + 1.0;
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_17 = u_xlat16_38 * 4.0 + 2.0;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_15.xyz = u_xlat16_2.www * u_xlat16_15.xyz;
#endif
    u_xlatb33 = _MainLightCookieTextureFormat!=-1.0;
    if(u_xlatb33){
        u_xlat1.xy = vs_TEXCOORD1.yy * hlslcc_mtx4x4_MainLightWorldToLight[1].xy;
        u_xlat1.xy = hlslcc_mtx4x4_MainLightWorldToLight[0].xy * vs_TEXCOORD1.xx + u_xlat1.xy;
        u_xlat1.xy = hlslcc_mtx4x4_MainLightWorldToLight[2].xy * vs_TEXCOORD1.zz + u_xlat1.xy;
        u_xlat1.xy = u_xlat1.xy + hlslcc_mtx4x4_MainLightWorldToLight[3].xy;
        u_xlat1.xy = u_xlat1.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
        u_xlat16_1 = texture(_MainLightCookieTexture, u_xlat1.xy, _GlobalMipBias.x);
        u_xlatb7.xy = equal(vec4(vec4(_MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat)), vec4(0.0, 1.0, 0.0, 0.0)).xy;
        u_xlat16_28 = (u_xlatb7.y) ? u_xlat16_1.w : u_xlat16_1.x;
        u_xlat16_8.xyz = (u_xlatb7.x) ? u_xlat16_1.xyz : vec3(u_xlat16_28);
    } else {
        u_xlat16_8.x = float(1.0);
        u_xlat16_8.y = float(1.0);
        u_xlat16_8.z = float(1.0);
    }
    u_xlat16_8.xyz = u_xlat16_8.xyz * _MainLightColor.xyz;
    u_xlat16_28 = dot((-u_xlat16_3.xyz), u_xlat0.xyz);
    u_xlat16_28 = u_xlat16_28 + u_xlat16_28;
    u_xlat16_9.xyz = u_xlat0.xyz * (-vec3(u_xlat16_28)) + (-u_xlat16_3.xyz);
    u_xlat16_28 = dot(u_xlat0.xyz, u_xlat16_3.xyz);
    u_xlat16_28 = clamp(u_xlat16_28, 0.0, 1.0);
    u_xlat16_28 = (-u_xlat16_28) + 1.0;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_39 = (-u_xlat16_36) * 0.699999988 + 1.70000005;
    u_xlat16_36 = u_xlat16_36 * u_xlat16_39;
    u_xlat16_36 = u_xlat16_36 * 6.0;
    u_xlat16_1 = textureLod(unity_SpecCube0, u_xlat16_9.xyz, u_xlat16_36);
    u_xlat16_36 = u_xlat16_1.w + -1.0;
    u_xlat16_36 = unity_SpecCube0_HDR.w * u_xlat16_36 + 1.0;
    u_xlat16_36 = max(u_xlat16_36, 0.0);
    u_xlat16_36 = log2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.y;
    u_xlat16_36 = exp2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_1.xyz * vec3(u_xlat16_36);
    u_xlat16_10.xy = vec2(u_xlat16_38) * vec2(u_xlat16_38) + vec2(-1.0, 1.0);
    u_xlat16_36 = float(1.0) / u_xlat16_10.y;
    u_xlat16_21.xyz = (-u_xlat16_5.xyz) + vec3(u_xlat16_4);
    u_xlat16_21.xyz = vec3(u_xlat16_28) * u_xlat16_21.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(u_xlat16_36) * u_xlat16_21.xyz;
    u_xlat16_9.xyz = u_xlat1.xyz * u_xlat16_9.xyz;
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_15.xyz + u_xlat16_9.xyz;
    u_xlat16_36 = dot(u_xlat0.xyz, _MainLightPosition.xyz);
    u_xlat16_36 = clamp(u_xlat16_36, 0.0, 1.0);
    u_xlat16_36 = u_xlat16_36 * unity_LightData.z;
    u_xlat16_8.xyz = vec3(u_xlat16_36) * u_xlat16_8.xyz;
    u_xlat1.xyz = u_xlat16_3.xyz + _MainLightPosition.xyz;
    u_xlat33 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat33 = max(u_xlat33, 1.17549435e-38);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat1.xyz = vec3(u_xlat33) * u_xlat1.xyz;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat1.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat11.x = dot(_MainLightPosition.xyz, u_xlat1.xyz);
    u_xlat11.x = clamp(u_xlat11.x, 0.0, 1.0);
#else
    u_xlat16_6.xyz = vec3(u_xlat16_18) + (-u_xlat16_5.xyz);
    u_xlat16_2.xzw = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xy = u_xlat16_1.xx * u_xlat16_1.xx + vec2(-1.0, 1.0);
    u_xlat16_29 = float(1.0) / u_xlat16_6.y;
    u_xlat7.xyz = u_xlat16_2.xzw * vec3(u_xlat16_29);
    u_xlat16_9.xyz = u_xlat16_9.xyz * u_xlat7.xyz;
    u_xlat16_2.xyz = vec3(u_xlat16_10) * u_xlat16_3.xyz;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_2.xyz = u_xlat16_3.www * u_xlat16_2.xyz;
#endif
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_2.xyz + u_xlat16_9.xyz;
    u_xlat24 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat24 = max(u_xlat24, 1.17549435e-38);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat4.xyz = vec3(u_xlat24) * u_xlat4.xyz;
    u_xlat24 = dot(_MainLightPosition.xyz, u_xlat4.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.x = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat16_26 = dot(u_xlat0.xyz, _MainLightPosition.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat16_26 = u_xlat16_26 * unity_LightData.z;
    u_xlat16_14.xyz = vec3(u_xlat16_26) * _MainLightColor.xyz;
    u_xlat0.x = u_xlat4.x * u_xlat4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_6.x + 1.00001001;
#endif
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
#if defined(_LIGHT_COOKIES)
    u_xlat0.x = u_xlat0.x * u_xlat16_10.x + 1.00001001;
    u_xlat16_3.x = u_xlat11.x * u_xlat11.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat11.x = max(u_xlat16_3.x, 0.100000001);
    u_xlat0.x = u_xlat11.x * u_xlat0.x;
    u_xlat0.x = u_xlat16_17 * u_xlat0.x;
    u_xlat0.x = u_xlat16_6 / u_xlat0.x;
    u_xlat16_3.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
    u_xlat16_3.x = min(u_xlat16_3.x, 1000.0);
    u_xlat16_3.xyz = u_xlat16_5.xyz * u_xlat16_3.xxx + u_xlat16_15.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_2, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb1 = _Surface==1.0;
    SV_Target0.w = (u_xlatb1) ? u_xlat16_0.w : 1.0;
#else
    u_xlat16_26 = u_xlat24 * u_xlat24;
    u_xlat8 = max(u_xlat16_26, 0.100000001);
    u_xlat0.x = u_xlat8 * u_xlat0.x;
    u_xlat16_26 = u_xlat16_1.x * 4.0 + 2.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_26;
    u_xlat0.x = u_xlat16_1.x / u_xlat0.x;
    u_xlat16_1.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.x = min(u_xlat16_1.x, 1000.0);
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_1.xxx + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat16_14.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_3, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb4 = _Surface==1.0;
    SV_Target0.w = (u_xlatb4) ? u_xlat16_0.w : 1.0;
#endif
#else
#if defined(_LIGHT_COOKIES)
    u_xlat16_36 = (-_Smoothness) + 1.0;
    u_xlat16_38 = u_xlat16_36 * u_xlat16_36;
    u_xlat16_38 = max(u_xlat16_38, 0.0078125);
    u_xlat16_6 = u_xlat16_38 * u_xlat16_38;
    u_xlat16_4 = u_xlat16_4 + 1.0;
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_17 = u_xlat16_38 * 4.0 + 2.0;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_15.xyz = u_xlat16_1.www * u_xlat16_15.xyz;
#endif
    u_xlatb0 = _MainLightCookieTextureFormat!=-1.0;
    if(u_xlatb0){
        u_xlat0.xy = vs_TEXCOORD1.yy * hlslcc_mtx4x4_MainLightWorldToLight[1].xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[0].xy * vs_TEXCOORD1.xx + u_xlat0.xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[2].xy * vs_TEXCOORD1.zz + u_xlat0.xy;
        u_xlat0.xy = u_xlat0.xy + hlslcc_mtx4x4_MainLightWorldToLight[3].xy;
        u_xlat0.xy = u_xlat0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
        u_xlat16_0 = texture(_MainLightCookieTexture, u_xlat0.xy, _GlobalMipBias.x);
        u_xlatb7.xy = equal(vec4(vec4(_MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat)), vec4(0.0, 1.0, 0.0, 0.0)).xy;
        u_xlat16_28 = (u_xlatb7.y) ? u_xlat16_0.w : u_xlat16_0.x;
        u_xlat16_8.xyz = (u_xlatb7.x) ? u_xlat16_0.xyz : vec3(u_xlat16_28);
    } else {
        u_xlat16_8.x = float(1.0);
        u_xlat16_8.y = float(1.0);
        u_xlat16_8.z = float(1.0);
    }
    u_xlat16_8.xyz = u_xlat16_8.xyz * _MainLightColor.xyz;
    u_xlat16_28 = dot((-u_xlat16_3.xyz), u_xlat2.xyz);
    u_xlat16_28 = u_xlat16_28 + u_xlat16_28;
    u_xlat16_9.xyz = u_xlat2.xyz * (-vec3(u_xlat16_28)) + (-u_xlat16_3.xyz);
    u_xlat16_28 = dot(u_xlat2.xyz, u_xlat16_3.xyz);
    u_xlat16_28 = clamp(u_xlat16_28, 0.0, 1.0);
    u_xlat16_28 = (-u_xlat16_28) + 1.0;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_39 = (-u_xlat16_36) * 0.699999988 + 1.70000005;
    u_xlat16_36 = u_xlat16_36 * u_xlat16_39;
    u_xlat16_36 = u_xlat16_36 * 6.0;
    u_xlat16_0 = textureLod(unity_SpecCube0, u_xlat16_9.xyz, u_xlat16_36);
    u_xlat16_36 = u_xlat16_0.w + -1.0;
    u_xlat16_36 = unity_SpecCube0_HDR.w * u_xlat16_36 + 1.0;
    u_xlat16_36 = max(u_xlat16_36, 0.0);
    u_xlat16_36 = log2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.y;
    u_xlat16_36 = exp2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_0.xyz * vec3(u_xlat16_36);
    u_xlat16_10.xy = vec2(u_xlat16_38) * vec2(u_xlat16_38) + vec2(-1.0, 1.0);
    u_xlat16_36 = float(1.0) / u_xlat16_10.y;
    u_xlat16_21.xyz = (-u_xlat16_5.xyz) + vec3(u_xlat16_4);
    u_xlat16_21.xyz = vec3(u_xlat16_28) * u_xlat16_21.xyz + u_xlat16_5.xyz;
    u_xlat0.xyz = vec3(u_xlat16_36) * u_xlat16_21.xyz;
    u_xlat16_9.xyz = u_xlat0.xyz * u_xlat16_9.xyz;
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_15.xyz + u_xlat16_9.xyz;
    u_xlat16_36 = dot(u_xlat2.xyz, _MainLightPosition.xyz);
    u_xlat16_36 = clamp(u_xlat16_36, 0.0, 1.0);
    u_xlat16_36 = u_xlat16_36 * unity_LightData.z;
    u_xlat16_8.xyz = vec3(u_xlat16_36) * u_xlat16_8.xyz;
    u_xlat0.xyz = u_xlat16_3.xyz + _MainLightPosition.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = max(u_xlat33, 1.17549435e-38);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat0.x = dot(_MainLightPosition.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat11 = u_xlat33 * u_xlat33;
    u_xlat11 = u_xlat11 * u_xlat16_10.x + 1.00001001;
    u_xlat16_3.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat11 * u_xlat11;
    u_xlat11 = max(u_xlat16_3.x, 0.100000001);
    u_xlat0.x = u_xlat11 * u_xlat0.x;
    u_xlat0.x = u_xlat16_17 * u_xlat0.x;
    u_xlat0.x = u_xlat16_6 / u_xlat0.x;
    u_xlat16_3.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
    u_xlat16_3.x = min(u_xlat16_3.x, 1000.0);
    u_xlat16_3.xyz = u_xlat16_5.xyz * u_xlat16_3.xxx + u_xlat16_15.xyz;
    u_xlat16_1.xyz = u_xlat16_3.xyz * u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_1, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb2 = _Surface==1.0;
    SV_Target0.w = (u_xlatb2) ? u_xlat16_0.w : 1.0;
#else
    u_xlat16_6.xyz = vec3(u_xlat16_18) + (-u_xlat16_5.xyz);
    u_xlat16_2.xzw = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xy = u_xlat16_0.xx * u_xlat16_0.xx + vec2(-1.0, 1.0);
    u_xlat16_29 = float(1.0) / u_xlat16_6.y;
    u_xlat7.xyz = u_xlat16_2.xzw * vec3(u_xlat16_29);
    u_xlat16_8.xyz = u_xlat16_8.xyz * u_xlat7.xyz;
    u_xlat16_2.xyz = vec3(u_xlat16_10) * u_xlat16_3.xyz;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_2.xyz = u_xlat16_3.www * u_xlat16_2.xyz;
#endif
    u_xlat16_8.xyz = vs_TEXCOORD8.xyz * u_xlat16_2.xyz + u_xlat16_8.xyz;
    u_xlat25 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat25 = max(u_xlat25, 1.17549435e-38);
    u_xlat25 = inversesqrt(u_xlat25);
    u_xlat4.xyz = vec3(u_xlat25) * u_xlat4.xyz;
    u_xlat25 = dot(_MainLightPosition.xyz, u_xlat4.xyz);
    u_xlat25 = clamp(u_xlat25, 0.0, 1.0);
    u_xlat4.x = dot(u_xlat1.xyz, u_xlat4.xyz);
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat16_26 = dot(u_xlat1.xyz, _MainLightPosition.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat16_26 = u_xlat16_26 * unity_LightData.z;
    u_xlat16_14.xyz = vec3(u_xlat16_26) * _MainLightColor.xyz;
    u_xlat1.x = u_xlat4.x * u_xlat4.x;
    u_xlat1.x = u_xlat1.x * u_xlat16_6.x + 1.00001001;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat16_26 = u_xlat25 * u_xlat25;
    u_xlat9 = max(u_xlat16_26, 0.100000001);
    u_xlat1.x = u_xlat9 * u_xlat1.x;
    u_xlat16_26 = u_xlat16_0.x * 4.0 + 2.0;
    u_xlat16_0.x = u_xlat16_0.x * u_xlat16_0.x;
    u_xlat1.x = u_xlat1.x * u_xlat16_26;
    u_xlat1.x = u_xlat16_0.x / u_xlat1.x;
    u_xlat16_0.x = u_xlat1.x + -6.10351562e-05;
    u_xlat16_0.x = max(u_xlat16_0.x, 0.0);
    u_xlat16_0.x = min(u_xlat16_0.x, 1000.0);
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_0.xxx + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat16_14.xyz + u_xlat16_8.xyz;
    u_xlat16_0 = min(u_xlat16_3, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb1 = _Surface==1.0;
    SV_Target0.w = (u_xlatb1) ? u_xlat16_0.w : 1.0;
#endif
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
#if defined(_LIGHT_COOKIES)
    u_xlat16_36 = (-_Smoothness) + 1.0;
    u_xlat16_38 = u_xlat16_36 * u_xlat16_36;
    u_xlat16_38 = max(u_xlat16_38, 0.0078125);
    u_xlat16_6 = u_xlat16_38 * u_xlat16_38;
    u_xlat16_4 = u_xlat16_4 + 1.0;
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_17 = u_xlat16_38 * 4.0 + 2.0;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_15.xyz = u_xlat16_1.www * u_xlat16_15.xyz;
#endif
    u_xlatb0 = _MainLightCookieTextureFormat!=-1.0;
    if(u_xlatb0){
        u_xlat0.xy = vs_TEXCOORD1.yy * hlslcc_mtx4x4_MainLightWorldToLight[1].xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[0].xy * vs_TEXCOORD1.xx + u_xlat0.xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[2].xy * vs_TEXCOORD1.zz + u_xlat0.xy;
        u_xlat0.xy = u_xlat0.xy + hlslcc_mtx4x4_MainLightWorldToLight[3].xy;
        u_xlat0.xy = u_xlat0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
        u_xlat16_0 = texture(_MainLightCookieTexture, u_xlat0.xy, _GlobalMipBias.x);
        u_xlatb7.xy = equal(vec4(vec4(_MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat)), vec4(0.0, 1.0, 0.0, 0.0)).xy;
        u_xlat16_28 = (u_xlatb7.y) ? u_xlat16_0.w : u_xlat16_0.x;
        u_xlat16_8.xyz = (u_xlatb7.x) ? u_xlat16_0.xyz : vec3(u_xlat16_28);
    } else {
        u_xlat16_8.x = float(1.0);
        u_xlat16_8.y = float(1.0);
        u_xlat16_8.z = float(1.0);
    }
    u_xlat16_8.xyz = u_xlat16_8.xyz * _MainLightColor.xyz;
    u_xlat16_28 = dot((-u_xlat16_3.xyz), u_xlat2.xyz);
    u_xlat16_28 = u_xlat16_28 + u_xlat16_28;
    u_xlat16_9.xyz = u_xlat2.xyz * (-vec3(u_xlat16_28)) + (-u_xlat16_3.xyz);
    u_xlat16_28 = dot(u_xlat2.xyz, u_xlat16_3.xyz);
    u_xlat16_28 = clamp(u_xlat16_28, 0.0, 1.0);
    u_xlat16_28 = (-u_xlat16_28) + 1.0;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_39 = (-u_xlat16_36) * 0.699999988 + 1.70000005;
    u_xlat16_36 = u_xlat16_36 * u_xlat16_39;
    u_xlat16_36 = u_xlat16_36 * 6.0;
    u_xlat16_0 = textureLod(unity_SpecCube0, u_xlat16_9.xyz, u_xlat16_36);
    u_xlat16_36 = u_xlat16_0.w + -1.0;
    u_xlat16_36 = unity_SpecCube0_HDR.w * u_xlat16_36 + 1.0;
    u_xlat16_36 = max(u_xlat16_36, 0.0);
    u_xlat16_36 = log2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.y;
    u_xlat16_36 = exp2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_0.xyz * vec3(u_xlat16_36);
    u_xlat16_10.xy = vec2(u_xlat16_38) * vec2(u_xlat16_38) + vec2(-1.0, 1.0);
    u_xlat16_36 = float(1.0) / u_xlat16_10.y;
    u_xlat16_21.xyz = (-u_xlat16_5.xyz) + vec3(u_xlat16_4);
    u_xlat16_21.xyz = vec3(u_xlat16_28) * u_xlat16_21.xyz + u_xlat16_5.xyz;
    u_xlat0.xyz = vec3(u_xlat16_36) * u_xlat16_21.xyz;
    u_xlat16_9.xyz = u_xlat0.xyz * u_xlat16_9.xyz;
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_15.xyz + u_xlat16_9.xyz;
    u_xlat16_36 = dot(u_xlat2.xyz, _MainLightPosition.xyz);
    u_xlat16_36 = clamp(u_xlat16_36, 0.0, 1.0);
    u_xlat16_36 = u_xlat16_36 * unity_LightData.z;
    u_xlat16_8.xyz = vec3(u_xlat16_36) * u_xlat16_8.xyz;
    u_xlat0.xyz = u_xlat16_3.xyz + _MainLightPosition.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = max(u_xlat33, 1.17549435e-38);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat0.x = dot(_MainLightPosition.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat11 = u_xlat33 * u_xlat33;
    u_xlat11 = u_xlat11 * u_xlat16_10.x + 1.00001001;
    u_xlat16_3.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat11 * u_xlat11;
    u_xlat11 = max(u_xlat16_3.x, 0.100000001);
    u_xlat0.x = u_xlat11 * u_xlat0.x;
    u_xlat0.x = u_xlat16_17 * u_xlat0.x;
    u_xlat0.x = u_xlat16_6 / u_xlat0.x;
    u_xlat16_3.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
    u_xlat16_3.x = min(u_xlat16_3.x, 1000.0);
    u_xlat16_3.xyz = u_xlat16_5.xyz * u_xlat16_3.xxx + u_xlat16_15.xyz;
    u_xlat16_1.xyz = u_xlat16_3.xyz * u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_1, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb2 = _Surface==1.0;
    SV_Target0.w = (u_xlatb2) ? u_xlat16_0.w : 1.0;
#else
    u_xlat16_6.xyz = vec3(u_xlat16_18) + (-u_xlat16_5.xyz);
    u_xlat16_2.xzw = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xy = u_xlat16_1.xx * u_xlat16_1.xx + vec2(-1.0, 1.0);
    u_xlat16_29 = float(1.0) / u_xlat16_6.y;
    u_xlat7.xyz = u_xlat16_2.xzw * vec3(u_xlat16_29);
    u_xlat16_9.xyz = u_xlat16_9.xyz * u_xlat7.xyz;
    u_xlat16_2.xyz = vec3(u_xlat16_10) * u_xlat16_3.xyz;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_2.xyz = u_xlat16_3.www * u_xlat16_2.xyz;
#endif
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_2.xyz + u_xlat16_9.xyz;
    u_xlat24 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat24 = max(u_xlat24, 1.17549435e-38);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat4.xyz = vec3(u_xlat24) * u_xlat4.xyz;
    u_xlat24 = dot(_MainLightPosition.xyz, u_xlat4.xyz);
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat4.x = dot(u_xlat0.xyz, u_xlat4.xyz);
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat16_26 = dot(u_xlat0.xyz, _MainLightPosition.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat16_26 = u_xlat16_26 * unity_LightData.z;
    u_xlat16_14.xyz = vec3(u_xlat16_26) * _MainLightColor.xyz;
    u_xlat0.x = u_xlat4.x * u_xlat4.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_6.x + 1.00001001;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat16_26 = u_xlat24 * u_xlat24;
    u_xlat8 = max(u_xlat16_26, 0.100000001);
    u_xlat0.x = u_xlat8 * u_xlat0.x;
    u_xlat16_26 = u_xlat16_1.x * 4.0 + 2.0;
    u_xlat16_1.x = u_xlat16_1.x * u_xlat16_1.x;
    u_xlat0.x = u_xlat0.x * u_xlat16_26;
    u_xlat0.x = u_xlat16_1.x / u_xlat0.x;
    u_xlat16_1.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_1.x = max(u_xlat16_1.x, 0.0);
    u_xlat16_1.x = min(u_xlat16_1.x, 1000.0);
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_1.xxx + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat16_14.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_3, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb4 = _Surface==1.0;
    SV_Target0.w = (u_xlatb4) ? u_xlat16_0.w : 1.0;
#endif
#else
#if defined(_LIGHT_COOKIES)
    u_xlat16_36 = (-_Smoothness) + 1.0;
    u_xlat16_38 = u_xlat16_36 * u_xlat16_36;
    u_xlat16_38 = max(u_xlat16_38, 0.0078125);
    u_xlat16_6 = u_xlat16_38 * u_xlat16_38;
    u_xlat16_4 = u_xlat16_4 + 1.0;
    u_xlat16_4 = clamp(u_xlat16_4, 0.0, 1.0);
    u_xlat16_17 = u_xlat16_38 * 4.0 + 2.0;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_15.xyz = u_xlat16_1.www * u_xlat16_15.xyz;
#endif
    u_xlatb0 = _MainLightCookieTextureFormat!=-1.0;
    if(u_xlatb0){
        u_xlat0.xy = vs_TEXCOORD1.yy * hlslcc_mtx4x4_MainLightWorldToLight[1].xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[0].xy * vs_TEXCOORD1.xx + u_xlat0.xy;
        u_xlat0.xy = hlslcc_mtx4x4_MainLightWorldToLight[2].xy * vs_TEXCOORD1.zz + u_xlat0.xy;
        u_xlat0.xy = u_xlat0.xy + hlslcc_mtx4x4_MainLightWorldToLight[3].xy;
        u_xlat0.xy = u_xlat0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
        u_xlat16_0 = texture(_MainLightCookieTexture, u_xlat0.xy, _GlobalMipBias.x);
        u_xlatb7.xy = equal(vec4(vec4(_MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat, _MainLightCookieTextureFormat)), vec4(0.0, 1.0, 0.0, 0.0)).xy;
        u_xlat16_28 = (u_xlatb7.y) ? u_xlat16_0.w : u_xlat16_0.x;
        u_xlat16_8.xyz = (u_xlatb7.x) ? u_xlat16_0.xyz : vec3(u_xlat16_28);
    } else {
        u_xlat16_8.x = float(1.0);
        u_xlat16_8.y = float(1.0);
        u_xlat16_8.z = float(1.0);
    }
    u_xlat16_8.xyz = u_xlat16_8.xyz * _MainLightColor.xyz;
    u_xlat16_28 = dot((-u_xlat16_3.xyz), u_xlat2.xyz);
    u_xlat16_28 = u_xlat16_28 + u_xlat16_28;
    u_xlat16_9.xyz = u_xlat2.xyz * (-vec3(u_xlat16_28)) + (-u_xlat16_3.xyz);
    u_xlat16_28 = dot(u_xlat2.xyz, u_xlat16_3.xyz);
    u_xlat16_28 = clamp(u_xlat16_28, 0.0, 1.0);
    u_xlat16_28 = (-u_xlat16_28) + 1.0;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_28 = u_xlat16_28 * u_xlat16_28;
    u_xlat16_39 = (-u_xlat16_36) * 0.699999988 + 1.70000005;
    u_xlat16_36 = u_xlat16_36 * u_xlat16_39;
    u_xlat16_36 = u_xlat16_36 * 6.0;
    u_xlat16_0 = textureLod(unity_SpecCube0, u_xlat16_9.xyz, u_xlat16_36);
    u_xlat16_36 = u_xlat16_0.w + -1.0;
    u_xlat16_36 = unity_SpecCube0_HDR.w * u_xlat16_36 + 1.0;
    u_xlat16_36 = max(u_xlat16_36, 0.0);
    u_xlat16_36 = log2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.y;
    u_xlat16_36 = exp2(u_xlat16_36);
    u_xlat16_36 = u_xlat16_36 * unity_SpecCube0_HDR.x;
    u_xlat16_9.xyz = u_xlat16_0.xyz * vec3(u_xlat16_36);
    u_xlat16_10.xy = vec2(u_xlat16_38) * vec2(u_xlat16_38) + vec2(-1.0, 1.0);
    u_xlat16_36 = float(1.0) / u_xlat16_10.y;
    u_xlat16_21.xyz = (-u_xlat16_5.xyz) + vec3(u_xlat16_4);
    u_xlat16_21.xyz = vec3(u_xlat16_28) * u_xlat16_21.xyz + u_xlat16_5.xyz;
    u_xlat0.xyz = vec3(u_xlat16_36) * u_xlat16_21.xyz;
    u_xlat16_9.xyz = u_xlat0.xyz * u_xlat16_9.xyz;
    u_xlat16_9.xyz = vs_TEXCOORD8.xyz * u_xlat16_15.xyz + u_xlat16_9.xyz;
    u_xlat16_36 = dot(u_xlat2.xyz, _MainLightPosition.xyz);
    u_xlat16_36 = clamp(u_xlat16_36, 0.0, 1.0);
    u_xlat16_36 = u_xlat16_36 * unity_LightData.z;
    u_xlat16_8.xyz = vec3(u_xlat16_36) * u_xlat16_8.xyz;
    u_xlat0.xyz = u_xlat16_3.xyz + _MainLightPosition.xyz;
    u_xlat33 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat33 = max(u_xlat33, 1.17549435e-38);
    u_xlat33 = inversesqrt(u_xlat33);
    u_xlat0.xyz = vec3(u_xlat33) * u_xlat0.xyz;
    u_xlat33 = dot(u_xlat2.xyz, u_xlat0.xyz);
    u_xlat33 = clamp(u_xlat33, 0.0, 1.0);
    u_xlat0.x = dot(_MainLightPosition.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat11 = u_xlat33 * u_xlat33;
    u_xlat11 = u_xlat11 * u_xlat16_10.x + 1.00001001;
    u_xlat16_3.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat11 * u_xlat11;
    u_xlat11 = max(u_xlat16_3.x, 0.100000001);
    u_xlat0.x = u_xlat11 * u_xlat0.x;
    u_xlat0.x = u_xlat16_17 * u_xlat0.x;
    u_xlat0.x = u_xlat16_6 / u_xlat0.x;
    u_xlat16_3.x = u_xlat0.x + -6.10351562e-05;
    u_xlat16_3.x = max(u_xlat16_3.x, 0.0);
    u_xlat16_3.x = min(u_xlat16_3.x, 1000.0);
    u_xlat16_3.xyz = u_xlat16_5.xyz * u_xlat16_3.xxx + u_xlat16_15.xyz;
    u_xlat16_1.xyz = u_xlat16_3.xyz * u_xlat16_8.xyz + u_xlat16_9.xyz;
    u_xlat16_0 = min(u_xlat16_1, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb2 = _Surface==1.0;
    SV_Target0.w = (u_xlatb2) ? u_xlat16_0.w : 1.0;
#else
    u_xlat16_6.xyz = vec3(u_xlat16_18) + (-u_xlat16_5.xyz);
    u_xlat16_2.xzw = u_xlat16_2.xxx * u_xlat16_6.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xy = u_xlat16_0.xx * u_xlat16_0.xx + vec2(-1.0, 1.0);
    u_xlat16_29 = float(1.0) / u_xlat16_6.y;
    u_xlat7.xyz = u_xlat16_2.xzw * vec3(u_xlat16_29);
    u_xlat16_8.xyz = u_xlat16_8.xyz * u_xlat7.xyz;
    u_xlat16_2.xyz = vec3(u_xlat16_10) * u_xlat16_3.xyz;
#if defined(_ALPHAPREMULTIPLY_ON)
    u_xlat16_2.xyz = u_xlat16_3.www * u_xlat16_2.xyz;
#endif
    u_xlat16_8.xyz = vs_TEXCOORD8.xyz * u_xlat16_2.xyz + u_xlat16_8.xyz;
    u_xlat25 = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat25 = max(u_xlat25, 1.17549435e-38);
    u_xlat25 = inversesqrt(u_xlat25);
    u_xlat4.xyz = vec3(u_xlat25) * u_xlat4.xyz;
    u_xlat25 = dot(_MainLightPosition.xyz, u_xlat4.xyz);
    u_xlat25 = clamp(u_xlat25, 0.0, 1.0);
    u_xlat4.x = dot(u_xlat1.xyz, u_xlat4.xyz);
    u_xlat4.x = clamp(u_xlat4.x, 0.0, 1.0);
    u_xlat16_26 = dot(u_xlat1.xyz, _MainLightPosition.xyz);
    u_xlat16_26 = clamp(u_xlat16_26, 0.0, 1.0);
    u_xlat16_26 = u_xlat16_26 * unity_LightData.z;
    u_xlat16_14.xyz = vec3(u_xlat16_26) * _MainLightColor.xyz;
    u_xlat1.x = u_xlat4.x * u_xlat4.x;
    u_xlat1.x = u_xlat1.x * u_xlat16_6.x + 1.00001001;
    u_xlat1.x = u_xlat1.x * u_xlat1.x;
    u_xlat16_26 = u_xlat25 * u_xlat25;
    u_xlat9 = max(u_xlat16_26, 0.100000001);
    u_xlat1.x = u_xlat9 * u_xlat1.x;
    u_xlat16_26 = u_xlat16_0.x * 4.0 + 2.0;
    u_xlat16_0.x = u_xlat16_0.x * u_xlat16_0.x;
    u_xlat1.x = u_xlat1.x * u_xlat16_26;
    u_xlat1.x = u_xlat16_0.x / u_xlat1.x;
    u_xlat16_0.x = u_xlat1.x + -6.10351562e-05;
    u_xlat16_0.x = max(u_xlat16_0.x, 0.0);
    u_xlat16_0.x = min(u_xlat16_0.x, 1000.0);
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_0.xxx + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat16_14.xyz + u_xlat16_8.xyz;
    u_xlat16_0 = min(u_xlat16_3, vec4(65504.0, 65504.0, 65504.0, 65504.0));
    u_xlatb1 = _Surface==1.0;
    SV_Target0.w = (u_xlatb1) ? u_xlat16_0.w : 1.0;
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat16_0.xyz;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "DepthOnly"
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="DepthOnly" "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "UniversalMaterialType"="Lit" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask R
Cull [_Cull]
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
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ LOD_FADE_CROSSFADE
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
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
#if defined(LOD_FADE_CROSSFADE)
	vec2 unity_LODFadeArray;
#endif
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#else
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
#if defined(LOD_FADE_CROSSFADE)
	UNITY_UNIFORM vec4                unity_LODFade;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightData;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHC;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#endif
vec4 u_xlat0;
#if defined(INSTANCING_ON)
int u_xlati0;
#endif
vec4 u_xlat1;
void main()
{
#if defined(INSTANCING_ON)
    u_xlati0 = gl_InstanceID + unity_BaseInstanceID;
#if defined(LOD_FADE_CROSSFADE)
    u_xlati0 = u_xlati0 * 9;
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + unity_Builtins0Array[u_xlati0 / 9].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
#else
    u_xlati0 = int(u_xlati0 << (3 & int(0x1F)));
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + unity_Builtins0Array[u_xlati0 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
#endif
#else
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
#endif
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#if defined(INSTANCING_ON)
    vs_SV_InstanceID0 = uint(0u);
#endif
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
#endif
precision highp float;
precision highp int;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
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
uniform 	vec2 _GlobalMipBias;
uniform 	float _DitheringTextureInvSize;
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
	vec2 unity_LODFadeArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _DitheringTexture;
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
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
uniform 	vec2 _GlobalMipBias;
uniform 	float _DitheringTextureInvSize;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4                unity_LODFade;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightData;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_LightIndices[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_ProbesOcclusion;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube0_HDR;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SpecCube1_HDR;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube0_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMax;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_BoxMin;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_SpecCube1_ProbePosition;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LightmapST;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DynamicLightmapST;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHAb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBr;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBg;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHBb;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_SHC;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Min;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RendererBounds_Max;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousM[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixPreviousMI[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_MotionVectorsParams;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _DitheringTexture;
#endif
#endif
layout(location = 0) out mediump float SV_TARGET0;
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
vec2 u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
bool u_xlatb1;
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
vec2 u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
bool u_xlatb1;
#endif
#endif
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
#if defined(INSTANCING_ON)
#if defined(LOD_FADE_CROSSFADE)
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(_DitheringTextureInvSize);
    u_xlat16_0 = texture(_DitheringTexture, u_xlat0.xy, _GlobalMipBias.x).w;
    u_xlatb1 = unity_Builtins0Array[0].unity_LODFadeArray.x>=0.0;
    u_xlat0.x = (u_xlatb1) ? abs(u_xlat16_0) : -abs(u_xlat16_0);
    u_xlat0.x = (-u_xlat0.x) + unity_Builtins0Array[0].unity_LODFadeArray.x;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
#endif
#else
#if defined(LOD_FADE_CROSSFADE)
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(_DitheringTextureInvSize);
    u_xlat16_0 = texture(_DitheringTexture, u_xlat0.xy, _GlobalMipBias.x).w;
    u_xlatb1 = unity_LODFade.x>=0.0;
    u_xlat0.x = (u_xlatb1) ? abs(u_xlat16_0) : -abs(u_xlat16_0);
    u_xlat0.x = (-u_xlat0.x) + unity_LODFade.x;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
#endif
#endif
    SV_TARGET0 = hlslcc_FragCoord.z;
    return;
}
#endif
ENDGLSL
}
}
Fallback "Hidden/Universal Render Pipeline/FallbackError"
}
