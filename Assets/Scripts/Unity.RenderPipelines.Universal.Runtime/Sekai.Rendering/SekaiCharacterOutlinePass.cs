using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	public class SekaiCharacterOutlinePass : global::UnityEngine.Rendering.Universal.ScriptableRenderPass
	{
		internal static class PropertyId
		{
			public static readonly int OutlineWidthId = global::UnityEngine.Shader.PropertyToID("_SekaiOutlineWidth");

			public static readonly int OutlineFactorId = global::UnityEngine.Shader.PropertyToID("_SekaiOutlineFactor");
		}

		[global::System.SerializableAttribute]
		public class OutlineSettings
		{
			[global::UnityEngine.HeaderAttribute("幅（最小）")]
			[global::UnityEngine.SerializeField]
			public float outlineWidthMin;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("幅（最大）")]
			public float outlineWidthMax;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("変化距離（最小）")]
			public float outlineDistanceNear;

			[global::UnityEngine.HeaderAttribute("変化距離（最小）")]
			[global::UnityEngine.SerializeField]
			public float outlineDistanceFar;

			[global::UnityEngine.SerializeField]
			[global::UnityEngine.HeaderAttribute("FOV補正カーブ")]
			public global::UnityEngine.AnimationCurve fovCurve;
		}

		private OutlineSettings m_Settings;

		private string m_ProfilerTag;

		public void Setup(OutlineSettings settings)
		{
			m_Settings = settings;
		}

		public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			UpdateOutline(renderingData.cameraData.camera);
		}

		private void UpdateOutline(global::UnityEngine.Camera camera)
		{
			float fieldOfView = camera.fieldOfView;
			OutlineSettings settings = m_Settings;
			global::UnityEngine.AnimationCurve fovCurve = settings.fovCurve;
			float num;
			if (fovCurve != null)
			{
				num = fovCurve.Evaluate(fieldOfView);
				settings = m_Settings;
			}
			else
			{
				num = fieldOfView;
			}
			float outlineWidthMin = settings.outlineWidthMin;
			float outlineWidthMax = settings.outlineWidthMax;
			float outlineDistanceNear = settings.outlineDistanceNear;
			float outlineDistanceFar = settings.outlineDistanceFar;
			global::UnityEngine.Shader.SetGlobalVector(PropertyId.OutlineWidthId, new global::UnityEngine.Vector4
			{
				x = outlineWidthMin * 0.01f,
				y = outlineWidthMax * 0.01f
			});
			global::UnityEngine.Shader.SetGlobalVector(PropertyId.OutlineFactorId, new global::UnityEngine.Vector4
			{
				x = outlineDistanceNear,
				y = 1f / (outlineDistanceFar - outlineDistanceNear),
				z = fieldOfView / num
			});
		}
	}
}
