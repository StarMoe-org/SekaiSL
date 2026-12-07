// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Live2D Cubism/Unlit"
{
Properties {
[PerRendererData] _MainTex ("Main Texture", 2D) = "white" {}
[PerRendererData] cubism_ModelOpacity ("Model Opacity", Float) = 1
_SrcColor ("Source Color", Float) = 0
_DstColor ("Destination Color", Float) = 0
_SrcAlpha ("Source Alpha", Float) = 0
_DstAlpha ("Destination Alpha", Float) = 0
_Cull ("Culling", Float) = 0
[Toggle(CUBISM_MASK_ON)] cubism_MaskOn ("Mask?", Float) = 0
[Toggle(CUBISM_INVERT_ON)] cubism_InvertOn ("Inverted?", Float) = 0
[PerRendererData] cubism_MaskTexture ("cubism_Internal", 2D) = "white" {}
[PerRendererData] cubism_MaskTile ("cubism_Internal", Vector) = (0,0,0,0)
[PerRendererData] cubism_MaskTransform ("cubism_Internal", Vector) = (0,0,0,0)
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend [_SrcColor] [_DstColor], [_SrcAlpha] [_DstAlpha]
BlendOp Add, Add
ColorMask RGBA
Cull [_Cull]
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
#pragma multi_compile _ CUBISM_INVERT_ON
#pragma multi_compile _ CUBISM_MASK_ON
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
UNITY_BINDING(1) uniform UnityPerDraw {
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
UNITY_BINDING(2) uniform UnityPerFrame {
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
#if defined(CUBISM_INVERT_ON)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM float                cubism_ModelOpacity;
	UNITY_UNIFORM vec4                cubism_MaskTile;
	UNITY_UNIFORM vec4                cubism_MaskTransform;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#else
#if defined(CUBISM_MASK_ON)
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM float                cubism_ModelOpacity;
	UNITY_UNIFORM vec4                cubism_MaskTile;
	UNITY_UNIFORM vec4                cubism_MaskTransform;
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
#if defined(CUBISM_INVERT_ON)
out highp vec2 vs_TEXCOORD3;
#else
#if defined(CUBISM_MASK_ON)
out highp vec2 vs_TEXCOORD3;
#endif
#endif
vec4 u_xlat0;
vec4 u_xlat1;
#if defined(CUBISM_INVERT_ON)
float u_xlat4;
#else
#if defined(CUBISM_MASK_ON)
float u_xlat4;
#endif
#endif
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
    vs_COLOR0 = in_COLOR0;
#if defined(CUBISM_INVERT_ON)
    u_xlat0.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * cubism_MaskTile.ww;
    u_xlat4 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat1.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    vs_TEXCOORD3.xy = u_xlat1.xy * vec2(u_xlat4) + u_xlat0.xy;
#else
#if defined(CUBISM_MASK_ON)
    u_xlat0.xy = cubism_MaskTile.yz + vec2(0.5, 0.5);
    u_xlat0.xy = u_xlat0.xy * cubism_MaskTile.ww;
    u_xlat4 = cubism_MaskTile.w * cubism_MaskTransform.z;
    u_xlat1.xy = in_POSITION0.xy + (-cubism_MaskTransform.xy);
    vs_TEXCOORD3.xy = u_xlat1.xy * vec2(u_xlat4) + u_xlat0.xy;
#endif
#endif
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
	UNITY_UNIFORM float                cubism_ModelOpacity;
#if defined(CUBISM_INVERT_ON)
	UNITY_UNIFORM vec4                cubism_MaskTile;
	UNITY_UNIFORM vec4                cubism_MaskTransform;
#else
#if defined(CUBISM_MASK_ON)
	UNITY_UNIFORM vec4                cubism_MaskTile;
	UNITY_UNIFORM vec4                cubism_MaskTransform;
#else
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXcubism_MaskTile;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXcubism_MaskTransform;
#endif
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
#if defined(CUBISM_INVERT_ON)
UNITY_LOCATION(1) uniform mediump sampler2D cubism_MaskTexture;
#else
#if defined(CUBISM_MASK_ON)
UNITY_LOCATION(1) uniform mediump sampler2D cubism_MaskTexture;
#endif
#endif
in mediump vec4 vs_COLOR0;
in highp vec2 vs_TEXCOORD0;
#if defined(CUBISM_INVERT_ON)
in highp vec2 vs_TEXCOORD3;
#else
#if defined(CUBISM_MASK_ON)
in highp vec2 vs_TEXCOORD3;
#endif
#endif
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(CUBISM_INVERT_ON)
bvec2 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
bvec4 u_xlatb1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
bvec2 u_xlatb3;
#else
#if defined(CUBISM_MASK_ON)
bvec2 u_xlatb0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
bvec4 u_xlatb1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
bvec2 u_xlatb3;
#else
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#endif
void main()
{
#if defined(CUBISM_INVERT_ON)
    u_xlat0.xy = cubism_MaskTile.ww * cubism_MaskTile.yz;
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD3.xyxx, u_xlat0.xyxx).xy;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat3.xy = cubism_MaskTile.yz * cubism_MaskTile.ww + cubism_MaskTile.ww;
    u_xlatb3.xy = greaterThanEqual(u_xlat3.xyxx, vs_TEXCOORD3.xyxx).xy;
    u_xlat3.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat3.y = u_xlatb3.y ? float(1.0) : 0.0;
;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat3.y * u_xlat0.x;
    u_xlatb1 = equal(cubism_MaskTile.xxxx, vec4(0.0, 1.0, 2.0, 3.0));
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb1.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb1.w ? float(1.0) : 0.0;
;
    u_xlat0 = u_xlat0.xxxx * u_xlat1;
    u_xlat16_1 = texture(cubism_MaskTexture, vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * u_xlat16_1.xy;
    u_xlat0.x = u_xlat0.y + u_xlat0.x;
    u_xlat0.x = u_xlat16_1.z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = u_xlat16_1.w * u_xlat0.w + u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 * vs_COLOR0;
    u_xlat16_2.xyz = u_xlat1.www * u_xlat1.xyz;
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    u_xlat0 = u_xlat1 * vec4(cubism_ModelOpacity);
#else
#if defined(CUBISM_MASK_ON)
    u_xlat0.xy = cubism_MaskTile.ww * cubism_MaskTile.yz;
    u_xlatb0.xy = greaterThanEqual(vs_TEXCOORD3.xyxx, u_xlat0.xyxx).xy;
    u_xlat0.x = u_xlatb0.x ? float(1.0) : 0.0;
    u_xlat0.y = u_xlatb0.y ? float(1.0) : 0.0;
;
    u_xlat0.x = u_xlat0.y * u_xlat0.x;
    u_xlat3.xy = cubism_MaskTile.yz * cubism_MaskTile.ww + cubism_MaskTile.ww;
    u_xlatb3.xy = greaterThanEqual(u_xlat3.xyxx, vs_TEXCOORD3.xyxx).xy;
    u_xlat3.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat3.y = u_xlatb3.y ? float(1.0) : 0.0;
;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat3.y * u_xlat0.x;
    u_xlatb1 = equal(cubism_MaskTile.xxxx, vec4(0.0, 1.0, 2.0, 3.0));
    u_xlat1.x = u_xlatb1.x ? float(1.0) : 0.0;
    u_xlat1.y = u_xlatb1.y ? float(1.0) : 0.0;
    u_xlat1.z = u_xlatb1.z ? float(1.0) : 0.0;
    u_xlat1.w = u_xlatb1.w ? float(1.0) : 0.0;
;
    u_xlat0 = u_xlat0.xxxx * u_xlat1;
    u_xlat16_1 = texture(cubism_MaskTexture, vs_TEXCOORD3.xy);
    u_xlat0.xy = u_xlat0.xy * u_xlat16_1.xy;
    u_xlat0.x = u_xlat0.y + u_xlat0.x;
    u_xlat0.x = u_xlat16_1.z * u_xlat0.z + u_xlat0.x;
    u_xlat0.x = u_xlat16_1.w * u_xlat0.w + u_xlat0.x;
    u_xlat16_1 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat1 = u_xlat16_1 * vs_COLOR0;
    u_xlat16_2.xyz = u_xlat1.www * u_xlat1.xyz;
    u_xlat1.w = u_xlat0.x * u_xlat1.w;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    u_xlat0 = u_xlat1 * vec4(cubism_ModelOpacity);
#else
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat0 = u_xlat16_0 * vs_COLOR0;
    u_xlat16_1.xyz = u_xlat0.www * u_xlat0.xyz;
    u_xlat0.w = u_xlat0.w * cubism_ModelOpacity;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(cubism_ModelOpacity);
#endif
#endif
    SV_Target0 = u_xlat0;
    return;
}
#endif
ENDGLSL
}
}
}
