using System;
using System.Linq;
using System.Runtime.CompilerServices;
using CP;

using Sekai.Rendering;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Sekai.Core.Rendering
{
	public static class RenderConfig
	{
		public static class Mysekai
		{
			public const int RENDERER_MYSEKAI = 0;

			public const int RENDERER_INDOOR = 1;
		}

		private const string DefaultFontAssetPath = "Font/FOT-RodinNTLGPro-DB";

		public const int RENDERER_SEKAI_SCENE = 0;

		public const int RENDERER_SEKAI = 1;

		public const int RENDERER_SEKAI_UI = 2;

		public const int RENDERER_OVERDRAW = 3;

		public const int RENDERER_SCENARIO = 4;

		public const int RENDERER_SEKAI_LIVE = 5;

		public const int RENDERER_FORWARD = 6;

		public const int RENDERER_AREA = 7;

		public const int RENDERER_MONITOR = 8;

		public const int RENDERER_MYSEKAI = 9;

		public const int RENDERER_SUBCAMERA_LIVE = 10;

		private static global::UnityEngine.Rendering.RenderPipelineAsset renderPipelineAsset;

		private static int currentQualityIndex;

		private static bool useSekaiRP;

		private static global::UnityEngine.Shader defaultCanvasShader;

		private static global::UnityEngine.Shader rpCanvasShader;

		private static global::UnityEngine.Material defaultFontMaterial;

		private static global::UnityEngine.Shader defaultFontShader;

		private static global::UnityEngine.Shader rpFontShader;

		public static bool useMultiResolutionRendering;

		public static global::UnityEngine.Camera lookAtTargetCamera;

		public static bool UseSekaiRP => useSekaiRP;

		static RenderConfig()
		{
			currentQualityIndex = -1;
			useSekaiRP = false;
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += BeginCameraRenderingInRP;
			global::UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += EndCameraRenderingInRP;
			defaultCanvasShader = global::UnityEngine.Shader.Find("UI/Default");
			rpCanvasShader = global::UnityEngine.Shader.Find("Sekai/SekaiRP/UI/Default");
			global::UnityEngine.Material defaultCanvasMaterial = global::UnityEngine.Canvas.GetDefaultCanvasMaterial();
			if (defaultCanvasMaterial is null)
			{
				throw new global::System.NullReferenceException();
			}
			defaultCanvasMaterial.shader = defaultCanvasShader;
			defaultFontShader = global::UnityEngine.Shader.Find("GUI/Text Shader");
			rpFontShader = global::UnityEngine.Shader.Find("Sekai/SekaiRP/GUI/Font");
			defaultFontMaterial = global::UnityEngine.Resources.Load<global::UnityEngine.Font>("Font/FOT-RodinNTLGPro-DB").material;
			global::UnityEngine.Material material = defaultFontMaterial;
			if (material is null)
			{
				throw new global::System.NullReferenceException();
			}
			material.shader = defaultFontShader;
		}

		public static void ApplyURP(global::CP.LogFilterType type)
		{
			global::UnityEngine.Rendering.RenderPipelineAsset renderPipeline = global::UnityEngine.QualitySettings.renderPipeline;
			global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset universalRenderPipelineAsset = ((renderPipeline is null) ? null : (renderPipeline as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset));
			if (universalRenderPipelineAsset != null)
			{
				universalRenderPipelineAsset.DestroySekaiRenderers();
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderConfig).TypeHandle);
			global::UnityEngine.QualitySettings.renderPipeline = null;
			SetDefaultCanvasShader(defaultCanvasShader);
			useSekaiRP = false;
		}

		public static void ApplySekaiRP(global::CP.LogFilterType type)
		{
			DestroySekaiRenderers(requireDisposeUIBlurTexHandle: true);
			UnityEngine.Object obj = global::UnityEngine.Resources.Load("Rendering/SekaiRP");
			global::UnityEngine.Rendering.RenderPipelineAsset renderPipelineAsset = ((obj is null) ? null : (obj as global::UnityEngine.Rendering.RenderPipelineAsset));
			if (renderPipelineAsset == null)
			{
				global::CP.LogUtility.LogError("Rendering/SekaiRPのロードに失敗しました");
				return;
			}
			if (renderPipelineAsset is not null && renderPipelineAsset is global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)
			{
				global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset universalRenderPipelineAsset = renderPipelineAsset as global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
				return;
			}
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderConfig).TypeHandle);
			global::UnityEngine.QualitySettings.renderPipeline = renderPipelineAsset;
			global::UnityEngine.Shader shader = rpCanvasShader;
			useSekaiRP = true;
			SetDefaultCanvasShader(shader);
		}

		public static void ApplyMysekaiRP(global::CP.LogFilterType type = global::CP.LogFilterType.Mysekai)
		{
			DestroySekaiRenderers(requireDisposeUIBlurTexHandle: true);
			
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderConfig).TypeHandle);
				
				global::UnityEngine.Shader shader = defaultCanvasShader;
				useSekaiRP = false;
				SetDefaultCanvasShader(shader);
			}
		}

		private static void BeginCameraRenderingInRP(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Material material = defaultFontMaterial;
			bool flag = useSekaiRP;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(RenderConfig).TypeHandle);
			if (material is null)
			{
				throw new global::System.NullReferenceException();
			}
			material.shader = (flag ? rpFontShader : defaultFontShader);
		}

		private static void EndCameraRenderingInRP(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Material material = defaultFontMaterial;
			if (material is null)
			{
				throw new global::System.NullReferenceException();
			}
			material.shader = defaultFontShader;
		}

		private static void SetDefaultCanvasShader(global::UnityEngine.Shader canvasShader)
		{
			global::UnityEngine.Canvas.GetDefaultCanvasMaterial().shader = canvasShader;
			global::UnityEngine.UI.StencilMaterial.ClearAll();
			foreach (global::UnityEngine.Canvas item in from x in UnityEngine.Object.FindObjectsOfType<global::UnityEngine.Canvas>()
				where x.isActiveAndEnabled
				select x)
			{
				item.enabled = false;
				item.enabled = true;
			}
		}

		public static void SwitchOverrideRenderPipeline(global::UnityEngine.Rendering.RenderPipelineAsset overrideRenderPipelineAsset)
		{
			global::UnityEngine.QualitySettings.renderPipeline = overrideRenderPipelineAsset;
		}

		public static void DestroySekaiRenderers(bool requireDisposeUIBlurTexHandle)
		{
			global::Sekai.Rendering.SekaiUIBuffer.RequireDisposeUIBlurTexHandle = requireDisposeUIBlurTexHandle;
			global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset?.DestroySekaiRenderers();
		}
	}
}
