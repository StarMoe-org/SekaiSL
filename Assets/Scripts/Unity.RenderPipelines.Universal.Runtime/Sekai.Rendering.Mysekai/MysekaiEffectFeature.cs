using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiEffectFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::System.SerializableAttribute]
		public class RenderObjectsSettings
		{
			public string passTag = "Render Mysekai Effect";

			public global::UnityEngine.Rendering.Universal.RenderPassEvent Event = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingOpaques;

			public global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.FilterSettings filterSettings = new global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.FilterSettings();

			public global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.CustomCameraSettings cameraSettings = new global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.CustomCameraSettings();
		}

		public RenderObjectsSettings settings = new RenderObjectsSettings();

		private global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022 _renderEffectPass;

		private MysekaiParticleBloomVolume _bloomVolume;

		private bool IsActive
		{
			get
			{
				if (_bloomVolume != null)
				{
					return _bloomVolume.IsActive();
				}
				return false;
			}
		}

		public override void Create()
		{
			RenderObjectsSettings renderObjectsSettings = settings;
			global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.FilterSettings filterSettings = renderObjectsSettings.filterSettings;
			global::UnityEngine.Experimental.Rendering.Universal.RenderQueueType renderQueueType = filterSettings.RenderQueueType;
			global::UnityEngine.LayerMask layerMask = filterSettings.LayerMask;
			_renderEffectPass = new global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022(renderPassEvent: renderObjectsSettings.Event, profilerTag: renderObjectsSettings.passTag, shaderTags: filterSettings.PassNames, renderQueueType: renderQueueType, layerMask: layerMask);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			base.SetupRenderPasses(renderer, in renderingData);
			MysekaiBuffer.ReAllocateTextureIfNeeded(in renderingData.cameraData.cameraTargetDescriptor);
			MysekaiBuffer.RTHandleDefine rTHandles = MysekaiBuffer.RTHandles;
			global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer2 = renderingData.cameraData.renderer;
			global::UnityEngine.Rendering.RTHandle effectSourceTex = rTHandles.EffectSourceTex;
			global::UnityEngine.Rendering.RTHandle cameraDepthTargetHandle = renderer2.cameraDepthTargetHandle;
			_renderEffectPass.ConfigureTarget(effectSourceTex, cameraDepthTargetHandle);
			RenderObjectsSettings renderObjectsSettings = settings;
			_renderEffectPass.renderPassEvent = renderObjectsSettings.Event;
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				_bloomVolume = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<MysekaiParticleBloomVolume>();
				renderer.EnqueuePass(_renderEffectPass);
			}
		}
	}
}
