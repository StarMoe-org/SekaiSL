// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/SekaiRP/MobAvatar"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_AnimTex ("AnimationTexture", 2D) = "white" {}
_Intensity ("Intensity", Range(0,1)) = 0.1
[KeywordEnum(None, Front, Back)] _Cull ("Culling", Float) = 2
}
SubShader {
Tags { "QUEUE"="Geometry" "RenderType"="Opaque" }
LOD 100
Pass {
Tags { "LIGHTMODE"="SekaiLowBase" "QUEUE"="Geometry" "RenderType"="Opaque" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask RGBA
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
#if !defined(INSTANCING_ON)
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#endif
uniform 	vec2 rp_FogFactor;
uniform 	mediump vec4 rp_FogColor;
uniform 	vec2 rp_HeightFogFactor;
uniform 	mediump vec4 rp_HeightFogColor;
uniform 	vec3 rp_AvatarVisibilityStagePosition;
uniform 	vec3 rp_AvatarVisibilityPlayerPosition;
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _AnimTex_TexelSize;
uniform 	vec4 _MinValue;
uniform 	vec4 _MaxValue;
uniform 	float _MobAvatarCurrentTime;
uniform 	float _FrameRate;
uniform 	int _TotalFrame;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	mediump vec4 _Color;
	float _CurrentStartFrame;
	float _CurrentFrame;
	float _CurrentStartTime;
	float _PrevStartFrame;
	float _PrevFrame;
	float _PrevStartTime;
	float _FadeTime;
	float _Speed;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	mediump vec4 _Color;
uniform 	float _CurrentStartFrame;
uniform 	float _CurrentFrame;
uniform 	float _CurrentStartTime;
uniform 	float _PrevStartFrame;
uniform 	float _PrevFrame;
uniform 	float _PrevStartTime;
uniform 	float _FadeTime;
uniform 	float _Speed;
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _AnimTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec2 vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD5;
#if defined(INSTANCING_ON)
vec3 u_xlat0;
bool u_xlatb0;
#else
vec4 u_xlat0;
int u_xlati0;
#endif
vec4 u_xlat1;
#if defined(INSTANCING_ON)
int u_xlati1;
vec4 u_xlat2;
vec3 u_xlat3;
float u_xlat4;
vec3 u_xlat5;
float u_xlat8;
#else
vec3 u_xlat2;
float u_xlat3;
float u_xlat6;
#endif
float u_xlat9;
int u_xlati9;
bool u_xlatb9;
#if defined(INSTANCING_ON)
float u_xlat12;
int u_xlati12;
float u_xlat13;
int u_xlati13;
bool u_xlatb13;
#else
float u_xlat10;
bool u_xlatb10;
#endif
void main()
{
#if !defined(INSTANCING_ON)
    u_xlati0 = int(_CurrentFrame);
    u_xlati0 = u_xlati0 + int(0xFFFFFFFFu);
    u_xlat0.x = float(u_xlati0);
    u_xlat3 = _MobAvatarCurrentTime + (-_CurrentStartTime);
    u_xlat6 = u_xlat3 * _Speed;
    u_xlat3 = u_xlat3 / _FadeTime;
    u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
    u_xlat6 = u_xlat6 * _FrameRate;
    u_xlat1.xyz = trunc(vec3(_CurrentFrame, _CurrentStartFrame, _PrevStartFrame));
    u_xlat6 = u_xlat6 / u_xlat1.x;
    u_xlatb9 = u_xlat6>=(-u_xlat6);
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
    u_xlat6 = u_xlat9 * u_xlat6;
    u_xlat6 = fract(u_xlat6);
    u_xlat6 = u_xlat6 * u_xlat9;
    u_xlat0.x = u_xlat6 * u_xlat0.x + u_xlat1.y;
    u_xlat6 = float(_TotalFrame);
    u_xlat0.x = u_xlat0.x / u_xlat6;
    u_xlat2.y = _AnimTex_TexelSize.y * 0.5 + u_xlat0.x;
#endif
    u_xlat0.x = float(uint(gl_VertexID));
#if defined(INSTANCING_ON)
    u_xlat4 = _AnimTex_TexelSize.x * 0.5;
    u_xlat0.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat4;
    u_xlati12 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati1 = u_xlati12 * 3;
    u_xlati12 = int(u_xlati12 << (3 & int(0x1F)));
    u_xlat5.x = _MobAvatarCurrentTime + (-PropsArray[u_xlati1 / 3]._PrevStartTime);
    u_xlat5.x = u_xlat5.x * PropsArray[u_xlati1 / 3]._Speed;
    u_xlat5.x = u_xlat5.x * _FrameRate;
    u_xlat9 = trunc(PropsArray[u_xlati1 / 3]._PrevFrame);
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlatb9 = u_xlat5.x>=(-u_xlat5.x);
#else
    u_xlat9 = _AnimTex_TexelSize.x * 0.5;
    u_xlat2.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat9;
    u_xlat1.xyw = textureLod(_AnimTex, u_xlat2.xy, 1.0).xyz;
    u_xlat0.x = _MobAvatarCurrentTime + (-_PrevStartTime);
    u_xlat0.x = u_xlat0.x * _Speed;
    u_xlat0.x = u_xlat0.x * _FrameRate;
    u_xlat9 = trunc(_PrevFrame);
    u_xlat0.x = u_xlat0.x / u_xlat9;
    u_xlatb9 = u_xlat0.x>=(-u_xlat0.x);
#endif
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
#if defined(INSTANCING_ON)
    u_xlat5.x = u_xlat9 * u_xlat5.x;
    u_xlat5.x = fract(u_xlat5.x);
    u_xlat5.x = u_xlat5.x * u_xlat9;
    u_xlati9 = int(PropsArray[u_xlati1 / 3]._PrevFrame);
#else
    u_xlat0.x = u_xlat9 * u_xlat0.x;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlati9 = int(_PrevFrame);
#endif
    u_xlati9 = u_xlati9 + int(0xFFFFFFFFu);
    u_xlat9 = float(u_xlati9);
#if defined(INSTANCING_ON)
    u_xlat2.xyz = trunc(vec3(PropsArray[u_xlati1 / 3]._CurrentFrame, PropsArray[u_xlati1 / 3]._CurrentStartFrame, PropsArray[u_xlati1 / 3]._PrevStartFrame));
    u_xlat5.x = u_xlat5.x * u_xlat9 + u_xlat2.z;
    u_xlat9 = float(_TotalFrame);
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlat0.z = _AnimTex_TexelSize.y * 0.5 + u_xlat5.x;
    u_xlat3.xyz = textureLod(_AnimTex, u_xlat0.xz, 1.0).xyz;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati1 / 3]._CurrentStartTime);
    u_xlat5.x = u_xlat8 * PropsArray[u_xlati1 / 3]._Speed;
    u_xlat8 = u_xlat8 / PropsArray[u_xlati1 / 3]._FadeTime;
    u_xlat8 = clamp(u_xlat8, 0.0, 1.0);
    u_xlat5.x = u_xlat5.x * _FrameRate;
    u_xlat5.x = u_xlat5.x / u_xlat2.x;
    u_xlatb13 = u_xlat5.x>=(-u_xlat5.x);
    u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
    u_xlat5.x = u_xlat13 * u_xlat5.x;
    u_xlat5.x = fract(u_xlat5.x);
    u_xlat5.x = u_xlat5.x * u_xlat13;
    u_xlati13 = int(PropsArray[u_xlati1 / 3]._CurrentFrame);
    u_xlati13 = u_xlati13 + int(0xFFFFFFFFu);
    u_xlat13 = float(u_xlati13);
    u_xlat5.x = u_xlat5.x * u_xlat13 + u_xlat2.y;
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlat0.y = _AnimTex_TexelSize.y * 0.5 + u_xlat5.x;
    u_xlat5.xyz = textureLod(_AnimTex, u_xlat0.xy, 1.0).xyz;
    u_xlat5.xyz = (-u_xlat3.xyz) + u_xlat5.xyz;
    u_xlatb0 = 0.0<PropsArray[u_xlati1 / 3]._FadeTime;
    vs_COLOR0 = PropsArray[u_xlati1 / 3]._Color;
    u_xlat0.x = (u_xlatb0) ? u_xlat8 : 1.0;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat5.xyz + u_xlat3.xyz;
#else
    u_xlat0.x = u_xlat0.x * u_xlat9 + u_xlat1.z;
    u_xlat0.x = u_xlat0.x / u_xlat6;
    u_xlat2.z = _AnimTex_TexelSize.y * 0.5 + u_xlat0.x;
    u_xlat0.xzw = textureLod(_AnimTex, u_xlat2.xz, 1.0).xyz;
    u_xlat1.xyz = (-u_xlat0.xzw) + u_xlat1.xyw;
    u_xlatb10 = 0.0<_FadeTime;
    u_xlat3 = (u_xlatb10) ? u_xlat3 : 1.0;
    u_xlat0.xyz = vec3(u_xlat3) * u_xlat1.xyz + u_xlat0.xzw;
#endif
    u_xlat1.xyz = (-_MinValue.xyz) + _MaxValue.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz + _MinValue.xyz;
#if defined(INSTANCING_ON)
    u_xlat1 = u_xlat0.yyyy * unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat0.x = (-rp_FogFactor.xxxy.w) * u_xlat1.z + rp_FogFactor.xxxy.z;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    vs_TEXCOORD3.x = u_xlat0.x * rp_FogColor.w;
#else
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat1.x = (-rp_FogFactor.xxxy.w) * u_xlat0.z + rp_FogFactor.xxxy.z;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = (-u_xlat1.x) + 1.0;
    vs_TEXCOORD3.x = u_xlat1.x * rp_FogColor.w;
#endif
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlat0.xyz = in_POSITION0.yyy * unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat12 = u_xlat0.y + (-rp_HeightFogFactor.x);
    u_xlat12 = u_xlat12 * rp_HeightFogFactor.y;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    vs_TEXCOORD3.y = u_xlat12 * rp_HeightFogColor.w;
    vs_TEXCOORD1 = u_xlat1;
    gl_Position = u_xlat1;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat0.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
#else
    u_xlat1.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat10 = u_xlat1.y + (-rp_HeightFogFactor.x);
    u_xlat10 = u_xlat10 * rp_HeightFogFactor.y;
    u_xlat10 = clamp(u_xlat10, 0.0, 1.0);
    vs_TEXCOORD3.y = u_xlat10 * rp_HeightFogColor.w;
    vs_COLOR0 = _Color;
    vs_TEXCOORD1 = u_xlat0;
    gl_Position = u_xlat0;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat1.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat9 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat9 = max(u_xlat9, 0.00100000005);
    vs_TEXCOORD4.y = float(1.0) / u_xlat9;
#endif
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
#if !defined(INSTANCING_ON)
    u_xlat0.x = u_xlat0.x + -36.0;
#endif
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#if defined(INSTANCING_ON)
    vs_TEXCOORD4.y = float(1.0) / u_xlat0.x;
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = u_xlat0.x + -36.0;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#endif
    vs_TEXCOORD4.x = 6.65999985 / u_xlat0.x;
    vs_TEXCOORD5.xyz = in_POSITION0.xyz;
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
uniform 	float rp_GlobalIntensity;
uniform 	float rp_AmbientLightIntensity;
uniform 	mediump vec4 rp_AmbientLightColor;
uniform 	mediump vec4 rp_StagePointLightColorArray[3];
uniform 	vec4 rp_StagePointLightPositionArray[3];
uniform 	vec4 rp_StagePointLightNearFarArray[3];
uniform 	mediump vec4 rp_FogColor;
uniform 	mediump vec4 rp_HeightFogColor;
uniform 	float rp_UseStageHsvc;
uniform 	float rp_StageHueSinAngle;
uniform 	float rp_StageHueCosAngle;
uniform 	float rp_StageSaturation;
uniform 	float rp_StageValue;
uniform 	float rp_StageContrast;
uniform 	float _Intensity;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
in highp vec2 vs_TEXCOORD3;
in mediump vec4 vs_COLOR0;
in highp vec3 vs_TEXCOORD2;
in highp vec2 vs_TEXCOORD4;
in highp vec3 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
vec4 u_xlat0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
bvec3 u_xlatb1;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
bool u_xlatb3;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
vec3 u_xlat9;
mediump float u_xlat16_10;
float u_xlat11;
float u_xlat16;
float u_xlat24;
float u_xlat25;
float u_xlat27;
mediump float u_xlat16_28;
void main()
{
    u_xlat0.x = (-vs_TEXCOORD5.y) + 0.379999995;
    u_xlat0.x = -abs(u_xlat0.x) * 1.70000005 + 0.5;
    u_xlat0.x = u_xlat0.x + u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat8.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat8.x;
    u_xlat8.x = vs_TEXCOORD5.z + 0.0500000007;
    u_xlat8.x = u_xlat8.x * 1.81818175;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat16 = u_xlat8.x * -2.0 + 3.0;
    u_xlat8.x = u_xlat8.x * u_xlat8.x;
    u_xlat8.x = u_xlat8.x * u_xlat16;
    u_xlat0.x = u_xlat8.x * u_xlat0.x;
    u_xlat0.x = min(u_xlat0.x, 1.0);
    u_xlat8.xyz = (-vs_TEXCOORD2.xyz) + rp_StagePointLightPositionArray[2].xyz;
    u_xlat8.x = dot(u_xlat8.xyz, u_xlat8.xyz);
    u_xlat8.x = u_xlat8.x + (-rp_StagePointLightNearFarArray[2].y);
    u_xlat16 = (-rp_StagePointLightNearFarArray[2].y) + rp_StagePointLightNearFarArray[2].x;
    u_xlat16 = float(1.0) / u_xlat16;
    u_xlat8.x = u_xlat16 * u_xlat8.x;
    u_xlat8.x = clamp(u_xlat8.x, 0.0, 1.0);
    u_xlat16 = u_xlat8.x * -2.0 + 3.0;
    u_xlat8.x = u_xlat8.x * u_xlat8.x;
    u_xlat8.x = u_xlat8.x * u_xlat16;
    u_xlat1.xyz = (-vs_TEXCOORD2.xyz) + rp_StagePointLightPositionArray[1].xyz;
    u_xlat16 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat16 = u_xlat16 + (-rp_StagePointLightNearFarArray[1].y);
    u_xlat24 = (-rp_StagePointLightNearFarArray[1].y) + rp_StagePointLightNearFarArray[1].x;
    u_xlat24 = float(1.0) / u_xlat24;
    u_xlat16 = u_xlat24 * u_xlat16;
    u_xlat16 = clamp(u_xlat16, 0.0, 1.0);
    u_xlat24 = u_xlat16 * -2.0 + 3.0;
    u_xlat16 = u_xlat16 * u_xlat16;
    u_xlat16 = u_xlat16 * u_xlat24;
    u_xlat1.xyz = (-vs_TEXCOORD2.xyz) + rp_StagePointLightPositionArray[0].xyz;
    u_xlat24 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat24 = u_xlat24 + (-rp_StagePointLightNearFarArray[0].y);
    u_xlat1.x = (-rp_StagePointLightNearFarArray[0].y) + rp_StagePointLightNearFarArray[0].x;
    u_xlat1.x = float(1.0) / u_xlat1.x;
    u_xlat24 = u_xlat24 * u_xlat1.x;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat1.x = u_xlat24 * -2.0 + 3.0;
    u_xlat24 = u_xlat24 * u_xlat24;
    u_xlat24 = u_xlat24 * u_xlat1.x;
    u_xlat16_2.x = (-rp_StageHueCosAngle) + 1.0;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_10 = (-u_xlat16_1.w) + 1.0;
    u_xlatb3 = u_xlat16_10>=0.00999999978;
    u_xlat11 = (u_xlatb3) ? 0.0 : 1.0;
    u_xlat16_10 = (u_xlatb3) ? 1.0 : 0.0;
    u_xlat16_4.xyz = u_xlat16_1.xyz + (-vs_COLOR0.xyz);
    u_xlat16_4.xyz = u_xlat16_1.www * u_xlat16_4.xyz + vs_COLOR0.xyz;
    u_xlat1.xyz = vec3(u_xlat11) * u_xlat16_4.xyz;
    u_xlat25 = vs_TEXCOORD4.y + vs_TEXCOORD4.x;
    u_xlat25 = clamp(u_xlat25, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat25) * u_xlat1.xyz;
    u_xlat5.xyz = u_xlat3.zxy * vec3(0.57735002, 0.57735002, 0.57735002);
    u_xlat5.xyz = u_xlat3.zxy * vec3(0.57735002, 0.57735002, 0.57735002) + (-u_xlat5.zxy);
    u_xlat5.xyz = u_xlat5.xyz * vec3(vec3(rp_StageHueSinAngle, rp_StageHueSinAngle, rp_StageHueSinAngle));
    u_xlat5.xyz = u_xlat3.xyz * vec3(vec3(rp_StageHueCosAngle, rp_StageHueCosAngle, rp_StageHueCosAngle)) + u_xlat5.xyz;
    u_xlat27 = dot(vec3(0.57735002, 0.57735002, 0.57735002), u_xlat3.xyz);
    u_xlat27 = u_xlat27 * 0.57735002;
    u_xlat5.xyz = vec3(u_xlat27) * u_xlat16_2.xxx + u_xlat5.xyz;
    u_xlat16_2.xzw = u_xlat5.xyz + vec3(-0.5, -0.5, -0.5);
    u_xlat16_28 = rp_StageValue * 2.0 + -1.0;
    u_xlat16_6.xy = vec2(rp_StageSaturation, rp_StageContrast) + vec2(rp_StageSaturation, rp_StageContrast);
    u_xlat16_2.xzw = u_xlat16_2.xzw * u_xlat16_6.yyy + vec3(u_xlat16_28);
    u_xlat16_2.xzw = u_xlat16_2.xzw + vec3(0.5, 0.5, 0.5);
    u_xlat16_28 = dot(u_xlat16_2.xzw, vec3(0.212599993, 0.715200007, 0.0722000003));
    u_xlat16_2.xzw = u_xlat16_2.xzw + (-vec3(u_xlat16_28));
    u_xlat16_2.xzw = u_xlat16_6.xxx * u_xlat16_2.xzw + vec3(u_xlat16_28);
    u_xlat1.xyz = (-u_xlat1.xyz) * vec3(u_xlat25) + u_xlat16_2.xzw;
    u_xlat1.xyz = vec3(vec3(rp_UseStageHsvc, rp_UseStageHsvc, rp_UseStageHsvc)) * u_xlat1.xyz + u_xlat3.xyz;
    u_xlat16_2.xzw = (-u_xlat1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_6.xyz = (-rp_AmbientLightColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xzw = (-u_xlat16_2.xzw) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlatb1.xyz = greaterThanEqual(u_xlat1.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xzw = (-u_xlat16_6.xyz) * rp_AmbientLightColor.xyz + u_xlat16_2.xzw;
    u_xlat16_6.xyz = u_xlat16_6.xyz * rp_AmbientLightColor.xyz;
    u_xlat16_2.xzw = u_xlat16_7.xyz * u_xlat16_2.xzw + u_xlat16_6.xyz;
    u_xlat1.xyz = u_xlat16_2.xzw * vec3(rp_AmbientLightIntensity);
    u_xlat16_2.x = max(u_xlat1.z, u_xlat1.y);
    u_xlat16_2.x = max(u_xlat1.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat24 = u_xlat24 * u_xlat16_2.x;
    u_xlat1.xyz = vec3(u_xlat24) * rp_StagePointLightColorArray[0].xyz + u_xlat1.xyz;
    u_xlat16_2.x = max(u_xlat1.z, u_xlat1.y);
    u_xlat16_2.x = max(u_xlat1.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16 = u_xlat16 * u_xlat16_2.x;
    u_xlat1.xyz = vec3(u_xlat16) * rp_StagePointLightColorArray[1].xyz + u_xlat1.xyz;
    u_xlat16_2.x = max(u_xlat1.z, u_xlat1.y);
    u_xlat16_2.x = max(u_xlat1.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat8.x = u_xlat8.x * u_xlat16_2.x;
    u_xlat8.xyz = u_xlat8.xxx * rp_StagePointLightColorArray[2].xyz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat8.xyz * vec3(rp_GlobalIntensity);
    u_xlat8.xyz = (-u_xlat8.xyz) * vec3(rp_GlobalIntensity) + rp_FogColor.xyz;
    u_xlat8.xyz = vs_TEXCOORD3.xxx * u_xlat8.xyz + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat8.xyz) + rp_HeightFogColor.xyz;
    u_xlat8.xyz = vs_TEXCOORD3.yyy * u_xlat1.xyz + u_xlat8.xyz;
    u_xlat16_2.x = max(u_xlat8.y, u_xlat8.x);
    u_xlat16_2.x = max(u_xlat8.z, u_xlat16_2.x);
    u_xlat1.x = (-u_xlat16_2.x) + 1.0;
    u_xlat1.x = u_xlat1.x * 0.600000024 + 0.200000003;
    u_xlat0.x = u_xlat0.x * u_xlat1.x;
    u_xlat16_2.x = max(u_xlat16_4.y, u_xlat16_4.x);
    u_xlat16_2.x = max(u_xlat16_4.z, u_xlat16_2.x);
    u_xlat1.x = u_xlat16_2.x * 0.800000012 + 0.200000003;
    u_xlat1.x = u_xlat0.x * u_xlat1.x;
    u_xlat9.xyz = u_xlat0.xxx * vs_COLOR0.xyz;
    u_xlat9.xyz = u_xlat9.xyz * vec3(0.25, 0.25, 0.25);
    u_xlat3.xyz = (-u_xlat8.xyz) + vs_COLOR0.xyz;
    u_xlat0.xyz = u_xlat1.xxx * u_xlat3.xyz + u_xlat8.xyz;
    SV_Target0.xyz = u_xlat16_4.xyz * vec3(u_xlat16_10) + u_xlat0.xyz;
    u_xlat0.xyz = vec3(u_xlat16_10) * u_xlat16_4.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(_Intensity);
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.5, 0.5, 0.5) + u_xlat9.xyz;
    SV_Target0.w = 1.0;
    u_xlat0.w = 2.0;
    SV_Target1 = u_xlat0;
    return;
}
#endif
ENDGLSL
}
Pass {
Tags { "LIGHTMODE"="SekaiLowBaseOver" "QUEUE"="Geometry" "RenderType"="Opaque" }
Blend One One, One One
BlendOp Add, Add
ColorMask RGBA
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
#if !defined(INSTANCING_ON)
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#endif
uniform 	vec2 rp_FogFactor;
uniform 	mediump vec4 rp_FogColor;
uniform 	vec2 rp_HeightFogFactor;
uniform 	mediump vec4 rp_HeightFogColor;
uniform 	vec3 rp_AvatarVisibilityStagePosition;
uniform 	vec3 rp_AvatarVisibilityPlayerPosition;
uniform 	vec4 _MainTex_ST;
uniform 	vec4 _AnimTex_TexelSize;
uniform 	vec4 _MinValue;
uniform 	vec4 _MaxValue;
uniform 	float _MobAvatarCurrentTime;
uniform 	float _FrameRate;
uniform 	int _TotalFrame;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	mediump vec4 _Color;
	float _CurrentStartFrame;
	float _CurrentFrame;
	float _CurrentStartTime;
	float _PrevStartFrame;
	float _PrevFrame;
	float _PrevStartTime;
	float _FadeTime;
	float _Speed;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	mediump vec4 _Color;
uniform 	float _CurrentStartFrame;
uniform 	float _CurrentFrame;
uniform 	float _CurrentStartTime;
uniform 	float _PrevStartFrame;
uniform 	float _PrevFrame;
uniform 	float _PrevStartTime;
uniform 	float _FadeTime;
uniform 	float _Speed;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _AnimTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD3;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD1;
out highp vec3 vs_TEXCOORD2;
out highp vec2 vs_TEXCOORD4;
out highp vec3 vs_TEXCOORD5;
#if defined(INSTANCING_ON)
vec3 u_xlat0;
bool u_xlatb0;
#else
vec4 u_xlat0;
int u_xlati0;
#endif
vec4 u_xlat1;
#if defined(INSTANCING_ON)
int u_xlati1;
vec4 u_xlat2;
vec3 u_xlat3;
float u_xlat4;
vec3 u_xlat5;
float u_xlat8;
#else
vec3 u_xlat2;
float u_xlat3;
float u_xlat6;
#endif
float u_xlat9;
int u_xlati9;
bool u_xlatb9;
#if defined(INSTANCING_ON)
float u_xlat12;
int u_xlati12;
float u_xlat13;
int u_xlati13;
bool u_xlatb13;
#else
float u_xlat10;
bool u_xlatb10;
#endif
void main()
{
#if !defined(INSTANCING_ON)
    u_xlati0 = int(_CurrentFrame);
    u_xlati0 = u_xlati0 + int(0xFFFFFFFFu);
    u_xlat0.x = float(u_xlati0);
    u_xlat3 = _MobAvatarCurrentTime + (-_CurrentStartTime);
    u_xlat6 = u_xlat3 * _Speed;
    u_xlat3 = u_xlat3 / _FadeTime;
    u_xlat3 = clamp(u_xlat3, 0.0, 1.0);
    u_xlat6 = u_xlat6 * _FrameRate;
    u_xlat1.xyz = trunc(vec3(_CurrentFrame, _CurrentStartFrame, _PrevStartFrame));
    u_xlat6 = u_xlat6 / u_xlat1.x;
    u_xlatb9 = u_xlat6>=(-u_xlat6);
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
    u_xlat6 = u_xlat9 * u_xlat6;
    u_xlat6 = fract(u_xlat6);
    u_xlat6 = u_xlat6 * u_xlat9;
    u_xlat0.x = u_xlat6 * u_xlat0.x + u_xlat1.y;
    u_xlat6 = float(_TotalFrame);
    u_xlat0.x = u_xlat0.x / u_xlat6;
    u_xlat2.y = _AnimTex_TexelSize.y * 0.5 + u_xlat0.x;
#endif
    u_xlat0.x = float(uint(gl_VertexID));
#if defined(INSTANCING_ON)
    u_xlat4 = _AnimTex_TexelSize.x * 0.5;
    u_xlat0.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat4;
    u_xlati12 = gl_InstanceID + unity_BaseInstanceID;
    u_xlati1 = u_xlati12 * 3;
    u_xlati12 = int(u_xlati12 << (3 & int(0x1F)));
    u_xlat5.x = _MobAvatarCurrentTime + (-PropsArray[u_xlati1 / 3]._PrevStartTime);
    u_xlat5.x = u_xlat5.x * PropsArray[u_xlati1 / 3]._Speed;
    u_xlat5.x = u_xlat5.x * _FrameRate;
    u_xlat9 = trunc(PropsArray[u_xlati1 / 3]._PrevFrame);
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlatb9 = u_xlat5.x>=(-u_xlat5.x);
#else
    u_xlat9 = _AnimTex_TexelSize.x * 0.5;
    u_xlat2.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat9;
    u_xlat1.xyw = textureLod(_AnimTex, u_xlat2.xy, 1.0).xyz;
    u_xlat0.x = _MobAvatarCurrentTime + (-_PrevStartTime);
    u_xlat0.x = u_xlat0.x * _Speed;
    u_xlat0.x = u_xlat0.x * _FrameRate;
    u_xlat9 = trunc(_PrevFrame);
    u_xlat0.x = u_xlat0.x / u_xlat9;
    u_xlatb9 = u_xlat0.x>=(-u_xlat0.x);
#endif
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
#if defined(INSTANCING_ON)
    u_xlat5.x = u_xlat9 * u_xlat5.x;
    u_xlat5.x = fract(u_xlat5.x);
    u_xlat5.x = u_xlat5.x * u_xlat9;
    u_xlati9 = int(PropsArray[u_xlati1 / 3]._PrevFrame);
#else
    u_xlat0.x = u_xlat9 * u_xlat0.x;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlati9 = int(_PrevFrame);
#endif
    u_xlati9 = u_xlati9 + int(0xFFFFFFFFu);
    u_xlat9 = float(u_xlati9);
#if defined(INSTANCING_ON)
    u_xlat2.xyz = trunc(vec3(PropsArray[u_xlati1 / 3]._CurrentFrame, PropsArray[u_xlati1 / 3]._CurrentStartFrame, PropsArray[u_xlati1 / 3]._PrevStartFrame));
    u_xlat5.x = u_xlat5.x * u_xlat9 + u_xlat2.z;
    u_xlat9 = float(_TotalFrame);
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlat0.z = _AnimTex_TexelSize.y * 0.5 + u_xlat5.x;
    u_xlat3.xyz = textureLod(_AnimTex, u_xlat0.xz, 1.0).xyz;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati1 / 3]._CurrentStartTime);
    u_xlat5.x = u_xlat8 * PropsArray[u_xlati1 / 3]._Speed;
    u_xlat8 = u_xlat8 / PropsArray[u_xlati1 / 3]._FadeTime;
    u_xlat8 = clamp(u_xlat8, 0.0, 1.0);
    u_xlat5.x = u_xlat5.x * _FrameRate;
    u_xlat5.x = u_xlat5.x / u_xlat2.x;
    u_xlatb13 = u_xlat5.x>=(-u_xlat5.x);
    u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
    u_xlat5.x = u_xlat13 * u_xlat5.x;
    u_xlat5.x = fract(u_xlat5.x);
    u_xlat5.x = u_xlat5.x * u_xlat13;
    u_xlati13 = int(PropsArray[u_xlati1 / 3]._CurrentFrame);
    u_xlati13 = u_xlati13 + int(0xFFFFFFFFu);
    u_xlat13 = float(u_xlati13);
    u_xlat5.x = u_xlat5.x * u_xlat13 + u_xlat2.y;
    u_xlat5.x = u_xlat5.x / u_xlat9;
    u_xlat0.y = _AnimTex_TexelSize.y * 0.5 + u_xlat5.x;
    u_xlat5.xyz = textureLod(_AnimTex, u_xlat0.xy, 1.0).xyz;
    u_xlat5.xyz = (-u_xlat3.xyz) + u_xlat5.xyz;
    u_xlatb0 = 0.0<PropsArray[u_xlati1 / 3]._FadeTime;
    vs_COLOR0 = PropsArray[u_xlati1 / 3]._Color;
    u_xlat0.x = (u_xlatb0) ? u_xlat8 : 1.0;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat5.xyz + u_xlat3.xyz;
#else
    u_xlat0.x = u_xlat0.x * u_xlat9 + u_xlat1.z;
    u_xlat0.x = u_xlat0.x / u_xlat6;
    u_xlat2.z = _AnimTex_TexelSize.y * 0.5 + u_xlat0.x;
    u_xlat0.xzw = textureLod(_AnimTex, u_xlat2.xz, 1.0).xyz;
    u_xlat1.xyz = (-u_xlat0.xzw) + u_xlat1.xyw;
    u_xlatb10 = 0.0<_FadeTime;
    u_xlat3 = (u_xlatb10) ? u_xlat3 : 1.0;
    u_xlat0.xyz = vec3(u_xlat3) * u_xlat1.xyz + u_xlat0.xzw;
#endif
    u_xlat1.xyz = (-_MinValue.xyz) + _MaxValue.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz + _MinValue.xyz;
#if defined(INSTANCING_ON)
    u_xlat1 = u_xlat0.yyyy * unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat0.x = (-rp_FogFactor.xxxy.w) * u_xlat1.z + rp_FogFactor.xxxy.z;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    vs_TEXCOORD3.x = u_xlat0.x * rp_FogColor.w;
#else
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat1.x = (-rp_FogFactor.xxxy.w) * u_xlat0.z + rp_FogFactor.xxxy.z;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat1.x = (-u_xlat1.x) + 1.0;
    vs_TEXCOORD3.x = u_xlat1.x * rp_FogColor.w;
#endif
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlat0.xyz = in_POSITION0.yyy * unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati12 / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat12 = u_xlat0.y + (-rp_HeightFogFactor.x);
    u_xlat12 = u_xlat12 * rp_HeightFogFactor.y;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    vs_TEXCOORD3.y = u_xlat12 * rp_HeightFogColor.w;
    vs_TEXCOORD1 = u_xlat1;
    gl_Position = u_xlat1;
    vs_TEXCOORD2.xyz = u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat0.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
#else
    u_xlat1.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat10 = u_xlat1.y + (-rp_HeightFogFactor.x);
    u_xlat10 = u_xlat10 * rp_HeightFogFactor.y;
    u_xlat10 = clamp(u_xlat10, 0.0, 1.0);
    vs_TEXCOORD3.y = u_xlat10 * rp_HeightFogColor.w;
    vs_COLOR0 = _Color;
    vs_TEXCOORD1 = u_xlat0;
    gl_Position = u_xlat0;
    vs_TEXCOORD2.xyz = u_xlat1.xyz;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat1.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat9 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat9 = max(u_xlat9, 0.00100000005);
    vs_TEXCOORD4.y = float(1.0) / u_xlat9;
#endif
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
#if !defined(INSTANCING_ON)
    u_xlat0.x = u_xlat0.x + -36.0;
#endif
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#if defined(INSTANCING_ON)
    vs_TEXCOORD4.y = float(1.0) / u_xlat0.x;
    u_xlat0.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat0.x = u_xlat0.x + -36.0;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#endif
    vs_TEXCOORD4.x = 6.65999985 / u_xlat0.x;
    vs_TEXCOORD5.xyz = in_POSITION0.xyz;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
layout(location = 0) out mediump vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.100000001, 0.100000001, 0.100000001, 1.0);
    return;
}
#endif
ENDGLSL
}
}
}
