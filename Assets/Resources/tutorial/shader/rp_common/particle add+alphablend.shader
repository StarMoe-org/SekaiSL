// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Sekai/SekaiRP/Particle-Add+AlphaBlend"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_HueShift ("Hue Shift", Range(-180,180)) = 0
_Saturation ("Saturation", Range(0,2)) = 1
_Brightness ("Brightness", Range(0,2)) = 1
[HideInInspector] _FadeAlpha ("Fade Alpha", Range(0,1)) = 1
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
LOD 0
Pass {
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="SekaiBlend" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend One OneMinusSrcAlpha, One OneMinusSrcAlpha
BlendOp Add, Add
ColorMask RGB
Cull Off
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
uniform 	float rp_LowResolutionRenderingViewDirBias;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerCamera {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_Time;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_SinTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_CosTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DeltaTime;
	UNITY_UNIFORM vec3                _WorldSpaceCameraPos;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ProjectionParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ScreenParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ZBufferParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_OrthoParams;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(2) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_WorldToObject[4];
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
UNITY_BINDING(0) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _MainTex_ST;
	UNITY_UNIFORM float                _HueShift;
	UNITY_UNIFORM float                _Saturation;
	UNITY_UNIFORM float                _Brightness;
	UNITY_UNIFORM float                _FadeAlpha;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec3 in_TEXCOORD0;
in highp vec3 in_NORMAL0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb2;
float u_xlat9;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_TEXCOORD0.z;
    vs_COLOR0 = in_COLOR0;
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlatb2 = u_xlat9<0.0;
    u_xlat9 = min(abs(u_xlat9), 1.0);
    u_xlat2.x = (u_xlatb2) ? -1.0 : 1.0;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat2.xxx;
    u_xlat2.x = (-u_xlat9) + 1.0;
    u_xlat9 = u_xlat9 * u_xlat2.x;
    u_xlat9 = u_xlat9 * rp_LowResolutionRenderingViewDirBias;
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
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
	UNITY_UNIFORM vec4                _MainTex_ST;
	UNITY_UNIFORM float                _HueShift;
	UNITY_UNIFORM float                _Saturation;
	UNITY_UNIFORM float                _Brightness;
	UNITY_UNIFORM float                _FadeAlpha;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp vec2 vs_TEXCOORD0;
in highp float vs_TEXCOORD1;
in mediump vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
float u_xlat2;
mediump vec4 u_xlat16_2;
bool u_xlatb2;
vec4 u_xlat3;
vec3 u_xlat4;
float u_xlat5;
float u_xlat6;
void main()
{
    u_xlat0.z = float(-1.0);
    u_xlat0.w = float(0.666666687);
    u_xlat1.z = float(1.0);
    u_xlat1.w = float(-1.0);
    u_xlat16_2 = texture(_MainTex, vs_TEXCOORD0.xy);
    u_xlat3 = u_xlat16_2 * vs_COLOR0;
    u_xlatb2 = u_xlat3.y>=u_xlat3.z;
    u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
    u_xlat0.xy = u_xlat3.zy;
    u_xlat1.xy = vs_COLOR0.yz * u_xlat16_2.yz + (-u_xlat0.xy);
    u_xlat0 = vec4(u_xlat2) * u_xlat1.xywz + u_xlat0.xywz;
    u_xlat1.z = u_xlat0.w;
    u_xlatb2 = u_xlat3.x>=u_xlat0.x;
    u_xlat2 = u_xlatb2 ? 1.0 : float(0.0);
    u_xlat0.w = u_xlat3.x;
    u_xlat6 = u_xlat3.w * _FadeAlpha;
    u_xlat1.xyw = u_xlat0.wyx;
    u_xlat1 = (-u_xlat0) + u_xlat1;
    u_xlat0 = vec4(u_xlat2) * u_xlat1 + u_xlat0;
    u_xlat1.x = min(u_xlat0.y, u_xlat0.w);
    u_xlat1.x = u_xlat0.x + (-u_xlat1.x);
    u_xlat5 = u_xlat1.x * 6.0 + 1.00000001e-10;
    u_xlat4.x = (-u_xlat0.y) + u_xlat0.w;
    u_xlat4.x = u_xlat4.x / u_xlat5;
    u_xlat4.x = u_xlat4.x + u_xlat0.z;
    u_xlat4.x = _HueShift * 0.00277777785 + abs(u_xlat4.x);
    u_xlat4.x = fract(u_xlat4.x);
    u_xlat4.xyz = u_xlat4.xxx + vec3(1.0, 0.666666687, 0.333333343);
    u_xlat4.xyz = fract(u_xlat4.xyz);
    u_xlat4.xyz = u_xlat4.xyz * vec3(6.0, 6.0, 6.0) + vec3(-3.0, -3.0, -3.0);
    u_xlat4.xyz = abs(u_xlat4.xyz) + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = clamp(u_xlat4.xyz, 0.0, 1.0);
    u_xlat4.xyz = u_xlat4.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat5 = u_xlat0.x + 1.00000001e-10;
    u_xlat0.x = u_xlat0.x * _Brightness;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat1.x = u_xlat1.x / u_xlat5;
    u_xlat1.x = u_xlat1.x * _Saturation;
    u_xlat1.x = clamp(u_xlat1.x, 0.0, 1.0);
    u_xlat4.xyz = u_xlat1.xxx * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat4.xyz * u_xlat0.xxx;
    SV_Target0.xyz = vec3(u_xlat6) * u_xlat0.xyz;
    u_xlatb0 = 0.5>=vs_TEXCOORD1;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat0.x = u_xlat0.x * u_xlat6;
    SV_Target0.w = u_xlat0.x;
    return;
}
#endif
ENDGLSL
}
Pass {
Tags { "IGNOREPROJECTOR"="true" "LIGHTMODE"="SekaiBlendOver" "PreviewType"="Plane" "QUEUE"="Transparent" "RenderType"="Transparent" }
Blend One One, One One
BlendOp Add, Add
ColorMask RGB
Cull Off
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
uniform 	float rp_LowResolutionRenderingViewDirBias;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityPerCamera {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_Time;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_SinTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_CosTime;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_DeltaTime;
	UNITY_UNIFORM vec3                _WorldSpaceCameraPos;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ProjectionParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ScreenParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedX_ZBufferParams;
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_OrthoParams;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(1) uniform UnityPerDraw {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_ObjectToWorld[4];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_WorldToObject[4];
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
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(3) uniform UnityPerMaterial {
#endif
	UNITY_UNIFORM vec4                _MainTex_ST;
	UNITY_UNIFORM float Xhlslcc_UnusedX_HueShift;
	UNITY_UNIFORM float Xhlslcc_UnusedX_Saturation;
	UNITY_UNIFORM float Xhlslcc_UnusedX_Brightness;
	UNITY_UNIFORM float Xhlslcc_UnusedX_FadeAlpha;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
in highp vec4 in_POSITION0;
in mediump vec4 in_COLOR0;
in highp vec3 in_TEXCOORD0;
in highp vec3 in_NORMAL0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD1;
out mediump vec4 vs_COLOR0;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bool u_xlatb2;
float u_xlat9;
void main()
{
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1 = in_TEXCOORD0.z;
    vs_COLOR0 = in_COLOR0;
    u_xlat0.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat0.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat0.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat9 = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat0.xyz = vec3(u_xlat9) * u_xlat0.xyz;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat9 = dot(u_xlat2.xyz, u_xlat2.xyz);
    u_xlat9 = inversesqrt(u_xlat9);
    u_xlat2.xyz = vec3(u_xlat9) * u_xlat2.xyz;
    u_xlat9 = dot(u_xlat0.xyz, u_xlat2.xyz);
    u_xlatb2 = u_xlat9<0.0;
    u_xlat9 = min(abs(u_xlat9), 1.0);
    u_xlat2.x = (u_xlatb2) ? -1.0 : 1.0;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat2.xxx;
    u_xlat2.x = (-u_xlat9) + 1.0;
    u_xlat9 = u_xlat9 * u_xlat2.x;
    u_xlat9 = u_xlat9 * rp_LowResolutionRenderingViewDirBias;
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat9) + u_xlat1.xyz;
    u_xlat2 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat2;
    u_xlat0 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat2;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat0;
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
precision highp float;
precision highp int;
layout(location = 0) out mediump vec4 SV_Target0;
void main()
{
    SV_Target0 = vec4(0.100000001, 0.100000001, 0.100000001, 1.0);
    return;
}
#endif
ENDGLSL
}
}
}
