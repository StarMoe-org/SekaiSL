using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteAlways]
	public class WaterSurfaceController : global::UnityEngine.MonoBehaviour
	{
		private static class WaterSurfacePropertyId
		{
			public static readonly int SmoothnessId = global::UnityEngine.Shader.PropertyToID("_Smoothness");

			public static readonly int DistortionPowerId = global::UnityEngine.Shader.PropertyToID("_DistortionPower");

			public static readonly int DistortionDistanceId = global::UnityEngine.Shader.PropertyToID("_DistortionDistance");

			public static readonly int MoveSpeedXId = global::UnityEngine.Shader.PropertyToID("_MoveSpeedX");

			public static readonly int MoveSpeedYId = global::UnityEngine.Shader.PropertyToID("_MoveSpeedY");

			public static readonly int NoiseSizeId = global::UnityEngine.Shader.PropertyToID("_NoiseTex_ST");

			public static readonly int NormalNoiseSizeId = global::UnityEngine.Shader.PropertyToID("_NormalNoiseSize");

			public static readonly int NormalPowerId = global::UnityEngine.Shader.PropertyToID("_NormalPower");

			public static readonly int BrightnessId = global::UnityEngine.Shader.PropertyToID("_Brightness");

			public static readonly int LightDirId = global::UnityEngine.Shader.PropertyToID("_LightDir");

			public static readonly int UseSecondaryNormalId = global::UnityEngine.Shader.PropertyToID("_UseSecondaryNormal");

			public static readonly int UsePolarUVId = global::UnityEngine.Shader.PropertyToID("_UsePolarUV");

			public static readonly int CenterPosId = global::UnityEngine.Shader.PropertyToID("_CenterPos");

			public static readonly int RadialScaleId = global::UnityEngine.Shader.PropertyToID("_RadialScale");

			public static readonly int RadialSpreadSpeedId = global::UnityEngine.Shader.PropertyToID("_RadialSpreadSpeed");

			public static readonly int RotationSpeedId = global::UnityEngine.Shader.PropertyToID("_RotationSpeed");

			public static readonly int PolarCenterMaskSizeId = global::UnityEngine.Shader.PropertyToID("_PolarCenterMaskSize");

			public static readonly int PolarCenterMaskFadeId = global::UnityEngine.Shader.PropertyToID("_PolarCenterMaskFade");

			public static readonly int WaterSurfaceTimeId = global::UnityEngine.Shader.PropertyToID("_WaterSurfaceTime");
		}

		private global::UnityEngine.Material _material;

		private void OnEnable()
		{
			global::UnityEngine.MeshRenderer component = gameObject.GetComponent<global::UnityEngine.MeshRenderer>();
			if (_material == null && component != null)
			{
				_material = new global::UnityEngine.Material(component.sharedMaterial);
				component.material = _material;
			}
		}

		public void OnDestroy()
		{
			bool isPlaying = global::UnityEngine.Application.isPlaying;
			global::UnityEngine.Material material = _material;
			if (isPlaying)
			{
				global::UnityEngine.Object.Destroy(material);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(material);
			}
		}

		private void UpdateSmoothness(float smoothness)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.SmoothnessId, smoothness);
			}
		}

		private void UpdateDistortionPower(float distortionPower)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.DistortionPowerId, distortionPower);
			}
		}

		private void UpdateDistortionDistance(float distortionDistance)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.DistortionDistanceId, distortionDistance);
			}
		}

		private void UpdateWaveMoveSpeed(global::UnityEngine.Vector2 moveSpeed)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.MoveSpeedXId, moveSpeed.x);
				_material.SetFloat(WaterSurfacePropertyId.MoveSpeedYId, moveSpeed.y);
			}
		}

		private void UpdateWaveNoiseSize(global::UnityEngine.Vector2 waveNoiseSize)
		{
			if (_material != null)
			{
				_material.SetVector(WaterSurfacePropertyId.NoiseSizeId, new global::UnityEngine.Vector4
				{
					x = waveNoiseSize.x,
					y = waveNoiseSize.y
				});
			}
		}

		private void UpdateWaveNomalSize(global::UnityEngine.Vector2 waveNomalSize)
		{
			if (_material != null)
			{
				_material.SetVector(WaterSurfacePropertyId.NormalNoiseSizeId, new global::UnityEngine.Vector4
				{
					x = waveNomalSize.x,
					y = waveNomalSize.y
				});
			}
		}

		private void UpdateNormalPower(float normalPower)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.NormalPowerId, normalPower);
			}
		}

		private void UpdateBrightness(float brightness)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.BrightnessId, brightness);
			}
		}

		private void UpdateLightDir(global::UnityEngine.Vector3 lightDir)
		{
			if (_material != null)
			{
				_material.SetVector(WaterSurfacePropertyId.LightDirId, new global::UnityEngine.Vector4
				{
					x = lightDir.x,
					y = lightDir.y,
					z = lightDir.z
				});
			}
		}

		private void ChangeUseSecondaryNormal(bool useSecondaryNormal)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.UseSecondaryNormalId, (!useSecondaryNormal) ? 0f : 1f);
			}
		}

		private void ChangeUsePolarUV(bool usePolarUV)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.UsePolarUVId, (!usePolarUV) ? 0f : 1f);
			}
		}

		private void UpdatePolarCenterPos(global::UnityEngine.Vector2 centerPos)
		{
			if (_material != null)
			{
				_material.SetVector(WaterSurfacePropertyId.CenterPosId, new global::UnityEngine.Vector4
				{
					x = centerPos.x,
					y = centerPos.y
				});
			}
		}

		private void UpdateRadialScale(float radialScale)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.RadialScaleId, radialScale);
			}
		}

		private void UpdateRadialSpreadSpeed(float radialSpreadSpeed)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.RadialSpreadSpeedId, radialSpreadSpeed);
			}
		}

		private void UpdateRotationSpeed(float rotationSpeed)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.RotationSpeedId, rotationSpeed);
			}
		}

		private void UpdatePolarCenterMaskSize(float maskSize)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.PolarCenterMaskSizeId, maskSize);
			}
		}

		private void UpdatePolarCenterMaskFade(float maskFade)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.PolarCenterMaskFadeId, maskFade);
			}
		}

		private void UpdateTime(float time)
		{
			if (_material != null)
			{
				_material.SetFloat(WaterSurfacePropertyId.WaterSurfaceTimeId, time);
			}
		}

		public void UpdateSmoothnessParameters(float smoothness)
		{
			UpdateSmoothness(smoothness);
		}

		public void UpdateDistortionParameters(float distortionPower, float distortionDistance, global::UnityEngine.Vector2 moveSpeed)
		{
			UpdateDistortionPower(distortionPower);
			UpdateDistortionDistance(distortionDistance);
			UpdateWaveMoveSpeed(moveSpeed);
		}

		public void UpdateWaveParameters(global::UnityEngine.Vector2 noiseSize, global::UnityEngine.Vector2 normalNoiseSize, float normalPower, float brightness, global::UnityEngine.Vector3 lightDir)
		{
			UpdateWaveNoiseSize(noiseSize);
			UpdateWaveNomalSize(normalNoiseSize);
			UpdateNormalPower(normalPower);
			UpdateBrightness(brightness);
			UpdateLightDir(lightDir);
		}

		public void UpdateSecondaryNormalParameters(bool useSecondaryNormal)
		{
			ChangeUseSecondaryNormal(useSecondaryNormal);
		}

		public void UpdatePolarWaveParameters(bool usePolarUV, global::UnityEngine.Vector2 centerPos, float radialScale, float radialSpreadSpeed, float rotationSpeed, float maskSize, float maskFade)
		{
			ChangeUsePolarUV(usePolarUV);
			UpdatePolarCenterPos(centerPos);
			UpdateRadialScale(radialScale);
			UpdateRadialSpreadSpeed(radialSpreadSpeed);
			UpdateRotationSpeed(rotationSpeed);
			UpdatePolarCenterMaskSize(maskSize);
			UpdatePolarCenterMaskFade(maskFade);
		}

		public void UpdateTimerParameter(double time)
		{
			UpdateTime((float)time);
		}
	}
}
