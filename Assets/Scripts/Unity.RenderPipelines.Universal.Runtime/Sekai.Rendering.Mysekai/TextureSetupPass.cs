using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class TextureSetupPass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		private global::UnityEngine.RenderTextureDescriptor _baseDescriptor;

		private int _textureId;

		public TextureSetupPass(global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent)
		{
			base.renderPassEvent = renderPassEvent;
		}

		public void Setup(int textureId, global::UnityEngine.RenderTextureDescriptor descriptor)
		{
			_textureId = textureId;
			_baseDescriptor = descriptor;
		}

		public override void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
			base.Configure(cmd, cameraTextureDescriptor);
			int textureId = _textureId;
			if (textureId != 0)
			{
				cmd.GetTemporaryRT(textureId, _baseDescriptor);
				ConfigureTarget(_textureId);
				ConfigureClear(global::UnityEngine.Rendering.ClearFlag.Color, default);
			}
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
		}

		public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			base.OnCameraCleanup(cmd);
			int textureId = _textureId;
			if (textureId != 0)
			{
				cmd.ReleaseTemporaryRT(textureId);
			}
		}
	}
}
