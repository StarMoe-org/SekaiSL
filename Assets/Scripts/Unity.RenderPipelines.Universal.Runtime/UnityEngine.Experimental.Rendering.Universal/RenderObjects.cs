using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UnityEngine.Experimental.Rendering.Universal
{
	[global::UnityEngine.TooltipAttribute("Render Objects simplifies the injection of additional render passes by exposing a selection of commonly used settings.")]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class RenderObjects : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::System.SerializableAttribute]
		public class RenderObjectsSettings
		{
			public enum OverrideMaterialMode
			{
				None,
				Material,
				Shader
			}

			public string passTag = "RenderObjectsFeature";

			public global::UnityEngine.Rendering.Universal.RenderPassEvent Event = global::UnityEngine.Rendering.Universal.RenderPassEvent.AfterRenderingOpaques;

			public FilterSettings filterSettings = new FilterSettings();

			public global::UnityEngine.Material overrideMaterial;

			public int overrideMaterialPassIndex;

			public global::UnityEngine.Shader overrideShader;

			public int overrideShaderPassIndex;

			public OverrideMaterialMode overrideMode = OverrideMaterialMode.Material;

			public bool overrideDepthState;

			public global::UnityEngine.Rendering.CompareFunction depthCompareFunction = global::UnityEngine.Rendering.CompareFunction.LessEqual;

			public bool enableWrite = true;

			public global::UnityEngine.Rendering.Universal.StencilStateData stencilSettings = new global::UnityEngine.Rendering.Universal.StencilStateData();

			public CustomCameraSettings cameraSettings = new CustomCameraSettings();
		}

		[global::System.SerializableAttribute]
		public class FilterSettings
		{
			public RenderQueueType RenderQueueType;

			public global::UnityEngine.LayerMask LayerMask;

			public string[] PassNames;

			public FilterSettings()
			{
				RenderQueueType = RenderQueueType.Opaque;
				LayerMask = 0;
			}
		}

		[global::System.SerializableAttribute]
		public class CustomCameraSettings
		{
			public bool overrideCamera;

			public bool restoreCamera = true;

			public global::UnityEngine.Vector4 offset;

			public float cameraFieldOfView = 60f;
		}

		public RenderObjectsSettings settings = new RenderObjectsSettings();

		private RenderObjectsPass renderObjectsPass;

		public override void Create()
		{
			RenderObjectsSettings renderObjectsSettings = settings;
			global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent = renderObjectsSettings.Event;
			FilterSettings filterSettings = renderObjectsSettings.filterSettings;
			if (renderPassEvent <= (global::UnityEngine.Rendering.Universal.RenderPassEvent)149)
			{
				renderObjectsSettings.Event = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingPrePasses;
				renderPassEvent = global::UnityEngine.Rendering.Universal.RenderPassEvent.BeforeRenderingPrePasses;
			}
			this.renderObjectsPass = new RenderObjectsPass(renderQueueType: filterSettings.RenderQueueType, layerMask: filterSettings.LayerMask, profilerTag: renderObjectsSettings.passTag, renderPassEvent: renderPassEvent, shaderTags: filterSettings.PassNames, cameraSettings: settings.cameraSettings);
			RenderObjectsSettings renderObjectsSettings2 = settings;
			RenderObjectsSettings.OverrideMaterialMode overrideMode = renderObjectsSettings2.overrideMode;
			if (overrideMode != RenderObjectsSettings.OverrideMaterialMode.Shader)
			{
				if (overrideMode != RenderObjectsSettings.OverrideMaterialMode.Material)
				{
					if (overrideMode != RenderObjectsSettings.OverrideMaterialMode.None)
					{
						goto IL_027a;
					}
					this.renderObjectsPass.overrideMaterial = null;
					this.renderObjectsPass.overrideShader = null;
				}
				else
				{
					this.renderObjectsPass.overrideMaterial = renderObjectsSettings2.overrideMaterial;
					RenderObjectsSettings renderObjectsSettings3 = settings;
					RenderObjectsPass renderObjectsPass = this.renderObjectsPass;
					renderObjectsPass.overrideMaterialPassIndex = renderObjectsSettings3.overrideMaterialPassIndex;
					renderObjectsPass.overrideShader = null;
				}
				renderObjectsSettings2 = settings;
			}
			else
			{
				this.renderObjectsPass.overrideMaterial = null;
				RenderObjectsSettings renderObjectsSettings4 = settings;
				this.renderObjectsPass.overrideShader = renderObjectsSettings4.overrideShader;
				RenderObjectsSettings renderObjectsSettings5 = settings;
				this.renderObjectsPass.overrideShaderPassIndex = renderObjectsSettings5.overrideShaderPassIndex;
				renderObjectsSettings2 = settings;
			}
			IL_027a:
			if (renderObjectsSettings2.overrideDepthState)
			{
				this.renderObjectsPass.SetDetphState(renderObjectsSettings2.enableWrite, renderObjectsSettings2.depthCompareFunction);
				renderObjectsSettings2 = settings;
			}
			global::UnityEngine.Rendering.Universal.StencilStateData stencilSettings = renderObjectsSettings2.stencilSettings;
			if (stencilSettings.overrideStencilState)
			{
				this.renderObjectsPass.SetStencilState(stencilSettings.stencilReference, stencilSettings.stencilCompareFunction, stencilSettings.passOperation, stencilSettings.failOperation, stencilSettings.zFailOperation);
			}
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			renderer.EnqueuePass(renderObjectsPass);
		}

		internal override bool SupportsNativeRenderPass()
		{
			return true;
		}
	}
}
