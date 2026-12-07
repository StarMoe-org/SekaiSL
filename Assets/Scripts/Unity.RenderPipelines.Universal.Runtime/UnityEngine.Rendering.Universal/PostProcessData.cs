using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	public class PostProcessData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class ShaderResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/StopNaN.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader stopNanPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/SubpixelMorphologicalAntialiasing.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader subpixelMorphologicalAntialiasingPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/GaussianDepthOfField.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader gaussianDepthOfFieldPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/BokehDepthOfField.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader bokehDepthOfFieldPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/CameraMotionBlur.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader cameraMotionBlurPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/PaniniProjection.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader paniniProjectionPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/LutBuilderLdr.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader lutBuilderLdrPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/LutBuilderHdr.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader lutBuilderHdrPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/Bloom.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader bloomPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/TemporalAA.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader temporalAntialiasingPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/LensFlareDataDriven.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader LensFlareDataDrivenPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/ScalingSetup.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader scalingSetupPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/EdgeAdaptiveSpatialUpsampling.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader easuPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/UberPost.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader uberPostPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/PostProcessing/FinalPost.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader finalPostPassPS;
		}

		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class TextureResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Textures/BlueNoise16/L/LDR_LLL1_{0}.png", 0, 32, global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D[] blueNoise16LTex;

			[global::UnityEngine.Rendering.ReloadAttribute(new string[] { "Textures/FilmGrain/Thin01.png", "Textures/FilmGrain/Thin02.png", "Textures/FilmGrain/Medium01.png", "Textures/FilmGrain/Medium02.png", "Textures/FilmGrain/Medium03.png", "Textures/FilmGrain/Medium04.png", "Textures/FilmGrain/Medium05.png", "Textures/FilmGrain/Medium06.png", "Textures/FilmGrain/Large01.png", "Textures/FilmGrain/Large02.png" }, global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D[] filmGrainTex;

			[global::UnityEngine.Rendering.ReloadAttribute("Textures/SMAA/AreaTex.tga", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D smaaAreaTex;

			[global::UnityEngine.Rendering.ReloadAttribute("Textures/SMAA/SearchTex.tga", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Texture2D smaaSearchTex;
		}

		public ShaderResources shaders;

		public TextureResources textures;
	}
}
