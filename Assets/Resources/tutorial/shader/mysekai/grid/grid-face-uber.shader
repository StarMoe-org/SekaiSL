// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Mysekai/Grid/Face-Uber"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_Color ("Color", Color) = (1,1,1,1)
_TileSize ("Tile Size", Range(0,1)) = 1
_PatternRepeat ("Pattern Repeat", Float) = 5
_FillRate ("Fill Rate", Range(0,1)) = 0.5
[Main(Group_Settings, _, on, off)] _groupSettings ("描画設定", Float) = 1
[SubEnum(Group_Settings,UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest", Float) = 4
[SubToggle(Group_Settings, _)] _ZWrite ("ZWrite", Float) = 1
[Title(Tile)] _HighlightColor ("_HighlightColor", Color) = (1,1,1,1)
[Space] _FixtureExistColor ("_FixtureExistColor", Color) = (1,1,1,1)
[Space] _HidedFixtureColor ("_HidedFixtureColor", Color) = (1,1,1,1)
_HidedFixtureColor2 ("_HidedFixtureColor2", Color) = (1,1,1,1)
[Space] _MotionAreaColor ("_MotionAreaColor", Color) = (1,1,1,1)
_MotionAreaColor2 ("_MotionAreaColor2", Color) = (1,1,1,1)
[Space] _MotionDisableAreaColor ("_MotionDisableAreaColor", Color) = (1,1,1,1)
_MotionDisableAreaColor2 ("_MotionDisableAreaColor2", Color) = (1,1,1,1)
[Space] _MotionConflictArea ("_MotionConflictArea", Color) = (1,1,1,1)
_MotionConflictArea2 ("_MotionConflictArea2", Color) = (1,1,1,1)
[ReadOnly] [Main(Group_Stencil, _, on, off)] _groupStencil ("ステンシル", Float) = 1
[ReadOnly] [Sub(Group_Stencil)] _Stencil ("Stencil ID [0;255]", Float) = 0
[ReadOnly] [Sub(Group_Stencil)] _StencilReadMask ("Stencil ReadMask [0;255]", Float) = 255
[ReadOnly] [Sub(Group_Stencil)] _StencilWriteMask ("Stencil WriteMask [0;255]", Float) = 255
[ReadOnly] [SubEnum(Group_Stencil, UnityEngine.Rendering.CompareFunction)] _StencilComp ("Stencil Comparison", Float) = 0
[ReadOnly] [SubEnum(Group_Stencil, UnityEngine.Rendering.StencilOp)] _StencilOp ("Stencil Operation", Float) = 0
[ReadOnly] [SubEnum(Group_Stencil, UnityEngine.Rendering.StencilOp)] _StencilFail ("Stencil Fail", Float) = 0
[ReadOnly] [SubEnum(Group_Stencil, UnityEngine.Rendering.StencilOp)] _StencilZFail ("Stencil ZFail", Float) = 0
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="MysekaiObject" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 100
Pass {
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="MysekaiObject" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGBA
Cull Back
ZTest Always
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
Fail [_StencilFail]
ZFail [_StencilZFail]
}
GLSLPROGRAM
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_Color;
	UNITY_UNIFORM mediump float                _TileSize;
	UNITY_UNIFORM mediump float                _PatternRepeat;
	UNITY_UNIFORM mediump float                _FillRate;
	UNITY_UNIFORM mediump vec4                _HighlightColor;
	UNITY_UNIFORM mediump vec4                _FixtureExistColor;
	UNITY_UNIFORM mediump vec4                _HidedFixtureColor;
	UNITY_UNIFORM mediump vec4                _HidedFixtureColor2;
	UNITY_UNIFORM mediump vec4                _MotionAreaColor;
	UNITY_UNIFORM mediump vec4                _MotionAreaColor2;
	UNITY_UNIFORM mediump vec4                _MotionDisableAreaColor;
	UNITY_UNIFORM mediump vec4                _MotionDisableAreaColor2;
	UNITY_UNIFORM mediump vec4                _MotionConflictArea;
	UNITY_UNIFORM mediump vec4                _MotionConflictArea2;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec4 vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz + hlslcc_mtx4x4unity_ObjectToWorld[3].xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = u_xlat0 + hlslcc_mtx4x4unity_MatrixVP[3];
    vs_TEXCOORD0.zw = in_TEXCOORD0.xy * vec2(_TileSize);
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM mediump vec4 Xhlslcc_UnusedX_Color;
	UNITY_UNIFORM mediump float                _TileSize;
	UNITY_UNIFORM mediump float                _PatternRepeat;
	UNITY_UNIFORM mediump float                _FillRate;
	UNITY_UNIFORM mediump vec4                _HighlightColor;
	UNITY_UNIFORM mediump vec4                _FixtureExistColor;
	UNITY_UNIFORM mediump vec4                _HidedFixtureColor;
	UNITY_UNIFORM mediump vec4                _HidedFixtureColor2;
	UNITY_UNIFORM mediump vec4                _MotionAreaColor;
	UNITY_UNIFORM mediump vec4                _MotionAreaColor2;
	UNITY_UNIFORM mediump vec4                _MotionDisableAreaColor;
	UNITY_UNIFORM mediump vec4                _MotionDisableAreaColor2;
	UNITY_UNIFORM mediump vec4                _MotionConflictArea;
	UNITY_UNIFORM mediump vec4                _MotionConflictArea2;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec4 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
int u_xlati0;
uvec4 u_xlatu0;
bvec3 u_xlatb0;
vec4 u_xlat1;
ivec3 u_xlati1;
float u_xlat2;
bool u_xlatb2;
int u_xlati3;
int u_xlati6;
void main()
{
    u_xlatu0.xy =  uvec2(ivec2(vs_TEXCOORD0.xy));
    u_xlatu0.z = uint(uint(0u));
    u_xlatu0.w = uint(uint(0u));
    u_xlat0.xyz = texelFetch(_MainTex, ivec2(u_xlatu0.xy), int(u_xlatu0.w)).xyz;
    u_xlatb0.xyz = lessThan(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
    u_xlati1.xyz = (u_xlatb0.z) ? ivec3(0, 2, 4) : ivec3(1, 3, 5);
    u_xlati6 = (u_xlatb0.y) ? u_xlati1.x : u_xlati1.y;
    u_xlati3 = (u_xlatb0.y) ? u_xlati1.z : 6;
    u_xlati0 = (u_xlatb0.x) ? u_xlati6 : u_xlati3;
    switch(u_xlati0){
        case 0:
            u_xlat16_0.x = float(0.0);
            u_xlat16_0.y = float(0.0);
            u_xlat16_0.z = float(0.0);
            u_xlat16_0.w = float(0.0);
            break;
        case 1:
            u_xlat16_0 = _HighlightColor;
            break;
        case 2:
            u_xlat16_0 = _FixtureExistColor;
            break;
        case 3:
            u_xlat1.x = dot(vs_TEXCOORD0.zw, vec2(0.707106769, -0.707106769));
            u_xlat2 = u_xlat1.x * _PatternRepeat;
            u_xlat2 = fract(u_xlat2);
            u_xlatb2 = _FillRate>=u_xlat2;
            u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
            u_xlat1 = (-_HidedFixtureColor) + _HidedFixtureColor2;
            u_xlat0 = vec4(u_xlat2) * u_xlat1 + _HidedFixtureColor;
            u_xlat16_0 = u_xlat0;
            break;
        case 4:
            u_xlat2 = dot(vs_TEXCOORD0.zw, vec2(0.707106769, -0.707106769));
            u_xlat2 = u_xlat2 * _PatternRepeat;
            u_xlat2 = fract(u_xlat2);
            u_xlatb2 = _FillRate>=u_xlat2;
            u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
            u_xlat1 = (-_MotionAreaColor) + _MotionAreaColor2;
            u_xlat0 = vec4(u_xlat2) * u_xlat1 + _MotionAreaColor;
            u_xlat16_0 = u_xlat0;
            break;
        case 5:
            u_xlat2 = dot(vs_TEXCOORD0.zw, vec2(0.707106769, -0.707106769));
            u_xlat2 = u_xlat2 * _PatternRepeat;
            u_xlat2 = fract(u_xlat2);
            u_xlatb2 = _FillRate>=u_xlat2;
            u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
            u_xlat1 = (-_MotionDisableAreaColor) + _MotionDisableAreaColor2;
            u_xlat0 = vec4(u_xlat2) * u_xlat1 + _MotionDisableAreaColor;
            u_xlat16_0 = u_xlat0;
            break;
        case 6:
            u_xlat2 = dot(vs_TEXCOORD0.zw, vec2(0.707106769, -0.707106769));
            u_xlat2 = u_xlat2 * _PatternRepeat;
            u_xlat2 = fract(u_xlat2);
            u_xlatb2 = _FillRate>=u_xlat2;
            u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
            u_xlat1 = (-_MotionConflictArea) + _MotionConflictArea2;
            u_xlat0 = vec4(u_xlat2) * u_xlat1 + _MotionConflictArea;
            u_xlat16_0 = u_xlat0;
            break;
    }
    SV_Target0 = u_xlat16_0;
    SV_Target0 = clamp(SV_Target0, 0.0, 1.0);
    return;
}
#endif
ENDGLSL
}
}
}
