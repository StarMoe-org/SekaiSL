// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/Live/Sprites/Default"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
_Color ("Tint", Color) = (1,1,1,1)
[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
[HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
[HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
[PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
[PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Off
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
#pragma multi_compile _ ETC1_EXTERNAL_ALPHA
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ PIXELSNAP_ON
#ifdef VERTEX
#version 300 es
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
#else
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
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
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
#else
#if defined(INSTANCING_ON)
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#else
uniform 	mediump vec4 _RendererColor;
uniform 	mediump vec2 _Flip;
#endif
#else
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#else
uniform 	mediump vec4 _RendererColor;
uniform 	mediump vec2 _Flip;
#endif
#endif
uniform 	mediump vec4 _Color;
#if defined(ETC1_EXTERNAL_ALPHA)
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
struct PerDrawSpriteArray_Type {
	mediump vec4 unity_SpriteRendererColorArray;
	mediump vec2 unity_SpriteFlipArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDrawSprite {
#endif
	UNITY_UNIFORM PerDrawSpriteArray_Type                PerDrawSpriteArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#else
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
struct PerDrawSpriteArray_Type {
	mediump vec4 unity_SpriteRendererColorArray;
	mediump vec2 unity_SpriteFlipArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDrawSprite {
#endif
	UNITY_UNIFORM PerDrawSpriteArray_Type                PerDrawSpriteArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#endif
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
#else
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
#endif
vec4 u_xlat1;
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
vec4 u_xlat2;
#if defined(PIXELSNAP_ON)
vec2 u_xlat3;
#endif
vec2 u_xlat6;
#endif
#else
#if defined(INSTANCING_ON)
vec4 u_xlat2;
#if defined(PIXELSNAP_ON)
vec2 u_xlat3;
#endif
vec2 u_xlat6;
#endif
#endif
void main()
{
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(1) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    u_xlat6.xy = in_POSITION0.xy * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteFlipArray.xy;
    u_xlat1 = u_xlat6.yyyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat6.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
#if defined(PIXELSNAP_ON)
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat3.xy = u_xlat1.xy / u_xlat1.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat3.xy = u_xlat3.xy * u_xlat1.xy;
    u_xlat3.xy = roundEven(u_xlat3.xy);
    u_xlat3.xy = u_xlat3.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat1.ww * u_xlat3.xy;
    gl_Position.zw = u_xlat1.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
#endif
    u_xlat1 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat1 * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteRendererColorArray;
#else
    u_xlat0.xy = in_POSITION0.xy * _Flip.xy;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#if defined(PIXELSNAP_ON)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0.xy = u_xlat0.xy / u_xlat0.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * u_xlat1.xy;
    u_xlat0.xy = roundEven(u_xlat0.xy);
    u_xlat0.xy = u_xlat0.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat0.ww * u_xlat0.xy;
    gl_Position.zw = u_xlat0.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
    u_xlat0 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat0 * _RendererColor;
#endif
#else
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(1) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    u_xlat6.xy = in_POSITION0.xy * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteFlipArray.xy;
    u_xlat1 = u_xlat6.yyyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat6.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
#if defined(PIXELSNAP_ON)
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat3.xy = u_xlat1.xy / u_xlat1.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat3.xy = u_xlat3.xy * u_xlat1.xy;
    u_xlat3.xy = roundEven(u_xlat3.xy);
    u_xlat3.xy = u_xlat3.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat1.ww * u_xlat3.xy;
    gl_Position.zw = u_xlat1.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
#endif
    u_xlat1 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat1 * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteRendererColorArray;
#else
    u_xlat0.xy = in_POSITION0.xy * _Flip.xy;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#if defined(PIXELSNAP_ON)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0.xy = u_xlat0.xy / u_xlat0.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * u_xlat1.xy;
    u_xlat0.xy = roundEven(u_xlat0.xy);
    u_xlat0.xy = u_xlat0.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat0.ww * u_xlat0.xy;
    gl_Position.zw = u_xlat0.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
    u_xlat0 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat0 * _RendererColor;
#endif
#endif
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#if defined(ETC1_EXTERNAL_ALPHA)
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
#if defined(ETC1_EXTERNAL_ALPHA)
uniform 	float _EnableExternalAlpha;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
#if defined(ETC1_EXTERNAL_ALPHA)
UNITY_LOCATION(1) uniform mediump sampler2D _AlphaTex;
#endif
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out highp vec4 SV_Target0;
layout(location = 1) out highp vec4 SV_Target1;
layout(location = 2) out highp vec4 SV_Target2;
#if defined(ETC1_EXTERNAL_ALPHA)
float u_xlat0;
#endif
mediump vec4 u_xlat16_0;
#if defined(ETC1_EXTERNAL_ALPHA)
mediump vec4 u_xlat16_1;
#endif
void main()
{
#if defined(ETC1_EXTERNAL_ALPHA)
    u_xlat16_0.x = texture(_AlphaTex, vs_TEXCOORD0.xy).x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0.x + (-u_xlat16_1.w);
    u_xlat16_1.w = _EnableExternalAlpha * u_xlat0 + u_xlat16_1.w;
    u_xlat16_0 = u_xlat16_1 * vs_COLOR0;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_0 = u_xlat16_0 * vs_COLOR0;
#endif
    SV_Target0.xyz = u_xlat16_0.www * u_xlat16_0.xyz;
    SV_Target0.w = u_xlat16_0.w;
    SV_Target1 = vec4(0.0, 0.0, 0.0, 0.0);
    SV_Target2 = vec4(0.0, 0.0, 0.0, 1.0);
    return;
}
#endif
ENDGLSL
}
Pass {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="SekaiBlend" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Off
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
#pragma multi_compile _ ETC1_EXTERNAL_ALPHA
#pragma multi_compile _ INSTANCING_ON
#pragma multi_compile _ PIXELSNAP_ON
#ifdef VERTEX
#version 300 es
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
#endif
#else
#if defined(INSTANCING_ON)
#ifndef UNITY_RUNTIME_INSTANCING_ARRAY_SIZE
	#define UNITY_RUNTIME_INSTANCING_ARRAY_SIZE 2
#endif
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
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
#else
#if defined(INSTANCING_ON)
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
#else
#if defined(PIXELSNAP_ON)
uniform 	vec4 _ScreenParams;
#endif
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
#endif
#endif
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#else
uniform 	mediump vec4 _RendererColor;
uniform 	mediump vec2 _Flip;
#endif
#else
#if defined(INSTANCING_ON)
uniform 	int unity_BaseInstanceID;
#else
uniform 	mediump vec4 _RendererColor;
uniform 	mediump vec2 _Flip;
#endif
#endif
uniform 	mediump vec4 _Color;
#if defined(ETC1_EXTERNAL_ALPHA)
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
struct PerDrawSpriteArray_Type {
	mediump vec4 unity_SpriteRendererColorArray;
	mediump vec2 unity_SpriteFlipArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDrawSprite {
#endif
	UNITY_UNIFORM PerDrawSpriteArray_Type                PerDrawSpriteArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#else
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
struct PerDrawSpriteArray_Type {
	mediump vec4 unity_SpriteRendererColorArray;
	mediump vec2 unity_SpriteFlipArray;
};
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityInstancing_PerDrawSprite {
#endif
	UNITY_UNIFORM PerDrawSpriteArray_Type                PerDrawSpriteArray[UNITY_RUNTIME_INSTANCING_ARRAY_SIZE];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#endif
#endif
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
vec4 u_xlat0;
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
#else
#if defined(INSTANCING_ON)
ivec2 u_xlati0;
#endif
#endif
vec4 u_xlat1;
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
vec4 u_xlat2;
#if defined(PIXELSNAP_ON)
vec2 u_xlat3;
#endif
vec2 u_xlat6;
#endif
#else
#if defined(INSTANCING_ON)
vec4 u_xlat2;
#if defined(PIXELSNAP_ON)
vec2 u_xlat3;
#endif
vec2 u_xlat6;
#endif
#endif
void main()
{
#if defined(ETC1_EXTERNAL_ALPHA)
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(1) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    u_xlat6.xy = in_POSITION0.xy * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteFlipArray.xy;
    u_xlat1 = u_xlat6.yyyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat6.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
#if defined(PIXELSNAP_ON)
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat3.xy = u_xlat1.xy / u_xlat1.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat3.xy = u_xlat3.xy * u_xlat1.xy;
    u_xlat3.xy = roundEven(u_xlat3.xy);
    u_xlat3.xy = u_xlat3.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat1.ww * u_xlat3.xy;
    gl_Position.zw = u_xlat1.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
#endif
    u_xlat1 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat1 * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteRendererColorArray;
#else
    u_xlat0.xy = in_POSITION0.xy * _Flip.xy;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#if defined(PIXELSNAP_ON)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0.xy = u_xlat0.xy / u_xlat0.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * u_xlat1.xy;
    u_xlat0.xy = roundEven(u_xlat0.xy);
    u_xlat0.xy = u_xlat0.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat0.ww * u_xlat0.xy;
    gl_Position.zw = u_xlat0.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
    u_xlat0 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat0 * _RendererColor;
#endif
#else
#if defined(INSTANCING_ON)
    u_xlati0.x = gl_InstanceID + unity_BaseInstanceID;
    u_xlati0.xy = ivec2(u_xlati0.x << (int(1) & int(0x1F)), u_xlati0.x << (int(3) & int(0x1F)));
    u_xlat6.xy = in_POSITION0.xy * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteFlipArray.xy;
    u_xlat1 = u_xlat6.yyyy * unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[1];
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[0] * u_xlat6.xxxx + u_xlat1;
    u_xlat1 = unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + unity_Builtins0Array[u_xlati0.y / 8].hlslcc_mtx4x4unity_ObjectToWorldArray[3];
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat2;
#if defined(PIXELSNAP_ON)
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
    u_xlat3.xy = u_xlat1.xy / u_xlat1.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat3.xy = u_xlat3.xy * u_xlat1.xy;
    u_xlat3.xy = roundEven(u_xlat3.xy);
    u_xlat3.xy = u_xlat3.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat1.ww * u_xlat3.xy;
    gl_Position.zw = u_xlat1.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat2;
#endif
    u_xlat1 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat1 * PerDrawSpriteArray[u_xlati0.x / 2].unity_SpriteRendererColorArray;
#else
    u_xlat0.xy = in_POSITION0.xy * _Flip.xy;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
#if defined(PIXELSNAP_ON)
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0.xy = u_xlat0.xy / u_xlat0.ww;
    u_xlat1.xy = _ScreenParams.xy * vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * u_xlat1.xy;
    u_xlat0.xy = roundEven(u_xlat0.xy);
    u_xlat0.xy = u_xlat0.xy / u_xlat1.xy;
    gl_Position.xy = u_xlat0.ww * u_xlat0.xy;
    gl_Position.zw = u_xlat0.zw;
#else
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
#endif
    u_xlat0 = in_COLOR0 * _Color;
    u_xlat0 = u_xlat0 * _RendererColor;
#endif
#endif
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#if defined(ETC1_EXTERNAL_ALPHA)
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
#if defined(ETC1_EXTERNAL_ALPHA)
uniform 	float _EnableExternalAlpha;
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
#if defined(ETC1_EXTERNAL_ALPHA)
UNITY_LOCATION(1) uniform mediump sampler2D _AlphaTex;
#endif
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(ETC1_EXTERNAL_ALPHA)
float u_xlat0;
#endif
mediump vec4 u_xlat16_0;
#if defined(ETC1_EXTERNAL_ALPHA)
mediump vec4 u_xlat16_1;
#endif
void main()
{
#if defined(ETC1_EXTERNAL_ALPHA)
    u_xlat16_0.x = texture(_AlphaTex, vs_TEXCOORD0.xy).x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0.x + (-u_xlat16_1.w);
    u_xlat16_1.w = _EnableExternalAlpha * u_xlat0 + u_xlat16_1.w;
    u_xlat16_0 = u_xlat16_1 * vs_COLOR0;
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_0 = u_xlat16_0 * vs_COLOR0;
#endif
    SV_Target0.xyz = u_xlat16_0.www * u_xlat16_0.xyz;
    SV_Target0.w = u_xlat16_0.w;
    return;
}
#endif
ENDGLSL
}
}
}
