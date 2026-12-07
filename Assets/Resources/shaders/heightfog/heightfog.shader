// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sekai/Live/HeightFog"
{
Properties {
[HideInInspector] _FogIntensity ("Fog Intensity", Float) = 0
[HideInInspector] _FogLayersMode ("Fog Layers Mode", Float) = 0
[HideInInspector] _FogAxisOption ("Fog Axis Option", Vector) = (0,0,0,1)
[HideInInspector] _DistanceColorStart ("Distance Color Start", Color) = (0,0,0,0)
[HideInInspector] _DistanceColorEnd ("Distance Color End", Color) = (0,0,0,0)
[HideInInspector] _DistanceColorDuo ("Distance Color Duo", Float) = 0
[HideInInspector] _DistanceStart ("Distance Start", Float) = 0
[HideInInspector] _DistanceEnd ("Distance End", Float) = 0
[HideInInspector] _DirectionalDir ("Directional Dir", Vector) = (0,0,0,1)
[HideInInspector] _DirectionalIntensity ("Directional Intensity", Float) = 0
[HideInInspector] _HeightParams ("Height Params", Vector) = (0,0,0,0)
[HideInInspector] _NoiseParams ("Noise Params", Vector) = (0,0,0,0)
[HideInInspector] _NoiseDistanceEnd ("Noise Distance End", Float) = 0
[HideInInspector] _NoiseSpeed ("Noise Speed", Vector) = (0,0,0,1)
[HideInInspector] _CurrentTime ("Current Time", Float) = 0
}
SubShader {
Tags {  }
LOD 0
Pass {
Name "Height Fog"
Tags { "QUEUE"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Front
ZTest Always
ZWrite Off
ZClip False
AlphaToMask Off
Offset 0, 0
Stencil {
Ref 0
ReadMask 255
WriteMask 255
}
GLSLPROGRAM
#pragma multi_compile _ _USE_NOISE3D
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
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
in highp vec4 in_POSITION0;
out highp vec3 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD2;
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
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD0.xyz = u_xlat0.xyz;
    gl_Position = u_xlat1;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD1.zw = u_xlat1.zw;
    vs_TEXCOORD1.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD2 = in_POSITION0;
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
uniform 	vec2 _GlobalMipBias;
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ZBufferParams;
uniform 	mediump vec4 _SekaiShadowColor;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM float                _FogIntensity;
	UNITY_UNIFORM int                _FogLayersMode;
	UNITY_UNIFORM mediump vec3                _FogAxisOption;
	UNITY_UNIFORM mediump vec4                _DistanceColorStart;
	UNITY_UNIFORM mediump vec4                _DistanceColorEnd;
	UNITY_UNIFORM float                _DistanceColorDuo;
	UNITY_UNIFORM float                _DistanceStart;
	UNITY_UNIFORM float                _DistanceEnd;
	UNITY_UNIFORM mediump vec3                _DirectionalDir;
	UNITY_UNIFORM mediump float                _DirectionalIntensity;
	UNITY_UNIFORM vec4                _HeightParams;
#if defined(_USE_NOISE3D)
	UNITY_UNIFORM vec4                _NoiseParams;
	UNITY_UNIFORM mediump float                _NoiseDistanceEnd;
	UNITY_UNIFORM mediump vec3                _NoiseSpeed;
	UNITY_UNIFORM float                _CurrentTime;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_NoiseParams;
	UNITY_UNIFORM mediump float Xhlslcc_UnusedX_NoiseDistanceEnd;
	UNITY_UNIFORM mediump vec3 Xhlslcc_UnusedX_NoiseSpeed;
	UNITY_UNIFORM float Xhlslcc_UnusedX_CurrentTime;
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform highp sampler2D _CameraDepthTexture;
in highp vec3 vs_TEXCOORD0;
in highp vec4 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
layout(location = 2) out mediump vec4 SV_Target2;
#if defined(_USE_NOISE3D)
vec4 u_xlat0;
#else
vec3 u_xlat0;
#endif
vec4 u_xlat1;
vec3 u_xlat2;
#if defined(_USE_NOISE3D)
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec4 u_xlat6;
float u_xlat7;
float u_xlat8;
vec2 u_xlat14;
float u_xlat21;
#else
vec3 u_xlat3;
float u_xlat4;
float u_xlat6;
float u_xlat9;
#endif
void main()
{
#if defined(_USE_NOISE3D)
    u_xlat0.x = _CurrentTime + _CurrentTime;
    u_xlat0.xyz = u_xlat0.xxx * (-vec3(_NoiseSpeed.z, _NoiseSpeed.x, _NoiseSpeed.y));
    u_xlat1.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    u_xlat21 = texture(_CameraDepthTexture, u_xlat1.xy, _GlobalMipBias.x).x;
    u_xlat21 = _ZBufferParams.z * u_xlat21 + _ZBufferParams.w;
    u_xlat21 = float(1.0) / u_xlat21;
    u_xlat1.xyz = (-vs_TEXCOORD0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat1.xyz = u_xlat1.xyz / vs_TEXCOORD1.www;
    u_xlat2.xyz = (-vec3(u_xlat21)) * u_xlat1.zxy + _WorldSpaceCameraPos.zxy;
    u_xlat1.xyz = vec3(u_xlat21) * u_xlat1.xyz;
    u_xlat0.xyz = u_xlat2.xyz * _NoiseParams.www + u_xlat0.xyz;
    u_xlat3.xyz = floor(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz + (-u_xlat3.xyz);
    u_xlat4 = u_xlat3.yyzz + vec4(0.0, 1.0, 0.0, 1.0);
    u_xlat5 = u_xlat4.xyxy * vec4(34.0, 34.0, 34.0, 34.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat4.xyxy * u_xlat5;
    u_xlat6 = u_xlat5.zwzw * vec4(0.00346020772, 0.00346020772, 0.00346020772, 0.00346020772);
    u_xlat6 = floor(u_xlat6);
    u_xlat5 = (-u_xlat6) * vec4(289.0, 289.0, 289.0, 289.0) + u_xlat5;
    u_xlat4 = u_xlat4.zzww + u_xlat5;
    u_xlat5 = u_xlat4 * vec4(34.0, 34.0, 34.0, 34.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = u_xlat4 * u_xlat5;
    u_xlat5 = u_xlat4 * vec4(0.00346020772, 0.00346020772, 0.00346020772, 0.00346020772);
    u_xlat5 = floor(u_xlat5);
    u_xlat4 = (-u_xlat5) * vec4(289.0, 289.0, 289.0, 289.0) + u_xlat4;
    u_xlat3 = u_xlat3.xxxx + u_xlat4;
    u_xlat4 = u_xlat3 * vec4(34.0, 34.0, 34.0, 34.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat4 = u_xlat3 * u_xlat4;
    u_xlat3 = u_xlat3 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat4 * vec4(0.00346020772, 0.00346020772, 0.00346020772, 0.00346020772);
    u_xlat5 = floor(u_xlat5);
    u_xlat4 = (-u_xlat5) * vec4(289.0, 289.0, 289.0, 289.0) + u_xlat4;
    u_xlat4 = u_xlat4 * vec4(0.024390243, 0.024390243, 0.024390243, 0.024390243);
    u_xlat4 = fract(u_xlat4);
    u_xlat5.xyz = u_xlat0.xyz * u_xlat0.xyz;
    u_xlat0.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(3.0, 3.0, 3.0);
    u_xlat6.xyz = (-u_xlat5.xyz) * u_xlat0.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat5.xyz;
    u_xlat4 = u_xlat4 * u_xlat6.xxxx;
    u_xlat5 = u_xlat3 * vec4(34.0, 34.0, 34.0, 34.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat3 = u_xlat3 * u_xlat5;
    u_xlat5 = u_xlat3 * vec4(0.00346020772, 0.00346020772, 0.00346020772, 0.00346020772);
    u_xlat5 = floor(u_xlat5);
    u_xlat3 = (-u_xlat5) * vec4(289.0, 289.0, 289.0, 289.0) + u_xlat3;
    u_xlat3 = u_xlat3 * vec4(0.024390243, 0.024390243, 0.024390243, 0.024390243);
    u_xlat3 = fract(u_xlat3);
    u_xlat3 = u_xlat3 * u_xlat0.xxxx + u_xlat4;
    u_xlat0.xw = u_xlat6.yy * u_xlat3.xz;
    u_xlat0.xy = u_xlat3.yw * u_xlat0.yy + u_xlat0.xw;
    u_xlat0.x = u_xlat6.z * u_xlat0.x;
    u_xlat0.x = u_xlat0.y * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = u_xlat0.x + (-_NoiseParams.y);
    u_xlat7 = (-_NoiseParams.y) + _NoiseParams.z;
    u_xlat0.x = u_xlat0.x / u_xlat7;
#else
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.ww;
    u_xlat0.x = texture(_CameraDepthTexture, u_xlat0.xy, _GlobalMipBias.x).x;
    u_xlat0.x = _ZBufferParams.z * u_xlat0.x + _ZBufferParams.w;
    u_xlat0.x = float(1.0) / u_xlat0.x;
    u_xlat3.xyz = (-vs_TEXCOORD0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3.xyz = u_xlat3.xyz / vs_TEXCOORD1.www;
    u_xlat1.xyz = (-u_xlat0.xxx) * u_xlat3.xyz + _WorldSpaceCameraPos.xyz;
    u_xlat0.xyz = u_xlat3.xyz * u_xlat0.xxx;
    u_xlat1.xy = u_xlat1.xy * _FogAxisOption.xy;
    u_xlat9 = u_xlat1.y + u_xlat1.x;
    u_xlat9 = u_xlat1.z * _FogAxisOption.z + u_xlat9;
    u_xlat1.x = dot((-u_xlat0.xyz), (-u_xlat0.xyz));
    u_xlat4 = sqrt(u_xlat1.x);
    u_xlat1.x = inversesqrt(u_xlat1.x);
    u_xlat0.xyz = (-u_xlat0.xyz) * u_xlat1.xxx;
    u_xlat0.x = dot(u_xlat0.xyz, _DirectionalDir.xyz);
    u_xlat0.x = u_xlat0.x * 0.5 + 0.5;
#endif
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
#if defined(_USE_NOISE3D)
    u_xlat0.x = u_xlat0.x + -1.0;
    u_xlat7 = dot((-u_xlat1.xyz), (-u_xlat1.xyz));
    u_xlat14.x = sqrt(u_xlat7);
    u_xlat7 = inversesqrt(u_xlat7);
    u_xlat1.xyz = vec3(u_xlat7) * (-u_xlat1.xyz);
    u_xlat7 = dot(u_xlat1.xyz, _DirectionalDir.xyz);
    u_xlat7 = u_xlat7 * 0.5 + 0.5;
    u_xlat7 = clamp(u_xlat7, 0.0, 1.0);
    u_xlat7 = u_xlat7 * _DirectionalIntensity;
    u_xlat21 = u_xlat14.x + (-_NoiseDistanceEnd);
    u_xlat1.xy = u_xlat14.xx + (-vec2(_DistanceStart, _DistanceEnd));
    u_xlat14.x = (-_NoiseDistanceEnd) + 0.00999999978;
    u_xlat14.x = u_xlat21 / u_xlat14.x;
    u_xlat14.x = clamp(u_xlat14.x, 0.0, 1.0);
    u_xlat14.x = u_xlat14.x * _NoiseParams.x;
    u_xlat0.x = u_xlat14.x * u_xlat0.x + 1.0;
    u_xlat14.xy = u_xlat2.yz * _FogAxisOption.xy;
    u_xlat14.x = u_xlat14.y + u_xlat14.x;
    u_xlat14.x = u_xlat2.x * _FogAxisOption.z + u_xlat14.x;
    u_xlat21 = u_xlat1.y / _HeightParams.w;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat21;
    u_xlat21 = u_xlat21 * _HeightParams.z + _HeightParams.y;
    u_xlat14.x = (-u_xlat21) + u_xlat14.x;
    u_xlat21 = (-u_xlat21) + _HeightParams.x;
    u_xlat14.x = u_xlat14.x / u_xlat21;
    u_xlat14.x = clamp(u_xlat14.x, 0.0, 1.0);
    u_xlat21 = (-_DistanceStart) + _DistanceEnd;
    u_xlat21 = u_xlat1.x / u_xlat21;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat1.x = u_xlat14.x + u_xlat21;
    u_xlat1.x = min(u_xlat1.x, 1.0);
    u_xlat1.x = (-u_xlat21) * u_xlat14.x + u_xlat1.x;
    u_xlat14.x = u_xlat14.x * u_xlat21;
    u_xlat8 = float(_FogLayersMode);
    u_xlat14.x = u_xlat8 * u_xlat1.x + u_xlat14.x;
    u_xlat0.x = u_xlat0.x * u_xlat14.x;
    u_xlat1.w = u_xlat0.x * _FogIntensity;
    u_xlat0.x = u_xlat21 * u_xlat21;
    u_xlat0.x = u_xlat21 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _DistanceColorDuo;
#else
    u_xlat0.x = u_xlat0.x * _DirectionalIntensity;
    u_xlat3.xy = vec2(u_xlat4) + (-vec2(_DistanceStart, _DistanceEnd));
    u_xlat6 = u_xlat3.y / _HeightParams.w;
    u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
    u_xlat6 = u_xlat6 * u_xlat6;
    u_xlat6 = u_xlat6 * _HeightParams.z + _HeightParams.y;
    u_xlat9 = (-u_xlat6) + u_xlat9;
    u_xlat6 = (-u_xlat6) + _HeightParams.x;
    u_xlat6 = u_xlat9 / u_xlat6;
    u_xlat6 = clamp(u_xlat6, 0.0, 1.0);
    u_xlat9 = (-_DistanceStart) + _DistanceEnd;
    u_xlat3.x = u_xlat3.x / u_xlat9;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat9 = u_xlat6 + u_xlat3.x;
    u_xlat9 = min(u_xlat9, 1.0);
    u_xlat9 = (-u_xlat3.x) * u_xlat6 + u_xlat9;
    u_xlat6 = u_xlat6 * u_xlat3.x;
    u_xlat1.x = float(_FogLayersMode);
    u_xlat6 = u_xlat1.x * u_xlat9 + u_xlat6;
    u_xlat1.w = u_xlat6 * _FogIntensity;
    u_xlat6 = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat6;
    u_xlat3.x = u_xlat3.x * _DistanceColorDuo;
#endif
    u_xlat2.xyz = (-_DistanceColorStart.xyz) + _DistanceColorEnd.xyz;
#if defined(_USE_NOISE3D)
    u_xlat0.xzw = u_xlat0.xxx * u_xlat2.xyz + _DistanceColorStart.xyz;
    u_xlat2.xyz = (-u_xlat0.xzw) + _SekaiShadowColor.xyz;
    u_xlat1.xyz = vec3(u_xlat7) * u_xlat2.xyz + u_xlat0.xzw;
#else
    u_xlat3.xyz = u_xlat3.xxx * u_xlat2.xyz + _DistanceColorStart.xyz;
    u_xlat2.xyz = (-u_xlat3.xyz) + _SekaiShadowColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat2.xyz + u_xlat3.xyz;
#endif
    SV_Target0 = u_xlat1;
    SV_Target1 = vec4(0.0, 0.0, 0.0, 0.0);
    SV_Target2 = vec4(0.0, 0.0, 0.0, 0.0);
    return;
}
#endif
ENDGLSL
}
}
Fallback "Hidden/Transparent-Fallback"
}
