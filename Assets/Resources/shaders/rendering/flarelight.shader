// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sekai/SekaiRP/Flarelight"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
}
SubShader {
Tags { "QUEUE"="Geometry" "RenderType"="Opaque" }
LOD 100
Pass {
Tags { "LIGHTMODE"="SekaiBase" "QUEUE"="Geometry" "RenderType"="Opaque" }
Blend One One, One One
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
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 rp_FlareLightFactor;
UNITY_LOCATION(0) uniform mediump sampler2D _FlareLightTex;
in highp vec4 in_POSITION0;
out highp float vs_TEXCOORD0;
vec4 u_xlat0;
vec4 u_xlat1;
void main()
{
    u_xlat0.x = max(rp_FlareLightFactor.w, 0.00100000005);
    u_xlat0.xy = in_POSITION0.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy + rp_FlareLightFactor.xy;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4glstate_matrix_projection[1];
    u_xlat0 = hlslcc_mtx4x4glstate_matrix_projection[0] * u_xlat0.xxxx + u_xlat1;
    gl_Position = u_xlat0 + hlslcc_mtx4x4glstate_matrix_projection[3];
    u_xlat0.xy = in_POSITION0.xy * vec2(0.5, 0.5) + vec2(0.5, 0.5);
    u_xlat0.x = textureLod(_FlareLightTex, u_xlat0.xy, 0.0).x;
    vs_TEXCOORD0 = u_xlat0.x;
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
uniform 	mediump vec4 rp_FlareLightColor;
in highp float vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
vec3 u_xlat1;
void main()
{
    u_xlat16_0.xyz = rp_FlareLightColor.www * rp_FlareLightColor.xyz;
    u_xlat1.x = (-vs_TEXCOORD0) + 1.0;
    u_xlat1.xyz = u_xlat16_0.xyz * u_xlat1.xxx;
    SV_Target0.xyz = u_xlat1.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
}
