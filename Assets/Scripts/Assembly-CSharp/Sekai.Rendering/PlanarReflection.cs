using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteInEditMode]
	public class PlanarReflection : global::UnityEngine.MonoBehaviour
	{
		private readonly global::System.Collections.Generic.List<global::UnityEngine.Mesh> _meshes = new global::System.Collections.Generic.List<global::UnityEngine.Mesh>();

		private void Start()
		{
			global::UnityEngine.Renderer[] componentsInChildren = transform.GetComponentsInChildren<global::UnityEngine.Renderer>();
			if (componentsInChildren.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::UnityEngine.Renderer renderer = componentsInChildren[(nint)num];
				if (renderer is not null)
				{
					if (renderer is global::UnityEngine.MeshRenderer)
					{
						global::UnityEngine.MeshRenderer meshRenderer = renderer as global::UnityEngine.MeshRenderer;
						_meshes.Add(meshRenderer.GetComponent<global::UnityEngine.MeshFilter>().sharedMesh);
						SetupMaterial(meshRenderer);
					}
					if (componentsInChildren[(nint)num] is global::UnityEngine.SkinnedMeshRenderer)
					{
						_meshes.Add(((global::UnityEngine.SkinnedMeshRenderer)renderer).sharedMesh);
						SetupMaterial(renderer);
					}
				}
				if (num + 1L >= componentsInChildren.Length)
				{
					break;
				}
				num++;
			}
		}

		private void Update()
		{
			if (PlanarReflectionPass.Instance != null)
			{
				PlanarReflectionPass.Instance.TargetTransform = transform;
				PlanarReflectionPass.Instance.Meshes = _meshes;
			}
		}

		private void SetupMaterial(global::UnityEngine.Renderer renderer)
		{
			global::UnityEngine.Material sharedMaterial = renderer.sharedMaterial;
			sharedMaterial.SetOverrideTag("RenderType", "Transparent");
			sharedMaterial.renderQueue = 2999;
		}
	}
}
