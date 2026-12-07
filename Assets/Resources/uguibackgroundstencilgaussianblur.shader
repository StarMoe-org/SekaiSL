// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Custom/UI/Background/Stencil/GaussianBlur"
{
Properties {
_MainTex ("-", 2D) = "" {}
_Strength ("Strength", Float) = 0.1
_GaussParam0 ("GaussParam0", Vector) = (1,0,0,0)
_GaussParam1 ("GaussParam1", Vector) = (0,0,0,0)
_SamplingLevel ("SamplingLevel", Float) = 8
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
uniform 	vec4 _GrabTexture_TexelSize;
uniform 	float _Strength;
in highp vec4 in_POSITION0;
out mediump vec2 vs_TEXCOORD0;
out mediump vec2 vs_TEXCOORD1;
out mediump vec2 vs_TEXCOORD2;
mediump  vec4 phase0_Output0_2;
out mediump vec2 vs_TEXCOORD3;
vec4 u_xlat0;
vec4 u_xlat1;
vec2 u_xlat4;
bool u_xlatb5;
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
    u_xlat4.xy = u_xlat0.xy + _GrabTexture_TexelSize.xy;
    u_xlat4.xy = u_xlat4.xy * _GrabTexture_ST.xy + _GrabTexture_ST.zw;
    u_xlat1.xy = u_xlat0.xy * _GrabTexture_ST.xy + _GrabTexture_ST.zw;
    u_xlatb5 = 0.0<_Strength;
    vs_TEXCOORD0.xy = (bool(u_xlatb5)) ? u_xlat4.xy : u_xlat1.xy;
    u_xlat1 = _GrabTexture_TexelSize.xyxy * vec4(-0.5, -0.5, 0.5, -0.5) + u_xlat0.xyxy;
    u_xlat0.xy = _GrabTexture_TexelSize.xy * vec2(-0.5, 0.5) + u_xlat0.xy;
    u_xlat0.zw = u_xlat0.xy * _GrabTexture_ST.xy + _GrabTexture_ST.zw;
    u_xlat1 = u_xlat1 * _GrabTexture_ST.xyxy + _GrabTexture_ST.zwzw;
    vs_TEXCOORD1.xy = u_xlat1.xy;
    u_xlat0.xy = u_xlat1.zw;
    phase0_Output0_2 = u_xlat0;
vs_TEXCOORD2 = phase0_Output0_2.xy;
vs_TEXCOORD3 = phase0_Output0_2.zw;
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
uniform 	float _Strength;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD0;
in mediump vec2 vs_TEXCOORD1;
in mediump vec2 vs_TEXCOORD2;
in mediump vec2 vs_TEXCOORD3;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
bool u_xlatb1;
mediump vec4 u_xlat16_2;
void main()
{
    u_xlat16_0 = texture(_GrabTexture, vs_TEXCOORD0.xy);
    u_xlatb1 = 0.0<_Strength;
    if(u_xlatb1){
        u_xlat16_1 = texture(_GrabTexture, vs_TEXCOORD1.xy);
        u_xlat1 = u_xlat16_0 + u_xlat16_1;
        u_xlat16_2 = texture(_GrabTexture, vs_TEXCOORD2.xy);
        u_xlat1 = u_xlat1 + u_xlat16_2;
        u_xlat16_2 = texture(_GrabTexture, vs_TEXCOORD3.xy);
        u_xlat1 = u_xlat1 + u_xlat16_2;
        SV_Target0 = u_xlat1 * vec4(0.25, 0.25, 0.25, 0.25);
        return;
    }
    SV_Target0 = u_xlat16_0;
    return;
}
#endif
ENDGLSL
}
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
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec2 vs_TEXCOORD1;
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
    vs_TEXCOORD0.zw = u_xlat0.zw;
    u_xlat0.xyz = u_xlat0.xyw * vec3(0.5, 0.5, 0.5);
    u_xlat0.xy = u_xlat0.zz + u_xlat0.xy;
    vs_TEXCOORD0.xy = u_xlat0.xy;
    vs_TEXCOORD1.xy = u_xlat0.xy;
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
uniform 	float _Strength;
uniform 	vec4 _GaussParam0;
uniform 	vec4 _GaussParam1;
uniform 	int _SamplingLevel;
uniform 	vec4 _GrabTexture_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
bool u_xlatb1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
ivec2 u_xlati4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump float u_xlat16_7;
float u_xlat12;
bool u_xlatb12;
mediump float u_xlat16_13;
mediump float u_xlat16_15;
bool u_xlatb20;
bool u_xlatb28;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0 = texture(_GrabTexture, vs_TEXCOORD1.xy);
    u_xlatb1 = 0.0<_Strength;
    if(u_xlatb1){
        u_xlat1 = u_xlat16_0 * _GaussParam0.xxxx;
        u_xlat16_2.yw = vs_TEXCOORD1.yy;
        u_xlat16_3 = u_xlat1;
        u_xlati4.x = 1;
        while(true){
            u_xlatb12 = u_xlati4.x<4;
            u_xlatb20 = u_xlati4.x<_SamplingLevel;
            u_xlatb12 = u_xlatb20 && u_xlatb12;
            if(!u_xlatb12){break;}
            u_xlat16_5.x = float(u_xlati4.x);
            u_xlat16_13 = u_xlat16_5.x * _GrabTexture_TexelSize.x;
            u_xlat16_2.x = u_xlat16_13 * _Strength + vs_TEXCOORD1.x;
            u_xlat16_6 = texture(_GrabTexture, u_xlat16_2.xy);
            u_xlat12 = dot(_GaussParam0, ImmCB_0[u_xlati4.x]);
            u_xlat6 = u_xlat16_6 * vec4(u_xlat12) + u_xlat16_3;
            u_xlat16_2.x = u_xlat16_5.x * (-_GrabTexture_TexelSize.x);
            u_xlat16_2.z = u_xlat16_2.x * _Strength + vs_TEXCOORD1.x;
            u_xlat16_5 = texture(_GrabTexture, u_xlat16_2.zw);
            u_xlat3 = u_xlat16_5 * vec4(u_xlat12) + u_xlat6;
            u_xlati4.x = u_xlati4.x + 1;
            u_xlat16_3 = u_xlat3;
        }
        u_xlat16_1.yw = vs_TEXCOORD1.yy;
        u_xlat16_2 = u_xlat16_3;
        u_xlati4.x = 4;
        while(true){
            u_xlatb20 = u_xlati4.x<8;
            u_xlatb28 = u_xlati4.x<_SamplingLevel;
            u_xlatb20 = u_xlatb28 && u_xlatb20;
            if(!u_xlatb20){break;}
            u_xlat16_7 = float(u_xlati4.x);
            u_xlat16_15 = u_xlat16_7 * _GrabTexture_TexelSize.x;
            u_xlat16_1.x = u_xlat16_15 * _Strength + vs_TEXCOORD1.x;
            u_xlat16_5 = texture(_GrabTexture, u_xlat16_1.xy);
            u_xlati4.xy = u_xlati4.xx + ivec2(1, int(0xFFFFFFFCu));
            u_xlat12 = dot(_GaussParam1, ImmCB_0[u_xlati4.y]);
            u_xlat5 = u_xlat16_5 * vec4(u_xlat12) + u_xlat16_2;
            u_xlat16_7 = u_xlat16_7 * (-_GrabTexture_TexelSize.x);
            u_xlat16_1.z = u_xlat16_7 * _Strength + vs_TEXCOORD1.x;
            u_xlat16_6 = texture(_GrabTexture, u_xlat16_1.zw);
            u_xlat2 = u_xlat16_6 * vec4(u_xlat12) + u_xlat5;
            u_xlat16_2 = u_xlat2;
        }
        SV_Target0 = u_xlat16_2;
    } else {
        SV_Target0 = u_xlat16_0;
    }
    return;
}
#endif
ENDGLSL
}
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
in highp vec4 in_POSITION0;
out highp vec4 vs_TEXCOORD0;
out mediump vec2 vs_TEXCOORD1;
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
    vs_TEXCOORD0.zw = u_xlat0.zw;
    u_xlat0.xyz = u_xlat0.xyw * vec3(0.5, 0.5, 0.5);
    u_xlat0.xy = u_xlat0.zz + u_xlat0.xy;
    vs_TEXCOORD0.xy = u_xlat0.xy;
    vs_TEXCOORD1.xy = u_xlat0.xy;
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
uniform 	float _Strength;
uniform 	vec4 _GaussParam0;
uniform 	int _SamplingLevel;
uniform 	vec4 _GrabTexture_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _GrabTexture;
in mediump vec2 vs_TEXCOORD1;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec4 u_xlat16_0;
float u_xlat1;
bool u_xlatb1;
vec4 u_xlat2;
mediump vec2 u_xlat16_2;
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec4 u_xlat5;
mediump vec4 u_xlat16_5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
bool u_xlatb6;
mediump vec2 u_xlat16_7;
ivec2 u_xlati9;
mediump vec3 u_xlat16_11;
mediump vec2 u_xlat16_13;
mediump vec2 u_xlat16_15;
float u_xlat17;
bool u_xlatb17;
mediump vec2 u_xlat16_18;
mediump vec2 u_xlat16_19;
bool u_xlatb25;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat16_0 = texture(_GrabTexture, vs_TEXCOORD1.xy);
    u_xlatb1 = 0.0<_Strength;
    if(u_xlatb1){
        u_xlat1 = _Strength * _GrabTexture_TexelSize.y;
        u_xlat2 = u_xlat16_0 * _GaussParam0.xxxx;
        u_xlat16_3.x = float(0.0);
        u_xlat16_19.x = float(0.0);
        u_xlat16_4 = u_xlat2;
        u_xlati9.x = 1;
        while(true){
            u_xlatb17 = u_xlati9.x<4;
            u_xlatb25 = u_xlati9.x<_SamplingLevel;
            u_xlatb17 = u_xlatb25 && u_xlatb17;
            if(!u_xlatb17){break;}
            u_xlat16_5.x = float(u_xlati9.x);
            u_xlat16_3.y = u_xlat1 * u_xlat16_5.x;
            u_xlat16_13.xy = u_xlat16_3.xy + vs_TEXCOORD1.xy;
            u_xlat16_6 = texture(_GrabTexture, u_xlat16_13.xy);
            u_xlat17 = dot(_GaussParam0, ImmCB_0[u_xlati9.x]);
            u_xlat6 = u_xlat16_6 * vec4(u_xlat17) + u_xlat16_4;
            u_xlat16_19.y = (-u_xlat1) * u_xlat16_5.x;
            u_xlat16_11.xz = u_xlat16_19.xy + vs_TEXCOORD1.xy;
            u_xlat16_5 = texture(_GrabTexture, u_xlat16_11.xz);
            u_xlat4 = u_xlat16_5 * vec4(u_xlat17) + u_xlat6;
            u_xlati9.x = u_xlati9.x + 1;
            u_xlat16_4 = u_xlat4;
        }
        u_xlat16_2.x = float(0.0);
        u_xlat16_18.x = float(0.0);
        u_xlat16_3 = u_xlat16_4;
        u_xlati9.x = 4;
        while(true){
            u_xlatb25 = u_xlati9.x<8;
            u_xlatb6 = u_xlati9.x<_SamplingLevel;
            u_xlatb25 = u_xlatb25 && u_xlatb6;
            if(!u_xlatb25){break;}
            u_xlat16_7.x = float(u_xlati9.x);
            u_xlat16_2.y = u_xlat1 * u_xlat16_7.x;
            u_xlat16_15.xy = u_xlat16_2.xy + vs_TEXCOORD1.xy;
            u_xlat16_5 = texture(_GrabTexture, u_xlat16_15.xy);
            u_xlati9.xy = u_xlati9.xx + ivec2(1, int(0xFFFFFFFCu));
            u_xlat17 = dot(_GaussParam0, ImmCB_0[u_xlati9.y]);
            u_xlat5 = u_xlat16_5 * vec4(u_xlat17) + u_xlat16_3;
            u_xlat16_18.y = (-u_xlat1) * u_xlat16_7.x;
            u_xlat16_7.xy = u_xlat16_18.xy + vs_TEXCOORD1.xy;
            u_xlat16_6 = texture(_GrabTexture, u_xlat16_7.xy);
            u_xlat3 = u_xlat16_6 * vec4(u_xlat17) + u_xlat5;
            u_xlat16_3 = u_xlat3;
        }
        SV_Target0 = u_xlat16_3;
    } else {
        SV_Target0 = u_xlat16_0;
    }
    return;
}
#endif
ENDGLSL
}
}
}
