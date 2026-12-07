using System.Diagnostics;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.Diagnostics.DebuggerDisplayAttribute("Texture ({handle.index})")]
	public struct TextureHandle
	{
		private static TextureHandle s_NullHandle;

		internal ResourceHandle handle;

		public static TextureHandle nullHandle => s_NullHandle;

		internal TextureHandle(int handle, bool shared = false)
		{
			ResourceHandle resourceHandle = default;
			this.handle = new ResourceHandle(handle, RenderGraphResourceType.Texture, shared);
		}

		public static implicit operator global::UnityEngine.Rendering.RenderTargetIdentifier(TextureHandle texture)
		{
			TextureHandle textureHandle = texture;
			if (textureHandle.IsValid())
			{
				return RenderGraphResourceRegistry.current.GetTexture(in textureHandle);
			}
			return default;
		}

		public static implicit operator global::UnityEngine.Texture(TextureHandle texture)
		{
			TextureHandle textureHandle = texture;
			return (!textureHandle.IsValid()) ? null : RenderGraphResourceRegistry.current.GetTexture(in textureHandle);
		}

		public static implicit operator global::UnityEngine.RenderTexture(TextureHandle texture)
		{
			TextureHandle textureHandle = texture;
			return (!textureHandle.IsValid()) ? null : RenderGraphResourceRegistry.current.GetTexture(in textureHandle);
		}

		public static implicit operator global::UnityEngine.Rendering.RTHandle(TextureHandle texture)
		{
			TextureHandle textureHandle = texture;
			if (textureHandle.IsValid())
			{
				return RenderGraphResourceRegistry.current.GetTexture(in textureHandle);
			}
			return null;
		}

		public bool IsValid()
		{
			return this.handle.IsValid();
		}
	}
}
