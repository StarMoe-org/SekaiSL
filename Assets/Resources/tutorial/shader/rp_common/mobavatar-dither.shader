// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/SekaiRP/MobAvatar-Dither"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_AnimTex ("AnimationTexture", 2D) = "white" {}
_DitherTex ("DitherTexture", 2D) = "white" {}
_Intensity ("Intensity", Range(0,1)) = 0.1
}
SubShader {
Tags { "QUEUE"="AlphaTest" "RenderType"="Opaque" }
LOD 100
Pass {
Tags { "LIGHTMODE"="SekaiBase" "QUEUE"="AlphaTest" "RenderType"="Opaque" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask RGBA
Cull Back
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
	float _Alpha;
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
uniform 	float _Alpha;
#endif
UNITY_LOCATION(2) uniform mediump sampler2D _AnimTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD3;
out highp vec2 vs_TEXCOORD4;
out highp vec2 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
vec4 u_xlat0;
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
bool u_xlatb0;
#else
int u_xlati0;
#endif
vec4 u_xlat1;
#if defined(INSTANCING_ON)
vec4 u_xlat2;
vec3 u_xlat3;
float u_xlat4;
float u_xlat8;
#else
vec3 u_xlat2;
float u_xlat3;
float u_xlat6;
#endif
float u_xlat9;
#if defined(INSTANCING_ON)
float u_xlat12;
int u_xlati12;
bool u_xlatb12;
float u_xlat13;
int u_xlati13;
bool u_xlatb13;
#else
int u_xlati9;
bool u_xlatb9;
float u_xlat10;
bool u_xlatb10;
#endif
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(2) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    vs_TEXCOORD1 = PropsArray[u_xlati0.x / 4]._Alpha;
    vs_COLOR0 = PropsArray[u_xlati0.x / 4]._Color;
    u_xlat8 = float(uint(gl_VertexID));
    u_xlat12 = _AnimTex_TexelSize.x * 0.5;
    u_xlat1.x = u_xlat8 * _AnimTex_TexelSize.x + u_xlat12;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati0.x / 4]._PrevStartTime);
    u_xlat8 = u_xlat8 * PropsArray[u_xlati0.x / 4]._Speed;
    u_xlat8 = u_xlat8 * _FrameRate;
    u_xlat12 = trunc(PropsArray[u_xlati0.x / 4]._PrevFrame);
    u_xlat8 = u_xlat8 / u_xlat12;
    u_xlatb12 = u_xlat8>=(-u_xlat8);
    u_xlat12 = (u_xlatb12) ? 1.0 : -1.0;
    u_xlat8 = u_xlat12 * u_xlat8;
    u_xlat8 = fract(u_xlat8);
    u_xlat8 = u_xlat8 * u_xlat12;
    u_xlati12 = int(PropsArray[u_xlati0.x / 4]._PrevFrame);
    u_xlati12 = u_xlati12 + int(0xFFFFFFFFu);
    u_xlat12 = float(u_xlati12);
    u_xlat2.xyz = trunc(vec3(PropsArray[u_xlati0.x / 4]._CurrentFrame, PropsArray[u_xlati0.x / 4]._CurrentStartFrame, PropsArray[u_xlati0.x / 4]._PrevStartFrame));
    u_xlat8 = u_xlat8 * u_xlat12 + u_xlat2.z;
    u_xlat12 = float(_TotalFrame);
    u_xlat8 = u_xlat8 / u_xlat12;
    u_xlat1.z = _AnimTex_TexelSize.y * 0.5 + u_xlat8;
    u_xlat3.xyz = textureLod(_AnimTex, u_xlat1.xz, 1.0).xyz;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati0.x / 4]._CurrentStartTime);
    u_xlat9 = u_xlat8 * PropsArray[u_xlati0.x / 4]._Speed;
    u_xlat8 = u_xlat8 / PropsArray[u_xlati0.x / 4]._FadeTime;
    u_xlat8 = clamp(u_xlat8, 0.0, 1.0);
    u_xlat9 = u_xlat9 * _FrameRate;
    u_xlat9 = u_xlat9 / u_xlat2.x;
    u_xlatb13 = u_xlat9>=(-u_xlat9);
    u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
    u_xlat9 = u_xlat13 * u_xlat9;
    u_xlat9 = fract(u_xlat9);
    u_xlat9 = u_xlat9 * u_xlat13;
    u_xlati13 = int(PropsArray[u_xlati0.x / 4]._CurrentFrame);
    u_xlati13 = u_xlati13 + int(0xFFFFFFFFu);
    u_xlat13 = float(u_xlati13);
    u_xlat9 = u_xlat9 * u_xlat13 + u_xlat2.y;
    u_xlat12 = u_xlat9 / u_xlat12;
    u_xlat1.y = _AnimTex_TexelSize.y * 0.5 + u_xlat12;
    u_xlat1.xyz = textureLod(_AnimTex, u_xlat1.xy, 1.0).xyz;
    u_xlat1.xyz = (-u_xlat3.xyz) + u_xlat1.xyz;
    u_xlatb0 = 0.0<PropsArray[u_xlati0.x / 4]._FadeTime;
    u_xlat0.x = (u_xlatb0) ? u_xlat8 : 1.0;
    u_xlat0.xzw = u_xlat0.xxx * u_xlat1.xyz + u_xlat3.xyz;
#else
    vs_TEXCOORD1 = _Alpha;
    vs_COLOR0 = _Color;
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
    u_xlat0.x = float(uint(gl_VertexID));
    u_xlat9 = _AnimTex_TexelSize.x * 0.5;
    u_xlat2.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat9;
    u_xlat1.xyw = textureLod(_AnimTex, u_xlat2.xy, 1.0).xyz;
    u_xlat0.x = _MobAvatarCurrentTime + (-_PrevStartTime);
    u_xlat0.x = u_xlat0.x * _Speed;
    u_xlat0.x = u_xlat0.x * _FrameRate;
    u_xlat9 = trunc(_PrevFrame);
    u_xlat0.x = u_xlat0.x / u_xlat9;
    u_xlatb9 = u_xlat0.x>=(-u_xlat0.x);
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
    u_xlat0.x = u_xlat9 * u_xlat0.x;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlati9 = int(_PrevFrame);
    u_xlati9 = u_xlati9 + int(0xFFFFFFFFu);
    u_xlat9 = float(u_xlati9);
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
#if defined(INSTANCING_ON)
    u_xlat0.xzw = u_xlat0.xzw * u_xlat1.xyz + _MinValue.xyz;
    u_xlat1 = u_xlat0.zzzz * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * u_xlat0.wwww + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    vs_TEXCOORD2 = u_xlat1;
    u_xlat0.xzw = in_POSITION0.yyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].xyz;
    u_xlat0.xzw = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xyz * in_POSITION0.xxx + u_xlat0.xzw;
    u_xlat0.xzw = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xyz * in_POSITION0.zzz + u_xlat0.xzw;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat0.xzw;
    vs_TEXCOORD3.xyz = u_xlat0.xyz;
    u_xlat12 = (-rp_FogFactor.xxxy.w) * u_xlat1.z + rp_FogFactor.xxxy.z;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    gl_Position = u_xlat1;
    u_xlat12 = (-u_xlat12) + 1.0;
    vs_TEXCOORD4.x = u_xlat12 * rp_FogColor.w;
    u_xlat1.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = u_xlat12 + -36.0;
    u_xlat12 = max(u_xlat12, 0.00100000005);
    vs_TEXCOORD5.x = 6.65999985 / u_xlat12;
    u_xlat0.xzw = u_xlat0.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat4 = u_xlat0.y + (-rp_HeightFogFactor.x);
    u_xlat4 = u_xlat4 * rp_HeightFogFactor.y;
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    vs_TEXCOORD4.y = u_xlat4 * rp_HeightFogColor.w;
    u_xlat0.x = dot(u_xlat0.xzw, u_xlat0.xzw);
#else
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz + _MinValue.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD2 = u_xlat0;
    u_xlat1.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = u_xlat1.xyz;
    u_xlat10 = (-rp_FogFactor.xxxy.w) * u_xlat0.z + rp_FogFactor.xxxy.z;
    u_xlat10 = clamp(u_xlat10, 0.0, 1.0);
    gl_Position = u_xlat0;
    u_xlat0.x = (-u_xlat10) + 1.0;
    vs_TEXCOORD4.x = u_xlat0.x * rp_FogColor.w;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat0.x = u_xlat0.x + -36.0;
#endif
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#if !defined(INSTANCING_ON)
    vs_TEXCOORD5.x = 6.65999985 / u_xlat0.x;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat9 = u_xlat1.y + (-rp_HeightFogFactor.x);
    u_xlat9 = u_xlat9 * rp_HeightFogFactor.y;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    vs_TEXCOORD4.y = u_xlat9 * rp_HeightFogColor.w;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#endif
    vs_TEXCOORD5.y = float(1.0) / u_xlat0.x;
    vs_TEXCOORD6.xyz = in_POSITION0.xyz;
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
UNITY_LOCATION(0) uniform mediump sampler2D _DitherTex;
UNITY_LOCATION(1) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
in highp float vs_TEXCOORD1;
in mediump vec4 vs_COLOR0;
in highp vec3 vs_TEXCOORD3;
in highp vec2 vs_TEXCOORD4;
in highp vec2 vs_TEXCOORD5;
in highp vec3 vs_TEXCOORD6;
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
vec4 u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
vec3 u_xlat5;
bvec3 u_xlatb5;
vec3 u_xlat6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
vec3 u_xlat10;
mediump vec3 u_xlat16_11;
mediump vec2 u_xlat16_12;
float u_xlat18;
float u_xlat27;
bool u_xlatb27;
float u_xlat28;
float u_xlat31;
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(0.25, 0.25);
    u_xlat16_0 = texture(_DitherTex, u_xlat0.xy).x;
    u_xlat0.x = (-u_xlat16_0) + vs_TEXCOORD1;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    u_xlat0.x = (-vs_TEXCOORD6.y) + 0.379999995;
    u_xlat0.x = -abs(u_xlat0.x) * 1.70000005 + 0.5;
    u_xlat0.x = u_xlat0.x + u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, 0.0);
    u_xlat9.x = u_xlat0.x * -2.0 + 3.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat9.x;
    u_xlat9.x = vs_TEXCOORD6.z + 0.0500000007;
    u_xlat9.x = u_xlat9.x * 1.81818175;
    u_xlat9.x = clamp(u_xlat9.x, 0.0, 1.0);
    u_xlat18 = u_xlat9.x * -2.0 + 3.0;
    u_xlat9.x = u_xlat9.x * u_xlat9.x;
    u_xlat9.x = u_xlat9.x * u_xlat18;
    u_xlat0.x = u_xlat9.x * u_xlat0.x;
    u_xlat0.x = min(u_xlat0.x, 1.0);
    u_xlat9.xyz = (-vs_TEXCOORD3.xyz) + rp_StagePointLightPositionArray[1].xyz;
    u_xlat9.x = dot(u_xlat9.xyz, u_xlat9.xyz);
    u_xlat9.x = u_xlat9.x + (-rp_StagePointLightNearFarArray[1].y);
    u_xlat18 = (-rp_StagePointLightNearFarArray[1].y) + rp_StagePointLightNearFarArray[1].x;
    u_xlat18 = float(1.0) / u_xlat18;
    u_xlat9.x = u_xlat18 * u_xlat9.x;
    u_xlat9.x = clamp(u_xlat9.x, 0.0, 1.0);
    u_xlat18 = u_xlat9.x * -2.0 + 3.0;
    u_xlat9.x = u_xlat9.x * u_xlat9.x;
    u_xlat9.x = u_xlat9.x * u_xlat18;
    u_xlat1.xyz = (-vs_TEXCOORD3.xyz) + rp_StagePointLightPositionArray[0].xyz;
    u_xlat18 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat18 = u_xlat18 + (-rp_StagePointLightNearFarArray[0].y);
    u_xlat27 = (-rp_StagePointLightNearFarArray[0].y) + rp_StagePointLightNearFarArray[0].x;
    u_xlat27 = float(1.0) / u_xlat27;
    u_xlat18 = u_xlat27 * u_xlat18;
    u_xlat18 = clamp(u_xlat18, 0.0, 1.0);
    u_xlat27 = u_xlat18 * -2.0 + 3.0;
    u_xlat18 = u_xlat18 * u_xlat18;
    u_xlat18 = u_xlat18 * u_xlat27;
    u_xlat16_2.x = (-rp_StageHueCosAngle) + 1.0;
    u_xlat27 = (-vs_TEXCOORD1) * vs_TEXCOORD1 + 1.0;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_11.xyz = u_xlat16_1.xyz + (-vs_COLOR0.xyz);
    u_xlat16_11.xyz = u_xlat16_1.www * u_xlat16_11.xyz + vs_COLOR0.xyz;
    u_xlat16_3.xyz = (-u_xlat16_11.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = u_xlat16_3.xyz * vec3(u_xlat27) + u_xlat16_11.xyz;
    u_xlat16_11.x = (-u_xlat16_1.w) + 1.0;
    u_xlatb27 = u_xlat16_11.x>=0.00999999978;
    u_xlat28 = (u_xlatb27) ? 0.0 : 1.0;
    u_xlat16_11.x = (u_xlatb27) ? 1.0 : 0.0;
    u_xlat5.xyz = vec3(u_xlat28) * u_xlat4.xyz;
    u_xlat27 = vs_TEXCOORD5.y + vs_TEXCOORD5.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat6.xyz = vec3(u_xlat27) * u_xlat5.xyz;
    u_xlat7.xyz = u_xlat6.zxy * vec3(0.57735002, 0.57735002, 0.57735002);
    u_xlat7.xyz = u_xlat6.zxy * vec3(0.57735002, 0.57735002, 0.57735002) + (-u_xlat7.zxy);
    u_xlat7.xyz = u_xlat7.xyz * vec3(vec3(rp_StageHueSinAngle, rp_StageHueSinAngle, rp_StageHueSinAngle));
    u_xlat7.xyz = u_xlat6.xyz * vec3(vec3(rp_StageHueCosAngle, rp_StageHueCosAngle, rp_StageHueCosAngle)) + u_xlat7.xyz;
    u_xlat28 = dot(vec3(0.57735002, 0.57735002, 0.57735002), u_xlat6.xyz);
    u_xlat28 = u_xlat28 * 0.57735002;
    u_xlat7.xyz = vec3(u_xlat28) * u_xlat16_2.xxx + u_xlat7.xyz;
    u_xlat16_2.xzw = u_xlat7.xyz + vec3(-0.5, -0.5, -0.5);
    u_xlat16_3.x = rp_StageValue * 2.0 + -1.0;
    u_xlat16_12.xy = vec2(rp_StageSaturation, rp_StageContrast) + vec2(rp_StageSaturation, rp_StageContrast);
    u_xlat16_2.xzw = u_xlat16_2.xzw * u_xlat16_12.yyy + u_xlat16_3.xxx;
    u_xlat16_2.xzw = u_xlat16_2.xzw + vec3(0.5, 0.5, 0.5);
    u_xlat16_3.x = dot(u_xlat16_2.xzw, vec3(0.212599993, 0.715200007, 0.0722000003));
    u_xlat16_2.xzw = u_xlat16_2.xzw + (-u_xlat16_3.xxx);
    u_xlat16_2.xzw = u_xlat16_12.xxx * u_xlat16_2.xzw + u_xlat16_3.xxx;
    u_xlat5.xyz = (-u_xlat5.xyz) * vec3(u_xlat27) + u_xlat16_2.xzw;
    u_xlat5.xyz = vec3(vec3(rp_UseStageHsvc, rp_UseStageHsvc, rp_UseStageHsvc)) * u_xlat5.xyz + u_xlat6.xyz;
    u_xlat16_2.xzw = (-u_xlat5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-rp_AmbientLightColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xzw = (-u_xlat16_2.xzw) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat5.xyz + u_xlat5.xyz;
    u_xlatb5.xyz = greaterThanEqual(u_xlat5.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
    u_xlat16_8.x = (u_xlatb5.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb5.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb5.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xzw = (-u_xlat16_3.xyz) * rp_AmbientLightColor.xyz + u_xlat16_2.xzw;
    u_xlat16_3.xyz = u_xlat16_3.xyz * rp_AmbientLightColor.xyz;
    u_xlat16_2.xzw = u_xlat16_8.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat5.xyz = u_xlat16_2.xzw * vec3(rp_AmbientLightIntensity);
    u_xlat16_2.x = max(u_xlat5.z, u_xlat5.y);
    u_xlat16_2.x = max(u_xlat16_2.x, u_xlat5.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat18 = u_xlat18 * u_xlat16_2.x;
    u_xlat5.xyz = vec3(u_xlat18) * rp_StagePointLightColorArray[0].xyz + u_xlat5.xyz;
    u_xlat16_2.x = max(u_xlat5.z, u_xlat5.y);
    u_xlat16_2.x = max(u_xlat16_2.x, u_xlat5.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat9.x = u_xlat9.x * u_xlat16_2.x;
    u_xlat9.xyz = u_xlat9.xxx * rp_StagePointLightColorArray[1].xyz + u_xlat5.xyz;
    u_xlat16_2.x = max(u_xlat9.z, u_xlat9.y);
    u_xlat16_2.x = max(u_xlat9.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x + 0.5;
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat5.xyz = (-vs_TEXCOORD3.xyz) + rp_StagePointLightPositionArray[2].xyz;
    u_xlat28 = dot(u_xlat5.xyz, u_xlat5.xyz);
    u_xlat28 = u_xlat28 + (-rp_StagePointLightNearFarArray[2].y);
    u_xlat31 = (-rp_StagePointLightNearFarArray[2].y) + rp_StagePointLightNearFarArray[2].x;
    u_xlat31 = float(1.0) / u_xlat31;
    u_xlat28 = u_xlat28 * u_xlat31;
    u_xlat28 = clamp(u_xlat28, 0.0, 1.0);
    u_xlat31 = u_xlat28 * -2.0 + 3.0;
    u_xlat28 = u_xlat28 * u_xlat28;
    u_xlat28 = u_xlat28 * u_xlat31;
    u_xlat28 = u_xlat28 * u_xlat16_2.x;
    u_xlat9.xyz = vec3(u_xlat28) * rp_StagePointLightColorArray[2].xyz + u_xlat9.xyz;
    u_xlat5.xyz = u_xlat9.xyz * vec3(rp_GlobalIntensity);
    u_xlat9.xyz = (-u_xlat9.xyz) * vec3(rp_GlobalIntensity) + rp_FogColor.xyz;
    u_xlat9.xyz = vs_TEXCOORD4.xxx * u_xlat9.xyz + u_xlat5.xyz;
    u_xlat5.xyz = (-u_xlat9.xyz) + rp_HeightFogColor.xyz;
    u_xlat9.xyz = vs_TEXCOORD4.yyy * u_xlat5.xyz + u_xlat9.xyz;
    u_xlat16_2.x = max(u_xlat9.y, u_xlat9.x);
    u_xlat16_2.x = max(u_xlat9.z, u_xlat16_2.x);
    u_xlat28 = (-u_xlat16_2.x) + 1.0;
    u_xlat28 = u_xlat28 * 0.600000024 + 0.200000003;
    u_xlat0.x = u_xlat0.x * u_xlat28;
    u_xlat16_2.x = max(u_xlat16_1.y, u_xlat16_1.x);
    u_xlat16_2.x = max(u_xlat16_1.z, u_xlat16_2.x);
    u_xlat1.x = u_xlat16_2.x * 0.800000012 + 0.200000003;
    u_xlat1.x = u_xlat0.x * u_xlat1.x;
    u_xlat10.xyz = u_xlat0.xxx * vs_COLOR0.xyz;
    u_xlat10.xyz = u_xlat10.xyz * vec3(0.25, 0.25, 0.25);
    u_xlat5.xyz = (-u_xlat9.xyz) + vs_COLOR0.xyz;
    u_xlat0.xyz = u_xlat1.xxx * u_xlat5.xyz + u_xlat9.xyz;
    SV_Target0.xyz = u_xlat4.xyz * u_xlat16_11.xxx + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat16_11.xxx * u_xlat4.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(_Intensity);
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.5, 0.5, 0.5) + u_xlat10.xyz;
    SV_Target0.w = 1.0;
    u_xlat0.w = 2.0;
    SV_Target1 = u_xlat0;
    return;
}
#endif
ENDGLSL
}
Pass {
Tags { "LIGHTMODE"="SekaiBaseOver" "QUEUE"="AlphaTest" "RenderType"="Opaque" }
Blend One One, One One
BlendOp Add, Add
ColorMask RGBA
Cull Back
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
	float _Alpha;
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
uniform 	float _Alpha;
#endif
UNITY_LOCATION(1) uniform mediump sampler2D _AnimTex;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec4 vs_TEXCOORD2;
out highp vec3 vs_TEXCOORD3;
out highp vec2 vs_TEXCOORD4;
out highp vec2 vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD6;
vec4 u_xlat0;
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
bool u_xlatb0;
#else
int u_xlati0;
#endif
vec4 u_xlat1;
#if defined(INSTANCING_ON)
vec4 u_xlat2;
vec3 u_xlat3;
float u_xlat4;
float u_xlat8;
#else
vec3 u_xlat2;
float u_xlat3;
float u_xlat6;
#endif
float u_xlat9;
#if defined(INSTANCING_ON)
float u_xlat12;
int u_xlati12;
bool u_xlatb12;
float u_xlat13;
int u_xlati13;
bool u_xlatb13;
#else
int u_xlati9;
bool u_xlatb9;
float u_xlat10;
bool u_xlatb10;
#endif
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(2) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    vs_TEXCOORD1 = PropsArray[u_xlati0.x / 4]._Alpha;
    vs_COLOR0 = PropsArray[u_xlati0.x / 4]._Color;
    u_xlat8 = float(uint(gl_VertexID));
    u_xlat12 = _AnimTex_TexelSize.x * 0.5;
    u_xlat1.x = u_xlat8 * _AnimTex_TexelSize.x + u_xlat12;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati0.x / 4]._PrevStartTime);
    u_xlat8 = u_xlat8 * PropsArray[u_xlati0.x / 4]._Speed;
    u_xlat8 = u_xlat8 * _FrameRate;
    u_xlat12 = trunc(PropsArray[u_xlati0.x / 4]._PrevFrame);
    u_xlat8 = u_xlat8 / u_xlat12;
    u_xlatb12 = u_xlat8>=(-u_xlat8);
    u_xlat12 = (u_xlatb12) ? 1.0 : -1.0;
    u_xlat8 = u_xlat12 * u_xlat8;
    u_xlat8 = fract(u_xlat8);
    u_xlat8 = u_xlat8 * u_xlat12;
    u_xlati12 = int(PropsArray[u_xlati0.x / 4]._PrevFrame);
    u_xlati12 = u_xlati12 + int(0xFFFFFFFFu);
    u_xlat12 = float(u_xlati12);
    u_xlat2.xyz = trunc(vec3(PropsArray[u_xlati0.x / 4]._CurrentFrame, PropsArray[u_xlati0.x / 4]._CurrentStartFrame, PropsArray[u_xlati0.x / 4]._PrevStartFrame));
    u_xlat8 = u_xlat8 * u_xlat12 + u_xlat2.z;
    u_xlat12 = float(_TotalFrame);
    u_xlat8 = u_xlat8 / u_xlat12;
    u_xlat1.z = _AnimTex_TexelSize.y * 0.5 + u_xlat8;
    u_xlat3.xyz = textureLod(_AnimTex, u_xlat1.xz, 1.0).xyz;
    u_xlat8 = _MobAvatarCurrentTime + (-PropsArray[u_xlati0.x / 4]._CurrentStartTime);
    u_xlat9 = u_xlat8 * PropsArray[u_xlati0.x / 4]._Speed;
    u_xlat8 = u_xlat8 / PropsArray[u_xlati0.x / 4]._FadeTime;
    u_xlat8 = clamp(u_xlat8, 0.0, 1.0);
    u_xlat9 = u_xlat9 * _FrameRate;
    u_xlat9 = u_xlat9 / u_xlat2.x;
    u_xlatb13 = u_xlat9>=(-u_xlat9);
    u_xlat13 = (u_xlatb13) ? 1.0 : -1.0;
    u_xlat9 = u_xlat13 * u_xlat9;
    u_xlat9 = fract(u_xlat9);
    u_xlat9 = u_xlat9 * u_xlat13;
    u_xlati13 = int(PropsArray[u_xlati0.x / 4]._CurrentFrame);
    u_xlati13 = u_xlati13 + int(0xFFFFFFFFu);
    u_xlat13 = float(u_xlati13);
    u_xlat9 = u_xlat9 * u_xlat13 + u_xlat2.y;
    u_xlat12 = u_xlat9 / u_xlat12;
    u_xlat1.y = _AnimTex_TexelSize.y * 0.5 + u_xlat12;
    u_xlat1.xyz = textureLod(_AnimTex, u_xlat1.xy, 1.0).xyz;
    u_xlat1.xyz = (-u_xlat3.xyz) + u_xlat1.xyz;
    u_xlatb0 = 0.0<PropsArray[u_xlati0.x / 4]._FadeTime;
    u_xlat0.x = (u_xlatb0) ? u_xlat8 : 1.0;
    u_xlat0.xzw = u_xlat0.xxx * u_xlat1.xyz + u_xlat3.xyz;
#else
    vs_TEXCOORD1 = _Alpha;
    vs_COLOR0 = _Color;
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
    u_xlat0.x = float(uint(gl_VertexID));
    u_xlat9 = _AnimTex_TexelSize.x * 0.5;
    u_xlat2.x = u_xlat0.x * _AnimTex_TexelSize.x + u_xlat9;
    u_xlat1.xyw = textureLod(_AnimTex, u_xlat2.xy, 1.0).xyz;
    u_xlat0.x = _MobAvatarCurrentTime + (-_PrevStartTime);
    u_xlat0.x = u_xlat0.x * _Speed;
    u_xlat0.x = u_xlat0.x * _FrameRate;
    u_xlat9 = trunc(_PrevFrame);
    u_xlat0.x = u_xlat0.x / u_xlat9;
    u_xlatb9 = u_xlat0.x>=(-u_xlat0.x);
    u_xlat9 = (u_xlatb9) ? 1.0 : -1.0;
    u_xlat0.x = u_xlat9 * u_xlat0.x;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat0.x = u_xlat0.x * u_xlat9;
    u_xlati9 = int(_PrevFrame);
    u_xlati9 = u_xlati9 + int(0xFFFFFFFFu);
    u_xlat9 = float(u_xlati9);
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
#if defined(INSTANCING_ON)
    u_xlat0.xzw = u_xlat0.xzw * u_xlat1.xyz + _MinValue.xyz;
    u_xlat1 = u_xlat0.zzzz * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * u_xlat0.wwww + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    vs_TEXCOORD2 = u_xlat1;
    u_xlat0.xzw = in_POSITION0.yyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1].xyz;
    u_xlat0.xzw = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0].xyz * in_POSITION0.xxx + u_xlat0.xzw;
    u_xlat0.xzw = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2].xyz * in_POSITION0.zzz + u_xlat0.xzw;
    u_xlat0.xyz = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3].xyz * in_POSITION0.www + u_xlat0.xzw;
    vs_TEXCOORD3.xyz = u_xlat0.xyz;
    u_xlat12 = (-rp_FogFactor.xxxy.w) * u_xlat1.z + rp_FogFactor.xxxy.z;
    u_xlat12 = clamp(u_xlat12, 0.0, 1.0);
    gl_Position = u_xlat1;
    u_xlat12 = (-u_xlat12) + 1.0;
    vs_TEXCOORD4.x = u_xlat12 * rp_FogColor.w;
    u_xlat1.xyz = u_xlat0.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat12 = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat12 = u_xlat12 + -36.0;
    u_xlat12 = max(u_xlat12, 0.00100000005);
    vs_TEXCOORD5.x = 6.65999985 / u_xlat12;
    u_xlat0.xzw = u_xlat0.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat4 = u_xlat0.y + (-rp_HeightFogFactor.x);
    u_xlat4 = u_xlat4 * rp_HeightFogFactor.y;
    u_xlat4 = clamp(u_xlat4, 0.0, 1.0);
    vs_TEXCOORD4.y = u_xlat4 * rp_HeightFogColor.w;
    u_xlat0.x = dot(u_xlat0.xzw, u_xlat0.xzw);
#else
    u_xlat0.xyz = u_xlat0.xyz * u_xlat1.xyz + _MinValue.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD2 = u_xlat0;
    u_xlat1.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = u_xlat1.xyz;
    u_xlat10 = (-rp_FogFactor.xxxy.w) * u_xlat0.z + rp_FogFactor.xxxy.z;
    u_xlat10 = clamp(u_xlat10, 0.0, 1.0);
    gl_Position = u_xlat0;
    u_xlat0.x = (-u_xlat10) + 1.0;
    vs_TEXCOORD4.x = u_xlat0.x * rp_FogColor.w;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityStagePosition.xyz);
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat0.x = u_xlat0.x + -36.0;
#endif
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#if !defined(INSTANCING_ON)
    vs_TEXCOORD5.x = 6.65999985 / u_xlat0.x;
    u_xlat0.xyz = u_xlat1.xyz + (-rp_AvatarVisibilityPlayerPosition.xyz);
    u_xlat9 = u_xlat1.y + (-rp_HeightFogFactor.x);
    u_xlat9 = u_xlat9 * rp_HeightFogFactor.y;
    u_xlat9 = clamp(u_xlat9, 0.0, 1.0);
    vs_TEXCOORD4.y = u_xlat9 * rp_HeightFogColor.w;
    u_xlat0.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
#endif
    vs_TEXCOORD5.y = float(1.0) / u_xlat0.x;
    vs_TEXCOORD6.xyz = in_POSITION0.xyz;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _DitherTex;
in highp float vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(0.25, 0.25);
    u_xlat16_0 = texture(_DitherTex, u_xlat0.xy).x;
    u_xlat0.x = (-u_xlat16_0) + vs_TEXCOORD1;
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
    SV_Target0 = vec4(0.100000001, 0.100000001, 0.100000001, 1.0);
    return;
}
#endif
ENDGLSL
}
}
}
