// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Sirius/FastDof"
{
Properties {
}
SubShader {
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
LOD 100
Pass {
Name "Create Coc Texture"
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
uniform 	vec4 _ProjectionParams;
uniform 	vec4 _ZBufferParams;
uniform 	vec4 unity_OrthoParams;
uniform 	vec4 _CameraDepthTexture_TexelSize;
uniform 	vec4 _DofRange;
uniform 	int _FrameCount;
UNITY_LOCATION(0) uniform highp sampler2D _CameraDepthTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump float SV_Target0;
vec2 u_xlat0;
bool u_xlatb0;
float u_xlat1;
bool u_xlatb1;
vec2 u_xlat2;
void main()
{
    u_xlatb0 = vec4(0.0, 0.0, 0.0, 0.0)!=vec4(unity_OrthoParams.w);
    u_xlat1 = (-_ProjectionParams.y) + _ProjectionParams.z;
    u_xlat2.x = texture(_CameraDepthTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).x;
    u_xlat1 = u_xlat2.x * u_xlat1 + _ProjectionParams.y;
    u_xlat2.x = _ZBufferParams.z * u_xlat2.x + _ZBufferParams.w;
    u_xlat2.x = float(1.0) / u_xlat2.x;
    u_xlat0.x = (u_xlatb0) ? u_xlat1 : u_xlat2.x;
    u_xlat0.y = (-u_xlat0.x) + _DofRange.y;
    u_xlat0.x = u_xlat0.x + (-_DofRange.z);
    u_xlat0.xy = max(u_xlat0.xy, vec2(0.0, 0.0));
    u_xlat2.xy = (-_DofRange.zx) + _DofRange.wy;
    u_xlat0.xy = u_xlat0.xy / u_xlat2.xy;
    u_xlat1 = u_xlat0.y + u_xlat0.y;
    u_xlat1 = clamp(u_xlat1, 0.0, 1.0);
    u_xlat2.x = u_xlat1 * -2.0 + 3.0;
    u_xlat1 = u_xlat1 * u_xlat1;
    u_xlat1 = u_xlat1 * u_xlat2.x;
    u_xlat0.x = max(u_xlat1, u_xlat0.x);
    u_xlat0.x = min(u_xlat0.x, 1.0);
    u_xlatb1 = u_xlat0.x<0.00100000005;
    u_xlat2.x = float(_FrameCount);
    u_xlat2.xy = u_xlat2.xx * vec2(2.08299994, 4.8670001);
    u_xlat2.xy = vs_TEXCOORD0.xy * _CameraDepthTexture_TexelSize.xy + u_xlat2.xy;
    u_xlat2.x = dot(u_xlat2.xy, vec2(0.0671105608, 0.00583714992));
    u_xlat2.x = fract(u_xlat2.x);
    u_xlat2.x = u_xlat2.x * 52.9829178;
    u_xlat2.x = fract(u_xlat2.x);
    u_xlat2.x = u_xlat2.x + -0.5;
    u_xlat2.x = u_xlat2.x * 9.99999975e-05;
    u_xlat1 = u_xlatb1 ? u_xlat2.x : float(0.0);
    u_xlat0.x = u_xlat1 + u_xlat0.x;
    SV_Target0 = u_xlat0.x;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Down Sampling 4x4"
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
UNITY_LOCATION(1) uniform mediump sampler2D _CocTexture;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump float u_xlat16_0;
vec3 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
mediump float u_xlat16_4;
mediump float u_xlat16_8;
void main()
{
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1.xyz = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat2 = _SourceTex_TexelSize.xyxy * vec4(-1.0, 1.0, 1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_SourceTex, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_3.xyz;
    u_xlat16_3.xyz = texture(_SourceTex, u_xlat2.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_3.xyz;
    SV_Target0.xyz = u_xlat1.xyz * vec3(0.25, 0.25, 0.25);
    u_xlat16_0 = texture(_CocTexture, u_xlat0.xy, _GlobalMipBias.x).x;
    u_xlat16_4 = texture(_CocTexture, u_xlat0.zw, _GlobalMipBias.x).x;
    u_xlat0.x = min(u_xlat16_4, u_xlat16_0);
    u_xlat16_4 = texture(_CocTexture, u_xlat2.xy, _GlobalMipBias.x).x;
    u_xlat16_8 = texture(_CocTexture, u_xlat2.zw, _GlobalMipBias.x).x;
    u_xlat0.x = min(u_xlat16_4, u_xlat0.x);
    u_xlat0.x = min(u_xlat16_8, u_xlat0.x);
    SV_Target0.w = u_xlat0.x;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Down Sampling-2 4x4"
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
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
mediump vec4 u_xlat16_1;
mediump vec4 u_xlat16_2;
bool u_xlatb2;
bool u_xlatb3;
void main()
{
    u_xlat0 = _SourceTex_TexelSize.xyxy * vec4(-1.0, -1.0, 1.0, -1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_1 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat16_0 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlatb2 = u_xlat16_0.w<u_xlat16_1.w;
    u_xlat16_0 = (bool(u_xlatb2)) ? u_xlat16_1 : u_xlat16_0;
    u_xlat1 = _SourceTex_TexelSize.xyxy * vec4(-1.0, 1.0, 1.0, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2 = texture(_SourceTex, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat16_1 = texture(_SourceTex, u_xlat1.zw, _GlobalMipBias.x);
    u_xlatb3 = u_xlat16_2.w<u_xlat16_0.w;
    u_xlat16_0 = (bool(u_xlatb3)) ? u_xlat16_0 : u_xlat16_2;
    u_xlatb2 = u_xlat16_1.w<u_xlat16_0.w;
    SV_Target0 = (bool(u_xlatb2)) ? u_xlat16_0 : u_xlat16_1;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Vertical And Diagonal Blur"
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
#ifdef VERTEX
#version 300 es
out highp vec2 vs_TEXCOORD0;
int u_xlati0;
uvec2 u_xlatu0;
vec3 u_xlat1;
int u_xlati4;
void main()
{
    u_xlati0 = int(uint(uint(gl_VertexID) & 1u));
    u_xlatu0.y = uint(uint(gl_VertexID) >> (1u & uint(0x1F)));
    u_xlati4 = (-u_xlati0) + (-int(u_xlatu0.y));
    u_xlati0 = u_xlati0 + int(u_xlatu0.y);
    u_xlatu0.x = uint(uint(u_xlati0) & 1u);
    u_xlat1.xz = vec2(u_xlatu0.yx);
    vs_TEXCOORD0.xy = u_xlat1.xz;
    u_xlati0 = u_xlati4 + 1;
    u_xlatu0.x = uint(uint(u_xlati0) & 1u);
    u_xlat1.y = float(u_xlatu0.x);
    gl_Position.xy = u_xlat1.xy * vec2(2.0, -2.0) + vec2(-1.0, 1.0);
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
uniform 	mediump float _BlurRadius;
uniform 	vec4 _SourceTex_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _SourceTex;
UNITY_LOCATION(1) uniform mediump sampler2D _LowSourceTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
layout(location = 1) out mediump vec4 SV_Target1;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
mediump vec3 u_xlat16_5;
mediump vec4 u_xlat16_6;
vec3 u_xlat7;
mediump vec2 u_xlat16_8;
mediump float u_xlat16_13;
vec2 u_xlat14;
mediump float u_xlat16_15;
mediump float u_xlat16_17;
float u_xlat20;
mediump float u_xlat16_26;
float u_xlat27;
float u_xlat28;
float u_xlat29;
float u_xlat30;
float u_xlat32;
void main()
{
    u_xlat0.x = _BlurRadius * 0.375;
    u_xlat1.x = (-u_xlat0.x) * _SourceTex_TexelSize.y;
    u_xlat0 = u_xlat0.xxxx * _SourceTex_TexelSize.xyxy;
    u_xlat1.y = float(0.0);
    u_xlat1.z = float(3.0);
    u_xlat1.w = float(4.0);
    u_xlat2.xy = u_xlat1.yx + vs_TEXCOORD0.xy;
    u_xlat16_3 = texture(_SourceTex, u_xlat2.xy, _GlobalMipBias.x);
    u_xlat16_2.xyz = texture(_LowSourceTex, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat29 = max(u_xlat16_3.w, 0.00100000005);
    u_xlat3.xyz = (-u_xlat16_2.xyz) + u_xlat16_3.xyz;
    u_xlat16_4.x = u_xlat29 * 10.0;
    u_xlat16_4.x = min(u_xlat16_4.x, 1.0);
    u_xlat16_13 = u_xlat16_4.x * -2.0 + 3.0;
    u_xlat16_4.x = u_xlat16_4.x * u_xlat16_4.x;
    u_xlat16_4.x = u_xlat16_4.x * u_xlat16_13;
    u_xlat2.xyz = u_xlat16_4.xxx * u_xlat3.xyz + u_xlat16_2.xyz;
    u_xlat3.xy = u_xlat1.yx * vec2(2.0, 2.0) + vs_TEXCOORD0.xy;
    u_xlat1 = vec4(0.0, 3.0, 0.0, 4.0) * u_xlat1.zxwx + vs_TEXCOORD0.xyxy;
    u_xlat16_4 = texture(_SourceTex, u_xlat3.xy, _GlobalMipBias.x);
    u_xlat16_3.xyz = texture(_LowSourceTex, u_xlat3.xy, _GlobalMipBias.x).xyz;
    u_xlat5.xyz = (-u_xlat16_3.xyz) + u_xlat16_4.xyz;
    u_xlat30 = max(u_xlat16_4.w, 0.00100000005);
    u_xlat16_6.x = u_xlat30 * 10.0;
    u_xlat16_6.x = min(u_xlat16_6.x, 1.0);
    u_xlat16_15 = u_xlat16_6.x * -2.0 + 3.0;
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_6.x;
    u_xlat16_6.x = u_xlat16_6.x * u_xlat16_15;
    u_xlat3.xyz = u_xlat16_6.xxx * u_xlat5.xyz + u_xlat16_3.xyz;
    u_xlat5.x = u_xlat29 + u_xlat30;
    u_xlat16_4 = texture(_SourceTex, u_xlat1.xy, _GlobalMipBias.x);
    u_xlat14.x = max(u_xlat16_4.w, 0.00100000005);
    u_xlat5.x = u_xlat14.x + u_xlat5.x;
    u_xlat16_6 = texture(_SourceTex, u_xlat1.zw, _GlobalMipBias.x);
    u_xlat14.y = max(u_xlat16_6.w, 0.00100000005);
    u_xlat5.x = u_xlat14.y + u_xlat5.x;
    u_xlat30 = u_xlat30 / u_xlat5.x;
    u_xlat3.xyz = vec3(u_xlat30) * u_xlat3.xyz;
    u_xlat29 = u_xlat29 / u_xlat5.x;
    u_xlat2.xyz = u_xlat2.xyz * vec3(u_xlat29) + u_xlat3.xyz;
    u_xlat16_3.xyz = texture(_LowSourceTex, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_LowSourceTex, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat7.xyz = (-u_xlat16_3.xyz) + u_xlat16_4.xyz;
    u_xlat28 = u_xlat14.x / u_xlat5.x;
    u_xlat29 = u_xlat14.y / u_xlat5.x;
    u_xlat16_8.xy = u_xlat14.xy * vec2(10.0, 10.0);
    u_xlat16_8.xy = min(u_xlat16_8.xy, vec2(1.0, 1.0));
    u_xlat16_26 = u_xlat16_8.x * -2.0 + 3.0;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_8.x;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_26;
    u_xlat3.xyz = u_xlat16_8.xxx * u_xlat7.xyz + u_xlat16_3.xyz;
    u_xlat2.xyz = u_xlat3.xyz * vec3(u_xlat28) + u_xlat2.xyz;
    u_xlat16_8.x = u_xlat16_8.y * -2.0 + 3.0;
    u_xlat16_17 = u_xlat16_8.y * u_xlat16_8.y;
    u_xlat16_8.x = u_xlat16_17 * u_xlat16_8.x;
    u_xlat3.xyz = (-u_xlat16_1.xyz) + u_xlat16_6.xyz;
    u_xlat1.xyz = u_xlat16_8.xxx * u_xlat3.xyz + u_xlat16_1.xyz;
    u_xlat1.xyz = u_xlat1.xyz * vec3(u_xlat29) + u_xlat2.xyz;
    SV_Target0.xyz = u_xlat1.xyz;
    SV_Target0.w = 1.0;
    u_xlat2 = u_xlat0.zwzw * vec4(-0.866020024, 0.5, -1.73204005, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat0 = u_xlat0 * vec4(-2.59806013, 1.5, -3.4640801, 2.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3 = texture(_SourceTex, u_xlat2.zw, _GlobalMipBias.x);
    u_xlat28 = max(u_xlat16_3.w, 0.00100000005);
    u_xlat16_8.x = u_xlat28 * 10.0;
    u_xlat16_8.x = min(u_xlat16_8.x, 1.0);
    u_xlat16_17 = u_xlat16_8.x * -2.0 + 3.0;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_8.x;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_17;
    u_xlat16_5.xyz = texture(_LowSourceTex, u_xlat2.zw, _GlobalMipBias.x).xyz;
    u_xlat3.xyz = u_xlat16_3.xyz + (-u_xlat16_5.xyz);
    u_xlat3.xyz = u_xlat16_8.xxx * u_xlat3.xyz + u_xlat16_5.xyz;
    u_xlat16_4 = texture(_SourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x);
    u_xlat20 = max(u_xlat16_4.w, 0.00100000005);
    u_xlat16_8.x = u_xlat20 * 10.0;
    u_xlat16_8.x = min(u_xlat16_8.x, 1.0);
    u_xlat16_17 = u_xlat16_8.x * -2.0 + 3.0;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_8.x;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_17;
    u_xlat16_5.xyz = texture(_LowSourceTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat7.xyz = u_xlat16_4.xyz + (-u_xlat16_5.xyz);
    u_xlat5.xyz = u_xlat16_8.xxx * u_xlat7.xyz + u_xlat16_5.xyz;
    u_xlat16_4 = texture(_SourceTex, u_xlat2.xy, _GlobalMipBias.x);
    u_xlat16_2.xyw = texture(_LowSourceTex, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat7.xyz = (-u_xlat16_2.xyw) + u_xlat16_4.xyz;
    u_xlat30 = max(u_xlat16_4.w, 0.00100000005);
    u_xlat16_8.x = u_xlat30 * 10.0;
    u_xlat16_8.x = min(u_xlat16_8.x, 1.0);
    u_xlat16_17 = u_xlat16_8.x * -2.0 + 3.0;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_8.x;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_17;
    u_xlat2.xyw = u_xlat16_8.xxx * u_xlat7.xyz + u_xlat16_2.xyw;
    u_xlat32 = u_xlat20 + u_xlat30;
    u_xlat32 = u_xlat28 + u_xlat32;
    u_xlat16_4 = texture(_SourceTex, u_xlat0.xy, _GlobalMipBias.x);
    u_xlat7.x = max(u_xlat16_4.w, 0.00100000005);
    u_xlat32 = u_xlat32 + u_xlat7.x;
    u_xlat16_6 = texture(_SourceTex, u_xlat0.zw, _GlobalMipBias.x);
    u_xlat7.y = max(u_xlat16_6.w, 0.00100000005);
    u_xlat32 = u_xlat32 + u_xlat7.y;
    u_xlat30 = u_xlat30 / u_xlat32;
    u_xlat2.xyw = u_xlat2.xyw * vec3(u_xlat30);
    u_xlat20 = u_xlat20 / u_xlat32;
    u_xlat2.xyz = u_xlat5.xyz * vec3(u_xlat20) + u_xlat2.xyw;
    u_xlat28 = u_xlat28 / u_xlat32;
    u_xlat2.xyz = u_xlat3.xyz * vec3(u_xlat28) + u_xlat2.xyz;
    u_xlat16_3.xyz = texture(_LowSourceTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_LowSourceTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat5.xyz = (-u_xlat16_3.xyz) + u_xlat16_4.xyz;
    u_xlat27 = u_xlat7.x / u_xlat32;
    u_xlat28 = u_xlat7.y / u_xlat32;
    u_xlat16_8.xy = u_xlat7.xy * vec2(10.0, 10.0);
    u_xlat16_8.xy = min(u_xlat16_8.xy, vec2(1.0, 1.0));
    u_xlat16_26 = u_xlat16_8.x * -2.0 + 3.0;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_8.x;
    u_xlat16_8.x = u_xlat16_8.x * u_xlat16_26;
    u_xlat3.xyz = u_xlat16_8.xxx * u_xlat5.xyz + u_xlat16_3.xyz;
    u_xlat2.xyz = u_xlat3.xyz * vec3(u_xlat27) + u_xlat2.xyz;
    u_xlat16_8.x = u_xlat16_8.y * -2.0 + 3.0;
    u_xlat16_17 = u_xlat16_8.y * u_xlat16_8.y;
    u_xlat16_8.x = u_xlat16_17 * u_xlat16_8.x;
    u_xlat3.xyz = (-u_xlat16_0.xyz) + u_xlat16_6.xyz;
    u_xlat0.xyz = u_xlat16_8.xxx * u_xlat3.xyz + u_xlat16_0.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(u_xlat28) + u_xlat2.xyz;
    SV_Target1.xyz = u_xlat1.xyz + u_xlat0.xyz;
    SV_Target1.w = 2.0;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Hexa Blur"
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
uniform 	mediump float _BlurRadius;
uniform 	vec4 _VerticalBlurTex_TexelSize;
UNITY_LOCATION(0) uniform mediump sampler2D _VerticalBlurTex;
UNITY_LOCATION(1) uniform mediump sampler2D _DiagonalBlurTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
vec4 u_xlat0;
mediump vec3 u_xlat16_0;
vec4 u_xlat1;
mediump vec3 u_xlat16_1;
vec4 u_xlat2;
mediump vec3 u_xlat16_2;
mediump vec3 u_xlat16_3;
void main()
{
    u_xlat0.x = _BlurRadius * 0.375;
    u_xlat0 = u_xlat0.xxxx * _VerticalBlurTex_TexelSize.xyxy;
    u_xlat1 = u_xlat0.zwzw * vec4(-0.866020024, 0.5, -1.73204005, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_2.xyz = texture(_VerticalBlurTex, u_xlat1.xy, _GlobalMipBias.x).xyz;
    u_xlat16_1.xyz = texture(_VerticalBlurTex, u_xlat1.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat16_1.xyz + u_xlat16_2.xyz;
    u_xlat2 = u_xlat0.zwzw * vec4(-2.59806013, 1.5, -3.4640801, 2.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_VerticalBlurTex, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = texture(_VerticalBlurTex, u_xlat2.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_3.xyz;
    u_xlat1.xyz = u_xlat16_2.xyz + u_xlat1.xyz;
    u_xlat16_2.xyz = texture(_DiagonalBlurTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_2.xyz;
    u_xlat2 = u_xlat0.zwzw * vec4(0.866020024, 0.5, 1.73204005, 1.0) + vs_TEXCOORD0.xyxy;
    u_xlat0 = u_xlat0 * vec4(2.59806013, 1.5, 3.4640801, 2.0) + vs_TEXCOORD0.xyxy;
    u_xlat16_3.xyz = texture(_DiagonalBlurTex, u_xlat2.xy, _GlobalMipBias.x).xyz;
    u_xlat16_2.xyz = texture(_DiagonalBlurTex, u_xlat2.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_3.xyz;
    u_xlat1.xyz = u_xlat16_2.xyz + u_xlat1.xyz;
    u_xlat16_2.xyz = texture(_DiagonalBlurTex, u_xlat0.xy, _GlobalMipBias.x).xyz;
    u_xlat16_0.xyz = texture(_DiagonalBlurTex, u_xlat0.zw, _GlobalMipBias.x).xyz;
    u_xlat1.xyz = u_xlat1.xyz + u_xlat16_2.xyz;
    u_xlat0.xyz = u_xlat16_0.xyz + u_xlat1.xyz;
    u_xlat0.xyz = u_xlat0.xyz * vec3(0.0740740746, 0.0740740746, 0.0740740746);
    SV_Target0.xyz = u_xlat0.xyz;
    SV_Target0.w = 1.0;
    return;
}
#endif
ENDGLSL
}
Pass {
Name "Composite"
Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
Blend SrcAlpha OneMinusSrcAlpha, SrcAlpha OneMinusSrcAlpha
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
uniform 	float _Intensity;
UNITY_LOCATION(0) uniform mediump sampler2D _CocTexture;
UNITY_LOCATION(1) uniform mediump sampler2D _HexaBlurTex;
in highp vec2 vs_TEXCOORD0;
layout(location = 0) out mediump vec4 SV_Target0;
float u_xlat0;
mediump float u_xlat16_0;
bool u_xlatb0;
mediump vec4 u_xlat16_1;
float u_xlat2;
void main()
{
    u_xlat16_0 = texture(_CocTexture, vs_TEXCOORD0.xy, _GlobalMipBias.x).x;
    u_xlat0 = min(u_xlat16_0, 1.0);
    u_xlat2 = u_xlat0 + -9.99999975e-05;
    u_xlat0 = u_xlat0 * _Intensity;
    u_xlat16_1.w = min(u_xlat0, 1.0);
    u_xlatb0 = u_xlat2<0.0;
    if(u_xlatb0){discard;}
    u_xlat16_1.xyz = texture(_HexaBlurTex, vs_TEXCOORD0.xy, _GlobalMipBias.x).xyz;
    SV_Target0 = u_xlat16_1;
    return;
}
#endif
ENDGLSL
}
}
}
