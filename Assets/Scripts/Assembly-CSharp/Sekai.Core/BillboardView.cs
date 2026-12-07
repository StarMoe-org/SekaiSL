using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Core
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Renderer))]
	public class BillboardView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform root;

		private void Start()
		{
			if (root == null)
			{
				root = transform;
			}
		}

		private void OnEnable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += UpdateCamera;
		}

		private void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= UpdateCamera;
		}

		private void UpdateCamera(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			root.LookAt(camera.transform);
		}
	}
}
