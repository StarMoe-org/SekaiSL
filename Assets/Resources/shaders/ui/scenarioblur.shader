// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/Scenario/ScenarioGuassianBlur"
{
Properties {
_MainTex ("Base (RGB)", 2D) = "white" {}
_BlurSize ("BlurSizee", Float) = 1
}
SubShader {
Tags {  }
LOD 0
Pass {
Name "GAUSSIAN_BLUR_VERTICAL"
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
uniform 	mediump vec4 _MainTex_TexelSize;
uniform 	float _BlurSize;
in highp vec4 in_POSITION0;
in mediump vec2 in_TEXCOORD0;
out mediump vec2 vs_TEXCOORD0;
out mediump vec2 vs_TEXCOORD1;
out mediump vec2 vs_TEXCOORD2;
out mediump vec2 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
vec4 u_xlat1;
mediump float u_xlat16_2;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat16_2 = _MainTex_TexelSize.y + _MainTex_TexelSize.y;
    u_xlat0.w = u_xlat16_2 * _BlurSize;
    u_xlat0.y = _MainTex_TexelSize.y * _BlurSize;
    u_xlat0.x = float(0.0);
    u_xlat0.z = float(0.0);
    u_xlat1 = u_xlat0 + in_TEXCOORD0.xyxy;
    u_xlat0 = (-u_xlat0) + in_TEXCOORD0.xyxy;
    vs_TEXCOORD2.xy = u_xlat0.xy;
    vs_TEXCOORD4.xy = u_xlat0.zw;
    vs_TEXCOORD1.xy = u_xlat1.xy;
    vs_TEXCOORD3.xy = u_xlat1.zw;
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec2 vs_TEXCOORD0;
in mediump vec2 vs_TEXCOORD1;
in mediump vec2 vs_TEXCOORD2;
in mediump vec2 vs_TEXCOORD3;
in mediump vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD1.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz * vec3(0.244200006, 0.244200006, 0.244200006);
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.40259999, 0.40259999, 0.40259999) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.244200006, 0.244200006, 0.244200006) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD3.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.0544999987, 0.0544999987, 0.0544999987) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD4.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.0544999987, 0.0544999987, 0.0544999987) + u_xlat0.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "GAUSSIAN_BLUR_HORIZONTAL"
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
uniform 	mediump vec4 _MainTex_TexelSize;
uniform 	float _BlurSize;
in highp vec4 in_POSITION0;
in mediump vec2 in_TEXCOORD0;
out mediump vec2 vs_TEXCOORD0;
out mediump vec2 vs_TEXCOORD1;
out mediump vec2 vs_TEXCOORD2;
out mediump vec2 vs_TEXCOORD3;
out mediump vec2 vs_TEXCOORD4;
vec4 u_xlat0;
vec4 u_xlat1;
mediump float u_xlat16_2;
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
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat16_2 = _MainTex_TexelSize.x + _MainTex_TexelSize.x;
    u_xlat0.z = u_xlat16_2 * _BlurSize;
    u_xlat0.x = _MainTex_TexelSize.x * _BlurSize;
    u_xlat0.y = float(0.0);
    u_xlat0.w = float(0.0);
    u_xlat1 = u_xlat0 + in_TEXCOORD0.xyxy;
    u_xlat0 = (-u_xlat0) + in_TEXCOORD0.xyxy;
    vs_TEXCOORD2.xy = u_xlat0.xy;
    vs_TEXCOORD4.xy = u_xlat0.zw;
    vs_TEXCOORD1.xy = u_xlat1.xy;
    vs_TEXCOORD3.xy = u_xlat1.zw;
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in mediump vec2 vs_TEXCOORD0;
in mediump vec2 vs_TEXCOORD1;
in mediump vec2 vs_TEXCOORD2;
in mediump vec2 vs_TEXCOORD3;
in mediump vec2 vs_TEXCOORD4;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
void main()
{
    u_xlat16_0.xyz = texture(_MainTex, vs_TEXCOORD1.xy).xyz;
    u_xlat0.xyz = u_xlat16_0.xyz * vec3(0.244200006, 0.244200006, 0.244200006);
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD0.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.40259999, 0.40259999, 0.40259999) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD2.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.244200006, 0.244200006, 0.244200006) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD3.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.0544999987, 0.0544999987, 0.0544999987) + u_xlat0.xyz;
    u_xlat16_1.xyz = texture(_MainTex, vs_TEXCOORD4.xy).xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.0544999987, 0.0544999987, 0.0544999987) + u_xlat0.xyz;
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
Fallback "Diffuse"
}
