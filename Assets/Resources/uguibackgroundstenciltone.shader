// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Custom/UI/Background/Stencil/Tone"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
_SaturationRatio ("SaturationRatio", Range(0,1)) = 1
_BrightnessRatio ("BrightnessRatio", Range(0,1)) = 1
[MaterialToggle] _NegativePositiveInverse ("NegativePositiveInverse", Float) = 2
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
uniform 	mediump float _BrightnessRatio;
uniform 	mediump float _SaturationRatio;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
int u_xlati3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
bvec4 u_xlatb5;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_8;
bvec3 u_xlatb10;
mediump vec2 u_xlat16_11;
mediump float u_xlat16_15;
mediump float u_xlat16_22;
void main()
{
    u_xlat16_0 = texture(_GrabTexture, vs_TEXCOORD0.xy);
    u_xlat16_1.x = max(u_xlat16_0.x, u_xlat16_0.y);
    u_xlat16_8.x = min(u_xlat16_0.y, u_xlat16_0.x);
    u_xlat16_1.x = max(u_xlat16_0.z, u_xlat16_1.x);
    u_xlat16_8.x = min(u_xlat16_0.z, u_xlat16_8.x);
    u_xlat16_8.x = (-u_xlat16_8.x) + u_xlat16_1.x;
    u_xlat16_15 = u_xlat16_8.x / u_xlat16_1.x;
    u_xlat16_22 = u_xlat16_15 * _SaturationRatio;
    u_xlat16_22 = u_xlat16_22 * 255.0;
    u_xlat16_15 = u_xlat16_15 * 127.5 + u_xlat16_22;
    u_xlat16_22 = u_xlat16_1.x * _BrightnessRatio;
    u_xlat16_2.x = u_xlat16_1.x * 0.5 + u_xlat16_22;
    u_xlatb3.x = u_xlat16_15==0.0;
    if(u_xlatb3.x){
        u_xlat16_2.xyz = u_xlat16_2.xxx;
    } else {
        u_xlatb3.xy = equal(u_xlat16_0.yzyy, u_xlat16_0.xyxx).xy;
        u_xlatb3.x = u_xlatb3.y && u_xlatb3.x;
        u_xlat16_4.xyz = (-u_xlat16_0.zxy) + u_xlat16_0.yzx;
        u_xlat16_4.xyz = u_xlat16_4.xyz / u_xlat16_8.xxx;
        u_xlat16_8.x = u_xlat16_4.x * 60.0;
        u_xlatb10.xyz = equal(u_xlat16_0.xyzz, u_xlat16_1.xxxx).xyz;
        u_xlat16_1.xw = u_xlat16_4.yz * vec2(60.0, 60.0) + vec2(120.0, 240.0);
        u_xlat16_22 = (u_xlatb10.z) ? u_xlat16_1.w : 0.0;
        u_xlat16_1.x = (u_xlatb10.y) ? u_xlat16_1.x : u_xlat16_22;
        u_xlat16_1.x = (u_xlatb10.x) ? u_xlat16_8.x : u_xlat16_1.x;
        u_xlat16_1.x = (u_xlatb3.x) ? 0.0 : u_xlat16_1.x;
        u_xlatb3.x = u_xlat16_1.x<0.0;
        u_xlat16_8.x = u_xlat16_1.x + 360.0;
        u_xlat16_1.x = (u_xlatb3.x) ? u_xlat16_8.x : u_xlat16_1.x;
        u_xlat16_8.x = u_xlat16_15 * 0.00392156886;
        u_xlat16_2.z = (-u_xlat16_8.x) * u_xlat16_2.x + u_xlat16_2.x;
        u_xlat16_8.x = u_xlat16_1.x * 0.0166666675;
        u_xlati3 = int(u_xlat16_8.x);
        if(u_xlati3 == 0) {
            u_xlat16_15 = (-u_xlat16_2.z) + u_xlat16_2.x;
            u_xlat16_2.y = u_xlat16_8.x * u_xlat16_15 + u_xlat16_2.z;
        } else {
            u_xlat16_8.xyz = (-u_xlat16_1.xxx) + vec3(120.0, 240.0, 360.0);
            u_xlat16_8.xyz = u_xlat16_8.xyz * vec3(0.0166666675, 0.0166666675, 0.0166666675);
            u_xlat16_4.x = (-u_xlat16_2.z) + u_xlat16_2.x;
            u_xlat16_11.xy = u_xlat16_1.xx + vec2(-120.0, -240.0);
            u_xlat16_11.xy = u_xlat16_11.xy * vec2(0.0166666675, 0.0166666675);
            u_xlatb5 = equal(ivec4(u_xlati3), ivec4(1, 2, 3, 4));
            u_xlat16_6.xy = u_xlat16_11.xy * u_xlat16_4.xx + u_xlat16_2.zz;
            u_xlatb3.x = u_xlati3==5;
            u_xlat16_1.xyw = u_xlat16_8.zyx * u_xlat16_4.xxx + u_xlat16_2.zzz;
            u_xlat16_2.w = u_xlat16_1.x;
            u_xlat16_4.xyz = (u_xlatb3.x) ? u_xlat16_2.xzw : u_xlat16_0.xyz;
            u_xlat16_6.zw = u_xlat16_2.zx;
            u_xlat16_4.xyz = (u_xlatb5.w) ? u_xlat16_6.yzw : u_xlat16_4.xyz;
            u_xlat16_1.xz = u_xlat16_6.zw;
            u_xlat16_4.xyz = (u_xlatb5.z) ? u_xlat16_1.xyz : u_xlat16_4.xyz;
            u_xlat16_4.xyz = (u_xlatb5.y) ? u_xlat16_6.zwx : u_xlat16_4.xyz;
            u_xlat16_2.xyz = (u_xlatb5.x) ? u_xlat16_1.wzx : u_xlat16_4.xyz;
        }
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
