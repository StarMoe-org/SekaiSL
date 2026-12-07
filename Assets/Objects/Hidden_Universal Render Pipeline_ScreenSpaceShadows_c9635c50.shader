// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/Universal Render Pipeline/ScreenSpaceShadows"
{
Properties {
}
SubShader {
Tags { "IGNOREPROJECTOR"="true" "RenderPipeline"="UniversalPipeline" }
LOD 0
}
}
