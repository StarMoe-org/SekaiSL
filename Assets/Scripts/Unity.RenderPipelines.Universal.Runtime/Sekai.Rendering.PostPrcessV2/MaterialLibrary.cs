using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.PostPrcessV2
{
	public class MaterialLibrary
	{
		public readonly global::UnityEngine.Material uber;

		public readonly global::UnityEngine.Material boxBlur;

		public readonly global::UnityEngine.Material bloom;

		public readonly global::UnityEngine.Material sekaiDof;

		public readonly global::UnityEngine.Material subpixelMorphologicalAntialiasing;

		public MaterialLibrary()
		{
			uber = Load("Hidden/Sekai/V2/UberPost");
			boxBlur = Load("Hidden/CP/PostEffect/BoxBlur");
			bloom = Load("Hidden/SekaiRP/PostEffect/Bloom");
			sekaiDof = Load("Hidden/Sekai/V2/SekaiDepthOfField");
			subpixelMorphologicalAntialiasing = Load("Hidden/Sekai/SubpixelMorphologicalAntialiasing");
		}

		private global::UnityEngine.Material Load(string shaderName)
		{
			global::UnityEngine.Shader shader = global::UnityEngine.Shader.Find(shaderName);
			if (shader == null)
			{
				global::UnityEngine.Debug.LogErrorFormat("Missing shader. (" + shaderName + ") " + GetType().DeclaringType.Name + " render pass will not execute. Check for missing reference in the renderer resources.");
				return null;
			}
			if (!shader.isSupported)
			{
				return null;
			}
			return global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(shader);
		}

		internal void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(uber);
			global::UnityEngine.Rendering.CoreUtils.Destroy(boxBlur);
			global::UnityEngine.Rendering.CoreUtils.Destroy(bloom);
			global::UnityEngine.Rendering.CoreUtils.Destroy(sekaiDof);
			global::UnityEngine.Rendering.CoreUtils.Destroy(subpixelMorphologicalAntialiasing);
		}
	}
}
