// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/VirtualLive/Penlight-Color"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_LightColor ("LightColor", Color) = (1,1,1,1)
_Intensity ("Intensity", Range(0,1)) = 0.5
_Alpha ("Alpha", Range(0,1)) = 1
}
SubShader {
Tags { "RenderType"="Opaque" }
LOD 0
Pass {
Tags { "RenderType"="Opaque" }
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
uniform 	vec4 _MainTex_ST;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	mediump vec4 _LightColor;
	float _Intensity;
	float _Alpha;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	mediump vec4 _LightColor;
#endif
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#endif
vec4 u_xlat0;
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(3) & int(0x1F)), u_xlati0.x << (int(1) & int(0x1F)));
    vs_TEXCOORD1 = PropsArray[u_xlati0.y / 2]._LightColor;
    vs_SV_InstanceID0 =  uint(gl_InstanceID);
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
#else
    vs_TEXCOORD1 = _LightColor;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
#endif
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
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
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
struct PropsArray_Type {
	mediump vec4 _LightColor;
	float _Intensity;
	float _Alpha;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	float _Intensity;
uniform 	float _Alpha;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _DitherTex;
in highp vec2 vs_TEXCOORD0;
in highp vec4 vs_TEXCOORD1;
#if defined(INSTANCING_ON)
flat in highp uint vs_SV_InstanceID0;
#endif
layout(location = 0) out highp vec4 SV_Target0;
layout(location = 1) out highp vec4 SV_Target1;
layout(location = 2) out highp vec4 SV_Target2;
#if defined(INSTANCING_ON)
vec4 u_xlat0;
#else
vec3 u_xlat0;
#endif
mediump float u_xlat16_0;
bool u_xlatb0;
mediump vec4 u_xlat16_1;
#if defined(INSTANCING_ON)
int u_xlati2;
#endif
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(0.25, 0.25);
    u_xlat16_0 = texture(_DitherTex, u_xlat0.xy).x;
#if defined(INSTANCING_ON)
    u_xlati2 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlati2 = int(u_xlati2 << (1 & int(0x1F)));
    u_xlat0.x = (-u_xlat16_0) + PropsArray[u_xlati2 / 2]._Alpha;
#else
    u_xlat0.x = (-u_xlat16_0) + _Alpha;
#endif
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
#if defined(INSTANCING_ON)
    u_xlat0.xzw = vs_TEXCOORD1.xyz + vec3(-1.0, -1.0, -1.0);
#else
    u_xlat0.xyz = vs_TEXCOORD1.xyz + vec3(-1.0, -1.0, -1.0);
#endif
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
#if defined(INSTANCING_ON)
    u_xlat0.xzw = u_xlat16_1.www * u_xlat0.xzw + vec3(1.0, 1.0, 1.0);
    u_xlat0.xzw = u_xlat0.xzw * u_xlat16_1.xyz;
    SV_Target0.xyz = u_xlat0.xzw;
    SV_Target2.xyz = u_xlat0.xzw * vec3(PropsArray[u_xlati2 / 2]._Intensity);
    SV_Target2.w = PropsArray[u_xlati2 / 2]._Intensity;
#else
    u_xlat0.xyz = u_xlat16_1.www * u_xlat0.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_1.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target2.xyz = u_xlat0.xyz * vec3(_Intensity);
#endif
    SV_Target0.w = 1.0;
    SV_Target1 = vec4(0.0, 0.0, 0.0, 1.0);
#if !defined(INSTANCING_ON)
    SV_Target2.w = _Intensity;
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Tags { "LIGHTMODE"="SekaiBase" "RenderType"="Opaque" }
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
uniform 	vec4 _MainTex_ST;
#if defined(INSTANCING_ON)
struct unity_Builtins0Array_Type {
	vec4 hlslcc_mtx4x4unity_ObjectToWorldArray[4];
	vec4 hlslcc_mtx4x4unity_WorldToObjectArray[4];
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDraw0 {
#endif
	UNITY_UNIFORM unity_Builtins0Array_Type                unity_Builtins0Array[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
struct PropsArray_Type {
	mediump vec4 _LightColor;
	float _Intensity;
	float _Alpha;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	mediump vec4 _LightColor;
#endif
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
#if defined(INSTANCING_ON)
flat out highp uint vs_SV_InstanceID0;
#endif
vec4 u_xlat0;
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(3) & int(0x1F)), u_xlati0.x << (int(1) & int(0x1F)));
    vs_TEXCOORD1 = PropsArray[u_xlati0.y / 2]._LightColor;
    vs_SV_InstanceID0 =  uint(gl_InstanceID);
    u_xlat1 = in_POSITION0.yyyy * unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat0 = u_xlat1 + unity_Builtins0Array[u_xlati0.x / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
#else
    vs_TEXCOORD1 = _LightColor;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
#endif
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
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
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
struct PropsArray_Type {
	mediump vec4 _LightColor;
	float _Intensity;
	float _Alpha;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityInstancing_Props {
#endif
	UNITY_UNIFORM PropsArray_Type                PropsArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
uniform 	float _Intensity;
uniform 	float _Alpha;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _DitherTex;
in highp vec2 vs_TEXCOORD0;
in highp vec4 vs_TEXCOORD1;
#if defined(INSTANCING_ON)
flat in highp uint vs_SV_InstanceID0;
#endif
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
vec4 u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
#if defined(INSTANCING_ON)
vec4 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#if defined(INSTANCING_ON)
int u_xlati2;
#endif
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
    u_xlat0.xy = hlslcc_FragCoord.xy * vec2(0.25, 0.25);
    u_xlat16_0 = texture(_DitherTex, u_xlat0.xy).x;
#if defined(INSTANCING_ON)
    u_xlati2 = int(vs_SV_InstanceID0) + unity_BaseInstanceID;
    u_xlati2 = int(u_xlati2 << (1 & int(0x1F)));
    u_xlat0.x = (-u_xlat16_0) + PropsArray[u_xlati2 / 2]._Alpha;
#else
    u_xlat0.x = (-u_xlat16_0) + _Alpha;
#endif
    u_xlatb0 = u_xlat0.x<0.0;
    if(u_xlatb0){discard;}
#if defined(INSTANCING_ON)
    u_xlat0.xzw = vs_TEXCOORD1.xyz + vec3(-1.0, -1.0, -1.0);
#else
    u_xlat0.xyz = vs_TEXCOORD1.xyz + vec3(-1.0, -1.0, -1.0);
#endif
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
#if defined(INSTANCING_ON)
    u_xlat0.xzw = u_xlat16_1.www * u_xlat0.xzw + vec3(1.0, 1.0, 1.0);
    u_xlat0.xzw = u_xlat0.xzw * u_xlat16_1.xyz;
    SV_Target0.xyz = u_xlat0.xzw;
    u_xlat1.xyz = u_xlat0.xzw * vec3(PropsArray[u_xlati2 / 2]._Intensity);
    u_xlat1.w = PropsArray[u_xlati2 / 2]._Intensity;
    u_xlat0 = u_xlat1 * vec4(0.300000012, 0.300000012, 0.300000012, 0.300000012);
#else
    u_xlat0.xyz = u_xlat16_1.www * u_xlat0.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat16_1.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(_Intensity);
    SV_Target0.w = 1.0;
    u_xlat0.w = _Intensity;
    u_xlat0 = u_xlat0 * vec4(0.300000012, 0.300000012, 0.300000012, 0.300000012);
#endif
    SV_Target1 = u_xlat0;
#if defined(INSTANCING_ON)
    SV_Target0.w = 1.0;
#endif
    return;
}
#endif
ENDGLSL
}
}
Fallback "Legacy Shaders/VertexLit"
}
