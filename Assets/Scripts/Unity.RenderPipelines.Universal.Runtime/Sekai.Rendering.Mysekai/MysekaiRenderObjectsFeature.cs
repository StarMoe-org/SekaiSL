using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiRenderObjectsFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::System.SerializableAttribute]
		public class RenderObjectsSettings
		{
			public string passTag = "Render Mysekai Objects";

			public global::UnityEngine.Experimental.Rendering.Universal.RenderQueueType RenderQueueType;

			public global::UnityEngine.Rendering.Universal.RenderPassEvent Event = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingOpaques;

			public global::UnityEngine.LayerMask LayerMask = -1;

			public global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.CustomCameraSettings cameraSettings = new global::UnityEngine.Experimental.Rendering.Universal.RenderObjects.CustomCameraSettings();

			public bool renderPreview;
		}

		[global::UnityEngine.SerializeField]
		private RenderObjectsSettings settings = new RenderObjectsSettings();

		private global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022 _renderObjectsPass;

		private global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022 _renderPreviewPass;

		private readonly global::UnityEngine.Rendering.RTHandle[] _colorAttachments = new global::UnityEngine.Rendering.RTHandle[2];

		private readonly string[] _passNames = new string[1] { "MysekaiObject" };

		private readonly string[] _previewPassNames = new string[1] { "Preview" };

		public override void Create()
		{
			RenderObjectsSettings renderObjectsSettings = settings;
			global::UnityEngine.LayerMask layerMask = renderObjectsSettings.LayerMask;
			_renderObjectsPass = new global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022(renderObjectsSettings.passTag, shaderTags: _passNames, renderQueueType: renderObjectsSettings.RenderQueueType, renderPassEvent: renderObjectsSettings.Event, layerMask: layerMask);
			RenderObjectsSettings renderObjectsSettings2 = settings;
			global::UnityEngine.LayerMask layerMask2 = renderObjectsSettings2.LayerMask;
			_renderPreviewPass = new global::UnityEngine.Experimental.Rendering.Universal.MysekaiRenderObjectsPass2022(renderObjectsSettings2.passTag, shaderTags: _previewPassNames, renderQueueType: renderObjectsSettings2.RenderQueueType, renderPassEvent: renderObjectsSettings2.Event, layerMask: layerMask2);
		}

		public override void SetupRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, in global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			base.SetupRenderPasses(renderer, in renderingData);
			if (renderingData.cameraData.cameraType == global::UnityEngine.CameraType.Preview)
			{
				global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
				global::UnityEngine.Rendering.RTHandle cameraDepthTargetHandle = renderingData.cameraData.renderer.cameraDepthTargetHandle;
				_renderPreviewPass.ConfigureTarget(cameraColorTargetHandle, cameraDepthTargetHandle);
			}
			else
			{
				MysekaiBuffer.ReAllocateTextureIfNeeded(in renderingData.cameraData.cameraTargetDescriptor);
				global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer2 = renderingData.cameraData.renderer;
				global::UnityEngine.Rendering.RTHandle[] colorAttachments = _colorAttachments;
				global::UnityEngine.Rendering.RTHandle cameraColorTargetHandle2 = renderer2.cameraColorTargetHandle;
				if (colorAttachments == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (cameraColorTargetHandle2 != null)
				{
					object obj = cameraColorTargetHandle2;
					if (((!colorAttachments.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				colorAttachments[0] = cameraColorTargetHandle2;
				MysekaiBuffer.RTHandleDefine rTHandles = MysekaiBuffer.RTHandles;
				global::UnityEngine.Rendering.RTHandle[] colorAttachments2 = _colorAttachments;
				if (colorAttachments2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Rendering.RTHandle effectSourceTex = rTHandles.EffectSourceTex;
				if (effectSourceTex != null)
				{
					object obj2 = effectSourceTex;
					if (((!colorAttachments2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				colorAttachments2[1] = effectSourceTex;
				global::UnityEngine.Rendering.RTHandle cameraDepthTargetHandle2 = renderingData.cameraData.renderer.cameraDepthTargetHandle;
				_renderObjectsPass.ConfigureTarget(_colorAttachments, cameraDepthTargetHandle2);
			}
			RenderObjectsSettings renderObjectsSettings = settings;
			_renderObjectsPass.renderPassEvent = renderObjectsSettings.Event;
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
			{
				renderer.EnqueuePass((renderingData.cameraData.cameraType != global::UnityEngine.CameraType.Preview) ? _renderObjectsPass : _renderPreviewPass);
			}
		}
	}
}
