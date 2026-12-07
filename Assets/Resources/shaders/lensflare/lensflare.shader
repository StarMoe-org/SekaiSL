// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Meteor/LensFlare"
{
Properties {
_MainTex ("Texture", 2D) = "white" {}
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" }
LOD 400
Pass {
Name "Lens Flare"
Tags { "RenderPipeline"="UniversalPipeline" }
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
#version 310 es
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
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 hlslcc_mtx4x4_TransformMatrix[4];
 struct _FlareProcessBuffer_type {
	uint[3] value;
};
layout(std430, binding = 0) readonly buffer _FlareProcessBuffer {
	_FlareProcessBuffer_type _FlareProcessBuffer_buf[];
};
 struct _FlareElementBuffer_type {
	uint[12] value;
};
layout(std430, binding = 1) readonly buffer _FlareElementBuffer {
	_FlareElementBuffer_type _FlareElementBuffer_buf[];
};
layout(location = 0) out mediump vec2 vs_TEXCOORD0;
layout(location = 1) out mediump vec4 vs_COLOR0;
vec3 u_xlat0;
uvec3 u_xlatu0;
vec4 u_xlat1;
mediump vec2 u_xlat16_1;
uint u_xlatu2;
bool u_xlatb2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
mediump float u_xlat16_7;
float u_xlat10;
uint u_xlatu10;
vec2 u_xlat18;
uint u_xlatu24;
bool u_xlatb24;
uint uint_bitfieldExtract(uint value, int offset, int bits) { return (value >> uint(offset)) & uint(~(int(~0) << uint(bits))); }
void main()
{
    u_xlat0.z = 0.0;
    u_xlatu24 = uint(uint_bitfieldExtract(uint(gl_VertexID), 1 & int(0x1F), 1 & int(0x1F)));
    u_xlatb24 = 0u<u_xlatu24;
    u_xlat16_1.x = (u_xlatb24) ? -1.0 : 1.0;
    u_xlatu2 = uint(gl_VertexID) & 1u;
    u_xlatb2 = 0u<u_xlatu2;
    u_xlat16_1.y = (u_xlatb2) ? -1.0 : 1.0;
    u_xlatu10 = uint(gl_VertexID) >> (2u & uint(0x1F));
    u_xlat3 = vec4(uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(0 >> 2) + 0]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(0 >> 2) + 1]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(0 >> 2) + 2]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(0 >> 2) + 3]));
    u_xlat18.xy = vec2(uintBitsToFloat(_FlareProcessBuffer_buf[floatBitsToInt(u_xlat3.x)].value[(4 >> 2) + 0]), uintBitsToFloat(_FlareProcessBuffer_buf[floatBitsToInt(u_xlat3.x)].value[(4 >> 2) + 1]));
    u_xlat3.xz = u_xlat18.xx * u_xlat3.zw;
    u_xlat3.xz = u_xlat16_1.xy * u_xlat3.xz;
    u_xlat1 = vec4(uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(16 >> 2) + 0]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(16 >> 2) + 1]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(16 >> 2) + 2]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(16 >> 2) + 3]));
    u_xlat4 = vec4(uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(32 >> 2) + 0]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(32 >> 2) + 1]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(32 >> 2) + 2]), uintBitsToFloat(_FlareElementBuffer_buf[u_xlatu10].value[(32 >> 2) + 3]));
    u_xlat10 = u_xlat1.w * 0.0174532942;
    u_xlat5.x = sin(u_xlat10);
    u_xlat6.x = cos(u_xlat10);
    u_xlat6.y = (-u_xlat5.x);
    u_xlat6.z = u_xlat5.x;
    u_xlat0.y = dot(u_xlat6.zx, u_xlat3.xz);
    u_xlat0.x = dot(u_xlat6.xy, u_xlat3.xz);
    u_xlat0.xyz = u_xlat0.xyz + u_xlat1.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4_TransformMatrix[1];
    u_xlat1 = hlslcc_mtx4x4_TransformMatrix[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4_TransformMatrix[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4_TransformMatrix[3];
    u_xlat5 = u_xlat1.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat5 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat1.xxxx + u_xlat5;
    u_xlat5 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat1.zzzz + u_xlat5;
    gl_Position = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat1.wwww + u_xlat5;
    vs_TEXCOORD0.x = (u_xlatb24) ? u_xlat4.x : u_xlat4.z;
    vs_TEXCOORD0.y = (u_xlatb2) ? u_xlat4.y : u_xlat4.w;
    u_xlatu0.x = uint(floatBitsToUint(u_xlat3.y)) >> (24u & uint(0x1F));
    u_xlat0.x = float(u_xlatu0.x);
    u_xlat0.x = u_xlat18.y * u_xlat0.x;
    u_xlat1.w = u_xlat0.x * 0.00392156886;
    u_xlat16_7 = u_xlat0.x * 0.011764707;
    u_xlatu0.x = uint(floatBitsToUint(u_xlat3.y)) & 255u;
    u_xlatu0.yz = uvec2(uint_bitfieldExtract(uint(floatBitsToUint(u_xlat3.y)), int(8) & int(0x1F), int(8) & int(0x1F)), uint_bitfieldExtract(uint(floatBitsToUint(u_xlat3.y)), int(16) & int(0x1F), int(8) & int(0x1F)));
    u_xlat0.xyz = vec3(u_xlatu0.xyz);
    u_xlat1.xyz = u_xlat0.xyz * vec3(0.00392156886, 0.00392156886, 0.00392156886);
    vs_COLOR0 = u_xlat1 * vec4(u_xlat16_7);
    return;
}
#endif
#ifdef FRAGMENT
#version 310 es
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
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
layout(location = 0) in mediump vec2 vs_TEXCOORD0;
layout(location = 1) in mediump vec4 vs_COLOR0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec4 u_xlat16_0;
void main()
{
    u_xlat16_0 = texture(_MainTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat0 = u_xlat16_0 * vs_COLOR0;
    SV_Target0 = u_xlat0;
    return;
}
#endif
ENDGLSL
}
}
Fallback "Hidden/Transparent-Fallback"
}
