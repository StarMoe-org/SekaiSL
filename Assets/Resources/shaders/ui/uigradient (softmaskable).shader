// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sekai/UI/UIGradient (SoftMaskable)"
{
Properties {
_MainTex ("Sprite Texture", 2D) = "white" {}
_GradientTex ("Gradient Texture", 2D) = "white" {}
_Angle ("Angle", Range(0,360)) = 0
_Color ("Tint", Color) = (1,1,1,1)
_StencilComp ("Stencil Comparison", Float) = 8
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Name "Default"
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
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
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _Color;
uniform 	vec4 _ClipRect;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out mediump vec4 vs_TEXCOORD2;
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
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    gl_Position = u_xlat0;
    u_xlat1 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat1;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    vs_TEXCOORD1 = in_POSITION0;
    u_xlat0.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat0.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.ww / abs(u_xlat0.xy);
    u_xlat0.xy = vec2(_UIMaskSoftnessX, _UIMaskSoftnessY) * vec2(0.25, 0.25) + abs(u_xlat0.xy);
    u_xlat0.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat1 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat1 = min(u_xlat1, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat1.xy = in_POSITION0.xy * vec2(2.0, 2.0) + (-u_xlat1.xy);
    u_xlat0.xy = (-u_xlat1.zw) + u_xlat1.xy;
    vs_TEXCOORD2 = u_xlat0;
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
uniform 	mediump vec4 _MaskInteraction;
uniform 	float _Angle;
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
UNITY_LOCATION(1) uniform mediump sampler2D _GradientTex;
UNITY_LOCATION(2) uniform mediump sampler2D _SoftMaskTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD2;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
in mediump vec4 vs_TEXCOORD2;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(UNITY_UI_ALPHACLIP)
vec2 u_xlat0;
#endif
mediump vec4 u_xlat16_0;
#if defined(UNITY_UI_ALPHACLIP)
vec4 u_xlat1;
#else
vec2 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#if defined(UNITY_UI_ALPHACLIP)
bool u_xlatb1;
vec2 u_xlat2;
#else
vec4 u_xlat2;
#endif
mediump vec4 u_xlat16_2;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
mediump vec2 u_xlat16_3;
mediump vec4 u_xlat16_4;
mediump float u_xlat16_8;
#else
mediump vec4 u_xlat16_3;
#endif
#else
vec2 u_xlat3;
vec2 u_xlat4;
mediump vec2 u_xlat16_5;
#endif
void main()
{
vec4 hlslcc_FragCoord = vec4(gl_FragCoord.xyz, 1.0/gl_FragCoord.w);
#if defined(UNITY_UI_ALPHACLIP)
    u_xlat0.x = _Angle * 0.0174532942;
    u_xlat1.x = cos(u_xlat0.x);
    u_xlat0.x = sin(u_xlat0.x);
    u_xlat2.x = (-u_xlat0.x);
    u_xlat1.y = u_xlat0.x;
    u_xlat2.y = u_xlat1.x;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat16_3.y = dot(u_xlat0.xy, u_xlat2.xy);
    u_xlat16_3.x = dot(u_xlat0.xy, u_xlat1.xy);
    u_xlat16_3.xy = u_xlat16_3.xy + vec2(0.5, 0.5);
    u_xlat16_0 = texture(_GradientTex, u_xlat16_3.xy);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat1 = u_xlat1 * vs_COLOR0;
#if !defined(UNITY_UI_CLIP_RECT)
    u_xlat16_3.x = u_xlat1.w * u_xlat16_0.w + -0.00100000005;
#endif
    u_xlat16_0 = u_xlat16_0 * u_xlat1;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat1.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat1.xy = u_xlat1.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat1.xy = u_xlat1.xy * vs_TEXCOORD2.zw;
    u_xlat1.xy = clamp(u_xlat1.xy, 0.0, 1.0);
    u_xlat16_3.x = u_xlat1.y * u_xlat1.x;
    u_xlat16_8 = u_xlat16_0.w * u_xlat16_3.x + -0.00100000005;
    u_xlat16_3.x = u_xlat16_0.w * u_xlat16_3.x;
    u_xlatb1 = u_xlat16_8<0.0;
#else
    u_xlatb1 = u_xlat16_3.x<0.0;
#endif
    if(u_xlatb1){discard;}
    u_xlat16_1 = _MaskInteraction + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat2.xy = hlslcc_FragCoord.xy / _ScreenParams.xy;
    u_xlat16_2 = texture(_SoftMaskTex, u_xlat2.xy);
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_4 = u_xlat16_2 * vec4(-2.0, -2.0, -2.0, -2.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_4 + u_xlat16_2;
#else
    u_xlat16_3 = u_xlat16_2 * vec4(-2.0, -2.0, -2.0, -2.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_3 + u_xlat16_2;
#endif
    u_xlat16_1 = u_xlat16_1 + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat16_1 = _MaskInteraction * u_xlat16_1 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat16_8 = u_xlat16_1.y * u_xlat16_1.x;
    u_xlat16_8 = u_xlat16_1.z * u_xlat16_8;
    u_xlat16_8 = u_xlat16_1.w * u_xlat16_8;
    u_xlat2.x = u_xlat16_8 * u_xlat16_3.x;
#else
    u_xlat16_3.x = u_xlat16_1.y * u_xlat16_1.x;
    u_xlat16_3.x = u_xlat16_1.z * u_xlat16_3.x;
    u_xlat16_3.x = u_xlat16_1.w * u_xlat16_3.x;
    u_xlat2.x = u_xlat16_0.w * u_xlat16_3.x;
#endif
    SV_Target0.xyz = u_xlat16_0.xyz * u_xlat2.xxx;
    SV_Target0.w = u_xlat2.x;
#else
    u_xlat16_0 = _MaskInteraction + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat1.xy = hlslcc_FragCoord.xy / _ScreenParams.xy;
    u_xlat16_1 = texture(_SoftMaskTex, u_xlat1.xy);
    u_xlat16_2 = u_xlat16_1 * vec4(-2.0, -2.0, -2.0, -2.0) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_0 = u_xlat16_0 * u_xlat16_2 + u_xlat16_1;
    u_xlat16_0 = u_xlat16_0 + vec4(-1.0, -1.0, -1.0, -1.0);
    u_xlat16_0 = _MaskInteraction * u_xlat16_0 + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat16_0 = clamp(u_xlat16_0, 0.0, 1.0);
    u_xlat16_0.x = u_xlat16_0.y * u_xlat16_0.x;
    u_xlat16_0.x = u_xlat16_0.z * u_xlat16_0.x;
    u_xlat16_0.x = u_xlat16_0.w * u_xlat16_0.x;
    u_xlat1.x = _Angle * 0.0174532942;
    u_xlat3.x = cos(u_xlat1.x);
    u_xlat1.x = sin(u_xlat1.x);
    u_xlat4.x = (-u_xlat1.x);
    u_xlat3.y = u_xlat1.x;
    u_xlat4.y = u_xlat3.x;
    u_xlat1.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat16_2.y = dot(u_xlat1.xy, u_xlat4.xy);
    u_xlat16_2.x = dot(u_xlat1.xy, u_xlat3.xy);
    u_xlat16_5.xy = u_xlat16_2.xy + vec2(0.5, 0.5);
    u_xlat16_1 = texture(_GradientTex, u_xlat16_5.xy);
    u_xlat16_2 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat2 = u_xlat16_2 + _TextureSampleAdd;
    u_xlat2 = u_xlat2 * vs_COLOR0;
    u_xlat16_1 = u_xlat16_1 * u_xlat2;
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat3.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat3.xy = u_xlat3.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat3.xy = u_xlat3.xy * vs_TEXCOORD2.zw;
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat16_5.x = u_xlat3.y * u_xlat3.x;
    u_xlat16_5.x = u_xlat16_5.x * u_xlat16_1.w;
    u_xlat3.x = u_xlat16_0.x * u_xlat16_5.x;
#else
    u_xlat3.x = u_xlat16_0.x * u_xlat16_1.w;
#endif
    SV_Target0.xyz = u_xlat16_1.xyz * u_xlat3.xxx;
    SV_Target0.w = u_xlat3.x;
#endif
    return;
}
#endif
ENDGLSL
}
}
}
