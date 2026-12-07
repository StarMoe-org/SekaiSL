// 从 GLES3 程序重建，需要 OpenGLCore 或 OpenGLES3。
Shader "Hidden/CP/PostEffect/VirtualLive"
{
Properties {
}
SubShader {
Tags {  }
LOD 0
UsePass "Hidden/Sekai/PostEffect/Copy/BASE"
Pass {
Name "Combine"
Tags {  }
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
// 此 Pass 的程序未恢复。
}
}
}
