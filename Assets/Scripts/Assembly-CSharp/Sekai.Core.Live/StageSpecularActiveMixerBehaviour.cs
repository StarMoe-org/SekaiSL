using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	public class StageSpecularActiveMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		private global::UnityEngine.Material[] targetMaterials;

		private const string ENABLE_SPECULAR_KEYWORD = "_ENABLE_SPECULAR";

		private const string TARGET_SHADER_NAME = "Sekai/Live/Stage/LightMap";

		public void Initialize(global::UnityEngine.GameObject targetObject)
		{
			if (targetObject == null)
			{
				return;
			}
			global::UnityEngine.Renderer[] componentsInChildren = targetObject.GetComponentsInChildren<global::UnityEngine.Renderer>(includeInactive: true);
			global::System.Collections.Generic.List<global::UnityEngine.Material> list = new global::System.Collections.Generic.List<global::UnityEngine.Material>();
			if (componentsInChildren.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
					if (renderer.sharedMaterial != null && renderer.sharedMaterial.shader != null && renderer.sharedMaterial.shader.name == "Sekai/Live/Stage/LightMap")
					{
						global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
						if (sharedMaterial.HasProperty(global::Sekai.ShaderPropertyID.USE_SPECULAR) && sharedMaterial.GetInt(global::Sekai.ShaderPropertyID.USE_SPECULAR) == 1)
						{
							list.Add(sharedMaterial);
						}
					}
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				targetMaterials = list.ToArray();
			}
			else
			{
				targetMaterials = list.ToArray();
			}
		}

		public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
		{
			global::UnityEngine.Material[] array = targetMaterials;
			if (array == null || array.Length == 0)
			{
				return;
			}
			bool flag = playable.GetInputCount() < 1 || !(playable.GetInputWeight(0) > 0f);
			global::UnityEngine.Material[] array2 = targetMaterials;
			if (array2.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Material material = array2[(nint)num];
				if (material != null)
				{
					if (flag)
					{
						material.DisableKeyword("_ENABLE_SPECULAR");
					}
					else
					{
						material.EnableKeyword("_ENABLE_SPECULAR");
					}
				}
				if (num + 1L >= array2.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
