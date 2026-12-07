// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sekai/Live/ApplyDistortion"
{
Properties {
}
SubShader {
Tags { "RenderType"="Opaque" }
LOD 0
Pass {
Tags { "RenderType"="Opaque" }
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
UNITY_LOCATION(0) uniform mediump sampler2D _ApplyDistortionTex;
UNITY_LOCATION(1) uniform mediump sampler2D _ScreenSpaceUvTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec2 u_xlat0;
mediump vec4 u_xlat16_0;
bool u_xlatb0;
mediump vec2 u_xlat16_1;
vec2 u_xlat4;
mediump vec2 u_xlat16_4;
void main()
{
    u_xlat0.xy = dFdx(vs_TEXCOORD0.xy);
    u_xlat4.xy = dFdy(vs_TEXCOORD0.xy);
    u_xlat0.xy = abs(u_xlat4.xy) + abs(u_xlat0.xy);
    u_xlat16_4.xy = texture(_ScreenSpaceUvTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xy;
    u_xlat16_1.xy = u_xlat16_4.xy + vec2(0.5, 0.5);
    u_xlat16_1.xy = u_xlat16_1.xy * vec2(2.0, 2.0) + vec2(-1.0, -1.0);
    u_xlat4.xy = u_xlat16_1.xy * vec2(0.00999999978, 0.00999999978) + vs_TEXCOORD0.xy;
    u_xlat16_1.xy = u_xlat16_1.xy * vec2(0.00999999978, 0.00999999978);
    u_xlat0.xy = u_xlat0.xy + u_xlat4.xy;
    u_xlat0.x = texture(_ScreenSpaceUvTexture, u_xlat0.xy, _GlobalMipBias.x).z;
    u_xlatb0 = u_xlat0.x<0.00100000005;
    u_xlat16_1.xy = (bool(u_xlatb0)) ? vec2(0.0, 0.0) : u_xlat16_1.xy;
    u_xlat0.xy = u_xlat16_1.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_ApplyDistortionTex, u_xlat0.xy, _GlobalMipBias.x);
    SV_Target0 = u_xlat16_0;
    return;
}
#endif
ENDGLSL
}
}
}
