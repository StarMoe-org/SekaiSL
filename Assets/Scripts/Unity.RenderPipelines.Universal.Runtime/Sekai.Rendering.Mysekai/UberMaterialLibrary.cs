using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public sealed class UberMaterialLibrary
	{
		public global::UnityEngine.Material blit { get; private set; }

		public global::UnityEngine.Material sample { get; private set; }

		public global::UnityEngine.Material uber { get; private set; }

		public global::UnityEngine.Material finalPost { get; private set; }

		public global::UnityEngine.Material diffusion { get; private set; }

		public global::UnityEngine.Material bloom { get; private set; }

		public void Load()
		{
			sample = Load(sample, "Hidden/Mysekai/PostProcess/Sampling");
			blit = Load(blit, "Hidden/Mysekai/CoreBlit");
			uber = Load(uber, "Hidden/Mysekai/UberPostProcess");
			finalPost = LoadFromResource(finalPost, "Shaders/Mysekai/PostProcessing/FinalPost");
			bloom = Load(bloom, "Hidden/Mysekai/Bloom");
			diffusion = Load(diffusion, "Hidden/Mysekai/Diffusion");
		}

		public void Unload()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(sample);
			sample = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(blit);
			blit = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(uber);
			uber = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(finalPost);
			finalPost = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(bloom);
			bloom = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(diffusion);
			diffusion = null;
		}

		private global::UnityEngine.Material LoadFromResource(global::UnityEngine.Material material, string resourcePath)
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(material);
			global::UnityEngine.Material material2 = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(global::UnityEngine.Resources.Load<global::UnityEngine.Shader>(resourcePath));
			bool flag = material2 == null;
			return material2;
		}

		private global::UnityEngine.Material Load(global::UnityEngine.Material material, string shaderPath)
		{
			global::UnityEngine.Material material2;
			if (material != null)
			{
				material2 = material;
			}
			else
			{
				material2 = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shaderPath);
				bool flag = material2 == null;
			}
			return material2;
		}
	}
}
