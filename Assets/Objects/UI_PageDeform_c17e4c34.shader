// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "UI/PageDeform"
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
_Page ("Current Page", Float) = 0
_Tilt ("Tilt when Flip", Range(0,1)) = 0.5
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
Cull Back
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
uniform 	float _Page;
uniform 	vec4 hlslcc_mtx4x4_Canvas2Local[4];
uniform 	vec4 hlslcc_mtx4x4_Local2Canvas[4];
uniform 	float _Tilt;
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD2;
out highp vec4 vs_TEXCOORD1;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
float u_xlat2;
vec4 u_xlat3;
float u_xlat4;
float u_xlat5;
float u_xlat6;
float u_xlat8;
bool u_xlatb8;
float u_xlat10;
int u_xlati10;
float u_xlat12;
float u_xlat14;
int u_xlati14;
void main()
{
    u_xlat0.x = floor(_Page);
    u_xlat4 = u_xlat0.x + 0.5;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4_Canvas2Local[1];
    u_xlat1 = hlslcc_mtx4x4_Canvas2Local[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4_Canvas2Local[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4_Canvas2Local[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat8 = u_xlat1.x + -0.5;
    u_xlatb0 = u_xlat0.x>=u_xlat8;
    u_xlat0.xz = (bool(u_xlatb0)) ? vec2(-1.0, -0.5) : vec2(1.0, 0.5);
    u_xlat4 = u_xlat0.z + u_xlat4;
    u_xlat4 = (-u_xlat4) + u_xlat1.x;
    u_xlat8 = u_xlat0.x * (-u_xlat4);
    u_xlatb8 = u_xlat8>=0.0;
    u_xlat8 = u_xlatb8 ? 1.0 : float(0.0);
    u_xlat12 = u_xlat1.y * _Tilt;
    u_xlat1.x = fract(_Page);
    u_xlat12 = dot(vec2(u_xlat12), u_xlat1.xx);
    u_xlat2 = (-u_xlat1.x) + 1.0;
    u_xlat6 = u_xlat12 * u_xlat2 + u_xlat1.x;
    u_xlat12 = u_xlat12 * u_xlat2;
    u_xlat2 = u_xlat6 * 2.0 + -1.0;
    u_xlat2 = u_xlat0.x * u_xlat2 + -1.0;
    u_xlat2 = u_xlat8 * u_xlat2 + 1.0;
    u_xlat8 = u_xlat0.x * u_xlat8;
    u_xlat2 = u_xlat4 * u_xlat2;
    u_xlati10 = int((0.0<u_xlat2) ? 0xFFFFFFFFu : uint(0));
    u_xlati14 = int((u_xlat2<0.0) ? 0xFFFFFFFFu : uint(0));
    u_xlat2 = min(abs(u_xlat2), 0.5);
    u_xlati10 = (-u_xlati10) + u_xlati14;
    u_xlat10 = float(u_xlati10);
    u_xlat2 = u_xlat2 * u_xlat10;
    u_xlat10 = u_xlat6 + u_xlat6;
    u_xlat14 = (-u_xlat6) + 1.0;
    u_xlat6 = u_xlat6 * u_xlat14 + 1.0;
    u_xlat10 = u_xlat14 * u_xlat10;
    u_xlat10 = u_xlat4 * u_xlat10;
    u_xlat10 = (-u_xlat8) * u_xlat10 + 1.0;
    u_xlat8 = u_xlat8 * (-u_xlat4);
    u_xlat8 = u_xlat8 * 10.0;
    u_xlat5 = u_xlat1.y * u_xlat10;
    u_xlat3 = vec4(u_xlat5) * hlslcc_mtx4x4_Local2Canvas[1];
    u_xlat3 = hlslcc_mtx4x4_Local2Canvas[0] * vec4(u_xlat2) + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4_Local2Canvas[2] * u_xlat1.zzzz + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4_Local2Canvas[3] * u_xlat1.wwww + u_xlat3;
    u_xlat12 = u_xlat12 / u_xlat6;
    u_xlat12 = u_xlat12 + u_xlat1.x;
    u_xlat12 = (-u_xlat12) * 2.0 + 1.0;
    u_xlat4 = u_xlat4 * 2.0 + (-u_xlat12);
    vs_TEXCOORD2 = u_xlat4 * u_xlat0.x + u_xlat8;
    u_xlat0 = u_xlat3.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat3.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * u_xlat3.zzzz + u_xlat0;
    vs_TEXCOORD1 = u_xlat3;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
in highp float vs_TEXCOORD2;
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
#if defined(UNITY_UI_ALPHACLIP)
vec4 u_xlat0;
#if defined(UNITY_UI_CLIP_RECT)
bvec4 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump float u_xlat16_2;
float u_xlat10;
bool u_xlatb10;
#else
mediump vec4 u_xlat16_0;
bool u_xlatb0;
mediump float u_xlat16_1;
float u_xlat2;
bool u_xlatb2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec4 u_xlat0;
bvec4 u_xlatb0;
#else
float u_xlat0;
bool u_xlatb0;
#endif
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat7;
#endif
#endif
void main()
{
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.x = vs_TEXCOORD2<0.0;
    if(u_xlatb0.x){discard;}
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
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlatb10 = u_xlat16_2<0.0;
    if(u_xlatb10){discard;}
    u_xlat10 = vs_TEXCOORD2 * 2.0 + 0.5;
    u_xlat10 = min(u_xlat10, 1.0);
    u_xlat0.xyz = vec3(u_xlat10) * u_xlat1.xyz;
#else
    u_xlatb0 = vs_TEXCOORD2<0.0;
    if(u_xlatb0){discard;}
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 + _TextureSampleAdd;
    u_xlat16_1 = u_xlat0.w * vs_COLOR0.w + -0.00100000005;
    u_xlat0 = u_xlat0 * vs_COLOR0;
    u_xlatb2 = u_xlat16_1<0.0;
    if(u_xlatb2){discard;}
    u_xlat2 = vs_TEXCOORD2 * 2.0 + 0.5;
    u_xlat2 = min(u_xlat2, 1.0);
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat2);
#endif
    SV_Target0 = u_xlat0;
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0.x = vs_TEXCOORD2<0.0;
    if(u_xlatb0.x){discard;}
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlatb0.zw = greaterThanEqual(_ClipRect.zzzw, vs_TEXCOORD1.xxxy).zw;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
    u_xlat0.z = u_xlatb0.z ? float(1.0) : 0.0;
    u_xlat0.w = u_xlatb0.w ? float(1.0) : 0.0;
;
    u_xlat0.xy = u_xlat0.zw * u_xlat0.xy;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
#else
    u_xlatb0 = vs_TEXCOORD2<0.0;
    if(u_xlatb0){discard;}
    u_xlat0 = vs_TEXCOORD2 * 2.0 + 0.5;
    u_xlat0 = min(u_xlat0, 1.0);
#endif
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat1 = u_xlat1 * vs_COLOR0;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.w = u_xlat0.x * u_xlat1.w;
    u_xlat7 = vs_TEXCOORD2 * 2.0 + 0.5;
    u_xlat7 = min(u_xlat7, 1.0);
    u_xlat0.xyz = vec3(u_xlat7) * u_xlat1.xyz;
    SV_Target0 = u_xlat0;
#else
    u_xlat1.xyz = vec3(u_xlat0) * u_xlat1.xyz;
    SV_Target0 = u_xlat1;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
