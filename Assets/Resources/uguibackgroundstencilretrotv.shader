// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Custom/UI/Background/Stencil/RetroTV"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
[Toggle] _EnableVerticalLine ("Enable VerticalLive", Float) = 1
[Toggle] _EnableScanLine ("Enable ScanLine", Float) = 1
[Toggle] _EnableScanLineTail ("Enable ScanLineTail", Float) = 1
_ScanLineScale ("ScanLine Scale", Float) = 500
_ScanLineTail ("ScanLine Tail", Float) = 1.9
_ScanLineTailSpeed ("ScanLine TailSpeed", Float) = -0.1
[Toggle] _EnableBarrel ("Enable Barrel", Float) = 1
_BarrelStrength ("Barrel Strength", Range(0,1)) = 0
_BarrelPintch ("Barrel Factor", Range(0,1)) = 1
_SimulateFrameRate ("Simulate Frame Rate", Range(0.1,60)) = 15
_ColorNoiseRatio ("Color Noise Raito", Range(0,1)) = 0
_NoiseFactor ("NoiseFactor", Vector) = (0,0,0,0)
_NoiseOffset ("Offset", Vector) = (0,0,0,0)
_SinNoiseWidth ("SineNoiseWidth", Float) = 0
_SinNoiseScale ("SinNoiseScale", Float) = 0
_SinNoiseOffset ("SinNoiseOffset", Float) = 0
[Toggle] _EnableVignet ("Enable Vignet", Float) = 1
_VignetFactor ("Vignet Factor", Float) = 15
_StencilComp ("Stencil Comparison", Float) = 6
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
}
SubShader {
Tags { "QUEUE"="Transparent" }
LOD 0
GrabPass {  }
Pass {
Tags { "QUEUE"="Transparent" }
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
Ref [_Stencil]
ReadMask [_StencilReadMask]
WriteMask [_StencilWriteMask]
Comp [_StencilComp]
Pass [_StencilOp]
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
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _GrabTexture_ST;
in highp vec4 in_POSITION0;
out mediump vec2 vs_TEXCOORD0;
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
    u_xlat0.xyz = u_xlat0.xyw * vec3(0.5, 0.5, 0.5);
    u_xlat0.xy = u_xlat0.zz + u_xlat0.xy;
    u_xlat0.xy = u_xlat0.xy * _GrabTexture_ST.xy + _GrabTexture_ST.zw;
    vs_TEXCOORD0.xy = u_xlat0.xy;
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
uniform 	vec4 _Time;
uniform 	vec4 _ScreenParams;
uniform 	mediump float _EnableVerticalLine;
uniform 	mediump float _EnableScanLine;
uniform 	mediump float _EnableScanLineTail;
uniform 	mediump float _ScanLineScale;
uniform 	mediump float _ScanLineTail;
uniform 	mediump float _ScanLineTailSpeed;
uniform 	mediump float _EnableBarrel;
uniform 	mediump float _BarrelStrength;
uniform 	mediump float _BarrelPintch;
uniform 	mediump float _SimulateFrameRate;
uniform 	mediump float _EnableVignet;
uniform 	mediump float _VignetFactor;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump vec3 u_xlat16_0;
ivec4 u_xlati0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
bool u_xlatb4;
mediump vec2 u_xlat16_10;
mediump float u_xlat16_13;
mediump float u_xlat16_14;
void main()
{
    u_xlat0 = vs_TEXCOORD0.x * _ScreenParams.x;
    u_xlat0 = u_xlat0 * 0.333333343;
    u_xlatb4 = u_xlat0>=(-u_xlat0);
    u_xlat0 = fract(abs(u_xlat0));
    u_xlat0 = (u_xlatb4) ? u_xlat0 : (-u_xlat0);
    u_xlati0.yz = ivec2(uvec2(lessThan(vec4(0.0, 0.333299994, 0.666599989, 0.0), vec4(u_xlat0)).yz) * 0xFFFFFFFFu);
    u_xlati0.xw = ivec2(uvec2(lessThan(vec4(u_xlat0), vec4(0.333299994, 0.0, 0.0, 0.666599989)).xw) * 0xFFFFFFFFu);
    u_xlati0.x = int(uint(uint(u_xlati0.z) | uint(u_xlati0.x)));
    u_xlat16_1.x = (u_xlati0.y != 0) ? float(1.0) : float(0.0);
    u_xlat16_1.y = (u_xlati0.w != 0) ? float(1.0) : float(0.0);
    u_xlat16_1.z = (u_xlati0.x != 0) ? float(1.0) : float(0.0);
    u_xlat16_13 = _BarrelStrength * 0.5;
    u_xlat16_2.xy = vs_TEXCOORD0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat16_10.x = dot(u_xlat16_2.xy, u_xlat16_2.xy);
    u_xlat16_10.x = sqrt(u_xlat16_10.x);
    u_xlat16_10.x = (-u_xlat16_10.x) * _BarrelPintch + 1.0;
    u_xlat16_10.x = min(u_xlat16_10.x, 1.0);
    u_xlat16_13 = u_xlat16_13 * u_xlat16_10.x;
    u_xlat16_10.xy = vec2(u_xlat16_13) * u_xlat16_2.xy;
    u_xlat16_10.xy = vec2(vec2(_EnableBarrel, _EnableBarrel)) * (-u_xlat16_10.xy) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_GrabTexture, u_xlat16_10.xy).xyz;
    u_xlat16_3.xyz = u_xlat16_1.xzy * u_xlat16_0.xyz;
    u_xlat16_1.xyz = (-u_xlat16_0.xyz) + u_xlat16_3.xyz;
    u_xlat16_1.xyz = vec3(_EnableVerticalLine) * u_xlat16_1.xyz + u_xlat16_0.xyz;
    u_xlat0 = _Time.y * _SimulateFrameRate;
    u_xlat0 = floor(u_xlat0);
    u_xlat0 = u_xlat0 / _SimulateFrameRate;
    u_xlat16_13 = u_xlat0 * 10.0;
    u_xlat16_10.x = u_xlat0 * _ScanLineTailSpeed + vs_TEXCOORD0.y;
    u_xlat16_10.x = fract(u_xlat16_10.x);
    u_xlat16_10.x = u_xlat16_10.x + _ScanLineTail;
    u_xlat16_10.x = u_xlat16_10.x + -1.0;
    u_xlat16_14 = vs_TEXCOORD0.y * _ScanLineScale;
    u_xlat16_13 = u_xlat16_13 * _ScanLineTailSpeed + u_xlat16_14;
    u_xlat16_13 = sin(u_xlat16_13);
    u_xlat16_13 = u_xlat16_13 * 0.5 + 1.0;
    u_xlat16_13 = min(u_xlat16_13, 1.0);
    u_xlat16_13 = u_xlat16_13 * 0.5 + 0.5;
    u_xlat16_3.xyz = u_xlat16_1.xyz * vec3(u_xlat16_13) + (-u_xlat16_1.xyz);
    u_xlat16_1.xyz = vec3(vec3(_EnableScanLine, _EnableScanLine, _EnableScanLine)) * u_xlat16_3.xyz + u_xlat16_1.xyz;
    u_xlat16_13 = min(_ScanLineTail, 1.0);
    u_xlat16_13 = u_xlat16_10.x / u_xlat16_13;
    u_xlat16_13 = clamp(u_xlat16_13, 0.0, 1.0);
    u_xlat16_3.xyz = u_xlat16_1.xyz * vec3(u_xlat16_13) + (-u_xlat16_1.xyz);
    u_xlat16_1.xyz = vec3(vec3(_EnableScanLineTail, _EnableScanLineTail, _EnableScanLineTail)) * u_xlat16_3.xyz + u_xlat16_1.xyz;
    u_xlat16_10.xy = abs(u_xlat16_2.yx) * vec2(0.0625, 0.111111112);
    u_xlat16_10.xy = u_xlat16_10.xy * u_xlat16_10.xy;
    u_xlat16_2.xy = u_xlat16_10.xy * u_xlat16_2.xy + u_xlat16_2.xy;
    u_xlat16_2.xy = log2(abs(u_xlat16_2.xy));
    u_xlat16_2.xy = u_xlat16_2.xy * vec2(vec2(_VignetFactor, _VignetFactor));
    u_xlat16_2.xy = exp2(u_xlat16_2.xy);
    u_xlat16_13 = u_xlat16_2.y + u_xlat16_2.x;
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) * vec3(u_xlat16_13);
    SV_Target0.xyz = vec3(_EnableVignet) * u_xlat16_2.xyz + u_xlat16_1.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
}
