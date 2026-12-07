// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Mysekai/FinalPost"
{
Properties {
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
LOD 100
Pass {
Name "FinalPost"
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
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
#pragma multi_compile _ _POINT_SAMPLING
#pragma multi_compile _ _FXAA3_11_CONSOLE _FXAA3_11_PC_HIGH _FXAA3_11_PC_LOW _FXAA3_11_PC_MEDIUM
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
uniform 	vec4 _BlitScaleBias;
out highp vec2 vs_TEXCOORD0;
vec2 u_xlat0;
uvec3 u_xlatu0;
int int_bitfieldInsert(int base, int insert, int offset, int bits) {
    uint mask = uint(~(int(~0) << uint(bits)) << uint(offset));
    return int((uint(base) & ~mask) | ((uint(insert) << uint(offset)) & mask));
}
void main()
{
    u_xlatu0.x =  uint(int(int_bitfieldInsert(0, gl_VertexID, 1 & int(0x1F), 1)));
    u_xlatu0.z = uint(uint(gl_VertexID) & 2u);
    u_xlat0.xy = vec2(u_xlatu0.xz);
    gl_Position.xy = u_xlat0.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    vs_TEXCOORD0.xy = u_xlat0.xy * _BlitScaleBias.xy + _BlitScaleBias.zw;
    gl_Position.zw = vec2(-1.0, 1.0);
    return;
}
#endif
#ifdef FRAGMENT
#version 300 es
#if defined(_POINT_SAMPLING)
#if defined(_FXAA3_11_CONSOLE)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_HIGH)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_LOW)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_MEDIUM)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#endif
#endif
#endif
#endif
#else
#if defined(_FXAA3_11_CONSOLE)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_HIGH)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_LOW)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#else
#if defined(_FXAA3_11_PC_MEDIUM)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif
#endif
#endif
#endif
#endif
#endif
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
uniform 	vec2 _GlobalMipBias;
#if defined(_POINT_SAMPLING)
#if defined(_FXAA3_11_CONSOLE)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_HIGH)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_LOW)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_MEDIUM)
uniform 	vec4 _SourceSize;
#endif
#endif
#endif
#endif
#else
#if defined(_FXAA3_11_CONSOLE)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_HIGH)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_LOW)
uniform 	vec4 _SourceSize;
#else
#if defined(_FXAA3_11_PC_MEDIUM)
uniform 	vec4 _SourceSize;
#endif
#endif
#endif
#endif
#endif
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
mediump vec3 u_xlat16_0;
#if defined(_POINT_SAMPLING)
#if defined(_FXAA3_11_CONSOLE)
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec3 u_xlat2;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
float u_xlat8;
float u_xlat9;
vec2 u_xlat15;
vec2 u_xlat16;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
bool u_xlatb22;
float u_xlat23;
#else
#if defined(_FXAA3_11_PC_HIGH)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#else
#if defined(_FXAA3_11_PC_LOW)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#else
#if defined(_FXAA3_11_PC_MEDIUM)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#endif
#endif
#endif
#endif
#else
#if defined(_FXAA3_11_CONSOLE)
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec3 u_xlat2;
mediump vec3 u_xlat16_2;
vec3 u_xlat3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
float u_xlat8;
float u_xlat9;
vec2 u_xlat15;
vec2 u_xlat16;
float u_xlat21;
bool u_xlatb21;
float u_xlat22;
bool u_xlatb22;
float u_xlat23;
#else
#if defined(_FXAA3_11_PC_HIGH)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#else
#if defined(_FXAA3_11_PC_LOW)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#else
#if defined(_FXAA3_11_PC_MEDIUM)
vec4 u_xlat1;
bvec3 u_xlatb1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
ivec2 u_xlati2;
bvec2 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bool u_xlatb3;
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec2 u_xlat5;
mediump vec3 u_xlat16_5;
ivec2 u_xlati5;
mediump vec3 u_xlat16_6;
float u_xlat8;
mediump vec3 u_xlat16_8;
vec3 u_xlat9;
mediump vec3 u_xlat16_9;
int u_xlati9;
bool u_xlatb9;
vec2 u_xlat10;
vec3 u_xlat11;
ivec3 u_xlati11;
float u_xlat15;
bool u_xlatb15;
vec2 u_xlat16;
bool u_xlatb16;
float u_xlat17;
ivec2 u_xlati17;
float u_xlat21;
int u_xlati21;
float u_xlat22;
float u_xlat23;
bool u_xlatb23;
float u_xlat24;
int op_not(int value) { return -value - 1; }
ivec2 op_not(ivec2 a) { a.x = op_not(a.x); a.y = op_not(a.y); return a; }
ivec3 op_not(ivec3 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); return a; }
ivec4 op_not(ivec4 a) { a.x = op_not(a.x); a.y = op_not(a.y); a.z = op_not(a.z); a.w = op_not(a.w); return a; }
#endif
#endif
#endif
#endif
#endif
void main()
{
    u_xlat16_0.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
#if defined(_POINT_SAMPLING)
#if defined(_FXAA3_11_CONSOLE)
    u_xlat1.xy = (-_SourceSize.zw) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
    u_xlat1.zw = _SourceSize.zw * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat21 = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xw, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.zy, 0.0).xyz;
    u_xlat8 = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat22 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat8 = u_xlat8 + 0.00260416674;
    u_xlat9 = min(u_xlat21, u_xlat1.x);
    u_xlat16.x = max(u_xlat15.x, u_xlat8);
    u_xlat23 = min(u_xlat15.x, u_xlat8);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9 = min(u_xlat9, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.125;
    u_xlat23 = min(u_xlat22, u_xlat9);
    u_xlat16.x = max(u_xlat16.x, 0.0500000007);
    u_xlat22 = max(u_xlat22, u_xlat2.x);
    u_xlat22 = (-u_xlat23) + u_xlat22;
    u_xlatb22 = u_xlat22>=u_xlat16.x;
    if(u_xlatb22){
        u_xlat16.xy = _SourceSize.zw * vec2(-0.5, -0.5);
        u_xlat3.xy = _SourceSize.zw + _SourceSize.zw;
        u_xlat1.x = (-u_xlat8) + u_xlat1.x;
        u_xlat21 = (-u_xlat21) + u_xlat15.x;
        u_xlat4.x = u_xlat21 + u_xlat1.x;
        u_xlat4.y = (-u_xlat21) + u_xlat1.x;
        u_xlat21 = dot(u_xlat4.xy, u_xlat4.xy);
        u_xlat21 = inversesqrt(u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * u_xlat4.xy;
        u_xlat15.xy = (-u_xlat1.xy) * u_xlat16.xy + vs_TEXCOORD0.xy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat15.xy = u_xlat1.xy * u_xlat16.xy + vs_TEXCOORD0.xy;
        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat21 = min(abs(u_xlat1.y), abs(u_xlat1.x));
        u_xlat21 = u_xlat21 * 8.0;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
        u_xlat1.xy = max(u_xlat1.xy, vec2(-2.0, -2.0));
        u_xlat1.xy = min(u_xlat1.xy, vec2(2.0, 2.0));
        u_xlat15.xy = (-u_xlat1.xy) * u_xlat3.xy + vs_TEXCOORD0.xy;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat1.xy = u_xlat1.xy * u_xlat3.xy + vs_TEXCOORD0.xy;
        u_xlat16_1.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
        u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
        u_xlat1.xyz = u_xlat16_1.xyz + u_xlat16_6.xyz;
        u_xlat4.xyz = u_xlat3.xyz * vec3(0.25, 0.25, 0.25);
        u_xlat1.xyz = u_xlat1.xyz * vec3(0.25, 0.25, 0.25) + u_xlat4.xyz;
        u_xlat21 = dot(u_xlat1.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlatb22 = u_xlat21<u_xlat9;
        u_xlatb21 = u_xlat2.x<u_xlat21;
        u_xlatb21 = u_xlatb21 || u_xlatb22;
        u_xlat2.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_0.xyz = (bool(u_xlatb21)) ? u_xlat2.xyz : u_xlat1.xyz;
    }
#else
#if defined(_FXAA3_11_PC_HIGH)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                    u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                    u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                    u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                    u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#else
#if defined(_FXAA3_11_PC_LOW)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                    u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                    u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                    u_xlati5.xy = op_not(u_xlati17.xy);
                    u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                    u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                    u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                    if(u_xlati9 != 0) {
                        if(u_xlati17.x == 0) {
                            u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                            u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                        }
                        if(u_xlati17.y == 0) {
                            u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                            u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                        }
                        u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                        u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                        u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                        u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                        u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                        u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                        u_xlati5.xy = op_not(u_xlati17.xy);
                        u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                        u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                        u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                        if(u_xlati9 != 0) {
                            if(u_xlati17.x == 0) {
                                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                            }
                            if(u_xlati17.y == 0) {
                                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                            }
                            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                            u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                            u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                            u_xlati5.xy = op_not(u_xlati17.xy);
                            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                            u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                            u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                            if(u_xlati9 != 0) {
                                if(u_xlati17.x == 0) {
                                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                                }
                                if(u_xlati17.y == 0) {
                                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                                }
                                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                                u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                                u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                                u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                                u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                                u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                                u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                                u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                                u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                                u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                                u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                            }
                        }
                    }
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#else
#if defined(_FXAA3_11_PC_MEDIUM)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                    u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                    u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                    u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                    u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#endif
#endif
#endif
#endif
#else
#if defined(_FXAA3_11_CONSOLE)
    u_xlat1.xy = (-_SourceSize.zw) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
    u_xlat1.zw = _SourceSize.zw * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat21 = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xw, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.zy, 0.0).xyz;
    u_xlat8 = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat15.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat22 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat8 = u_xlat8 + 0.00260416674;
    u_xlat9 = min(u_xlat21, u_xlat1.x);
    u_xlat16.x = max(u_xlat15.x, u_xlat8);
    u_xlat23 = min(u_xlat15.x, u_xlat8);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9 = min(u_xlat9, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.125;
    u_xlat23 = min(u_xlat22, u_xlat9);
    u_xlat16.x = max(u_xlat16.x, 0.0500000007);
    u_xlat22 = max(u_xlat22, u_xlat2.x);
    u_xlat22 = (-u_xlat23) + u_xlat22;
    u_xlatb22 = u_xlat22>=u_xlat16.x;
    if(u_xlatb22){
        u_xlat16.xy = _SourceSize.zw * vec2(-0.5, -0.5);
        u_xlat3.xy = _SourceSize.zw + _SourceSize.zw;
        u_xlat1.x = (-u_xlat8) + u_xlat1.x;
        u_xlat21 = (-u_xlat21) + u_xlat15.x;
        u_xlat4.x = u_xlat21 + u_xlat1.x;
        u_xlat4.y = (-u_xlat21) + u_xlat1.x;
        u_xlat21 = dot(u_xlat4.xy, u_xlat4.xy);
        u_xlat21 = inversesqrt(u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * u_xlat4.xy;
        u_xlat15.xy = (-u_xlat1.xy) * u_xlat16.xy + vs_TEXCOORD0.xy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat15.xy = u_xlat1.xy * u_xlat16.xy + vs_TEXCOORD0.xy;
        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat21 = min(abs(u_xlat1.y), abs(u_xlat1.x));
        u_xlat21 = u_xlat21 * 8.0;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
        u_xlat1.xy = max(u_xlat1.xy, vec2(-2.0, -2.0));
        u_xlat1.xy = min(u_xlat1.xy, vec2(2.0, 2.0));
        u_xlat15.xy = (-u_xlat1.xy) * u_xlat3.xy + vs_TEXCOORD0.xy;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat15.xy, 0.0).xyz;
        u_xlat1.xy = u_xlat1.xy * u_xlat3.xy + vs_TEXCOORD0.xy;
        u_xlat16_1.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
        u_xlat3.xyz = u_xlat16_4.xyz + u_xlat16_5.xyz;
        u_xlat1.xyz = u_xlat16_1.xyz + u_xlat16_6.xyz;
        u_xlat4.xyz = u_xlat3.xyz * vec3(0.25, 0.25, 0.25);
        u_xlat1.xyz = u_xlat1.xyz * vec3(0.25, 0.25, 0.25) + u_xlat4.xyz;
        u_xlat21 = dot(u_xlat1.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlatb22 = u_xlat21<u_xlat9;
        u_xlatb21 = u_xlat2.x<u_xlat21;
        u_xlatb21 = u_xlatb21 || u_xlatb22;
        u_xlat2.xyz = u_xlat3.xyz * vec3(0.5, 0.5, 0.5);
        u_xlat16_0.xyz = (bool(u_xlatb21)) ? u_xlat2.xyz : u_xlat1.xyz;
    }
#else
#if defined(_FXAA3_11_PC_HIGH)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                    u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                    u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                    u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                    u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#else
#if defined(_FXAA3_11_PC_LOW)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                    u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                    u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                    u_xlati5.xy = op_not(u_xlati17.xy);
                    u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                    u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                    u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                    if(u_xlati9 != 0) {
                        if(u_xlati17.x == 0) {
                            u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                            u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                        }
                        if(u_xlati17.y == 0) {
                            u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                            u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                        }
                        u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                        u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                        u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                        u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                        u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
                        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                        u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
                        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                        u_xlati5.xy = op_not(u_xlati17.xy);
                        u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                        u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
                        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                        u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
                        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                        if(u_xlati9 != 0) {
                            if(u_xlati17.x == 0) {
                                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                            }
                            if(u_xlati17.y == 0) {
                                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                            }
                            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                            u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                            u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                            u_xlati5.xy = op_not(u_xlati17.xy);
                            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                            u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                            u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                            if(u_xlati9 != 0) {
                                if(u_xlati17.x == 0) {
                                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                                }
                                if(u_xlati17.y == 0) {
                                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                                }
                                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                                u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                                u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                                u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                                u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                                u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                                u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                                u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                                u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                                u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                                u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                            }
                        }
                    }
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#else
#if defined(_FXAA3_11_PC_MEDIUM)
    u_xlat21 = dot(u_xlat16_0.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat1 = _SourceSize.zwzw * vec4(0.0, 1.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat1.xy, 0.0).xyz;
    u_xlat1.x = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_8.xyz = textureLod(_BlitTexture, u_xlat1.zw, 0.0).xyz;
    u_xlat1.y = dot(u_xlat16_8.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2 = _SourceSize.zwzw * vec4(0.0, -1.0, -1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    u_xlat1.z = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat16_2.xyz = textureLod(_BlitTexture, u_xlat2.zw, 0.0).xyz;
    u_xlat1.w = dot(u_xlat16_2.xyz, vec3(0.298999995, 0.587000012, 0.114));
    u_xlat2.x = max(u_xlat21, u_xlat1.x);
    u_xlat9.x = min(u_xlat21, u_xlat1.x);
    u_xlat2.x = max(u_xlat1.y, u_xlat2.x);
    u_xlat9.x = min(u_xlat1.y, u_xlat9.x);
    u_xlat16.x = max(u_xlat1.w, u_xlat1.z);
    u_xlat23 = min(u_xlat1.w, u_xlat1.z);
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat9.x = min(u_xlat9.x, u_xlat23);
    u_xlat16.x = u_xlat2.x * 0.150000006;
    u_xlat2.x = (-u_xlat9.x) + u_xlat2.x;
    u_xlat9.x = max(u_xlat16.x, 0.0299999993);
    u_xlatb9 = u_xlat2.x>=u_xlat9.x;
    if(u_xlatb9){
        u_xlat9.xy = vs_TEXCOORD0.xy + (-_SourceSize.zw);
        u_xlat16_9.xyz = textureLod(_BlitTexture, u_xlat9.xy, 0.0).xyz;
        u_xlat9.x = dot(u_xlat16_9.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16.xy = vs_TEXCOORD0.xy + _SourceSize.zw;
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat16.xy, 0.0).xyz;
        u_xlat16.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat3 = _SourceSize.zwzw * vec4(1.0, -1.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
        u_xlat16_4.xyz = textureLod(_BlitTexture, u_xlat3.xy, 0.0).xyz;
        u_xlat23 = dot(u_xlat16_4.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat16_3.xyz = textureLod(_BlitTexture, u_xlat3.zw, 0.0).xyz;
        u_xlat3.x = dot(u_xlat16_3.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat10.xy = u_xlat1.xy + u_xlat1.zw;
        u_xlat2.x = float(1.0) / u_xlat2.x;
        u_xlat24 = u_xlat10.y + u_xlat10.x;
        u_xlat10.x = u_xlat21 * -2.0 + u_xlat10.x;
        u_xlat17 = u_xlat21 * -2.0 + u_xlat10.y;
        u_xlat4.x = u_xlat16.x + u_xlat23;
        u_xlat23 = u_xlat23 + u_xlat9.x;
        u_xlat11.x = u_xlat1.y * -2.0 + u_xlat4.x;
        u_xlat23 = u_xlat1.z * -2.0 + u_xlat23;
        u_xlat9.x = u_xlat9.x + u_xlat3.x;
        u_xlat16.x = u_xlat16.x + u_xlat3.x;
        u_xlat3.x = abs(u_xlat10.x) * 2.0 + abs(u_xlat11.x);
        u_xlat23 = abs(u_xlat17) * 2.0 + abs(u_xlat23);
        u_xlat10.x = u_xlat1.w * -2.0 + u_xlat9.x;
        u_xlat16.x = u_xlat1.x * -2.0 + u_xlat16.x;
        u_xlat3.x = u_xlat3.x + abs(u_xlat10.x);
        u_xlat16.x = u_xlat23 + abs(u_xlat16.x);
        u_xlat9.x = u_xlat4.x + u_xlat9.x;
        u_xlatb16 = u_xlat3.x>=u_xlat16.x;
        u_xlat9.x = u_xlat24 * 2.0 + u_xlat9.x;
        u_xlat1.xz = (bool(u_xlatb16)) ? u_xlat1.xz : u_xlat1.yw;
        u_xlat8 = (u_xlatb16) ? _SourceSize.w : _SourceSize.z;
        u_xlat22 = u_xlat9.x * 0.0833333358 + (-u_xlat21);
        u_xlat9.xz = (-vec2(u_xlat21)) + u_xlat1.zx;
        u_xlat1.xz = vec2(u_xlat21) + u_xlat1.xz;
        u_xlatb3 = abs(u_xlat9.x)>=abs(u_xlat9.z);
        u_xlat9.x = max(abs(u_xlat9.z), abs(u_xlat9.x));
        u_xlat8 = (u_xlatb3) ? (-u_xlat8) : u_xlat8;
        u_xlat22 = u_xlat2.x * abs(u_xlat22);
        u_xlat22 = clamp(u_xlat22, 0.0, 1.0);
        u_xlat2.x = u_xlatb16 ? _SourceSize.z : float(0.0);
        u_xlat2.w = (u_xlatb16) ? 0.0 : _SourceSize.w;
        u_xlat10.xy = vec2(u_xlat8) * vec2(0.5, 0.5) + vs_TEXCOORD0.xy;
        u_xlat10.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat10.x;
        u_xlat10.y = (u_xlatb16) ? u_xlat10.y : vs_TEXCOORD0.y;
        u_xlat4.xy = (-u_xlat2.xw) + u_xlat10.xy;
        u_xlat5.xy = u_xlat2.xw + u_xlat10.xy;
        u_xlat10.x = u_xlat22 * -2.0 + 3.0;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat4.xy, 0.0).xyz;
        u_xlat17 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat16_6.xyz = textureLod(_BlitTexture, u_xlat5.xy, 0.0).xyz;
        u_xlat24 = dot(u_xlat16_6.xyz, vec3(0.298999995, 0.587000012, 0.114));
        u_xlat1.x = (u_xlatb3) ? u_xlat1.z : u_xlat1.x;
        u_xlat15 = u_xlat9.x * 0.25;
        u_xlat21 = (-u_xlat1.x) * 0.5 + u_xlat21;
        u_xlat22 = u_xlat22 * u_xlat10.x;
        u_xlati21 = int((u_xlat21<0.0) ? 0xFFFFFFFFu : uint(0));
        u_xlat3.x = (-u_xlat1.x) * 0.5 + u_xlat17;
        u_xlat3.y = (-u_xlat1.x) * 0.5 + u_xlat24;
        u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
        u_xlat9.x = (-u_xlat2.x) * 1.5 + u_xlat4.x;
        u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
        u_xlat9.x = (-u_xlat2.w) * 1.5 + u_xlat4.y;
        u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.y : u_xlat9.x;
        u_xlati11.xz = op_not(u_xlati17.xy);
        u_xlati9 = int(uint(uint(u_xlati11.z) | uint(u_xlati11.x)));
        u_xlat11.x = u_xlat2.x * 1.5 + u_xlat5.x;
        u_xlat11.x = (u_xlati17.y != 0) ? u_xlat5.x : u_xlat11.x;
        u_xlat5.x = u_xlat2.w * 1.5 + u_xlat5.y;
        u_xlat11.z = (u_xlati17.y != 0) ? u_xlat5.y : u_xlat5.x;
        if(u_xlati9 != 0) {
            if(u_xlati17.x == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            if(u_xlati17.y == 0) {
                u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
            }
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
            u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
            u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
            u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
            u_xlat9.x = (-u_xlat2.x) * 2.0 + u_xlat4.x;
            u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
            u_xlat9.x = (-u_xlat2.w) * 2.0 + u_xlat4.z;
            u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
            u_xlati5.xy = op_not(u_xlati17.xy);
            u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
            u_xlat5.x = u_xlat2.x * 2.0 + u_xlat11.x;
            u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
            u_xlat5.x = u_xlat2.w * 2.0 + u_xlat11.z;
            u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
            if(u_xlati9 != 0) {
                if(u_xlati17.x == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                    u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                if(u_xlati17.y == 0) {
                    u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                    u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                }
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat9.x;
                u_xlati17.xy = ivec2(uvec2(greaterThanEqual(abs(u_xlat3.xyxy), vec4(u_xlat15)).xy) * 0xFFFFFFFFu);
                u_xlat9.x = (-u_xlat2.x) * 4.0 + u_xlat4.x;
                u_xlat4.x = (u_xlati17.x != 0) ? u_xlat4.x : u_xlat9.x;
                u_xlat9.x = (-u_xlat2.w) * 4.0 + u_xlat4.z;
                u_xlat4.z = (u_xlati17.x != 0) ? u_xlat4.z : u_xlat9.x;
                u_xlati5.xy = op_not(u_xlati17.xy);
                u_xlati9 = int(uint(uint(u_xlati5.y) | uint(u_xlati5.x)));
                u_xlat5.x = u_xlat2.x * 4.0 + u_xlat11.x;
                u_xlat11.x = (u_xlati17.y != 0) ? u_xlat11.x : u_xlat5.x;
                u_xlat5.x = u_xlat2.w * 4.0 + u_xlat11.z;
                u_xlat11.z = (u_xlati17.y != 0) ? u_xlat11.z : u_xlat5.x;
                if(u_xlati9 != 0) {
                    if(u_xlati17.x == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat4.xz, 0.0).xyz;
                        u_xlat3.x = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    if(u_xlati17.y == 0) {
                        u_xlat16_5.xyz = textureLod(_BlitTexture, u_xlat11.xz, 0.0).xyz;
                        u_xlat3.y = dot(u_xlat16_5.xyz, vec3(0.298999995, 0.587000012, 0.114));
                    }
                    u_xlat9.x = (-u_xlat1.x) * 0.5 + u_xlat3.x;
                    u_xlat3.x = (u_xlati17.x != 0) ? u_xlat3.x : u_xlat9.x;
                    u_xlat1.x = (-u_xlat1.x) * 0.5 + u_xlat3.y;
                    u_xlat3.y = (u_xlati17.y != 0) ? u_xlat3.y : u_xlat1.x;
                    u_xlatb1.xz = greaterThanEqual(abs(u_xlat3.xxyx), vec4(u_xlat15)).xz;
                    u_xlat9.x = (-u_xlat2.x) * 12.0 + u_xlat4.x;
                    u_xlat4.x = (u_xlatb1.x) ? u_xlat4.x : u_xlat9.x;
                    u_xlat9.x = (-u_xlat2.w) * 12.0 + u_xlat4.z;
                    u_xlat4.z = (u_xlatb1.x) ? u_xlat4.z : u_xlat9.x;
                    u_xlat1.x = u_xlat2.x * 12.0 + u_xlat11.x;
                    u_xlat11.x = (u_xlatb1.z) ? u_xlat11.x : u_xlat1.x;
                    u_xlat1.x = u_xlat2.w * 12.0 + u_xlat11.z;
                    u_xlat11.z = (u_xlatb1.z) ? u_xlat11.z : u_xlat1.x;
                }
            }
        }
        u_xlat1.x = (-u_xlat4.x) + vs_TEXCOORD0.x;
        u_xlat15 = u_xlat11.x + (-vs_TEXCOORD0.x);
        u_xlat2.x = (-u_xlat4.z) + vs_TEXCOORD0.y;
        u_xlat1.x = (u_xlatb16) ? u_xlat1.x : u_xlat2.x;
        u_xlat2.x = u_xlat11.z + (-vs_TEXCOORD0.y);
        u_xlat15 = (u_xlatb16) ? u_xlat15 : u_xlat2.x;
        u_xlati2.xy = ivec2(uvec2(lessThan(u_xlat3.xyxx, vec4(0.0, 0.0, 0.0, 0.0)).xy) * 0xFFFFFFFFu);
        u_xlat23 = u_xlat1.x + u_xlat15;
        u_xlatb2.xy = notEqual(ivec4(u_xlati21), u_xlati2.xyxx).xy;
        u_xlat21 = float(1.0) / u_xlat23;
        u_xlatb23 = u_xlat1.x<u_xlat15;
        u_xlat1.x = min(u_xlat15, u_xlat1.x);
        u_xlatb15 = (u_xlatb23) ? u_xlatb2.x : u_xlatb2.y;
        u_xlat22 = u_xlat22 * u_xlat22;
        u_xlat21 = u_xlat1.x * (-u_xlat21) + 0.5;
        u_xlat1.x = u_xlat22 * 0.649999976;
        u_xlat21 = u_xlatb15 ? u_xlat21 : float(0.0);
        u_xlat21 = max(u_xlat1.x, u_xlat21);
        u_xlat1.xy = vec2(u_xlat21) * vec2(u_xlat8) + vs_TEXCOORD0.xy;
        u_xlat2.x = (u_xlatb16) ? vs_TEXCOORD0.x : u_xlat1.x;
        u_xlat2.y = (u_xlatb16) ? u_xlat1.y : vs_TEXCOORD0.y;
        u_xlat16_0.xyz = textureLod(_BlitTexture, u_xlat2.xy, 0.0).xyz;
    }
#endif
#endif
#endif
#endif
#endif
    SV_Target0.xyz = u_xlat16_0.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
}
}
