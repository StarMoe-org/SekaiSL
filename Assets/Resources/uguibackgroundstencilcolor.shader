// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Custom/UI/Background/Stencil/Color"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_EffectRatio ("EffectRatio", Range(0,1)) = 1
[MaterialToggle] _NegativePositiveInverse ("NegativePositiveInverse", Float) = 0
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
uniform 	mediump vec4 _EffectColorFactor;
uniform 	mediump vec4 _CorrectionColor;
uniform 	mediump float _EffectRatio;
uniform 	mediump float _NegativePositiveInverse;
uniform 	int _CorrectionCalcType;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec3 u_xlat16_2;
bvec4 u_xlatb2;
mediump vec3 u_xlat16_3;
mediump vec4 u_xlat16_4;
bvec3 u_xlatb5;
mediump float u_xlat16_18;
void main()
{
    u_xlat16_0.xyz = (_CorrectionCalcType != 0) ? vec3(0.0, 0.0, 0.0) : _CorrectionColor.xyz;
    u_xlat16_1 = texture(_GrabTexture, vs_TEXCOORD0.xy);
    u_xlat16_2.xyz = (-u_xlat16_1.xyz) + vec3(1.0, 1.0, 1.0);
    u_xlat16_18 = dot(u_xlat16_1.xyz, vec3(0.298911989, 0.586610973, 0.114478));
    u_xlat16_2.xyz = (-vec3(u_xlat16_18)) * _EffectColorFactor.xyz + u_xlat16_2.xyz;
    u_xlat16_3.xyz = vec3(u_xlat16_18) * _EffectColorFactor.xyz;
    u_xlat16_2.xyz = vec3(vec3(_NegativePositiveInverse, _NegativePositiveInverse, _NegativePositiveInverse)) * u_xlat16_2.xyz + u_xlat16_3.xyz;
    u_xlat16_0.xyz = u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlatb2 = equal(ivec4(_CorrectionCalcType), ivec4(1, 2, 3, 4));
    u_xlat16_3.xyz = (u_xlatb2.x) ? (-_CorrectionColor.xyz) : vec3(0.0, 0.0, 0.0);
    u_xlat16_4.x = (u_xlatb2.y) ? float(1.0) : float(0.0);
    u_xlat16_4.y = (u_xlatb2.z) ? float(1.0) : float(0.0);
    u_xlat16_4.z = (u_xlatb2.w) ? float(1.0) : float(0.0);
    u_xlat16_0.xyz = u_xlat16_0.xyz + u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * _CorrectionColor.xyz + (-u_xlat16_0.xyz);
    u_xlat16_0.xyz = u_xlat16_4.xxx * u_xlat16_3.xyz + u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz / _CorrectionColor.xyz;
    u_xlat16_3.xyz = (-u_xlat16_0.xyz) + u_xlat16_3.xyz;
    u_xlat16_0.xyz = u_xlat16_4.yyy * u_xlat16_3.xyz + u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * _CorrectionColor.xyz;
    u_xlatb5.xyz = greaterThanEqual(u_xlat16_3.xyzx, (-u_xlat16_3.xyzx)).xyz;
    u_xlat16_3.x = (u_xlatb5.x) ? _CorrectionColor.x : (-_CorrectionColor.x);
    u_xlat16_3.y = (u_xlatb5.y) ? _CorrectionColor.y : (-_CorrectionColor.y);
    u_xlat16_3.z = (u_xlatb5.z) ? _CorrectionColor.z : (-_CorrectionColor.z);
    u_xlat16_4.xyw = vec3(1.0, 1.0, 1.0) / u_xlat16_3.xyz;
    u_xlat16_4.xyw = u_xlat16_0.xyz * u_xlat16_4.xyw;
    u_xlat16_4.xyw = fract(u_xlat16_4.xyw);
    u_xlat16_3.xyz = u_xlat16_3.xyz * u_xlat16_4.xyw + (-u_xlat16_0.xyz);
    u_xlat16_0.xyz = u_xlat16_4.zzz * u_xlat16_3.xyz + u_xlat16_0.xyz;
    u_xlat16_0.xyz = (-u_xlat16_1.xyz) + u_xlat16_0.xyz;
    SV_Target0.xyz = vec3(_EffectRatio) * u_xlat16_0.xyz + u_xlat16_1.xyz;
    SV_Target0.w = u_xlat16_1.w;
    return;
}
#endif
ENDGLSL
}
}
}
