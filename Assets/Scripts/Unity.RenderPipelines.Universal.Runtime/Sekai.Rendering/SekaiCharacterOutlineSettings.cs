using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class SekaiCharacterOutlineSettings : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HeaderAttribute("幅（最小）")]
		[global::UnityEngine.SerializeField]
		private float outlineWidthMin;

		[global::UnityEngine.HeaderAttribute("幅（最大）")]
		[global::UnityEngine.SerializeField]
		private float outlineWidthMax;

		[global::UnityEngine.HeaderAttribute("変化距離（最小）")]
		[global::UnityEngine.SerializeField]
		private float outlineDistanceNear;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("変化距離（最小）")]
		private float outlineDistanceFar;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("FOV補正カーブ")]
		private global::UnityEngine.AnimationCurve fovCurve;

		private static readonly int OutlineWidthId = global::UnityEngine.Shader.PropertyToID("_SekaiOutlineWidth");

		private static readonly int OutlineFactorId = global::UnityEngine.Shader.PropertyToID("_SekaiOutlineFactor");

		private void OnEnable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += OnRenderingCamera;
		}

		private void OnDisable()
		{
			global::UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= OnRenderingCamera;
		}

		private void OnRenderingCamera(global::UnityEngine.Rendering.ScriptableRenderContext context, global::UnityEngine.Camera camera)
		{
			float fieldOfView = camera.fieldOfView;
			float num = fovCurve?.Evaluate(fieldOfView) ?? fieldOfView;
			float num2 = outlineWidthMin;
			float num3 = outlineWidthMax;
			global::UnityEngine.Shader.SetGlobalVector(OutlineWidthId, new global::UnityEngine.Vector4
			{
				x = num2 * 0.01f,
				y = num3 * 0.01f
			});
			float num4 = outlineDistanceNear;
			float num5 = outlineDistanceFar;
			global::UnityEngine.Shader.SetGlobalVector(OutlineFactorId, new global::UnityEngine.Vector4
			{
				x = num4,
				y = 1f / (num5 - num4),
				z = fieldOfView / num
			});
		}
	}
}
