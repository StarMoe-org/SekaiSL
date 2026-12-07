// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Mysekai/UberPostProcess"
{
Properties {
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
LOD 100
Pass {
Name "UberPostProcessing"
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
Blend One Zero, One Zero
BlendOp Add, Add
ColorMask RGBA
Cull Off
ZTest Always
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
#pragma multi_compile _ _BLOOM_LQ
#pragma multi_compile _ _DISTORTION
#pragma multi_compile _ _GRAYSCALE
#pragma multi_compile _ _PARTICLE_BLOOM_LQ
#pragma multi_compile _ _SCREEN_FLAREPARA
#pragma multi_compile _ _SKY_DIFFUSION
#pragma multi_compile _ _SUN_FLAREPARA
#pragma multi_compile _ _GAMMA_20 _LINEAR_TO_SRGB_CONVERSION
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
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
#if defined(_BLOOM_LQ)
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
uniform 	mediump vec3 _GrayscaleColorBalance;
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
uniform 	mediump vec3 _GrayscaleColorBalance;
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
#endif
#endif
uniform 	mediump vec2 _Bloom_Enable_States;
uniform 	vec4 _Bloom_Params;
uniform 	float _Bloom_RGBM;
uniform 	float _BloomOverlayStrength;
#if defined(_DISTORTION)
uniform 	vec4 _Distortion_Params1;
uniform 	vec4 _Distortion_Params2;
#endif
#else
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
uniform 	mediump vec3 _GrayscaleColorBalance;
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
#endif
uniform 	vec4 _Distortion_Params1;
uniform 	vec4 _Distortion_Params2;
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
uniform 	mediump vec3 _GrayscaleColorBalance;
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#else
#if defined(_SKY_DIFFUSION)
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
uniform 	mediump vec4 _MysekaiScreenFlareColor;
uniform 	mediump vec4 _MysekaiScreenFlareColor2;
uniform 	mediump vec4 _MysekaiScreenFlareParam1;
uniform 	mediump vec2 _MysekaiScreenFlareParam2;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
uniform 	float _SkyDiffusionIntensity;
uniform 	mediump float _DiffusionContrast;
uniform 	int _DiffusionBlendMode;
#else
#if defined(_SUN_FLAREPARA)
uniform 	mediump vec4 _MysekaiSunFlareColor;
uniform 	mediump vec4 _MysekaiSunFlareColor2;
uniform 	mediump vec4 _MysekaiSunFlareParam1;
uniform 	mediump vec2 _MysekaiSunFlareParam2;
#endif
#endif
#endif
#endif
#endif
#endif
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
#if defined(_BLOOM_LQ)
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
UNITY_LOCATION(2) uniform mediump sampler2D _Bloom_Texture;
#else
UNITY_LOCATION(1) uniform mediump sampler2D _Bloom_Texture;
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#else
#if defined(_SKY_DIFFUSION)
UNITY_LOCATION(1) uniform mediump sampler2D _SkyDiffusionTex;
#endif
#endif
#endif
#endif
#endif
#endif
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
#if defined(_BLOOM_LQ)
mediump vec4 u_xlat16_0;
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bool u_xlatb0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bool u_xlatb0;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bool u_xlatb0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bool u_xlatb0;
#endif
#endif
#endif
#endif
#endif
vec3 u_xlat1;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#endif
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#endif
#else
bvec3 u_xlatb1;
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#endif
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
#endif
#else
bvec3 u_xlatb1;
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
vec3 u_xlat1;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
mediump vec4 u_xlat16_1;
#else
bool u_xlatb0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
vec3 u_xlat1;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
mediump vec4 u_xlat16_1;
#else
bool u_xlatb0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
vec3 u_xlat1;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
mediump vec4 u_xlat16_1;
#else
bool u_xlatb0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
mediump vec4 u_xlat16_1;
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
vec3 u_xlat1;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
mediump vec4 u_xlat16_1;
#else
bool u_xlatb0;
mediump vec3 u_xlat16_1;
#endif
#endif
#endif
#endif
#endif
#endif
vec3 u_xlat2;
#if defined(_DISTORTION)
bvec3 u_xlatb2;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
vec3 u_xlat3;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
mediump vec4 u_xlat16_4;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
#else
float u_xlat3;
bvec3 u_xlatb3;
#endif
vec3 u_xlat4;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_4;
#else
mediump vec3 u_xlat16_4;
#endif
#else
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
mediump vec4 u_xlat16_4;
#else
float u_xlat3;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
vec3 u_xlat3;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
mediump vec4 u_xlat16_4;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
#else
float u_xlat3;
bvec3 u_xlatb3;
#endif
vec3 u_xlat4;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_4;
#else
mediump vec3 u_xlat16_4;
#endif
#else
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
mediump vec4 u_xlat16_4;
#else
float u_xlat3;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
vec3 u_xlat3;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
mediump vec4 u_xlat16_4;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
#else
float u_xlat3;
bvec3 u_xlatb3;
#endif
vec3 u_xlat4;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_4;
#else
mediump vec3 u_xlat16_4;
#endif
#else
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
mediump vec4 u_xlat16_4;
#else
float u_xlat3;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
vec3 u_xlat3;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
mediump vec4 u_xlat16_4;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
#else
float u_xlat3;
bvec3 u_xlatb3;
#endif
vec3 u_xlat4;
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_4;
#else
mediump vec3 u_xlat16_4;
#endif
#else
#if defined(_SUN_FLAREPARA)
vec3 u_xlat3;
mediump vec4 u_xlat16_4;
#else
float u_xlat3;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
#endif
#endif
#endif
#endif
vec3 u_xlat5;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#endif
mediump vec3 u_xlat16_6;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#else
bvec3 u_xlatb7;
vec3 u_xlat8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_40;
#endif
#else
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_37;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#else
vec3 u_xlat10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat34;
bool u_xlatb35;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
vec3 u_xlat8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#else
vec3 u_xlat7;
vec2 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec2 u_xlat16;
float u_xlat17;
float u_xlat18;
float u_xlat25;
bool u_xlatb26;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#else
bvec3 u_xlatb7;
vec3 u_xlat8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_40;
#endif
#else
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_37;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#else
vec3 u_xlat10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat34;
bool u_xlatb35;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
vec3 u_xlat8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#else
vec3 u_xlat7;
vec2 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec2 u_xlat16;
float u_xlat17;
float u_xlat18;
float u_xlat25;
bool u_xlatb26;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#else
bvec3 u_xlatb7;
vec3 u_xlat8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_40;
#endif
#else
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_37;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#else
vec3 u_xlat10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat34;
bool u_xlatb35;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
vec3 u_xlat8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#else
vec3 u_xlat7;
vec2 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec2 u_xlat16;
float u_xlat17;
float u_xlat18;
float u_xlat25;
bool u_xlatb26;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#else
bvec3 u_xlatb7;
vec3 u_xlat8;
#endif
mediump vec3 u_xlat16_9;
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_40;
#endif
#else
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_37;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb10;
vec3 u_xlat11;
vec2 u_xlat13;
bool u_xlatb13;
float u_xlat14;
mediump float u_xlat16_16;
vec2 u_xlat24;
float u_xlat25;
float u_xlat26;
float u_xlat36;
float u_xlat37;
bool u_xlatb38;
#else
vec3 u_xlat10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat34;
bool u_xlatb35;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
vec3 u_xlat8;
mediump vec3 u_xlat16_9;
mediump vec3 u_xlat16_10;
vec2 u_xlat12;
bool u_xlatb12;
float u_xlat13;
mediump float u_xlat16_15;
vec2 u_xlat22;
float u_xlat23;
float u_xlat24;
float u_xlat33;
float u_xlat34;
bool u_xlatb35;
#else
vec3 u_xlat7;
vec2 u_xlat9;
bool u_xlatb9;
float u_xlat10;
vec2 u_xlat16;
float u_xlat17;
float u_xlat18;
float u_xlat25;
bool u_xlatb26;
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#else
mediump vec3 u_xlat16_2;
#endif
#endif
#endif
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb8;
#endif
bvec3 u_xlatb9;
vec3 u_xlat10;
mediump float u_xlat16_12;
float u_xlat33;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_34;
#endif
#else
vec3 u_xlat5;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb5;
#endif
bvec3 u_xlatb6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_31;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
bvec3 u_xlatb9;
vec3 u_xlat10;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_12;
float u_xlat33;
#endif
#else
vec3 u_xlat5;
bvec3 u_xlatb6;
vec3 u_xlat7;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb8;
#endif
bvec3 u_xlatb9;
vec3 u_xlat10;
mediump float u_xlat16_12;
float u_xlat33;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_34;
#endif
#else
vec3 u_xlat5;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb5;
#endif
bvec3 u_xlatb6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_31;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
bvec3 u_xlatb9;
vec3 u_xlat10;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_12;
float u_xlat33;
#endif
#else
vec3 u_xlat5;
bvec3 u_xlatb6;
vec3 u_xlat7;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb8;
#endif
bvec3 u_xlatb9;
vec3 u_xlat10;
mediump float u_xlat16_12;
float u_xlat33;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_34;
#endif
#else
vec3 u_xlat5;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb5;
#endif
bvec3 u_xlatb6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_31;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
bvec3 u_xlatb9;
vec3 u_xlat10;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_12;
float u_xlat33;
#endif
#else
vec3 u_xlat5;
bvec3 u_xlatb6;
vec3 u_xlat7;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb8;
#endif
bvec3 u_xlatb9;
vec3 u_xlat10;
mediump float u_xlat16_12;
float u_xlat33;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_34;
#endif
#else
vec3 u_xlat5;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb5;
#endif
bvec3 u_xlatb6;
vec3 u_xlat7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_31;
#endif
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
vec3 u_xlat8;
bvec3 u_xlatb9;
vec3 u_xlat10;
#if defined(_SUN_FLAREPARA)
mediump float u_xlat16_12;
float u_xlat33;
#endif
#else
vec3 u_xlat5;
bvec3 u_xlatb6;
vec3 u_xlat7;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
mediump float u_xlat16_11;
float u_xlat30;
#endif
#endif
#endif
#endif
#endif
#endif
#else
mediump vec3 u_xlat16_0;
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bvec4 u_xlatb0;
#endif
#else
bvec3 u_xlatb0;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#else
bvec4 u_xlatb0;
#endif
#else
bvec3 u_xlatb0;
#endif
#endif
#endif
#else
bvec3 u_xlatb0;
#endif
vec3 u_xlat1;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
vec3 u_xlat2;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
vec3 u_xlat2;
#else
bvec3 u_xlatb1;
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
float u_xlat2;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
vec3 u_xlat2;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
vec3 u_xlat2;
#else
bvec3 u_xlatb1;
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
float u_xlat2;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb2;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
vec3 u_xlat2;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
vec3 u_xlat2;
#else
bvec3 u_xlatb1;
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
float u_xlat2;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb2;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
vec3 u_xlat2;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb1;
#else
bool u_xlatb1;
#endif
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
vec3 u_xlat2;
#else
bvec3 u_xlatb1;
float u_xlat2;
#endif
bvec3 u_xlatb2;
#else
#if defined(_SUN_FLAREPARA)
bool u_xlatb1;
#else
bvec3 u_xlatb1;
#endif
float u_xlat2;
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb2;
#endif
#endif
#endif
#endif
#endif
float u_xlat3;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat4;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat4;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat4;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
vec3 u_xlat4;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
vec3 u_xlat4;
#endif
#endif
#endif
#endif
#endif
mediump vec3 u_xlat16_4;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#else
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_5;
#else
mediump vec3 u_xlat16_5;
#endif
#endif
#endif
#endif
#endif
mediump vec3 u_xlat16_6;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_9;
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if !defined(_SUN_FLAREPARA)
float u_xlat10;
#endif
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
#if !defined(_SUN_FLAREPARA)
bool u_xlatb30;
#endif
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#else
vec2 u_xlat8;
bool u_xlatb8;
float u_xlat9;
vec2 u_xlat14;
float u_xlat15;
float u_xlat16;
float u_xlat22;
bool u_xlatb23;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_9;
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if !defined(_SUN_FLAREPARA)
float u_xlat10;
#endif
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
#if !defined(_SUN_FLAREPARA)
bool u_xlatb30;
#endif
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#else
vec2 u_xlat8;
bool u_xlatb8;
float u_xlat9;
vec2 u_xlat14;
float u_xlat15;
float u_xlat16;
float u_xlat22;
bool u_xlatb23;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_9;
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if !defined(_SUN_FLAREPARA)
float u_xlat10;
bool u_xlatb10;
#endif
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
#if !defined(_SUN_FLAREPARA)
bool u_xlatb20;
#endif
float u_xlat21;
float u_xlat22;
#if !defined(_SUN_FLAREPARA)
float u_xlat30;
#endif
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#else
vec2 u_xlat8;
bool u_xlatb8;
float u_xlat9;
vec2 u_xlat14;
float u_xlat15;
float u_xlat16;
float u_xlat22;
bool u_xlatb23;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_9;
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
float u_xlat21;
float u_xlat22;
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#endif
#else
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
mediump vec3 u_xlat16_9;
#if !defined(_SUN_FLAREPARA)
float u_xlat10;
bool u_xlatb10;
#endif
vec2 u_xlat11;
bool u_xlatb11;
float u_xlat12;
vec2 u_xlat20;
#if !defined(_SUN_FLAREPARA)
bool u_xlatb20;
#endif
float u_xlat21;
float u_xlat22;
#if !defined(_SUN_FLAREPARA)
float u_xlat30;
#endif
float u_xlat31;
bool u_xlatb32;
mediump float u_xlat16_34;
#else
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat10;
bool u_xlatb10;
float u_xlat11;
vec2 u_xlat18;
float u_xlat19;
float u_xlat20;
float u_xlat28;
bool u_xlatb29;
mediump float u_xlat16_31;
#else
vec2 u_xlat8;
bool u_xlatb8;
float u_xlat9;
vec2 u_xlat14;
float u_xlat15;
float u_xlat16;
float u_xlat22;
bool u_xlatb23;
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
vec3 u_xlat1;
#else
bvec4 u_xlatb0;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
vec3 u_xlat1;
#else
bvec4 u_xlatb0;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#if defined(_SUN_FLAREPARA)
vec3 u_xlat1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
bvec3 u_xlatb0;
#if defined(_SKY_DIFFUSION)
vec3 u_xlat1;
#endif
#else
#if defined(_SKY_DIFFUSION)
bvec3 u_xlatb0;
#if defined(_SUN_FLAREPARA)
vec3 u_xlat1;
#endif
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb0;
#endif
#endif
#endif
#endif
#endif
mediump vec3 u_xlat16_1;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
#if defined(_SUN_FLAREPARA)
float u_xlat16;
#endif
mediump float u_xlat16_25;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
float u_xlat14;
#endif
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
#if !defined(_SUN_FLAREPARA)
float u_xlat8;
bool u_xlatb24;
#endif
mediump float u_xlat16_25;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
#if defined(_SUN_FLAREPARA)
float u_xlat16;
#endif
mediump float u_xlat16_25;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
float u_xlat14;
#endif
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
#if !defined(_SUN_FLAREPARA)
float u_xlat8;
bool u_xlatb24;
#endif
mediump float u_xlat16_25;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
#if defined(_SUN_FLAREPARA)
float u_xlat16;
#endif
mediump float u_xlat16_25;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
float u_xlat14;
#endif
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
#if !defined(_SUN_FLAREPARA)
float u_xlat8;
bool u_xlatb8;
float u_xlat16;
bool u_xlatb16;
float u_xlat24;
#endif
mediump float u_xlat16_25;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
mediump vec3 u_xlat16_4;
#endif
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
#if defined(_SKY_DIFFUSION)
mediump vec3 u_xlat16_7;
#if defined(_SUN_FLAREPARA)
float u_xlat16;
#endif
mediump float u_xlat16_25;
#else
#if defined(_SUN_FLAREPARA)
bvec3 u_xlatb7;
float u_xlat14;
#endif
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
mediump vec3 u_xlat16_3;
vec3 u_xlat4;
bvec3 u_xlatb4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
#if !defined(_SUN_FLAREPARA)
float u_xlat8;
bool u_xlatb8;
float u_xlat16;
bool u_xlatb16;
float u_xlat24;
#endif
mediump float u_xlat16_25;
#else
mediump vec3 u_xlat16_2;
bvec3 u_xlatb3;
#if defined(_SUN_FLAREPARA)
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump float u_xlat16_22;
mediump float u_xlat16_23;
#endif
#endif
#endif
#endif
#endif
#endif
#endif
void main()
{
#if defined(_BLOOM_LQ)
#if defined(_DISTORTION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat16.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat16.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat16.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat24.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat22.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat16.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#endif
#endif
    u_xlat0.xy = u_xlat0.xy * _Distortion_Params2.zz + (-_Distortion_Params1.xy);
    u_xlat0.xy = u_xlat0.xy * _Distortion_Params1.zw;
    u_xlat1.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat1.x = sqrt(u_xlat1.x);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3 = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#else
    u_xlatb9 = 0.0<_Distortion_Params2.w;
    if(u_xlatb9){
        u_xlat9.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat9.x);
        u_xlat3 = cos(u_xlat9.x);
        u_xlat9.x = u_xlat2.x / u_xlat3;
        u_xlat17 = float(1.0) / float(u_xlat9.y);
        u_xlat9.x = u_xlat9.x * u_xlat17 + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat9.xx + u_xlat16.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3 = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#else
    u_xlatb9 = 0.0<_Distortion_Params2.w;
    if(u_xlatb9){
        u_xlat9.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat9.x);
        u_xlat3 = cos(u_xlat9.x);
        u_xlat9.x = u_xlat2.x / u_xlat3;
        u_xlat17 = float(1.0) / float(u_xlat9.y);
        u_xlat9.x = u_xlat9.x * u_xlat17 + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat9.xx + u_xlat16.xy;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3 = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#else
    u_xlatb9 = 0.0<_Distortion_Params2.w;
    if(u_xlatb9){
        u_xlat9.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat9.x);
        u_xlat3 = cos(u_xlat9.x);
        u_xlat9.x = u_xlat2.x / u_xlat3;
        u_xlat17 = float(1.0) / float(u_xlat9.y);
        u_xlat9.x = u_xlat9.x * u_xlat17 + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat9.xx + u_xlat16.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb13 = 0.0<_Distortion_Params2.w;
    if(u_xlatb13){
        u_xlat13.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat13.x);
        u_xlat3.x = cos(u_xlat13.x);
        u_xlat13.x = u_xlat2.x / u_xlat3.x;
        u_xlat25 = float(1.0) / float(u_xlat13.y);
        u_xlat13.x = u_xlat13.x * u_xlat25 + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat13.xx + u_xlat24.xy;
#else
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3 = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb12 = 0.0<_Distortion_Params2.w;
    if(u_xlatb12){
        u_xlat12.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat12.x);
        u_xlat3.x = cos(u_xlat12.x);
        u_xlat12.x = u_xlat2.x / u_xlat3.x;
        u_xlat23 = float(1.0) / float(u_xlat12.y);
        u_xlat12.x = u_xlat12.x * u_xlat23 + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat12.xx + u_xlat22.xy;
#else
    u_xlatb9 = 0.0<_Distortion_Params2.w;
    if(u_xlatb9){
        u_xlat9.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat9.x);
        u_xlat3 = cos(u_xlat9.x);
        u_xlat9.x = u_xlat2.x / u_xlat3;
        u_xlat17 = float(1.0) / float(u_xlat9.y);
        u_xlat9.x = u_xlat9.x * u_xlat17 + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat9.xx + u_xlat16.xy;
#endif
#endif
#endif
#endif
#endif
    } else {
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#else
        u_xlat25 = float(1.0) / float(u_xlat1.x);
        u_xlat25 = u_xlat25 * _Distortion_Params2.x;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#else
        u_xlat25 = float(1.0) / float(u_xlat1.x);
        u_xlat25 = u_xlat25 * _Distortion_Params2.x;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#else
        u_xlat25 = float(1.0) / float(u_xlat1.x);
        u_xlat25 = u_xlat25 * _Distortion_Params2.x;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat37 = float(1.0) / float(u_xlat1.x);
        u_xlat37 = u_xlat37 * _Distortion_Params2.x;
#else
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat34 = float(1.0) / float(u_xlat1.x);
        u_xlat34 = u_xlat34 * _Distortion_Params2.x;
#else
        u_xlat25 = float(1.0) / float(u_xlat1.x);
        u_xlat25 = u_xlat25 * _Distortion_Params2.x;
#endif
#endif
#endif
#endif
#endif
        u_xlat1.x = u_xlat1.x * _Distortion_Params2.y;
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#else
        u_xlat10 = max(abs(u_xlat1.x), 1.0);
        u_xlat10 = float(1.0) / u_xlat10;
        u_xlat2.x = u_xlat10 * u_xlat2.x;
        u_xlat10 = u_xlat2.x * u_xlat2.x;
        u_xlat18 = u_xlat10 * 0.0208350997 + -0.0851330012;
        u_xlat18 = u_xlat10 * u_xlat18 + 0.180141002;
        u_xlat18 = u_xlat10 * u_xlat18 + -0.330299497;
        u_xlat10 = u_xlat10 * u_xlat18 + 0.999866009;
        u_xlat18 = u_xlat10 * u_xlat2.x;
        u_xlatb26 = 1.0<abs(u_xlat1.x);
        u_xlat18 = u_xlat18 * -2.0 + 1.57079637;
        u_xlat18 = u_xlatb26 ? u_xlat18 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat10 + u_xlat18;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#else
        u_xlat10 = max(abs(u_xlat1.x), 1.0);
        u_xlat10 = float(1.0) / u_xlat10;
        u_xlat2.x = u_xlat10 * u_xlat2.x;
        u_xlat10 = u_xlat2.x * u_xlat2.x;
        u_xlat18 = u_xlat10 * 0.0208350997 + -0.0851330012;
        u_xlat18 = u_xlat10 * u_xlat18 + 0.180141002;
        u_xlat18 = u_xlat10 * u_xlat18 + -0.330299497;
        u_xlat10 = u_xlat10 * u_xlat18 + 0.999866009;
        u_xlat18 = u_xlat10 * u_xlat2.x;
        u_xlatb26 = 1.0<abs(u_xlat1.x);
        u_xlat18 = u_xlat18 * -2.0 + 1.57079637;
        u_xlat18 = u_xlatb26 ? u_xlat18 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat10 + u_xlat18;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#else
        u_xlat10 = max(abs(u_xlat1.x), 1.0);
        u_xlat10 = float(1.0) / u_xlat10;
        u_xlat2.x = u_xlat10 * u_xlat2.x;
        u_xlat10 = u_xlat2.x * u_xlat2.x;
        u_xlat18 = u_xlat10 * 0.0208350997 + -0.0851330012;
        u_xlat18 = u_xlat10 * u_xlat18 + 0.180141002;
        u_xlat18 = u_xlat10 * u_xlat18 + -0.330299497;
        u_xlat10 = u_xlat10 * u_xlat18 + 0.999866009;
        u_xlat18 = u_xlat10 * u_xlat2.x;
        u_xlatb26 = 1.0<abs(u_xlat1.x);
        u_xlat18 = u_xlat18 * -2.0 + 1.57079637;
        u_xlat18 = u_xlatb26 ? u_xlat18 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat10 + u_xlat18;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat14 = max(abs(u_xlat1.x), 1.0);
        u_xlat14 = float(1.0) / u_xlat14;
        u_xlat2.x = u_xlat14 * u_xlat2.x;
        u_xlat14 = u_xlat2.x * u_xlat2.x;
        u_xlat26 = u_xlat14 * 0.0208350997 + -0.0851330012;
        u_xlat26 = u_xlat14 * u_xlat26 + 0.180141002;
        u_xlat26 = u_xlat14 * u_xlat26 + -0.330299497;
        u_xlat14 = u_xlat14 * u_xlat26 + 0.999866009;
        u_xlat26 = u_xlat14 * u_xlat2.x;
        u_xlatb38 = 1.0<abs(u_xlat1.x);
        u_xlat26 = u_xlat26 * -2.0 + 1.57079637;
        u_xlat26 = u_xlatb38 ? u_xlat26 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat14 + u_xlat26;
#else
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat13 = max(abs(u_xlat1.x), 1.0);
        u_xlat13 = float(1.0) / u_xlat13;
        u_xlat2.x = u_xlat13 * u_xlat2.x;
        u_xlat13 = u_xlat2.x * u_xlat2.x;
        u_xlat24 = u_xlat13 * 0.0208350997 + -0.0851330012;
        u_xlat24 = u_xlat13 * u_xlat24 + 0.180141002;
        u_xlat24 = u_xlat13 * u_xlat24 + -0.330299497;
        u_xlat13 = u_xlat13 * u_xlat24 + 0.999866009;
        u_xlat24 = u_xlat13 * u_xlat2.x;
        u_xlatb35 = 1.0<abs(u_xlat1.x);
        u_xlat24 = u_xlat24 * -2.0 + 1.57079637;
        u_xlat24 = u_xlatb35 ? u_xlat24 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat13 + u_xlat24;
#else
        u_xlat10 = max(abs(u_xlat1.x), 1.0);
        u_xlat10 = float(1.0) / u_xlat10;
        u_xlat2.x = u_xlat10 * u_xlat2.x;
        u_xlat10 = u_xlat2.x * u_xlat2.x;
        u_xlat18 = u_xlat10 * 0.0208350997 + -0.0851330012;
        u_xlat18 = u_xlat10 * u_xlat18 + 0.180141002;
        u_xlat18 = u_xlat10 * u_xlat18 + -0.330299497;
        u_xlat10 = u_xlat10 * u_xlat18 + 0.999866009;
        u_xlat18 = u_xlat10 * u_xlat2.x;
        u_xlatb26 = 1.0<abs(u_xlat1.x);
        u_xlat18 = u_xlat18 * -2.0 + 1.57079637;
        u_xlat18 = u_xlatb26 ? u_xlat18 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat10 + u_xlat18;
#endif
#endif
#endif
#endif
#endif
        u_xlat1.x = min(u_xlat1.x, 1.0);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#else
        u_xlat1.x = u_xlat25 * u_xlat1.x + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat1.xx + u_xlat16.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#else
        u_xlat1.x = u_xlat25 * u_xlat1.x + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat1.xx + u_xlat16.xy;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#else
        u_xlat1.x = u_xlat25 * u_xlat1.x + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat1.xx + u_xlat16.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat37 * u_xlat1.x + -1.0;
        u_xlat13.xy = u_xlat0.xy * u_xlat1.xx + u_xlat24.xy;
#else
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#endif
#else
#if defined(_SUN_FLAREPARA)
        u_xlat1.x = u_xlat34 * u_xlat1.x + -1.0;
        u_xlat12.xy = u_xlat0.xy * u_xlat1.xx + u_xlat22.xy;
#else
        u_xlat1.x = u_xlat25 * u_xlat1.x + -1.0;
        u_xlat9.xy = u_xlat0.xy * u_xlat1.xx + u_xlat16.xy;
#endif
#endif
#endif
#endif
#endif
#else
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = min(u_xlat16_0.xyz, vec3(100.0, 100.0, 100.0));
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(0.0773993805, 0.0773993805, 0.0773993805);
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_DISTORTION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
#if defined(_SUN_FLAREPARA)
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat14.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
#if defined(_SUN_FLAREPARA)
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat14.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
#if defined(_SUN_FLAREPARA)
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat14.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat20.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
#if defined(_SUN_FLAREPARA)
    u_xlat18.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#else
    u_xlat14.xy = u_xlat0.xy * _Distortion_Params2.zz + vec2(0.5, 0.5);
#endif
#endif
#endif
#endif
#endif
    u_xlat0.xy = u_xlat0.xy * _Distortion_Params2.zz + (-_Distortion_Params1.xy);
    u_xlat0.xy = u_xlat0.xy * _Distortion_Params1.zw;
    u_xlat1.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat1.x = sqrt(u_xlat1.x);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat11.x);
        u_xlat3 = cos(u_xlat11.x);
        u_xlat11.x = u_xlat2.x / u_xlat3;
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = sin(u_xlat11.x);
#else
        u_xlat2 = sin(u_xlat11.x);
#endif
        u_xlat3 = cos(u_xlat11.x);
#if defined(_SUN_FLAREPARA)
        u_xlat11.x = u_xlat2.x / u_xlat3;
#else
        u_xlat11.x = u_xlat2 / u_xlat3;
#endif
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#else
    u_xlatb8 = 0.0<_Distortion_Params2.w;
    if(u_xlatb8){
        u_xlat8.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat8.x);
        u_xlat3 = cos(u_xlat8.x);
        u_xlat8.x = u_xlat2 / u_xlat3;
        u_xlat15 = float(1.0) / float(u_xlat8.y);
        u_xlat8.x = u_xlat8.x * u_xlat15 + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat8.xx + u_xlat14.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat11.x);
        u_xlat3 = cos(u_xlat11.x);
        u_xlat11.x = u_xlat2.x / u_xlat3;
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = sin(u_xlat11.x);
#else
        u_xlat2 = sin(u_xlat11.x);
#endif
        u_xlat3 = cos(u_xlat11.x);
#if defined(_SUN_FLAREPARA)
        u_xlat11.x = u_xlat2.x / u_xlat3;
#else
        u_xlat11.x = u_xlat2 / u_xlat3;
#endif
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#else
    u_xlatb8 = 0.0<_Distortion_Params2.w;
    if(u_xlatb8){
        u_xlat8.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat8.x);
        u_xlat3 = cos(u_xlat8.x);
        u_xlat8.x = u_xlat2 / u_xlat3;
        u_xlat15 = float(1.0) / float(u_xlat8.y);
        u_xlat8.x = u_xlat8.x * u_xlat15 + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat8.xx + u_xlat14.xy;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat11.x);
        u_xlat3 = cos(u_xlat11.x);
        u_xlat11.x = u_xlat2.x / u_xlat3;
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = sin(u_xlat11.x);
#else
        u_xlat2 = sin(u_xlat11.x);
#endif
        u_xlat3 = cos(u_xlat11.x);
#if defined(_SUN_FLAREPARA)
        u_xlat11.x = u_xlat2.x / u_xlat3;
#else
        u_xlat11.x = u_xlat2 / u_xlat3;
#endif
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#else
    u_xlatb8 = 0.0<_Distortion_Params2.w;
    if(u_xlatb8){
        u_xlat8.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat8.x);
        u_xlat3 = cos(u_xlat8.x);
        u_xlat8.x = u_xlat2 / u_xlat3;
        u_xlat15 = float(1.0) / float(u_xlat8.y);
        u_xlat8.x = u_xlat8.x * u_xlat15 + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat8.xx + u_xlat14.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2.x = sin(u_xlat11.x);
        u_xlat3 = cos(u_xlat11.x);
        u_xlat11.x = u_xlat2.x / u_xlat3;
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb11 = 0.0<_Distortion_Params2.w;
    if(u_xlatb11){
        u_xlat11.xy = u_xlat1.xx * _Distortion_Params2.xy;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = sin(u_xlat11.x);
#else
        u_xlat2 = sin(u_xlat11.x);
#endif
        u_xlat3 = cos(u_xlat11.x);
#if defined(_SUN_FLAREPARA)
        u_xlat11.x = u_xlat2.x / u_xlat3;
#else
        u_xlat11.x = u_xlat2 / u_xlat3;
#endif
        u_xlat21 = float(1.0) / float(u_xlat11.y);
        u_xlat11.x = u_xlat11.x * u_xlat21 + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat11.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb10 = 0.0<_Distortion_Params2.w;
    if(u_xlatb10){
        u_xlat10.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat10.x);
        u_xlat3 = cos(u_xlat10.x);
        u_xlat10.x = u_xlat2 / u_xlat3;
        u_xlat19 = float(1.0) / float(u_xlat10.y);
        u_xlat10.x = u_xlat10.x * u_xlat19 + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat10.xx + u_xlat18.xy;
#else
    u_xlatb8 = 0.0<_Distortion_Params2.w;
    if(u_xlatb8){
        u_xlat8.xy = u_xlat1.xx * _Distortion_Params2.xy;
        u_xlat2 = sin(u_xlat8.x);
        u_xlat3 = cos(u_xlat8.x);
        u_xlat8.x = u_xlat2 / u_xlat3;
        u_xlat15 = float(1.0) / float(u_xlat8.y);
        u_xlat8.x = u_xlat8.x * u_xlat15 + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat8.xx + u_xlat14.xy;
#endif
#endif
#endif
#endif
#endif
    } else {
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
#if defined(_SUN_FLAREPARA)
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#else
        u_xlat22 = float(1.0) / float(u_xlat1.x);
        u_xlat22 = u_xlat22 * _Distortion_Params2.x;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
#if defined(_SUN_FLAREPARA)
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#else
        u_xlat22 = float(1.0) / float(u_xlat1.x);
        u_xlat22 = u_xlat22 * _Distortion_Params2.x;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
#if defined(_SUN_FLAREPARA)
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#else
        u_xlat22 = float(1.0) / float(u_xlat1.x);
        u_xlat22 = u_xlat22 * _Distortion_Params2.x;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#endif
#else
#if defined(_SKY_DIFFUSION)
        u_xlat31 = float(1.0) / float(u_xlat1.x);
        u_xlat31 = u_xlat31 * _Distortion_Params2.x;
#else
#if defined(_SUN_FLAREPARA)
        u_xlat28 = float(1.0) / float(u_xlat1.x);
        u_xlat28 = u_xlat28 * _Distortion_Params2.x;
#else
        u_xlat22 = float(1.0) / float(u_xlat1.x);
        u_xlat22 = u_xlat22 * _Distortion_Params2.x;
#endif
#endif
#endif
#endif
#endif
        u_xlat1.x = u_xlat1.x * _Distortion_Params2.y;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
        u_xlat22 = u_xlat12 * u_xlat2.x;
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#endif
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
#else
        u_xlat2 = u_xlat12 * u_xlat2;
        u_xlat12 = u_xlat2 * u_xlat2;
#endif
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
#if defined(_SUN_FLAREPARA)
        u_xlat22 = u_xlat12 * u_xlat2.x;
#else
        u_xlat22 = u_xlat12 * u_xlat2;
#endif
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = u_xlat2 * u_xlat12 + u_xlat22;
#endif
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#if defined(_SUN_FLAREPARA)
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#else
        u_xlat9 = max(abs(u_xlat1.x), 1.0);
        u_xlat9 = float(1.0) / u_xlat9;
        u_xlat2 = u_xlat9 * u_xlat2;
        u_xlat9 = u_xlat2 * u_xlat2;
        u_xlat16 = u_xlat9 * 0.0208350997 + -0.0851330012;
        u_xlat16 = u_xlat9 * u_xlat16 + 0.180141002;
        u_xlat16 = u_xlat9 * u_xlat16 + -0.330299497;
        u_xlat9 = u_xlat9 * u_xlat16 + 0.999866009;
        u_xlat16 = u_xlat9 * u_xlat2;
        u_xlatb23 = 1.0<abs(u_xlat1.x);
        u_xlat16 = u_xlat16 * -2.0 + 1.57079637;
        u_xlat16 = u_xlatb23 ? u_xlat16 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat9 + u_xlat16;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
        u_xlat22 = u_xlat12 * u_xlat2.x;
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#endif
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
#else
        u_xlat2 = u_xlat12 * u_xlat2;
        u_xlat12 = u_xlat2 * u_xlat2;
#endif
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
#if defined(_SUN_FLAREPARA)
        u_xlat22 = u_xlat12 * u_xlat2.x;
#else
        u_xlat22 = u_xlat12 * u_xlat2;
#endif
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = u_xlat2 * u_xlat12 + u_xlat22;
#endif
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#if defined(_SUN_FLAREPARA)
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#else
        u_xlat9 = max(abs(u_xlat1.x), 1.0);
        u_xlat9 = float(1.0) / u_xlat9;
        u_xlat2 = u_xlat9 * u_xlat2;
        u_xlat9 = u_xlat2 * u_xlat2;
        u_xlat16 = u_xlat9 * 0.0208350997 + -0.0851330012;
        u_xlat16 = u_xlat9 * u_xlat16 + 0.180141002;
        u_xlat16 = u_xlat9 * u_xlat16 + -0.330299497;
        u_xlat9 = u_xlat9 * u_xlat16 + 0.999866009;
        u_xlat16 = u_xlat9 * u_xlat2;
        u_xlatb23 = 1.0<abs(u_xlat1.x);
        u_xlat16 = u_xlat16 * -2.0 + 1.57079637;
        u_xlat16 = u_xlatb23 ? u_xlat16 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat9 + u_xlat16;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
        u_xlat22 = u_xlat12 * u_xlat2.x;
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#endif
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
#else
        u_xlat2 = u_xlat12 * u_xlat2;
        u_xlat12 = u_xlat2 * u_xlat2;
#endif
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
#if defined(_SUN_FLAREPARA)
        u_xlat22 = u_xlat12 * u_xlat2.x;
#else
        u_xlat22 = u_xlat12 * u_xlat2;
#endif
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = u_xlat2 * u_xlat12 + u_xlat22;
#endif
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#if defined(_SUN_FLAREPARA)
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#else
        u_xlat9 = max(abs(u_xlat1.x), 1.0);
        u_xlat9 = float(1.0) / u_xlat9;
        u_xlat2 = u_xlat9 * u_xlat2;
        u_xlat9 = u_xlat2 * u_xlat2;
        u_xlat16 = u_xlat9 * 0.0208350997 + -0.0851330012;
        u_xlat16 = u_xlat9 * u_xlat16 + 0.180141002;
        u_xlat16 = u_xlat9 * u_xlat16 + -0.330299497;
        u_xlat9 = u_xlat9 * u_xlat16 + 0.999866009;
        u_xlat16 = u_xlat9 * u_xlat2;
        u_xlatb23 = 1.0<abs(u_xlat1.x);
        u_xlat16 = u_xlat16 * -2.0 + 1.57079637;
        u_xlat16 = u_xlatb23 ? u_xlat16 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat9 + u_xlat16;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
        u_xlat22 = u_xlat12 * u_xlat2.x;
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = min(abs(u_xlat1.x), 1.0);
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#endif
        u_xlat12 = max(abs(u_xlat1.x), 1.0);
        u_xlat12 = float(1.0) / u_xlat12;
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat12 * u_xlat2.x;
        u_xlat12 = u_xlat2.x * u_xlat2.x;
#else
        u_xlat2 = u_xlat12 * u_xlat2;
        u_xlat12 = u_xlat2 * u_xlat2;
#endif
        u_xlat22 = u_xlat12 * 0.0208350997 + -0.0851330012;
        u_xlat22 = u_xlat12 * u_xlat22 + 0.180141002;
        u_xlat22 = u_xlat12 * u_xlat22 + -0.330299497;
        u_xlat12 = u_xlat12 * u_xlat22 + 0.999866009;
#if defined(_SUN_FLAREPARA)
        u_xlat22 = u_xlat12 * u_xlat2.x;
#else
        u_xlat22 = u_xlat12 * u_xlat2;
#endif
        u_xlatb32 = 1.0<abs(u_xlat1.x);
        u_xlat22 = u_xlat22 * -2.0 + 1.57079637;
        u_xlat22 = u_xlatb32 ? u_xlat22 : float(0.0);
#if defined(_SUN_FLAREPARA)
        u_xlat2.x = u_xlat2.x * u_xlat12 + u_xlat22;
#else
        u_xlat2 = u_xlat2 * u_xlat12 + u_xlat22;
#endif
#else
        u_xlat2 = min(abs(u_xlat1.x), 1.0);
#if defined(_SUN_FLAREPARA)
        u_xlat11 = max(abs(u_xlat1.x), 1.0);
        u_xlat11 = float(1.0) / u_xlat11;
        u_xlat2 = u_xlat11 * u_xlat2;
        u_xlat11 = u_xlat2 * u_xlat2;
        u_xlat20 = u_xlat11 * 0.0208350997 + -0.0851330012;
        u_xlat20 = u_xlat11 * u_xlat20 + 0.180141002;
        u_xlat20 = u_xlat11 * u_xlat20 + -0.330299497;
        u_xlat11 = u_xlat11 * u_xlat20 + 0.999866009;
        u_xlat20 = u_xlat11 * u_xlat2;
        u_xlatb29 = 1.0<abs(u_xlat1.x);
        u_xlat20 = u_xlat20 * -2.0 + 1.57079637;
        u_xlat20 = u_xlatb29 ? u_xlat20 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat11 + u_xlat20;
#else
        u_xlat9 = max(abs(u_xlat1.x), 1.0);
        u_xlat9 = float(1.0) / u_xlat9;
        u_xlat2 = u_xlat9 * u_xlat2;
        u_xlat9 = u_xlat2 * u_xlat2;
        u_xlat16 = u_xlat9 * 0.0208350997 + -0.0851330012;
        u_xlat16 = u_xlat9 * u_xlat16 + 0.180141002;
        u_xlat16 = u_xlat9 * u_xlat16 + -0.330299497;
        u_xlat9 = u_xlat9 * u_xlat16 + 0.999866009;
        u_xlat16 = u_xlat9 * u_xlat2;
        u_xlatb23 = 1.0<abs(u_xlat1.x);
        u_xlat16 = u_xlat16 * -2.0 + 1.57079637;
        u_xlat16 = u_xlatb23 ? u_xlat16 : float(0.0);
        u_xlat2 = u_xlat2 * u_xlat9 + u_xlat16;
#endif
#endif
#endif
#endif
#endif
        u_xlat1.x = min(u_xlat1.x, 1.0);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat22 * u_xlat1.x + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat1.xx + u_xlat14.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat22 * u_xlat1.x + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat1.xx + u_xlat14.xy;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat22 * u_xlat1.x + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat1.xx + u_xlat14.xy;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#else
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2.x) : u_xlat2.x;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
#endif
        u_xlat1.x = u_xlat31 * u_xlat1.x + -1.0;
        u_xlat11.xy = u_xlat0.xy * u_xlat1.xx + u_xlat20.xy;
#else
#if defined(_SUN_FLAREPARA)
        u_xlatb1 = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat28 * u_xlat1.x + -1.0;
        u_xlat10.xy = u_xlat0.xy * u_xlat1.xx + u_xlat18.xy;
#else
        u_xlatb1.x = u_xlat1.x<(-u_xlat1.x);
        u_xlat1.x = (u_xlatb1.x) ? (-u_xlat2) : u_xlat2;
        u_xlat1.x = u_xlat22 * u_xlat1.x + -1.0;
        u_xlat8.xy = u_xlat0.xy * u_xlat1.xx + u_xlat14.xy;
#endif
#endif
#endif
#endif
#endif
#else
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = min(u_xlat16_0.xyz, vec3(100.0, 100.0, 100.0));
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#else
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#else
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#else
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#else
#if !defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_2.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#endif
#endif
#endif
#endif
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(0.0773993805, 0.0773993805, 0.0773993805);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat14 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat14) + 1.0;
    u_xlat16_4.x = u_xlat14 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiScreenFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiScreenFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiScreenFlareColor2.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
#endif
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiSunFlareColor.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat14 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat14) + 1.0;
    u_xlat16_4.x = u_xlat14 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiScreenFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiScreenFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiScreenFlareColor2.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
#endif
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiSunFlareColor.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat14 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat14) + 1.0;
    u_xlat16_4.x = u_xlat14 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiScreenFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiScreenFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiScreenFlareColor2.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
#endif
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiSunFlareColor.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat14 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat14) + 1.0;
    u_xlat16_4.x = u_xlat14 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiScreenFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiScreenFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiScreenFlareColor2.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
#endif
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.5), _MysekaiSunFlareColor.xyzz).xyz;
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb7.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb7.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb7.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_3.xyz = u_xlat16_1.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_3.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
#else
    u_xlatb3.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb3.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb3.z) ? u_xlat16_2.z : u_xlat0.z;
#if defined(_SUN_FLAREPARA)
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_4.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_4.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_4.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_22 = (-u_xlat0.x) + 1.0;
    u_xlat16_4.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat16_4.y = u_xlat16_22 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_4.y = clamp(u_xlat16_4.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_4.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_22 = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_23 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_23 = u_xlat16_23 * _MysekaiSunFlareParam2.x;
    u_xlat16_22 = u_xlat16_22 * _MysekaiSunFlareParam2.x;
    u_xlat16_1.xyz = vec3(u_xlat16_22) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_4.xyz = (-u_xlat16_4.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_4.xyz = u_xlat16_4.xyz * u_xlat16_5.xyz;
    u_xlat16_2.xyz = u_xlat16_6.xyz * u_xlat16_2.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_23) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlat0.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
#endif
#endif
#endif
#endif
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 10:
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.x = (u_xlatb4.x) ? u_xlat16_2.x : u_xlat0.x;
    u_xlat16_1.y = (u_xlatb4.y) ? u_xlat16_2.y : u_xlat0.y;
    u_xlat16_1.z = (u_xlatb4.z) ? u_xlat16_2.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 15:
            u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
            u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = (-u_xlat16_2.xyz) * u_xlat16_3.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat0.xyz * u_xlat16_3.xyz;
            u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
            u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz + u_xlat16_2.xyz;
            u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat4.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat4.xyz;
#endif
            break;
        case 18:
            u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
            u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
            u_xlat16_5.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_5.xyz;
            u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat0.xyz + u_xlat16_3.xyz;
            u_xlat16_5.xyz = sqrt(u_xlat16_1.xyz);
            u_xlat16_6.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_7.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_7.xyz;
            u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_6.xyz + u_xlat16_2.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
            u_xlat16_2.xyz = u_xlat16_2.xyz * u_xlat16_5.xyz + u_xlat16_3.xyz;
            u_xlat0.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat1.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_1.xyz;
            u_xlat16_1.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
#else
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlatb3.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb3.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
#endif
#endif
#endif
#endif
#endif
#endif
    }
#if defined(_BLOOM_LQ)
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat9.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat9.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat9.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat9.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#endif
#endif
    u_xlat16_4.xyz = min(u_xlat16_0.xyz, vec3(100.0, 100.0, 100.0));
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(0.0773993805, 0.0773993805, 0.0773993805);
    u_xlat16_6.xyz = u_xlat16_4.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_6.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat9.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat9.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat9.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat13.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat12.xy, _GlobalMipBias.x).xyz;
#endif
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat9.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
#else
    u_xlatb0 = 0.0<_Bloom_RGBM;
    if(u_xlatb0){
#endif
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
#endif
#endif
#endif
#endif
    }
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat13.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_Bloom_Texture, u_xlat12.xy, _GlobalMipBias.x);
#endif
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
        u_xlat5.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_5.xyz = u_xlat5.xyz;
    }
#endif
#endif
#endif
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0 = texture(_Bloom_Texture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlatb0.x = 0.0<_Bloom_RGBM;
    if(u_xlatb0.x){
        u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
        u_xlat2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
        u_xlat16_2.xyz = u_xlat2.xyz;
    }
#endif
#endif
#endif
#endif
#endif
    u_xlat0.x = _Bloom_Enable_States.x * _Bloom_Params.x;
#if defined(_DISTORTION)
    u_xlat0.xyz = u_xlat0.xxx * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat0.xyz * _Bloom_Params.yzw + u_xlat16_4.xyz;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat10.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat7.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat10.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat7.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat10.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat7.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb10.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat11.x = u_xlatb10.x ? float(1.0) : 0.0;
    u_xlat11.y = u_xlatb10.y ? float(1.0) : 0.0;
    u_xlat11.z = u_xlatb10.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat10.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat2.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat2.xyz + u_xlat2.xyz;
    u_xlat3.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = (-u_xlat2.xyz) * u_xlat3.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat3.xyz = u_xlat16_5.xyz * u_xlat3.xyz;
    u_xlatb7.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat8.x = u_xlatb7.x ? float(1.0) : 0.0;
    u_xlat8.y = u_xlatb7.y ? float(1.0) : 0.0;
    u_xlat8.z = u_xlatb7.z ? float(1.0) : 0.0;
#else
    u_xlat1.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = u_xlat1.xyz + u_xlat1.xyz;
    u_xlat2.xyz = (-u_xlat16_5.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat1.xyz = (-u_xlat1.xyz) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
    u_xlat2.xyz = u_xlat16_5.xyz * u_xlat2.xyz;
    u_xlatb3.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat7.x = u_xlatb3.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb3.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb3.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#endif
#endif
#else
    u_xlat0.xyz = u_xlat0.xxx * u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat0.xyz * _Bloom_Params.yzw + u_xlat16_1.xyz;
    u_xlat4.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = u_xlat4.xyz + u_xlat4.xyz;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat8.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat8.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat8.xyz = u_xlat16_2.xyz * u_xlat8.xyz;
    u_xlatb9.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat10.x = u_xlatb9.x ? float(1.0) : 0.0;
    u_xlat10.y = u_xlatb9.y ? float(1.0) : 0.0;
    u_xlat10.z = u_xlatb9.z ? float(1.0) : 0.0;
#else
    u_xlat5.xyz = (-u_xlat16_2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat4.xyz = (-u_xlat4.xyz) * u_xlat5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat5.xyz = u_xlat16_1.xyz + u_xlat16_1.xyz;
    u_xlat5.xyz = u_xlat16_2.xyz * u_xlat5.xyz;
    u_xlatb6.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat7.x = u_xlatb6.x ? float(1.0) : 0.0;
    u_xlat7.y = u_xlatb6.y ? float(1.0) : 0.0;
    u_xlat7.z = u_xlatb6.z ? float(1.0) : 0.0;
#endif
#endif
#endif
#endif
#endif
;
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
#else
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
#endif
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat10.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat7.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
#else
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
#endif
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat10.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat7.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
#else
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
#endif
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat10.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat7.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
#else
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
#endif
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb10.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb10.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb10.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat11.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat10.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_5.x = (u_xlatb7.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb7.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb7.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat3.xyz * u_xlat8.xyz + u_xlat16_5.xyz;
    u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat2.xyz = vec3(_BloomOverlayStrength) * u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat2.xyz, vec3(0.0, 0.0, 0.0));
#else
    u_xlat16_5.x = (u_xlatb3.x) ? float(0.0) : float(1.0);
    u_xlat16_5.y = (u_xlatb3.y) ? float(0.0) : float(1.0);
    u_xlat16_5.z = (u_xlatb3.z) ? float(0.0) : float(1.0);
    u_xlat16_5.xyz = u_xlat1.xyz * u_xlat16_5.xyz;
    u_xlat16_5.xyz = u_xlat2.xyz * u_xlat7.xyz + u_xlat16_5.xyz;
    u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat1.xyz = vec3(_BloomOverlayStrength) * u_xlat1.xyz + u_xlat16_4.xyz;
    u_xlat16_4.xyz = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#endif
#endif
#endif
#endif
#endif
    u_xlat0.xyz = u_xlat0.xyz * _Bloom_Params.yzw + u_xlat16_4.xyz;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_16 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_15 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_40 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_40 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_40 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_40 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_37 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_37 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_37 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xzw = u_xlat16_9.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_37 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_16 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_15 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_16 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_15 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_40 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_40 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_40 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_40 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_37 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_37 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_37 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xzw = u_xlat16_9.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_37 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_16 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_15 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#endif
    u_xlat16_4.x = dot(u_xlat0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    SV_Target0.xyz = u_xlat16_4.xxx * _GrayscaleColorBalance.xyz;
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_16 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_15 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_40 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_40 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_40 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_40 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_37 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_37 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_37 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xzw = u_xlat16_9.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_37 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_16 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_15 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_16 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_15 = u_xlat16_4.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_9.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#else
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
#endif
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_40 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_40 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_40 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_40 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_40 = u_xlat16_40 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_40) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_37 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_37 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_37 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xzw = u_xlat16_9.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_37 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_37 = u_xlat16_37 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_37) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat13.xy + vec2(-0.5, -0.5);
    u_xlat36 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat36) + 1.0;
    u_xlat16_5.x = u_xlat36 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_16 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_16 = u_xlat16_16 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_16) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat1.xy = u_xlat12.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat1.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_4.x = (-u_xlat33) + 1.0;
    u_xlat16_5.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_4.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_4.xy = log2(u_xlat16_5.xy);
    u_xlat16_4.xy = u_xlat16_4.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_4.xy = exp2(u_xlat16_4.xy);
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareColor.w;
    u_xlat16_4.x = u_xlat16_4.x * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat0.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xzw = u_xlat16_4.xxx * u_xlat16_5.xyz + u_xlat0.xyz;
    u_xlat16_15 = u_xlat16_4.y * _MysekaiSunFlareColor2.w;
    u_xlat16_15 = u_xlat16_15 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_9.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_9.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_9.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_10.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_10.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_10.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_10.xyz;
    u_xlat16_5.xyz = u_xlat16_9.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xzw) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_15) * u_xlat16_5.xyz + u_xlat16_4.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_4.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb1.x) ? u_xlat16_4.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb1.y) ? u_xlat16_4.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb1.z) ? u_xlat16_4.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat0.xyz;
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.x = (u_xlatb9.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb9.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb9.z) ? float(0.0) : float(1.0);
#else
    u_xlat16_2.x = (u_xlatb6.x) ? float(0.0) : float(1.0);
    u_xlat16_2.y = (u_xlatb6.y) ? float(0.0) : float(1.0);
    u_xlat16_2.z = (u_xlatb6.z) ? float(0.0) : float(1.0);
#endif
#endif
#endif
#endif
    u_xlat16_2.xyz = u_xlat4.xyz * u_xlat16_2.xyz;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_2.xyz = u_xlat8.xyz * u_xlat10.xyz + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat5.xyz * u_xlat7.xyz + u_xlat16_2.xyz;
#endif
#endif
#endif
#endif
    u_xlat4.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat4.xyz = vec3(_BloomOverlayStrength) * u_xlat4.xyz + u_xlat16_1.xyz;
    u_xlat16_1.xyz = max(u_xlat4.xyz, vec3(0.0, 0.0, 0.0));
    u_xlat0.xyz = u_xlat0.xyz * _Bloom_Params.yzw + u_xlat16_1.xyz;
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SKY_DIFFUSION)
    u_xlat33 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat30 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb8.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb8.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb8.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb8.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb8.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb8.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb8.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb5.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb5.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb5.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb5.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb5.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb5.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb5.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_12 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_11 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_34 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_34 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#else
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_31 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xzw = u_xlat16_8.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_31 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_12 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat30 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_11 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SKY_DIFFUSION)
    u_xlat33 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat30 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb8.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb8.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb8.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb8.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb8.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb8.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb8.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb5.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb5.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb5.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb5.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb5.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb5.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb5.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_12 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_11 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_34 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_34 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#else
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_31 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xzw = u_xlat16_8.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_31 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_12 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat30 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_11 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#endif
    u_xlat16_1.x = dot(u_xlat0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    SV_Target0.xyz = u_xlat16_1.xxx * _GrayscaleColorBalance.xyz;
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SKY_DIFFUSION)
    u_xlat33 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat30 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb8.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb8.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb8.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb8.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb8.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb8.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb8.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb5.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb5.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb5.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb5.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb5.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb5.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb5.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_12 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_11 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_34 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_34 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#else
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_31 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xzw = u_xlat16_8.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_31 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_12 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat30 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_11 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SKY_DIFFUSION)
    u_xlat33 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat30 = dot(u_xlat4.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb8.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb8.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb8.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb8.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb8.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb8.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb8.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb5.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb5.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb5.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb5.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb5.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb5.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb5.z) ? float(0.0) : float(1.0);
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_12 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_11 = u_xlat16_1.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#else
    u_xlat16_8.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#else
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
#endif
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_34 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_34 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_34) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#else
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_31 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xzw = u_xlat16_8.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_31 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_31) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat33 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat33) + 1.0;
    u_xlat16_2.x = u_xlat33 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_12 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_12 = u_xlat16_12 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_12) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlat4.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat30 = dot(u_xlat4.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_1.x = (-u_xlat30) + 1.0;
    u_xlat16_2.x = u_xlat30 + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_1.x + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_1.xy = log2(u_xlat16_2.xy);
    u_xlat16_1.xy = u_xlat16_1.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_1.xy = exp2(u_xlat16_1.xy);
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareColor.w;
    u_xlat16_1.x = u_xlat16_1.x * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat0.xyz + u_xlat0.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_3.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat0.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xzw = u_xlat16_1.xxx * u_xlat16_2.xyz + u_xlat0.xyz;
    u_xlat16_11 = u_xlat16_1.y * _MysekaiSunFlareColor2.w;
    u_xlat16_11 = u_xlat16_11 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xzw * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xzw) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_8.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_8.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_8.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_9.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_9.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_9.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_9.xyz;
    u_xlat16_2.xyz = u_xlat16_8.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xzw) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_11) * u_xlat16_2.xyz + u_xlat16_1.xzw;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb4.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat0.xyzx).xyz;
    u_xlat16_1.xyz = u_xlat0.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat0.xyz = log2(abs(u_xlat0.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
    u_xlat0.xyz = u_xlat0.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    {
        vec3 hlslcc_movcTemp = u_xlat0;
        hlslcc_movcTemp.x = (u_xlatb4.x) ? u_xlat16_1.x : u_xlat0.x;
        hlslcc_movcTemp.y = (u_xlatb4.y) ? u_xlat16_1.y : u_xlat0.y;
        hlslcc_movcTemp.z = (u_xlatb4.z) ? u_xlat16_1.z : u_xlat0.z;
        u_xlat0 = hlslcc_movcTemp;
    }
#endif
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat0.xyz;
#endif
#endif
#else
#if defined(_DISTORTION)
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat8.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat8.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#endif
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat8.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#endif
#else
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
#else
#if defined(_SUN_FLAREPARA)
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat10.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat8.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
#endif
#endif
    u_xlat16_4.xyz = min(u_xlat16_0.xyz, vec3(100.0, 100.0, 100.0));
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(0.0773993805, 0.0773993805, 0.0773993805);
    u_xlat16_6.xyz = u_xlat16_4.xyz + vec3(0.0549999997, 0.0549999997, 0.0549999997);
    u_xlat16_6.xyz = u_xlat16_6.xyz * vec3(0.947867334, 0.947867334, 0.947867334);
    u_xlat0.xyz = log2(abs(u_xlat16_6.xyz));
    u_xlat0.xyz = u_xlat0.xyz * vec3(2.4000001, 2.4000001, 2.4000001);
    u_xlat0.xyz = exp2(u_xlat0.xyz);
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
    }
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat20.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat20.x) + 1.0;
    u_xlat16_5.x = u_xlat20.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#else
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat18.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat18.x) + 1.0;
    u_xlat16_5.x = u_xlat18.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiScreenFlareParam1.w);
#else
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiScreenFlareParam1.w);
#endif
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
#if defined(_SKY_DIFFUSION)
    u_xlat16_34 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_31 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
    }
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb0.xw = greaterThanEqual(vec4(0.00313080009, 0.0, 0.0, 0.00313080009), u_xlat16_4.xxxy).xw;
    u_xlat16_34 = u_xlat16_4.x * 12.9232101;
    u_xlat10 = log2(abs(u_xlat16_4.x));
    u_xlat10 = u_xlat10 * 0.416666657;
    u_xlat10 = exp2(u_xlat10);
    u_xlat10 = u_xlat10 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_34 : u_xlat10;
    u_xlat16_4.x = u_xlat16_4.y * 12.9232101;
    u_xlat1.x = log2(abs(u_xlat16_4.y));
    u_xlat1.x = u_xlat1.x * 0.416666657;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb0.w) ? u_xlat16_4.x : u_xlat1.x;
    u_xlatb30 = 0.00313080009>=u_xlat16_4.z;
    u_xlat16_4.x = u_xlat16_4.z * 12.9232101;
    u_xlat1.x = log2(abs(u_xlat16_4.z));
    u_xlat1.x = u_xlat1.x * 0.416666657;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb30) ? u_xlat16_4.x : u_xlat1.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb1.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb1.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb1.z) ? u_xlat16_5.z : u_xlat0.z;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
    }
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat20.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat20.x) + 1.0;
    u_xlat16_5.x = u_xlat20.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#else
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat18.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat18.x) + 1.0;
    u_xlat16_5.x = u_xlat18.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiScreenFlareParam1.w);
#else
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiScreenFlareParam1.w);
#endif
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
#if defined(_SKY_DIFFUSION)
    u_xlat16_34 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_31 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
    }
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb0.xw = greaterThanEqual(vec4(0.00313080009, 0.0, 0.0, 0.00313080009), u_xlat16_4.xxxy).xw;
    u_xlat16_34 = u_xlat16_4.x * 12.9232101;
    u_xlat10 = log2(abs(u_xlat16_4.x));
    u_xlat10 = u_xlat10 * 0.416666657;
    u_xlat10 = exp2(u_xlat10);
    u_xlat10 = u_xlat10 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_34 : u_xlat10;
    u_xlat16_4.x = u_xlat16_4.y * 12.9232101;
    u_xlat1.x = log2(abs(u_xlat16_4.y));
    u_xlat1.x = u_xlat1.x * 0.416666657;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb0.w) ? u_xlat16_4.x : u_xlat1.x;
    u_xlatb30 = 0.00313080009>=u_xlat16_4.z;
    u_xlat16_4.x = u_xlat16_4.z * 12.9232101;
    u_xlat1.x = log2(abs(u_xlat16_4.z));
    u_xlat1.x = u_xlat1.x * 0.416666657;
    u_xlat1.x = exp2(u_xlat1.x);
    u_xlat1.x = u_xlat1.x * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb30) ? u_xlat16_4.x : u_xlat1.x;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb1.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb1.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb1.z) ? u_xlat16_5.z : u_xlat0.z;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#endif
#endif
#endif
    u_xlat16_4.x = dot(u_xlat0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    SV_Target0.xyz = u_xlat16_4.xxx * _GrayscaleColorBalance.xyz;
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
    }
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat20.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat20.x) + 1.0;
    u_xlat16_5.x = u_xlat20.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#else
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat18.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat18.x) + 1.0;
    u_xlat16_5.x = u_xlat18.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiScreenFlareParam1.w);
#else
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiScreenFlareParam1.w);
#endif
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
#if defined(_SKY_DIFFUSION)
    u_xlat16_34 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_31 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
    }
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb0.x = 0.00313080009>=u_xlat16_4.x;
    u_xlat16_34 = u_xlat16_4.x * 12.9232101;
    u_xlat10 = log2(abs(u_xlat16_4.x));
    u_xlat10 = u_xlat10 * 0.416666657;
    u_xlat10 = exp2(u_xlat10);
    u_xlat10 = u_xlat10 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_34 : u_xlat10;
    u_xlatb10 = 0.00313080009>=u_xlat16_4.y;
    u_xlat16_4.x = u_xlat16_4.y * 12.9232101;
    u_xlat20.x = log2(abs(u_xlat16_4.y));
    u_xlat20.x = u_xlat20.x * 0.416666657;
    u_xlat20.x = exp2(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb10) ? u_xlat16_4.x : u_xlat20.x;
    u_xlatb20 = 0.00313080009>=u_xlat16_4.z;
    u_xlat16_4.x = u_xlat16_4.z * 12.9232101;
    u_xlat30 = log2(abs(u_xlat16_4.z));
    u_xlat30 = u_xlat30 * 0.416666657;
    u_xlat30 = exp2(u_xlat30);
    u_xlat30 = u_xlat30 * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb20) ? u_xlat16_4.x : u_xlat30;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb1.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb1.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb1.z) ? u_xlat16_5.z : u_xlat0.z;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
#if defined(_SKY_DIFFUSION)
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 10:
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
            break;
        default:
            break;
    }
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat20.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat20.x) + 1.0;
    u_xlat16_5.x = u_xlat20.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#else
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat18.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat18.x) + 1.0;
    u_xlat16_5.x = u_xlat18.x + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
#endif
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
#if defined(_SKY_DIFFUSION)
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiScreenFlareParam1.w);
#else
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiScreenFlareParam1.w);
#endif
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
#if defined(_SKY_DIFFUSION)
    u_xlat16_34 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_31 = u_xlat16_5.x * _MysekaiScreenFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiScreenFlareParam2.x;
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiScreenFlareParam2.x;
#endif
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
#endif
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SKY_DIFFUSION)
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#else
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#endif
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
#if defined(_SKY_DIFFUSION)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat16_0.xyz = texture(_SkyDiffusionTex, u_xlat11.xy, _GlobalMipBias.x).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + vec3(-0.217637643, -0.217637643, -0.217637643);
    u_xlat0.xyz = u_xlat0.xyz * vec3(_DiffusionContrast) + vec3(0.217637643, 0.217637643, 0.217637643);
    u_xlat0.xyz = clamp(u_xlat0.xyz, 0.0, 1.0);
    switch(_DiffusionBlendMode){
        case 6:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat0.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 10:
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 15:
            u_xlat16_5.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
            u_xlat16_6.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = (-u_xlat16_5.xyz) * u_xlat16_6.xyz + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat0.xyz * u_xlat16_6.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlatb2.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb2.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb2.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb2.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb2.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb2.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb2.z) ? float(0.0) : float(1.0);
#else
            u_xlatb1.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), u_xlat16_4.xyzx).xyz;
            u_xlat16_7.x = (u_xlatb1.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb1.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb1.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb1.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb1.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb1.z) ? float(0.0) : float(1.0);
#endif
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat2.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat2.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat1.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
            u_xlat1.xyz = vec3(_SkyDiffusionIntensity) * u_xlat1.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat1.xyz;
#endif
            break;
        case 18:
            u_xlat16_5.xyz = u_xlat16_4.xyz + u_xlat16_4.xyz;
            u_xlat16_6.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
            u_xlat16_7.xyz = (-u_xlat0.xyz) * vec3(2.0, 2.0, 2.0) + vec3(1.0, 1.0, 1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_7.xyz;
            u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat0.xyz + u_xlat16_6.xyz;
            u_xlat16_7.xyz = sqrt(u_xlat16_4.xyz);
            u_xlat16_8.xyz = u_xlat0.xyz * vec3(2.0, 2.0, 2.0) + vec3(-1.0, -1.0, -1.0);
            u_xlat16_9.xyz = (-u_xlat0.xyz) + vec3(1.0, 1.0, 1.0);
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_9.xyz;
            u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_8.xyz + u_xlat16_5.xyz;
            u_xlatb0.xyz = greaterThanEqual(u_xlat0.xyzx, vec4(0.5, 0.5, 0.5, 0.0)).xyz;
            u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
            u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
            u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
            u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
            u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
            u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
            u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
            u_xlat16_5.xyz = u_xlat16_5.xyz * u_xlat16_7.xyz + u_xlat16_6.xyz;
            u_xlat0.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
#if defined(_SUN_FLAREPARA)
            u_xlat4.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat4.xyz;
#else
            u_xlat0.xyz = vec3(_SkyDiffusionIntensity) * u_xlat0.xyz + u_xlat16_4.xyz;
            u_xlat16_4.xyz = u_xlat0.xyz;
#endif
            break;
        default:
            break;
    }
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = u_xlat11.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_34 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_34 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_34 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_34 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_34 = u_xlat16_34 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_34) * u_xlat16_5.xyz + u_xlat16_4.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#else
    u_xlatb0.x = 0.00313080009>=u_xlat16_4.x;
    u_xlat16_34 = u_xlat16_4.x * 12.9232101;
    u_xlat10 = log2(abs(u_xlat16_4.x));
    u_xlat10 = u_xlat10 * 0.416666657;
    u_xlat10 = exp2(u_xlat10);
    u_xlat10 = u_xlat10 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_34 : u_xlat10;
    u_xlatb10 = 0.00313080009>=u_xlat16_4.y;
    u_xlat16_4.x = u_xlat16_4.y * 12.9232101;
    u_xlat20.x = log2(abs(u_xlat16_4.y));
    u_xlat20.x = u_xlat20.x * 0.416666657;
    u_xlat20.x = exp2(u_xlat20.x);
    u_xlat20.x = u_xlat20.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb10) ? u_xlat16_4.x : u_xlat20.x;
    u_xlatb20 = 0.00313080009>=u_xlat16_4.z;
    u_xlat16_4.x = u_xlat16_4.z * 12.9232101;
    u_xlat30 = log2(abs(u_xlat16_4.z));
    u_xlat30 = u_xlat30 * 0.416666657;
    u_xlat30 = exp2(u_xlat30);
    u_xlat30 = u_xlat30 * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb20) ? u_xlat16_4.x : u_xlat30;
#endif
#else
#if defined(_SUN_FLAREPARA)
    u_xlatb2.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat0.z;
    u_xlat0.xy = u_xlat10.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_31 = (-u_xlat0.x) + 1.0;
    u_xlat16_5.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_5.x = clamp(u_xlat16_5.x, 0.0, 1.0);
    u_xlat16_5.y = u_xlat16_31 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_5.y = clamp(u_xlat16_5.y, 0.0, 1.0);
    u_xlat16_5.xy = log2(u_xlat16_5.xy);
    u_xlat16_5.xy = u_xlat16_5.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_5.xy = exp2(u_xlat16_5.xy);
    u_xlat16_31 = u_xlat16_5.x * _MysekaiSunFlareColor.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xzw = u_xlat16_4.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_5.xzw = u_xlat16_5.xzw + u_xlat16_5.xzw;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xzw = u_xlat16_7.xyz * u_xlat16_5.xzw + u_xlat16_6.xyz;
    u_xlat16_5.xzw = (-u_xlat16_4.xyz) + u_xlat16_5.xzw;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xzw + u_xlat16_4.xyz;
    u_xlat16_31 = u_xlat16_5.y * _MysekaiSunFlareColor2.w;
    u_xlat16_31 = u_xlat16_31 * _MysekaiSunFlareParam2.x;
    u_xlat16_5.xyz = u_xlat16_4.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = (-u_xlat16_4.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz + u_xlat16_6.xyz;
    u_xlat16_7.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_6.xyz = (-u_xlat16_6.xyz) * u_xlat16_7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_7.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_7.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_7.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_8.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_8.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_8.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_6.xyz = u_xlat16_6.xyz * u_xlat16_8.xyz;
    u_xlat16_5.xyz = u_xlat16_7.xyz * u_xlat16_5.xyz + u_xlat16_6.xyz;
    u_xlat16_5.xyz = (-u_xlat16_4.xyz) + u_xlat16_5.xyz;
    u_xlat16_4.xyz = vec3(u_xlat16_31) * u_xlat16_5.xyz + u_xlat16_4.xyz;
#else
    u_xlatb1.xyz = greaterThanEqual(vec4(0.0404499993, 0.0404499993, 0.0404499993, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_4.x = (u_xlatb1.x) ? u_xlat16_5.x : u_xlat0.x;
    u_xlat16_4.y = (u_xlatb1.y) ? u_xlat16_5.y : u_xlat0.y;
    u_xlat16_4.z = (u_xlatb1.z) ? u_xlat16_5.z : u_xlat0.z;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_4.xyzx).xyz;
    u_xlat16_5.xyz = u_xlat16_4.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat1.xyz = log2(abs(u_xlat16_4.xyz));
    u_xlat1.xyz = u_xlat1.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat1.xyz = exp2(u_xlat1.xyz);
    u_xlat1.xyz = u_xlat1.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_5.x : u_xlat1.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_5.y : u_xlat1.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_5.z : u_xlat1.z;
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat0.xyz;
#endif
#else
#if defined(_GRAYSCALE)
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat16 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat16) + 1.0;
    u_xlat16_2.x = u_xlat16 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiScreenFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb0.xw = greaterThanEqual(vec4(0.00313080009, 0.0, 0.0, 0.00313080009), u_xlat16_1.xxxy).xw;
    u_xlat16_25 = u_xlat16_1.x * 12.9232101;
    u_xlat8 = log2(abs(u_xlat16_1.x));
    u_xlat8 = u_xlat8 * 0.416666657;
    u_xlat8 = exp2(u_xlat8);
    u_xlat8 = u_xlat8 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_25 : u_xlat8;
    u_xlat16_1.x = u_xlat16_1.y * 12.9232101;
    u_xlat4.x = log2(abs(u_xlat16_1.y));
    u_xlat4.x = u_xlat4.x * 0.416666657;
    u_xlat4.x = exp2(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb0.w) ? u_xlat16_1.x : u_xlat4.x;
    u_xlatb24 = 0.00313080009>=u_xlat16_1.z;
    u_xlat16_1.x = u_xlat16_1.z * 12.9232101;
    u_xlat4.x = log2(abs(u_xlat16_1.z));
    u_xlat4.x = u_xlat4.x * 0.416666657;
    u_xlat4.x = exp2(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb24) ? u_xlat16_1.x : u_xlat4.x;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat16 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat16) + 1.0;
    u_xlat16_2.x = u_xlat16 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiScreenFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb0.xw = greaterThanEqual(vec4(0.00313080009, 0.0, 0.0, 0.00313080009), u_xlat16_1.xxxy).xw;
    u_xlat16_25 = u_xlat16_1.x * 12.9232101;
    u_xlat8 = log2(abs(u_xlat16_1.x));
    u_xlat8 = u_xlat8 * 0.416666657;
    u_xlat8 = exp2(u_xlat8);
    u_xlat8 = u_xlat8 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_25 : u_xlat8;
    u_xlat16_1.x = u_xlat16_1.y * 12.9232101;
    u_xlat4.x = log2(abs(u_xlat16_1.y));
    u_xlat4.x = u_xlat4.x * 0.416666657;
    u_xlat4.x = exp2(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb0.w) ? u_xlat16_1.x : u_xlat4.x;
    u_xlatb24 = 0.00313080009>=u_xlat16_1.z;
    u_xlat16_1.x = u_xlat16_1.z * 12.9232101;
    u_xlat4.x = log2(abs(u_xlat16_1.z));
    u_xlat4.x = u_xlat4.x * 0.416666657;
    u_xlat4.x = exp2(u_xlat4.x);
    u_xlat4.x = u_xlat4.x * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb24) ? u_xlat16_1.x : u_xlat4.x;
#endif
#endif
#endif
#endif
    u_xlat16_1.x = dot(u_xlat0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    SV_Target0.xyz = u_xlat16_1.xxx * _GrayscaleColorBalance.xyz;
#else
#if defined(_PARTICLE_BLOOM_LQ)
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat16 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat16) + 1.0;
    u_xlat16_2.x = u_xlat16 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiScreenFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb0.x = 0.00313080009>=u_xlat16_1.x;
    u_xlat16_25 = u_xlat16_1.x * 12.9232101;
    u_xlat8 = log2(abs(u_xlat16_1.x));
    u_xlat8 = u_xlat8 * 0.416666657;
    u_xlat8 = exp2(u_xlat8);
    u_xlat8 = u_xlat8 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_25 : u_xlat8;
    u_xlatb8 = 0.00313080009>=u_xlat16_1.y;
    u_xlat16_1.x = u_xlat16_1.y * 12.9232101;
    u_xlat16 = log2(abs(u_xlat16_1.y));
    u_xlat16 = u_xlat16 * 0.416666657;
    u_xlat16 = exp2(u_xlat16);
    u_xlat16 = u_xlat16 * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb8) ? u_xlat16_1.x : u_xlat16;
    u_xlatb16 = 0.00313080009>=u_xlat16_1.z;
    u_xlat16_1.x = u_xlat16_1.z * 12.9232101;
    u_xlat24 = log2(abs(u_xlat16_1.z));
    u_xlat24 = u_xlat24 * 0.416666657;
    u_xlat24 = exp2(u_xlat24);
    u_xlat24 = u_xlat24 * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb16) ? u_xlat16_1.x : u_xlat24;
#endif
#endif
#endif
#else
#if defined(_SCREEN_FLAREPARA)
#if defined(_SKY_DIFFUSION)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
#if defined(_SUN_FLAREPARA)
    u_xlat16 = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat16) + 1.0;
    u_xlat16_2.x = u_xlat16 + (-_MysekaiScreenFlareParam1.z);
#else
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiScreenFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiScreenFlareParam1.z);
#endif
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiScreenFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiScreenFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiScreenFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiScreenFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiScreenFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiScreenFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiScreenFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiScreenFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
#if defined(_SUN_FLAREPARA)
    u_xlatb4.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb4.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb4.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb4.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb4.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb4.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb4.z) ? float(0.0) : float(1.0);
#else
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiScreenFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
#endif
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#if defined(_SUN_FLAREPARA)
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
#endif
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#endif
#else
#if defined(_SKY_DIFFUSION)
#if defined(_SUN_FLAREPARA)
    u_xlat0.xy = vs_TEXCOORD0.xy + vec2(-0.5, -0.5);
    u_xlat0.x = dot(u_xlat0.xy, _MysekaiSunFlareParam1.xy);
    u_xlat16_25 = (-u_xlat0.x) + 1.0;
    u_xlat16_2.x = u_xlat0.x + (-_MysekaiSunFlareParam1.z);
    u_xlat16_2.x = clamp(u_xlat16_2.x, 0.0, 1.0);
    u_xlat16_2.y = u_xlat16_25 + (-_MysekaiSunFlareParam1.w);
    u_xlat16_2.y = clamp(u_xlat16_2.y, 0.0, 1.0);
    u_xlat16_2.xy = log2(u_xlat16_2.xy);
    u_xlat16_2.xy = u_xlat16_2.xy * _MysekaiSunFlareParam2.yy;
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_25 = u_xlat16_2.x * _MysekaiSunFlareColor.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xzw = u_xlat16_1.xyz * _MysekaiSunFlareColor.xyz;
    u_xlat16_2.xzw = u_xlat16_2.xzw + u_xlat16_2.xzw;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xzw = u_xlat16_5.xyz * u_xlat16_2.xzw + u_xlat16_3.xyz;
    u_xlat16_2.xzw = (-u_xlat16_1.xyz) + u_xlat16_2.xzw;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xzw + u_xlat16_1.xyz;
    u_xlat16_25 = u_xlat16_2.y * _MysekaiSunFlareColor2.w;
    u_xlat16_25 = u_xlat16_25 * _MysekaiSunFlareParam2.x;
    u_xlat16_2.xyz = u_xlat16_1.xyz * _MysekaiSunFlareColor2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = (-_MysekaiSunFlareColor2.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_3.xyz = (-u_xlat16_3.xyz) * u_xlat16_5.xyz + vec3(1.0, 1.0, 1.0);
    u_xlatb0.xyz = greaterThanEqual(vec4(0.5, 0.5, 0.5, 0.0), _MysekaiSunFlareColor2.xyzx).xyz;
    u_xlat16_5.x = (u_xlatb0.x) ? float(1.0) : float(0.0);
    u_xlat16_5.y = (u_xlatb0.y) ? float(1.0) : float(0.0);
    u_xlat16_5.z = (u_xlatb0.z) ? float(1.0) : float(0.0);
    u_xlat16_6.x = (u_xlatb0.x) ? float(0.0) : float(1.0);
    u_xlat16_6.y = (u_xlatb0.y) ? float(0.0) : float(1.0);
    u_xlat16_6.z = (u_xlatb0.z) ? float(0.0) : float(1.0);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_6.xyz;
    u_xlat16_2.xyz = u_xlat16_5.xyz * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + u_xlat16_2.xyz;
    u_xlat16_1.xyz = vec3(u_xlat16_25) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    u_xlatb0.xyz = greaterThanEqual(vec4(0.00313080009, 0.00313080009, 0.00313080009, 0.0), u_xlat16_1.xyzx).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * vec3(12.9232101, 12.9232101, 12.9232101);
    u_xlat4.xyz = log2(abs(u_xlat16_1.xyz));
    u_xlat4.xyz = u_xlat4.xyz * vec3(0.416666657, 0.416666657, 0.416666657);
    u_xlat4.xyz = exp2(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(1.05499995, 1.05499995, 1.05499995) + vec3(-0.0549999997, -0.0549999997, -0.0549999997);
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_2.x : u_xlat4.x;
    u_xlat0.y = (u_xlatb0.y) ? u_xlat16_2.y : u_xlat4.y;
    u_xlat0.z = (u_xlatb0.z) ? u_xlat16_2.z : u_xlat4.z;
#else
    u_xlatb0.x = 0.00313080009>=u_xlat16_1.x;
    u_xlat16_25 = u_xlat16_1.x * 12.9232101;
    u_xlat8 = log2(abs(u_xlat16_1.x));
    u_xlat8 = u_xlat8 * 0.416666657;
    u_xlat8 = exp2(u_xlat8);
    u_xlat8 = u_xlat8 * 1.05499995 + -0.0549999997;
    u_xlat0.x = (u_xlatb0.x) ? u_xlat16_25 : u_xlat8;
    u_xlatb8 = 0.00313080009>=u_xlat16_1.y;
    u_xlat16_1.x = u_xlat16_1.y * 12.9232101;
    u_xlat16 = log2(abs(u_xlat16_1.y));
    u_xlat16 = u_xlat16 * 0.416666657;
    u_xlat16 = exp2(u_xlat16);
    u_xlat16 = u_xlat16 * 1.05499995 + -0.0549999997;
    u_xlat0.y = (u_xlatb8) ? u_xlat16_1.x : u_xlat16;
    u_xlatb16 = 0.00313080009>=u_xlat16_1.z;
    u_xlat16_1.x = u_xlat16_1.z * 12.9232101;
    u_xlat24 = log2(abs(u_xlat16_1.z));
    u_xlat24 = u_xlat24 * 0.416666657;
    u_xlat24 = exp2(u_xlat24);
    u_xlat24 = u_xlat24 * 1.05499995 + -0.0549999997;
    u_xlat0.z = (u_xlatb16) ? u_xlat16_1.x : u_xlat24;
#endif
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat0.xyz;
#endif
#endif
#endif
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
}
