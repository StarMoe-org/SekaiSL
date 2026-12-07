// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Universal Render Pipeline/Bloom"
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
uniform 	vec4 _BlitTexture_TexelSize;
#endif
uniform 	vec4 _Params;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(_BLOOM_HQ)
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
#else
#if defined(_USE_RGBM)
vec3 u_xlat0;
#else
float u_xlat0;
#endif
#endif
mediump vec3 u_xlat16_1;
#if defined(_BLOOM_HQ)
mediump vec3 u_xlat16_2;
vec4 u_xlat3;
#else
float u_xlat2;
vec3 u_xlat3;
#endif
mediump vec3 u_xlat16_3;
#if defined(_BLOOM_HQ)
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
mediump vec3 u_xlat16_7;
float u_xlat9;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_10;
#else
mediump float u_xlat16_10;
#endif
float u_xlat24;
#else
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_4;
#else
mediump float u_xlat16_4;
#endif
float u_xlat5;
#endif
void main()
{
#if defined(_BLOOM_HQ)
    u_xlat0 = _BlitTexture_TexelSize.xxxx * vec4(-0.5, -0.5, 0.5, -0.5) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz + u_xlat16_1.xyz;
    u_xlat0 = _BlitTexture_TexelSize.xxxx * vec4(-0.5, 0.5, 0.5, 0.5) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat16_2.xyz = u_xlat16_0.xyz + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + (-_BlitTexture_TexelSize.xx);
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat1 = _BlitTexture_TexelSize.xxxx * vec4(0.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_3.xyz;
    u_xlat16_0.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_5.xyz;
    u_xlat1 = _BlitTexture_TexelSize.xxxx * vec4(-1.0, 0.0, -1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_5.xyz = u_xlat16_3.xyz + u_xlat16_5.xyz;
    u_xlat16_6.xyz = u_xlat16_0.xyz + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz * vec3(0.03125, 0.03125, 0.03125);
    u_xlat16_2.xyz = u_xlat16_2.xyz * vec3(0.125, 0.125, 0.125) + u_xlat16_5.xyz;
    u_xlat3 = _BlitTexture_TexelSize.xxxx * vec4(1.0, 0.0, 0.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_7.xyz = texture(_BlitTexture, u_xlat3.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = texture(_BlitTexture, u_xlat3.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz + u_xlat16_7.xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz + u_xlat16_7.xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat16_4.xyz = u_xlat16_3.xyz + u_xlat16_6.xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat0.xy = vs_TEXCOORD0.xy + _BlitTexture_TexelSize.xx;
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz + u_xlat16_5.xyz;
    u_xlat16_4.xyz = u_xlat16_3.xyz + u_xlat16_4.xyz;
    u_xlat16_2.xyz = u_xlat16_4.xyz * vec3(0.03125, 0.03125, 0.03125) + u_xlat16_2.xyz;
    u_xlat0.xyz = min(u_xlat16_2.xyz, _Params.yyy);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_2.x = max(u_xlat0.z, u_xlat16_2.x);
    u_xlat24 = u_xlat16_2.x + (-_Params.z);
    u_xlat16_2.x = max(u_xlat16_2.x, 9.99999975e-05);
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
    u_xlat24 = u_xlat24 / u_xlat16_2.x;
    u_xlat16_2.xyz = vec3(u_xlat24) * u_xlat0.xyz;
    u_xlat16_2.xyz = max(u_xlat16_2.xyz, vec3(0.0, 0.0, 0.0));
#if defined(_USE_RGBM)
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_2.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_10.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_2.x = max(u_xlat16_10.x, u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 255.0;
    u_xlat16_2.x = ceil(u_xlat16_2.x);
    u_xlat16_2.x = u_xlat16_2.x * 0.00392156886;
    u_xlat16_10.xyz = u_xlat0.xyz / u_xlat16_2.xxx;
    SV_Target0.w = u_xlat16_2.x;
    SV_Target0.xyz = sqrt(u_xlat16_10.xyz);
#else
    SV_Target0.xyz = sqrt(u_xlat16_2.xyz);
    SV_Target0.w = 1.0;
#endif
#else
#if defined(_USE_RGBM)
    u_xlat0.x = _Params.w + _Params.w;
#else
    u_xlat0 = _Params.w + _Params.w;
#endif
    u_xlat16_3.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat3.xyz = min(u_xlat16_3.xyz, _Params.yyy);
    u_xlat16_1.x = max(u_xlat3.y, u_xlat3.x);
    u_xlat16_1.x = max(u_xlat3.z, u_xlat16_1.x);
    u_xlat2 = u_xlat16_1.x + (-_Params.z);
    u_xlat16_1.x = max(u_xlat16_1.x, 9.99999975e-05);
    u_xlat5 = u_xlat2 + _Params.w;
    u_xlat5 = max(u_xlat5, 0.0);
#if defined(_USE_RGBM)
    u_xlat0.x = min(u_xlat0.x, u_xlat5);
    u_xlat16_4.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = _Params.w * 4.0 + 9.99999975e-05;
    u_xlat0.x = u_xlat16_4.x / u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat2);
    u_xlat0.x = u_xlat0.x / u_xlat16_1.x;
    u_xlat16_1.xyz = u_xlat0.xxx * u_xlat3.xyz;
#else
    u_xlat0 = min(u_xlat0, u_xlat5);
    u_xlat16_4 = u_xlat0 * u_xlat0;
    u_xlat0 = _Params.w * 4.0 + 9.99999975e-05;
    u_xlat0 = u_xlat16_4 / u_xlat0;
    u_xlat0 = max(u_xlat0, u_xlat2);
    u_xlat0 = u_xlat0 / u_xlat16_1.x;
    u_xlat16_1.xyz = vec3(u_xlat0) * u_xlat3.xyz;
#endif
    u_xlat16_1.xyz = max(u_xlat16_1.xyz, vec3(0.0, 0.0, 0.0));
#if defined(_USE_RGBM)
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_1.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_4.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_1.x = max(u_xlat16_4.x, u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 255.0;
    u_xlat16_1.x = ceil(u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 0.00392156886;
    u_xlat16_4.xyz = u_xlat0.xyz / u_xlat16_1.xxx;
    SV_Target0.w = u_xlat16_1.x;
    SV_Target0.xyz = sqrt(u_xlat16_4.xyz);
#else
    SV_Target0.xyz = sqrt(u_xlat16_1.xyz);
    SV_Target0.w = 1.0;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Bloom Blur Horizontal"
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
uniform 	vec4 _BlitTexture_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
#else
mediump vec3 u_xlat16_0;
#endif
vec4 u_xlat1;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_1;
#else
mediump vec3 u_xlat16_1;
#endif
vec4 u_xlat2;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_2;
#else
mediump vec3 u_xlat16_2;
#endif
mediump vec3 u_xlat16_3;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_4;
#else
mediump vec3 u_xlat16_4;
#endif
mediump vec3 u_xlat16_5;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_9;
#else
mediump vec3 u_xlat16_6;
#endif
void main()
{
    u_xlat0.xz = _BlitTexture_TexelSize.xx * vec2(8.0, 6.0);
    u_xlat0.y = float(0.0);
    u_xlat0.w = float(0.0);
    u_xlat1 = (-u_xlat0) + vs_TEXCOORD0.xyxy;
    u_xlat0 = u_xlat0.zwxw + vs_TEXCOORD0.xyxy;
#if defined(_USE_RGBM)
    u_xlat16_2 = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x);
    u_xlat16_1 = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_2.www * u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.432432413, 0.432432413, 0.432432413);
#else
    u_xlat16_2.xyz = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_4.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(0.0540540516, 0.0540540516, 0.0540540516);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.0162162203, 0.0162162203, 0.0162162203) + u_xlat16_4.xyz;
    u_xlat1.xz = _BlitTexture_TexelSize.xx * vec2(4.0, 2.0);
    u_xlat1.y = float(0.0);
    u_xlat1.w = float(0.0);
    u_xlat2 = (-u_xlat1) + vs_TEXCOORD0.xyxy;
    u_xlat1 = u_xlat1.zwxy + vs_TEXCOORD0.xyxy;
    u_xlat16_5.xyz = texture(_BlitTexture, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = texture(_BlitTexture, u_xlat2.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_6.xyz = u_xlat16_5.xyz * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_6.xyz * vec3(0.121621624, 0.121621624, 0.121621624) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.194594592, 0.194594592, 0.194594592) + u_xlat16_3.xyz;
    u_xlat16_2.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.227027029, 0.227027029, 0.227027029) + u_xlat16_3.xyz;
    u_xlat16_2.xyz = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x).xyz;
#endif
    u_xlat16_4.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
#if defined(_USE_RGBM)
    u_xlat16_4.xyz = u_xlat16_1.www * u_xlat16_4.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.129729763, 0.129729763, 0.129729763) + u_xlat16_3.xyz;
    u_xlat1.xz = _BlitTexture_TexelSize.xx * vec2(4.0, 2.0);
    u_xlat1.y = float(0.0);
    u_xlat1.w = float(0.0);
    u_xlat2 = (-u_xlat1) + vs_TEXCOORD0.xyxy;
    u_xlat1 = u_xlat1.zwxy + vs_TEXCOORD0.xyxy;
    u_xlat16_4 = texture(_BlitTexture, u_xlat2.xy, _GlobalMipBias.x);
    u_xlat16_2 = texture(_BlitTexture, u_xlat2.zw, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_4.xyz * u_xlat16_4.xyz;
    u_xlat16_5.xyz = u_xlat16_4.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(0.972972989, 0.972972989, 0.972972989) + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_5.xyz = u_xlat16_2.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(1.55675673, 1.55675673, 1.55675673) + u_xlat16_3.xyz;
    u_xlat16_2 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_5.xyz = u_xlat16_2.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(1.81621623, 1.81621623, 1.81621623) + u_xlat16_3.xyz;
    u_xlat16_2 = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat16_1 = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_5.xyz = u_xlat16_2.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(1.55675673, 1.55675673, 1.55675673) + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_5.xyz = u_xlat16_1.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(0.972972989, 0.972972989, 0.972972989) + u_xlat16_3.xyz;
    u_xlat16_1 = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat16_5.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_5.xyz = u_xlat16_1.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(0.432432413, 0.432432413, 0.432432413) + u_xlat16_3.xyz;
    u_xlat16_5.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_5.xyz = u_xlat16_0.www * u_xlat16_5.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(0.129729763, 0.129729763, 0.129729763) + u_xlat16_3.xyz;
    u_xlat0.xyz = u_xlat16_3.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_3.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_9.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_3.x = max(u_xlat16_9.x, u_xlat16_3.x);
    u_xlat16_3.x = u_xlat16_3.x * 255.0;
    u_xlat16_3.x = ceil(u_xlat16_3.x);
    u_xlat16_3.x = u_xlat16_3.x * 0.00392156886;
    u_xlat16_9.xyz = u_xlat0.xyz / u_xlat16_3.xxx;
    SV_Target0.w = u_xlat16_3.x;
    SV_Target0.xyz = sqrt(u_xlat16_9.xyz);
#else
    u_xlat16_6.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_3.xyz = u_xlat16_6.xyz * vec3(0.194594592, 0.194594592, 0.194594592) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.121621624, 0.121621624, 0.121621624) + u_xlat16_3.xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_6.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_6.xyz * vec3(0.0540540516, 0.0540540516, 0.0540540516) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.0162162203, 0.0162162203, 0.0162162203) + u_xlat16_3.xyz;
    SV_Target0.xyz = sqrt(u_xlat16_3.xyz);
    SV_Target0.w = 1.0;
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Bloom Blur Vertical"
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
uniform 	vec4 _BlitTexture_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
#else
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
#endif
mediump vec3 u_xlat16_1;
#if defined(_USE_RGBM)
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
#else
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
#endif
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_7;
#endif
void main()
{
#if defined(_USE_RGBM)
    u_xlat16_0 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_1.xyz = u_xlat16_0.www * u_xlat16_1.xyz;
#endif
    u_xlat0.x = 0.0;
    u_xlat0.yw = _BlitTexture_TexelSize.yy * vec2(3.23076916, 1.38461542);
#if defined(_USE_RGBM)
    u_xlat2 = (-u_xlat0.xyxw) + vs_TEXCOORD0.xyxy;
#else
    u_xlat1 = (-u_xlat0.xyxw) + vs_TEXCOORD0.xyxy;
#endif
    u_xlat0 = u_xlat0.xwxy + vs_TEXCOORD0.xyxy;
#if defined(_USE_RGBM)
    u_xlat16_3 = texture(_BlitTexture, u_xlat2.zw, _GlobalMipBias.x);
    u_xlat16_2 = texture(_BlitTexture, u_xlat2.xy, _GlobalMipBias.x);
    u_xlat16_4.xyz = u_xlat16_3.xyz * u_xlat16_3.xyz;
    u_xlat16_4.xyz = u_xlat16_3.www * u_xlat16_4.xyz;
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(2.52972984, 2.52972984, 2.52972984);
    u_xlat16_5.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat16_5.xyz = u_xlat16_2.www * u_xlat16_5.xyz;
    u_xlat16_4.xyz = u_xlat16_5.xyz * vec3(0.562162161, 0.562162161, 0.562162161) + u_xlat16_4.xyz;
    u_xlat16_1.xyz = u_xlat16_1.xyz * vec3(1.81621623, 1.81621623, 1.81621623) + u_xlat16_4.xyz;
    u_xlat16_2 = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x);
#else
    u_xlat16_2.xyz = texture(_BlitTexture, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_3.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
#endif
    u_xlat16_4.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
#if defined(_USE_RGBM)
    u_xlat16_4.xyz = u_xlat16_2.www * u_xlat16_4.xyz;
    u_xlat16_1.xyz = u_xlat16_4.xyz * vec3(2.52972984, 2.52972984, 2.52972984) + u_xlat16_1.xyz;
#else
    u_xlat16_4.xyz = u_xlat16_4.xyz * vec3(0.31621623, 0.31621623, 0.31621623);
    u_xlat16_3.xyz = u_xlat16_3.xyz * vec3(0.0702702701, 0.0702702701, 0.0702702701) + u_xlat16_4.xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_4.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.227027029, 0.227027029, 0.227027029) + u_xlat16_3.xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_BlitTexture, u_xlat0.zw, _GlobalMipBias.x).xyz;
#endif
    u_xlat16_4.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
#if defined(_USE_RGBM)
    u_xlat16_4.xyz = u_xlat16_0.www * u_xlat16_4.xyz;
    u_xlat16_1.xyz = u_xlat16_4.xyz * vec3(0.562162161, 0.562162161, 0.562162161) + u_xlat16_1.xyz;
    u_xlat0.xyz = u_xlat16_1.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_1.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_7.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_1.x = max(u_xlat16_7.x, u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 255.0;
    u_xlat16_1.x = ceil(u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 0.00392156886;
    u_xlat16_7.xyz = u_xlat0.xyz / u_xlat16_1.xxx;
    SV_Target0.w = u_xlat16_1.x;
    SV_Target0.xyz = sqrt(u_xlat16_7.xyz);
#else
    u_xlat16_5.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat16_3.xyz = u_xlat16_5.xyz * vec3(0.31621623, 0.31621623, 0.31621623) + u_xlat16_3.xyz;
    u_xlat16_3.xyz = u_xlat16_4.xyz * vec3(0.0702702701, 0.0702702701, 0.0702702701) + u_xlat16_3.xyz;
    SV_Target0.xyz = sqrt(u_xlat16_3.xyz);
    SV_Target0.w = 1.0;
#endif
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Bloom Upsample"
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
#if defined(_BLOOM_HQ)
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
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
#if defined(_BLOOM_HQ)
uniform 	vec4 _SourceTexLowMip_TexelSize;
#endif
uniform 	vec4 _Params;
UNITY_LOCATION(0) uniform mediump sampler2D _BlitTexture;
UNITY_LOCATION(1) uniform mediump sampler2D _SourceTexLowMip;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
#if defined(_BLOOM_HQ)
vec4 u_xlat0;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
#else
mediump vec3 u_xlat16_0;
#endif
vec4 u_xlat1;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_1;
vec3 u_xlat2;
#else
mediump vec2 u_xlat16_1;
vec2 u_xlat2;
mediump vec3 u_xlat16_2;
#endif
vec4 u_xlat3;
mediump vec4 u_xlat16_3;
#if defined(_USE_RGBM)
vec2 u_xlat4;
#else
vec3 u_xlat4;
mediump vec3 u_xlat16_4;
vec3 u_xlat5;
#endif
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
#if defined(_USE_RGBM)
mediump vec3 u_xlat16_12;
#endif
vec2 u_xlat14;
vec2 u_xlat16;
#else
vec3 u_xlat0;
#if defined(_USE_RGBM)
mediump vec4 u_xlat16_0;
#else
mediump vec3 u_xlat16_0;
#endif
mediump vec3 u_xlat16_1;
mediump vec3 u_xlat16_2;
#if defined(_USE_RGBM)
vec3 u_xlat3;
mediump vec3 u_xlat16_5;
#endif
#endif
void main()
{
#if defined(_BLOOM_HQ)
    u_xlat0.xy = vs_TEXCOORD0.xy * _SourceTexLowMip_TexelSize.zw + vec2(0.5, 0.5);
    u_xlat14.xy = fract(u_xlat0.xy);
    u_xlat0.xy = floor(u_xlat0.xy);
    u_xlat16_1.xy = u_xlat14.xy * vec2(0.5, 0.5) + vec2(-1.0, -1.0);
    u_xlat16_1.xy = u_xlat14.xy * u_xlat16_1.xy;
    u_xlat16_1.xy = u_xlat16_1.xy * u_xlat14.xy + vec2(0.666666687, 0.666666687);
    u_xlat2.xy = (-u_xlat16_1.xy) + vec2(1.0, 1.0);
    u_xlat16_3 = (-u_xlat14.xyxy) * vec4(0.5, 0.5, 0.166666672, 0.166666672) + vec4(0.5, 0.5, 0.5, 0.5);
    u_xlat16_3 = u_xlat14.xyxy * u_xlat16_3 + vec4(0.5, 0.5, -0.5, -0.5);
    u_xlat16_3 = u_xlat14.xyxy * u_xlat16_3 + vec4(0.166666672, 0.166666672, 0.166666672, 0.166666672);
    u_xlat14.xy = u_xlat2.xy + (-u_xlat16_3.xy);
    u_xlat14.xy = (-u_xlat16_3.zw) + u_xlat14.xy;
    u_xlat2.xy = u_xlat14.xy + u_xlat16_3.xy;
    u_xlat16.xy = u_xlat16_1.xy + u_xlat16_3.zw;
    u_xlat4.xy = vec2(1.0) / vec2(u_xlat2.xy);
    u_xlat3.xy = u_xlat14.xy * u_xlat4.xy + vec2(1.0, 1.0);
    u_xlat14.xy = vec2(1.0) / vec2(u_xlat16.xy);
    u_xlat3.zw = u_xlat16_1.xy * u_xlat14.xy + vec2(-1.0, -1.0);
    u_xlat1 = u_xlat0.xyxy + u_xlat3.zyxy;
    u_xlat0 = u_xlat0.xyxy + u_xlat3.zwxw;
    u_xlat0 = u_xlat0 + vec4(-0.5, -0.5, -0.5, -0.5);
    u_xlat0 = u_xlat0 * _SourceTexLowMip_TexelSize.xyxy;
    u_xlat0 = min(u_xlat0, vec4(1.0, 1.0, 1.0, 1.0));
    u_xlat1 = u_xlat1 + vec4(-0.5, -0.5, -0.5, -0.5);
    u_xlat1 = u_xlat1 * _SourceTexLowMip_TexelSize.xyxy;
    u_xlat1 = min(u_xlat1, vec4(1.0, 1.0, 1.0, 1.0));
#if defined(_USE_RGBM)
    u_xlat16_3 = textureLod(_SourceTexLowMip, u_xlat1.zw, 0.0);
    u_xlat16_1 = textureLod(_SourceTexLowMip, u_xlat1.xy, 0.0);
    u_xlat3 = u_xlat2.xxxx * u_xlat16_3;
    u_xlat1 = u_xlat16.xxxx * u_xlat16_1 + u_xlat3;
    u_xlat1 = u_xlat1 * u_xlat2.yyyy;
    u_xlat16_3 = textureLod(_SourceTexLowMip, u_xlat0.zw, 0.0);
    u_xlat16_0 = textureLod(_SourceTexLowMip, u_xlat0.xy, 0.0);
    u_xlat3 = u_xlat2.xxxx * u_xlat16_3;
    u_xlat0 = u_xlat16.xxxx * u_xlat16_0 + u_xlat3;
    u_xlat0 = u_xlat16.yyyy * u_xlat0 + u_xlat1;
    u_xlat16_5.xyz = u_xlat0.xyz * u_xlat0.xyz;
    u_xlat16_5.xyz = u_xlat0.www * u_xlat16_5.xyz;
    u_xlat16_0 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_6.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_6.xyz = u_xlat16_0.www * u_xlat16_6.xyz;
    u_xlat0.xyz = u_xlat16_6.xyz * vec3(8.0, 8.0, 8.0);
    u_xlat2.xyz = u_xlat16_5.xyz * vec3(8.0, 8.0, 8.0) + (-u_xlat0.xyz);
    u_xlat0.xyz = _Params.xxx * u_xlat2.xyz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_5.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_12.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_5.x = max(u_xlat16_12.x, u_xlat16_5.x);
    u_xlat16_5.x = u_xlat16_5.x * 255.0;
    u_xlat16_5.x = ceil(u_xlat16_5.x);
    u_xlat16_5.x = u_xlat16_5.x * 0.00392156886;
    u_xlat16_12.xyz = u_xlat0.xyz / u_xlat16_5.xxx;
    SV_Target0.w = u_xlat16_5.x;
    SV_Target0.xyz = sqrt(u_xlat16_12.xyz);
#else
    u_xlat16_4.xyz = textureLod(_SourceTexLowMip, u_xlat1.zw, 0.0).xyz;
    u_xlat16_5.xyz = textureLod(_SourceTexLowMip, u_xlat1.xy, 0.0).xyz;
    u_xlat4.xyz = u_xlat2.xxx * u_xlat16_4.xyz;
    u_xlat4.xyz = u_xlat16.xxx * u_xlat16_5.xyz + u_xlat4.xyz;
    u_xlat4.xyz = u_xlat2.yyy * u_xlat4.xyz;
    u_xlat16_5.xyz = textureLod(_SourceTexLowMip, u_xlat0.zw, 0.0).xyz;
    u_xlat16_0.xyz = textureLod(_SourceTexLowMip, u_xlat0.xy, 0.0).xyz;
    u_xlat5.xyz = u_xlat2.xxx * u_xlat16_5.xyz;
    u_xlat0.xyz = u_xlat16.xxx * u_xlat16_0.xyz + u_xlat5.xyz;
    u_xlat0.xyz = u_xlat16.yyy * u_xlat0.xyz + u_xlat4.xyz;
    u_xlat16_2.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_6.xyz = u_xlat16_2.xyz * u_xlat16_2.xyz;
    u_xlat0.xyz = u_xlat0.xyz * u_xlat0.xyz + (-u_xlat16_6.xyz);
    u_xlat0.xyz = _Params.xxx * u_xlat0.xyz + u_xlat16_6.xyz;
    SV_Target0.xyz = sqrt(u_xlat0.xyz);
    SV_Target0.w = 1.0;
#endif
#else
#if defined(_USE_RGBM)
    u_xlat16_0 = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_1.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_1.xyz = u_xlat16_0.www * u_xlat16_1.xyz;
    u_xlat16_0 = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz;
    u_xlat16_2.xyz = u_xlat16_0.www * u_xlat16_2.xyz;
    u_xlat0.xyz = u_xlat16_2.xyz * vec3(8.0, 8.0, 8.0);
    u_xlat3.xyz = u_xlat16_1.xyz * vec3(8.0, 8.0, 8.0) + (-u_xlat0.xyz);
    u_xlat0.xyz = _Params.xxx * u_xlat3.xyz + u_xlat0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.125, 0.125, 0.125);
    u_xlat16_1.x = max(u_xlat0.y, u_xlat0.x);
    u_xlat16_5.x = max(u_xlat0.z, 9.99999975e-06);
    u_xlat16_1.x = max(u_xlat16_5.x, u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 255.0;
    u_xlat16_1.x = ceil(u_xlat16_1.x);
    u_xlat16_1.x = u_xlat16_1.x * 0.00392156886;
    u_xlat16_5.xyz = u_xlat0.xyz / u_xlat16_1.xxx;
    SV_Target0.w = u_xlat16_1.x;
    SV_Target0.xyz = sqrt(u_xlat16_5.xyz);
#else
    u_xlat16_0.xyz = texture(_SourceTexLowMip, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_BlitTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = u_xlat16_1.xyz * u_xlat16_1.xyz;
    u_xlat0.xyz = u_xlat16_0.xyz * u_xlat16_0.xyz + (-u_xlat16_2.xyz);
    u_xlat0.xyz = _Params.xxx * u_xlat0.xyz + u_xlat16_2.xyz;
    SV_Target0.xyz = sqrt(u_xlat0.xyz);
    SV_Target0.w = 1.0;
#endif
#endif
    return;
}
#endif
ENDGLSL
}
}
}
