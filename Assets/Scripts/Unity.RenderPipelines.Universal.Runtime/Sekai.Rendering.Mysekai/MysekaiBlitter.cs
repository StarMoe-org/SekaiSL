using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaiBlitter
	{
		private static class ShaderPropertyIDs
		{
			public static readonly int SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");
		}

		public static void BlitCameraTexture(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Rendering.RenderBufferLoadAction colorLoadAction, global::UnityEngine.Rendering.RenderBufferStoreAction colorStoreAction, global::UnityEngine.Material material, int passIndex)
		{
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, colorLoadAction, colorStoreAction, material, passIndex);
		}

		public static void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Material material, int passIndex = 0)
		{
			cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTex, source);
			global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, material, passIndex);
		}
	}
}
