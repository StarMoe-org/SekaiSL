// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Mysekai/Bloom"
{
Properties {
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
LOD 100
Pass {
Name "Bloom Prefilter"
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
#pragma multi_compile _ _BLOOM_HQ
#pragma multi_compile _ _USE_RGBM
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
#if defined(_BLOOM_HQ)
uniform 	vec4 _SourceTex_TexelSize;
#endif
uniform 	vec4 _Params;
uniform 	vec2 _DarkParams;
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
vec4 u_xlat0;
#if defined(_BLOOM_HQ)
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
#else
vec3 u_xlat1;
#endif
mediump vec3 u_xlat16_1;
#if defined(_BLOOM_HQ)
bool u_xlatb1;
#endif
mediump vec3 u_xlat16_2;
#if defined(_BLOOM_HQ)
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
#else
float u_xlat3;
bool u_xlatb3;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_5;
#else
mediump float u_xlat16_5;
#endif
float u_xlat6;
#endif
float u_xlat9;
#if defined(_BLOOM_HQ)
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_10;
#else
mediump float u_xlat16_10;
#endif
float u_xlat24;
#endif
void main()
{
#if defined(_BLOOM_HQ)
    u_xlat0 = _SourceTex_TexelSize.xxxx * vec4(-0.5, -0.5, 0.5, -0.5) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz + u_xlat16_1.xyz;
    u_xlat0 = _SourceTex_TexelSize.xxxx * vec4(-0.5, 0.5, 0.5, 0.5) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + (-_SourceTex_TexelSize.xx);
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat1 = _SourceTex_TexelSize.xxxx * vec4(0.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_SourceTex, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_3.xyz;
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_5.xyz;
    u_xlat1 = _SourceTex_TexelSize.xxxx * vec4(-1.0, 0.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_SourceTex, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_5.xyz = u_xlat16_3.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = u_xlat16_0.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * vec3(0.03125, 0.03125, 0.03125);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.125, 0.125, 0.125) + u_xlat16_5.xyz;
    u_xlat3 = _SourceTex_TexelSize.xxxx * vec4(1.0, 0.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_7.xyz = texture(_SourceTex, u_xlat3.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = texture(_SourceTex, u_xlat3.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_7.xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat16_4.xyz = u_xlat16_3.xyz + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + _SourceTex_TexelSize.xx;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz + u_xlat16_5.xyz;
    u_xlat16_4.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat0.xyz = min(u_xlat16_2.xyz, _Params.yyy);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_2.x = max(u_xlat0.z, u_xlat16_2.x);
    u_xlat24 = u_xlat16_2.x + (-_Params.z);
    u_xlat1.x = u_xlat24 + _Params.w;
    u_xlat1.x = max(u_xlat1.x, 0.0);
    u_xlat9 = _Params.w + _Params.w;
    u_xlat1.x = min(u_xlat9, u_xlat1.x);
#if defined(_USE_RGBM)
    u_xlat16_10.x = u_xlat1.x * u_xlat1.x;
#else
    u_xlat16_10 = u_xlat1.x * u_xlat1.x;
#endif
    u_xlat1.x = _Params.w * 4.0 + 9.99999975e-05;
#if defined(_USE_RGBM)
    u_xlat1.x = u_xlat16_10.x / u_xlat1.x;
#else
    u_xlat1.x = u_xlat16_10 / u_xlat1.x;
#endif
    u_xlat24 = max(u_xlat24, u_xlat1.x);
#if defined(_USE_RGBM)
    u_xlat16_10.x = max(u_xlat16_2.x, 9.99999975e-05);
#else
    u_xlat16_10 = max(u_xlat16_2.x, 9.99999975e-05);
#endif
    u_xlatb1 = u_xlat16_2.x<_DarkParams.y;
#if defined(_USE_RGBM)
    u_xlat24 = u_xlat24 / u_xlat16_10.x;
#else
    u_xlat24 = u_xlat24 / u_xlat16_10;
#endif
    u_xlat16_2.xyz = vec3(u_xlat24) * u_xlat0.xyz;
    u_xlat0.xyz = max(u_xlat0.xyz, vec3(0.0, 0.0, 0.0));
#if defined(_USE_RGBM)
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat0.xyz = (bool(u_xlatb1)) ? u_xlat0.xyz : vec3(0.125, 0.125, 0.125);
#else
    u_xlat0.xyz = sqrt(u_xlat0.xyz);
    SV_Target1.xyz = (bool(u_xlatb1)) ? u_xlat0.xyz : vec3(1.0, 1.0, 1.0);
#endif
#else
    u_xlat0.x = _Params.w * 4.0 + 9.99999975e-05;
    u_xlat3 = _Params.w + _Params.w;
    u_xlat16_1.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = min(u_xlat16_1.xyz, _Params.yyy);
    u_xlat16_2.x = max(u_xlat1.y, u_xlat1.x);
    u_xlat16_2.x = max(u_xlat1.z, u_xlat16_2.x);
    u_xlat6 = u_xlat16_2.x + (-_Params.z);
    u_xlat9 = u_xlat6 + _Params.w;
    u_xlat9 = max(u_xlat9, 0.0);
    u_xlat3 = min(u_xlat3, u_xlat9);
#if defined(_USE_RGBM)
    u_xlat16_5.x = u_xlat3 * u_xlat3;
    u_xlat0.x = u_xlat16_5.x / u_xlat0.x;
#else
    u_xlat16_5 = u_xlat3 * u_xlat3;
    u_xlat0.x = u_xlat16_5 / u_xlat0.x;
#endif
    u_xlat0.x = max(u_xlat0.x, u_xlat6);
#if defined(_USE_RGBM)
    u_xlat16_5.x = max(u_xlat16_2.x, 9.99999975e-05);
#else
    u_xlat16_5 = max(u_xlat16_2.x, 9.99999975e-05);
#endif
    u_xlatb3 = u_xlat16_2.x<_DarkParams.y;
#if defined(_USE_RGBM)
    u_xlat0.x = u_xlat0.x / u_xlat16_5.x;
#else
    u_xlat0.x = u_xlat0.x / u_xlat16_5;
#endif
    u_xlat16_2.xyz = u_xlat0.xxx * u_xlat1.xyz;
    u_xlat0.xzw = max(u_xlat1.xyz, vec3(0.0, 0.0, 0.0));
#if defined(_USE_RGBM)
    u_xlat0.xzw = u_xlat0.xzw * vec3(0.125, 0.125, 0.125);
    u_xlat0.xyz = (bool(u_xlatb3)) ? u_xlat0.xzw : vec3(0.125, 0.125, 0.125);
#else
    u_xlat0.xzw = sqrt(u_xlat0.xzw);
    SV_Target1.xyz = (bool(u_xlatb3)) ? u_xlat0.xzw : vec3(1.0, 1.0, 1.0);
#endif
#endif
    u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
#if defined(_BLOOM_HQ)
#if defined(_USE_RGBM)
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_2.x = max(u_xlat1.y, u_xlat1.x);
    u_xlat16_10.x = max(u_xlat1.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_10.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_10.xyz = u_xlat1.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_10.xyz);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_10.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_10.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_10.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target1.w = u_xlat16_2.x;
    SV_Target1.xyz = sqrt(u_xlat16_10.xyz);
#else
    SV_Target0.xyz = sqrt(u_xlat16_2.xyz);
    SV_Target0.w = 1.0;
    SV_Target1.w = 1.0;
#endif
#else
#if defined(_USE_RGBM)
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_2.x = max(u_xlat1.y, u_xlat1.x);
    u_xlat16_5.x = max(u_xlat1.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_5.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_5.xyz = u_xlat1.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_5.xyz);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_5.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_5.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_5.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target1.w = u_xlat16_2.x;
    SV_Target1.xyz = sqrt(u_xlat16_5.xyz);
#else
    SV_Target0.xyz = sqrt(u_xlat16_2.xyz);
    SV_Target0.w = 1.0;
    SV_Target1.w = 1.0;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Bloom DownSample"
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
#pragma multi_compile _ _BLOOM_HQ
#pragma multi_compile _ _USE_RGBM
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
uniform 	vec4 _SourceTex_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(_BLOOM_HQ)
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#else
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
#endif
mediump vec3 u_xlat16_2;
#if defined(_BLOOM_HQ)
mediump vec3 u_xlat16_3;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_6;
#else
mediump vec3 u_xlat16_4;
#endif
#else
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_6;
#endif
#endif
void main()
{
#if defined(_BLOOM_HQ)
    u_xlat0 = (-_SourceTex_TexelSize.xyyy) * vec4(1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
#if defined(_USE_RGBM)
    u_xlat16_1 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
#else
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
#endif
#else
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
#if defined(_USE_RGBM)
    u_xlat16_1 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
#else
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
#endif
#endif
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
#if defined(_BLOOM_HQ)
#if defined(_USE_RGBM)
    u_xlat16_2.xyz = u_xlat16_1.www * u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(16.0, 16.0, 16.0);
#else
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat0.xy = (-_SourceTex_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
#endif
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_USE_RGBM)
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0.xy = (-_SourceTex_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
#else
    u_xlat16_4.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTex_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
#endif
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_USE_RGBM)
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat16_1 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(32.0, 32.0, 32.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTex_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
#else
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
#endif
    u_xlat0.xy = _SourceTex_TexelSize.xy * vec2(1.0, 1.0) + vs_TEXCOORD0.xy;
#if defined(_USE_RGBM)
    u_xlat16_0 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.0078125, 0.0078125, 0.0078125);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_6.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_6.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_6.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_6.xyz);
#else
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.0625, 0.0625, 0.0625);
    SV_Target0.xyz = sqrt(u_xlat16_2.xyz);
    SV_Target0.w = 1.0;
#endif
#else
#if defined(_USE_RGBM)
    u_xlat16_2.xyz = u_xlat16_1.www * u_xlat16_2.xyz;
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(8.0, 8.0, 8.0);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(8.0, 8.0, 8.0) + u_xlat1.xyz;
#else
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
#endif
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, 1.0, 1.0, 1.0) + vs_TEXCOORD0.xyxy;
#if defined(_USE_RGBM)
    u_xlat16_1 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.03125, 0.03125, 0.03125);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_6.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_6.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_6.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_6.xyz);
#else
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.25, 0.25, 0.25);
    SV_Target0.xyz = sqrt(u_xlat16_2.xyz);
    SV_Target0.w = 1.0;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Bloom UpSample"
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
#pragma multi_compile _ _USE_RGBM
#pragma multi_compile _ _BLOOM_HQ _BLOOM_MQ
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
uniform 	vec4 _SourceTexLowMip_TexelSize;
uniform 	vec4 _Params;
uniform 	vec2 _DarkParams;
uniform 	int _BloomDark;
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
UNITY_LOCATION(1) uniform mediump sampler2D _SourceTexLowMip;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
vec3 u_xlat1;
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_0;
mediump vec3 u_xlat16_1;
#endif
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_6;
float u_xlat12;
#else
#if defined(_BLOOM_HQ)
mediump vec3 u_xlat16_4;
float u_xlat15;
#else
#if defined(_BLOOM_MQ)
mediump vec3 u_xlat16_4;
float u_xlat15;
#else
float u_xlat12;
#endif
#endif
#endif
void main()
{
#if defined(_USE_RGBM)
#if defined(_BLOOM_HQ)
    u_xlat0 = (-_SourceTexLowMip_TexelSize.xyyy) * vec4(1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
#else
#if defined(_BLOOM_MQ)
    u_xlat0 = (-_SourceTexLowMip_TexelSize.xyyy) * vec4(1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
#else
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
#endif
#endif
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
#else
#if defined(_BLOOM_HQ)
    u_xlat0 = (-_SourceTexLowMip_TexelSize.xyyy) * vec4(1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
#else
#if defined(_BLOOM_MQ)
    u_xlat0 = (-_SourceTexLowMip_TexelSize.xyyy) * vec4(1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
#else
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
#endif
#endif
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
#endif
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
#if defined(_USE_RGBM)
    u_xlat16_2.xyz = u_xlat16_1.www * u_xlat16_2.xyz;
#if defined(_BLOOM_HQ)
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(16.0, 16.0, 16.0);
#else
#if defined(_BLOOM_MQ)
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(16.0, 16.0, 16.0);
#else
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(8.0, 8.0, 8.0);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(8.0, 8.0, 8.0) + u_xlat1.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 1.0, 1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
#endif
#endif
#else
#if defined(_BLOOM_HQ)
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
#else
#if defined(_BLOOM_MQ)
    u_xlat16_2.xyz = u_xlat16_2.xyz + u_xlat16_2.xyz;
#endif
#endif
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
#if defined(_BLOOM_HQ)
    u_xlat0.xy = (-_SourceTexLowMip_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
#else
#if defined(_BLOOM_MQ)
    u_xlat0.xy = (-_SourceTexLowMip_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
#else
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 1.0, 1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz + u_xlat16_2.xyz;
#endif
#endif
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
#if defined(_BLOOM_HQ)
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
#else
#if defined(_BLOOM_MQ)
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
#else
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
#endif
#endif
#endif
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_USE_RGBM)
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
#if defined(_BLOOM_HQ)
    u_xlat0.xy = (-_SourceTexLowMip_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
#else
#if defined(_BLOOM_MQ)
    u_xlat0.xy = (-_SourceTexLowMip_TexelSize.xy) * vec2(-1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
#else
    u_xlat16_0 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
#endif
#endif
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
#if defined(_BLOOM_HQ)
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat16_1 = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(32.0, 32.0, 32.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat0.xy = _SourceTexLowMip_TexelSize.xy * vec2(1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_0 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
#else
#if defined(_BLOOM_MQ)
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyxy * vec4(-1.0, 0.0, 1.0, 0.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat16_1 = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(32.0, 32.0, 32.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_1.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(16.0, 16.0, 16.0) + u_xlat16_2.xyz;
    u_xlat0.xy = _SourceTexLowMip_TexelSize.xy * vec2(1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0) + u_xlat16_2.xyz;
    u_xlat16_0 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_3.xyz = u_xlat16_0.www * u_xlat16_3.xyz;
#endif
#endif
    u_xlat0.xyz = u_xlat16_3.xyz * vec3(8.0, 8.0, 8.0);
#if defined(_BLOOM_HQ)
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(0.0625, 0.0625, 0.0625) + (-u_xlat0.xyz);
#else
#if defined(_BLOOM_MQ)
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(0.0625, 0.0625, 0.0625) + (-u_xlat0.xyz);
#else
    u_xlat1.xyz = u_xlat16_2.xyz * vec3(0.25, 0.25, 0.25) + (-u_xlat0.xyz);
#endif
#endif
    u_xlat12 = (_BloomDark != 0) ? _DarkParams.x : _Params.x;
    u_xlat0.xyz = vec3(u_xlat12) * u_xlat1.xyz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_6.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_6.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_6.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_6.xyz);
#else
#if defined(_BLOOM_HQ)
    u_xlat16_4.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat0.xy = _SourceTexLowMip_TexelSize.xy * vec2(1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.0625, 0.0625, 0.0625) + (-u_xlat16_3.xyz);
    u_xlat15 = (_BloomDark != 0) ? _DarkParams.x : _Params.x;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat16_3.xyz;
#else
#if defined(_BLOOM_MQ)
    u_xlat16_4.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat0 = _SourceTexLowMip_TexelSize.xyyy * vec4(-1.0, 1.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_3.xyz * vec3(2.0, 2.0, 2.0) + u_xlat16_2.xyz;
    u_xlat0.xy = _SourceTexLowMip_TexelSize.xy * vec2(1.0, 1.0) + vs_TEXCOORD0.xy;
    u_xlat16_0.xyz = texture(_SourceTexLowMip, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat16_0.xyz = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.0625, 0.0625, 0.0625) + (-u_xlat16_3.xyz);
    u_xlat15 = (_BloomDark != 0) ? _DarkParams.x : _Params.x;
    u_xlat0.xyz = vec3(u_xlat15) * u_xlat0.xyz + u_xlat16_3.xyz;
#else
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.25, 0.25, 0.25) + (-u_xlat16_3.xyz);
    u_xlat12 = (_BloomDark != 0) ? _DarkParams.x : _Params.x;
    u_xlat0.xyz = vec3(u_xlat12) * u_xlat0.xyz + u_xlat16_3.xyz;
#endif
#endif
    SV_Target0.xyz = sqrt(u_xlat0.xyz);
    SV_Target0.w = 1.0;
#endif
    return;
}
#endif
ENDGLSL
}
}
}
