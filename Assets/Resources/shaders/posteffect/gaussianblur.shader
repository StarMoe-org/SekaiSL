// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/CP/PostEffect/GaussianBlur"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_SamplingDistance ("Sampling Distance", Float) = 1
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
uniform 	vec4 _MainTex_ST;
uniform 	float _SamplingDistance;
uniform 	vec4 _Vector;
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out mediump vec2 vs_TEXCOORD0;
mediump  vec4 phase0_Output0_0;
out mediump vec2 vs_TEXCOORD1;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    u_xlat1.zw = vec2(_SamplingDistance) * _Vector.xy;
    u_xlat1.xy = (-u_xlat1.zw) * vec2(3.0, 3.0) + u_xlat0.xy;
    phase0_Output0_0 = u_xlat1;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = u_xlat0 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat0.wwww + u_xlat1;
vs_TEXCOORD0 = phase0_Output0_0.xy;
vs_TEXCOORD1 = phase0_Output0_0.zw;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
vec4 ImmCB_0[7];
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec2 vs_TEXCOORD0;
in mediump vec2 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec2 u_xlat16_1;
int u_xlati2;
mediump vec4 u_xlat16_3;
bool u_xlatb6;
void main()
{
ImmCB_0[0] = vec4(0.0359999985,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.112999998,0.0,0.0,0.0);
ImmCB_0[2] = vec4(0.216000006,0.0,0.0,0.0);
ImmCB_0[3] = vec4(0.268999994,0.0,0.0,0.0);
ImmCB_0[4] = vec4(0.216000006,0.0,0.0,0.0);
ImmCB_0[5] = vec4(0.112999998,0.0,0.0,0.0);
ImmCB_0[6] = vec4(0.0359999985,0.0,0.0,0.0);
    u_xlat16_0.x = float(0.0);
    u_xlat16_0.y = float(0.0);
    u_xlat16_0.z = float(0.0);
    u_xlat16_0.w = float(0.0);
    u_xlat16_1.xy = vs_TEXCOORD0.xy;
    u_xlati2 = 0;
    while(true){
        u_xlatb6 = u_xlati2>=7;
        if(u_xlatb6){break;}
        u_xlat16_3 = texture(_MainTex, u_xlat16_1.xy);
        u_xlat0 = u_xlat16_3 * ImmCB_0[u_xlati2].xxxx + u_xlat16_0;
        u_xlat16_1.xy = u_xlat16_1.xy + vs_TEXCOORD1.xy;
        u_xlati2 = u_xlati2 + 1;
        u_xlat16_0 = u_xlat0;
    }
    SV_Target0 = u_xlat16_0;
    return;
}
#endif
ENDGLSL
}
}
}
