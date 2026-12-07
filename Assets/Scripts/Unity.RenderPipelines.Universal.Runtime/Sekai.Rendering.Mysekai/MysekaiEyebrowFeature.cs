using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiEyebrowFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::System.SerializableAttribute]
		public class RenderObjectsSettings
		{
			public global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingTransparents;

			public string profilerTag = "Render Eyelash";

			public string[] passTags = new string[1] { "MysekaiEyebrow" };

			public global::UnityEngine.LayerMask layerMask = -1;
		}

		private global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022 _renderEyebrowPass;

		[global::UnityEngine.SerializeField]
		private RenderObjectsSettings _settings = new RenderObjectsSettings();

		private bool IsActive => MysekaiRenderSettings.IsRenderCharacterEyebrow;

		public override void Create()
		{
			RenderObjectsSettings settings = _settings;
			global::UnityEngine.LayerMask layerMask = settings.layerMask;
			_renderEyebrowPass = new global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022(renderPassEvent: settings.renderPassEvent, profilerTag: settings.profilerTag, shaderTags: settings.passTags, renderQueueType: global::UnityEngine.Experimental.Rendering.Universal.RenderQueueType.Opaque, layerMask: layerMask);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (IsActive)
			{
				base.SetupRenderPasses(renderer, in renderingData);
				global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
				global::UnityEngine.Rendering.RTHandle cameraDepthTargetHandle = renderingData.cameraData.renderer.cameraDepthTargetHandle;
				_renderEyebrowPass.ConfigureTarget(cameraColorTargetHandle, cameraDepthTargetHandle);
			}
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (IsActive && renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				renderer.EnqueuePass(_renderEyebrowPass);
			}
		}
	}
}
