// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sekai/PostEffect/GaussianBlur-Plus"
{
Properties {
}
SubShader {
Tags {  }
LOD 0
Pass {
Name "BASE"
Tags {  }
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
in highp vec4 in_POSITION0;
in highp vec2 in_TEXCOORD0;
out highp vec2 vs_TEXCOORD0;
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
vec4 ImmCB_0[4];
uniform 	vec4 _MainTex_TexelSize;
uniform 	vec2 _Vector;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
int u_xlati12;
vec2 u_xlat15;
mediump float u_xlat16_19;
void main()
{
ImmCB_0[0] = vec4(0.324000001,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.231999993,0.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0855000019,0.0,0.0,0.0);
ImmCB_0[3] = vec4(0.0205000006,0.0,0.0,0.0);
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat16_1.xyz = u_xlat16_0.xyz * vec3(0.324000001, 0.324000001, 0.324000001);
    u_xlat16_19 = u_xlat16_0.w + -0.5;
    u_xlat16_19 = abs(u_xlat16_19) * 5.0;
    u_xlat0.xy = _MainTex_TexelSize.xy * _Vector.xy;
    u_xlat16_2.xyz = u_xlat16_1.xyz;
    for(int u_xlati_loop_1 = 1 ; u_xlati_loop_1<4 ; u_xlati_loop_1++)
    {
        u_xlat3.x = float(u_xlati_loop_1);
        u_xlat3.xy = u_xlat0.xy * u_xlat3.xx;
        u_xlat15.xy = u_xlat3.xy * vec2(u_xlat16_19) + vs_TEXCOORD0.xy;
        u_xlat16_4.xyz = texture(_MainTex, u_xlat15.xy).xyz;
        u_xlat3.xy = (-u_xlat3.xy) * vec2(u_xlat16_19) + vs_TEXCOORD0.xy;
        u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
        u_xlat16_5.xyz = u_xlat16_3.xyz * ImmCB_0[u_xlati_loop_1].xxx;
        u_xlat16_5.xyz = u_xlat16_4.xyz * ImmCB_0[u_xlati_loop_1].xxx + u_xlat16_5.xyz;
        u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_5.xyz;
    }
    SV_Target0.xyz = u_xlat16_2.xyz;
    SV_Target0.w = u_xlat16_0.w;
    return;
}
#endif
ENDGLSL
}
}
}
