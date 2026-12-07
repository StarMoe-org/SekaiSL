// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/UI/UIDollyZoomEffect"
{
Properties {
[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
[PerRendererData] _Color ("Tint", Color) = (1,1,1,1)
_SamplingDistance ("Sampling Distance", Float) = 0
_DistortionStrength ("Distortion Strength", Float) = 0
_StencilComp ("Stencil Comparison", Float) = 8
_Stencil ("Stencil ID", Float) = 0
_StencilOp ("Stencil Operation", Float) = 0
_StencilWriteMask ("Stencil Write Mask", Float) = 255
_StencilReadMask ("Stencil Read Mask", Float) = 255
_ColorMask ("Color Mask", Float) = 15
}
SubShader {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Tags { "CanUseSpriteAtlas"="true" "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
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
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec2 vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = in_TEXCOORD0.xy;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
    vs_COLOR0 = in_COLOR0 * _Color;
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
vec4 ImmCB_0[7];
uniform 	vec4 _MainTex_ST;
uniform 	mediump vec4 _MainTex_TexelSize;
uniform 	float _SamplingDistance;
uniform 	float _DistortionStrength;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD1;
in mediump vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
bool u_xlatb1;
vec3 u_xlat2;
int u_xlati2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
bool u_xlatb8;
vec2 u_xlat12;
vec2 u_xlat14;
int u_xlati16;
bool u_xlatb22;
void main()
{
ImmCB_0[0] = vec4(0.0359999985,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.112999998,0.0,0.0,0.0);
ImmCB_0[2] = vec4(0.216000006,0.0,0.0,0.0);
ImmCB_0[3] = vec4(0.268999994,0.0,0.0,0.0);
ImmCB_0[4] = vec4(0.216000006,0.0,0.0,0.0);
ImmCB_0[5] = vec4(0.112999998,0.0,0.0,0.0);
ImmCB_0[6] = vec4(0.0359999985,0.0,0.0,0.0);
    u_xlat0.xy = vs_TEXCOORD1.xy + vec2(-0.5, -0.5);
    u_xlat12.x = dot(u_xlat0.xy, u_xlat0.xy);
    u_xlat12.x = _DistortionStrength * u_xlat12.x + 1.0;
    u_xlat0.xy = u_xlat0.xy * u_xlat12.xx + vec2(0.5, 0.5);
    u_xlat0.xy = clamp(u_xlat0.xy, 0.0, 1.0);
    u_xlat0.xy = u_xlat0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat12.xy = _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlatb1 = 0.00100000005<_SamplingDistance;
    if(u_xlatb1){
        u_xlat1 = _MainTex_TexelSize.xyxy * vec4(0.0, 1.0, 1.0, 0.0);
        u_xlat2.yz = u_xlat1.yz * vec2(_SamplingDistance);
        u_xlat2.x = _SamplingDistance;
        u_xlat2.xy = (-u_xlat2.xy) * vec2(0.0, 3.0) + u_xlat0.xy;
        u_xlat3.x = u_xlat2.z * 3.0;
        u_xlat3.y = 0.0;
        u_xlat14.xy = u_xlat0.xy + (-u_xlat3.xy);
        u_xlat16_3.x = float(0.0);
        u_xlat16_3.y = float(0.0);
        u_xlat16_3.z = float(0.0);
        u_xlat16_3.w = float(0.0);
        u_xlat4.xy = u_xlat2.xy;
        u_xlati16 = 0;
        while(true){
            u_xlatb22 = u_xlati16>=7;
            if(u_xlatb22){break;}
            u_xlat5.xy = max(u_xlat4.xy, _MainTex_ST.zw);
            u_xlat5.xy = min(u_xlat12.xy, u_xlat5.xy);
            u_xlat16_5 = texture(_MainTex, u_xlat5.xy);
            u_xlat5 = u_xlat16_5 * ImmCB_0[u_xlati16].xxxx;
            u_xlat3 = u_xlat5 * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat16_3;
            u_xlat4.xy = u_xlat1.xy * vec2(_SamplingDistance) + u_xlat4.xy;
            u_xlati16 = u_xlati16 + 1;
            u_xlat16_3 = u_xlat3;
        }
        u_xlat16_4 = u_xlat16_3;
        u_xlat1.xy = u_xlat14.xy;
        u_xlati2 = 0;
        while(true){
            u_xlatb8 = u_xlati2>=7;
            if(u_xlatb8){break;}
            u_xlat5.xy = max(u_xlat1.xy, _MainTex_ST.zw);
            u_xlat5.xy = min(u_xlat12.xy, u_xlat5.xy);
            u_xlat16_5 = texture(_MainTex, u_xlat5.xy);
            u_xlat5 = u_xlat16_5 * ImmCB_0[u_xlati2].xxxx;
            u_xlat4 = u_xlat5 * vec4(0.5, 0.5, 0.5, 0.5) + u_xlat16_4;
            u_xlat1.xy = u_xlat1.zw * vec2(_SamplingDistance) + u_xlat1.xy;
            u_xlati2 = u_xlati2 + 1;
            u_xlat16_4 = u_xlat4;
        }
        SV_Target0 = u_xlat16_4 * vs_COLOR0;
    } else {
        u_xlat0.xy = max(u_xlat0.xy, _MainTex_ST.zw);
        u_xlat0.xy = min(u_xlat12.xy, u_xlat0.xy);
        u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
        u_xlat0 = u_xlat16_0 * vs_COLOR0;
        SV_Target0 = u_xlat0;
    }
    return;
}
#endif
ENDGLSL
}
}
}
