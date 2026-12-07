// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/SekaiRP/UI/Loading"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
_Color ("Tint", Color) = (1,1,1,1)
_Speed ("Speed", Range(-100,100)) = 1
_StartAngle ("Start Angle", Range(0,1)) = 0
_FloorAngle ("Floor Angle", Range(0.01,1)) = 0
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
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "LIGHTMODE"="SekaiUI" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(2) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_WorldToObject[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_LODFade;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_WorldTransformParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_RenderingLayer;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(3) uniform UnityPerFrame {
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXglstate_lightmodel_ambient;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_AmbientSky;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_AmbientEquator;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_AmbientGround;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_IndirectSpecColor;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4glstate_matrix_projection[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixV[4];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_MatrixInvV[4];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_MatrixVP[4];
	UNITY_UNIFORM int Xhlslcc_UnusedXunity_StereoEyeIndex;
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedXunity_ShadowColor;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM mediump vec4                _Color;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
	UNITY_UNIFORM vec4                _ClipRect;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
	UNITY_UNIFORM vec4                _ClipRect;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ClipRect;
#endif
#endif
	UNITY_UNIFORM vec4                _MainTex_ST;
	UNITY_UNIFORM float                _Speed;
	UNITY_UNIFORM float                _StartAngle;
	UNITY_UNIFORM float                _FloorAngle;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec4 in_COLOR0;
in highp vec2 in_TEXCOORD0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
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
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    u_xlat0 = in_COLOR0 * _Color;
    vs_COLOR0 = u_xlat0;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_POSITION0;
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerCamera {
#endif
	UNITY_UNIFORM vec4                _Time;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_SinTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_CosTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DeltaTime;
	UNITY_UNIFORM vec3 Xhlslcc_UnusedX_WorldSpaceCameraPos;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ProjectionParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ScreenParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ZBufferParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_OrthoParams;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM mediump vec4                _Color;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
	UNITY_UNIFORM vec4                _ClipRect;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ClipRect;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
	UNITY_UNIFORM vec4                _ClipRect;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ClipRect;
#endif
#endif
	UNITY_UNIFORM vec4                _MainTex_ST;
	UNITY_UNIFORM float                _Speed;
	UNITY_UNIFORM float                _StartAngle;
	UNITY_UNIFORM float                _FloorAngle;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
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
vec2 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat2;
bvec2 u_xlatb2;
mediump float u_xlat16_3;
vec2 u_xlat4;
bvec2 u_xlatb4;
bool u_xlatb5;
float u_xlat8;
float u_xlat12;
bool u_xlatb12;
#else
mediump float u_xlat16_2;
float u_xlat3;
bool u_xlatb3;
bool u_xlatb4;
float u_xlat6;
float u_xlat9;
bool u_xlatb9;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
vec2 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
bvec2 u_xlatb3;
bool u_xlatb4;
#else
float u_xlat2;
bool u_xlatb2;
bool u_xlatb3;
float u_xlat4;
#endif
float u_xlat6;
#if defined(UNITY_UI_CLIP_RECT)
float u_xlat9;
bool u_xlatb9;
#else
bool u_xlatb6;
#endif
#endif
void main()
{
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat8 = max(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat8 = float(1.0) / u_xlat8;
    u_xlat12 = min(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat8 = u_xlat8 * u_xlat12;
    u_xlat12 = u_xlat8 * u_xlat8;
    u_xlat1.x = u_xlat12 * 0.0208350997 + -0.0851330012;
    u_xlat1.x = u_xlat12 * u_xlat1.x + 0.180141002;
    u_xlat1.x = u_xlat12 * u_xlat1.x + -0.330299497;
    u_xlat12 = u_xlat12 * u_xlat1.x + 0.999866009;
    u_xlat1.x = u_xlat12 * u_xlat8;
#else
    u_xlat6 = max(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat6 = float(1.0) / u_xlat6;
    u_xlat9 = min(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat6 = u_xlat6 * u_xlat9;
    u_xlat9 = u_xlat6 * u_xlat6;
    u_xlat1.x = u_xlat9 * 0.0208350997 + -0.0851330012;
    u_xlat1.x = u_xlat9 * u_xlat1.x + 0.180141002;
    u_xlat1.x = u_xlat9 * u_xlat1.x + -0.330299497;
    u_xlat9 = u_xlat9 * u_xlat1.x + 0.999866009;
    u_xlat1.x = u_xlat9 * u_xlat6;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat6 = max(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat6 = float(1.0) / u_xlat6;
    u_xlat9 = min(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat6 = u_xlat6 * u_xlat9;
    u_xlat9 = u_xlat6 * u_xlat6;
    u_xlat1.x = u_xlat9 * 0.0208350997 + -0.0851330012;
    u_xlat1.x = u_xlat9 * u_xlat1.x + 0.180141002;
    u_xlat1.x = u_xlat9 * u_xlat1.x + -0.330299497;
    u_xlat9 = u_xlat9 * u_xlat1.x + 0.999866009;
    u_xlat1.x = u_xlat9 * u_xlat6;
#else
    u_xlat4 = max(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat4 = float(1.0) / u_xlat4;
    u_xlat6 = min(abs(u_xlat0.y), abs(u_xlat0.x));
    u_xlat4 = u_xlat4 * u_xlat6;
    u_xlat6 = u_xlat4 * u_xlat4;
    u_xlat1.x = u_xlat6 * 0.0208350997 + -0.0851330012;
    u_xlat1.x = u_xlat6 * u_xlat1.x + 0.180141002;
    u_xlat1.x = u_xlat6 * u_xlat1.x + -0.330299497;
    u_xlat6 = u_xlat6 * u_xlat1.x + 0.999866009;
    u_xlat1.x = u_xlat6 * u_xlat4;
#endif
#endif
    u_xlat1.x = u_xlat1.x * -2.0 + 1.57079637;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb5 = abs(u_xlat0.y)<abs(u_xlat0.x);
    u_xlat1.x = u_xlatb5 ? u_xlat1.x : float(0.0);
    u_xlat8 = u_xlat8 * u_xlat12 + u_xlat1.x;
    u_xlatb12 = u_xlat0.y<(-u_xlat0.y);
    u_xlat12 = u_xlatb12 ? -3.14159274 : float(0.0);
    u_xlat8 = u_xlat12 + u_xlat8;
    u_xlat12 = min(u_xlat0.y, u_xlat0.x);
#else
    u_xlatb4 = abs(u_xlat0.y)<abs(u_xlat0.x);
    u_xlat1.x = u_xlatb4 ? u_xlat1.x : float(0.0);
    u_xlat6 = u_xlat6 * u_xlat9 + u_xlat1.x;
    u_xlatb9 = u_xlat0.y<(-u_xlat0.y);
    u_xlat9 = u_xlatb9 ? -3.14159274 : float(0.0);
    u_xlat6 = u_xlat9 + u_xlat6;
    u_xlat9 = min(u_xlat0.y, u_xlat0.x);
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb4 = abs(u_xlat0.y)<abs(u_xlat0.x);
    u_xlat1.x = u_xlatb4 ? u_xlat1.x : float(0.0);
    u_xlat6 = u_xlat6 * u_xlat9 + u_xlat1.x;
    u_xlatb9 = u_xlat0.y<(-u_xlat0.y);
    u_xlat9 = u_xlatb9 ? -3.14159274 : float(0.0);
    u_xlat6 = u_xlat9 + u_xlat6;
    u_xlat9 = min(u_xlat0.y, u_xlat0.x);
#else
    u_xlatb3 = abs(u_xlat0.y)<abs(u_xlat0.x);
    u_xlat1.x = u_xlatb3 ? u_xlat1.x : float(0.0);
    u_xlat4 = u_xlat4 * u_xlat6 + u_xlat1.x;
    u_xlatb6 = u_xlat0.y<(-u_xlat0.y);
    u_xlat6 = u_xlatb6 ? -3.14159274 : float(0.0);
    u_xlat4 = u_xlat6 + u_xlat4;
    u_xlat6 = min(u_xlat0.y, u_xlat0.x);
#endif
#endif
    u_xlat0.x = max(u_xlat0.y, u_xlat0.x);
    u_xlatb0 = u_xlat0.x>=(-u_xlat0.x);
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb4.x = u_xlat12<(-u_xlat12);
    u_xlatb0 = u_xlatb0 && u_xlatb4.x;
    u_xlat0.x = (u_xlatb0) ? (-u_xlat8) : u_xlat8;
#else
    u_xlatb3 = u_xlat9<(-u_xlat9);
    u_xlatb0 = u_xlatb0 && u_xlatb3;
    u_xlat0.x = (u_xlatb0) ? (-u_xlat6) : u_xlat6;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb3.x = u_xlat9<(-u_xlat9);
    u_xlatb0 = u_xlatb0 && u_xlatb3.x;
    u_xlat0.x = (u_xlatb0) ? (-u_xlat6) : u_xlat6;
#else
    u_xlatb2 = u_xlat6<(-u_xlat6);
    u_xlatb0 = u_xlatb0 && u_xlatb2;
    u_xlat0.x = (u_xlatb0) ? (-u_xlat4) : u_xlat4;
#endif
#endif
    u_xlat0.x = u_xlat0.x * 0.159240007 + 0.5;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat4.x = _Time.y * _Speed;
    u_xlat4.x = floor(u_xlat4.x);
    u_xlat0.x = u_xlat4.x * _FloorAngle + u_xlat0.x;
#else
    u_xlat3 = _Time.y * _Speed;
    u_xlat3 = floor(u_xlat3);
    u_xlat0.x = u_xlat3 * _FloorAngle + u_xlat0.x;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat3.x = _Time.y * _Speed;
    u_xlat3.x = floor(u_xlat3.x);
    u_xlat0.x = u_xlat3.x * _FloorAngle + u_xlat0.x;
#else
    u_xlat2 = _Time.y * _Speed;
    u_xlat2 = floor(u_xlat2);
    u_xlat0.x = u_xlat2 * _FloorAngle + u_xlat0.x;
#endif
#endif
    u_xlat0.x = u_xlat0.x + _StartAngle;
    u_xlat0.x = fract(u_xlat0.x);
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 + _TextureSampleAdd;
    u_xlat1 = u_xlat1 * vs_COLOR0;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat0.x * u_xlat1.w;
    u_xlatb4.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat4.x = u_xlatb4.x ? float(1.0) : 0.0;
    u_xlat4.y = u_xlatb4.y ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat4.xy = u_xlat4.xy * u_xlat2.xy;
    u_xlat4.x = u_xlat4.y * u_xlat4.x;
    u_xlat16_3 = u_xlat0.x * u_xlat4.x + -0.00100000005;
    u_xlat1.w = u_xlat4.x * u_xlat0.x;
#else
    u_xlat16_2 = u_xlat1.w * u_xlat0.x + -0.00100000005;
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
#endif
#else
#if defined(UNITY_UI_CLIP_RECT)
    u_xlat0.x = u_xlat0.x * u_xlat1.w;
    u_xlatb3.xy = greaterThanEqual(vs_TEXCOORD1.xyxx, _ClipRect.xyxx).xy;
    u_xlat3.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat3.y = u_xlatb3.y ? float(1.0) : 0.0;
;
    u_xlatb2.xy = greaterThanEqual(_ClipRect.zwzz, vs_TEXCOORD1.xyxx).xy;
    u_xlat2.x = u_xlatb2.x ? float(1.0) : 0.0;
    u_xlat2.y = u_xlatb2.y ? float(1.0) : 0.0;
;
    u_xlat3.xy = u_xlat3.xy * u_xlat2.xy;
    u_xlat3.x = u_xlat3.y * u_xlat3.x;
    u_xlat1.w = u_xlat3.x * u_xlat0.x;
#else
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
#endif
#endif
    SV_Target0 = u_xlat1;
#if defined(UNITY_UI_ALPHACLIP)
#if defined(UNITY_UI_CLIP_RECT)
    u_xlatb0 = u_xlat16_3<0.0;
#else
    u_xlatb0 = u_xlat16_2<0.0;
#endif
    if(u_xlatb0){discard;}
#endif
    return;
}
#endif
ENDGLSL
}
}
}
