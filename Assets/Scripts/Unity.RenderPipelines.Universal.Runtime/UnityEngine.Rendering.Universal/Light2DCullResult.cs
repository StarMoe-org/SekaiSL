using System;
using System.Collections.Generic;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	internal class Light2DCullResult : ILight2DCullResult
	{
		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> m_VisibleLights = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D>();

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> m_VisibleShadows = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D>();

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> visibleLights => m_VisibleLights;

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> visibleShadows => m_VisibleShadows;

		public bool IsSceneLit()
		{
			return Light2DManager.lights.Count > 0;
		}

		public LightStats GetLightStatsByLayer(int layer)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D>.Enumerator enumerator = m_VisibleLights.GetEnumerator();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					Light2D current = enumerator.Current;
					if (current.IsLitLayer(layer))
					{
						Light2D.NormalMapQuality normalMapQuality = current.normalMapQuality;
						float volumeOpacity = current.volumeOpacity;
						Light2D.LightType lightType = current.lightType;
						int blendStyleIndex = current.blendStyleIndex;
						int num6 = num + 1;
						int num7 = ((normalMapQuality != Light2D.NormalMapQuality.Disabled) ? (num2 + 1) : num2);
						int num8 = num3 + (((volumeOpacity > 0f) ? 1 : 0) & 1);
						int num9 = (1 << blendStyleIndex) | num4;
						num5 = ((lightType != Light2D.LightType.Global) ? (1 << blendStyleIndex) : 0) | num5;
						num4 = num9;
						num3 = num8;
						num2 = num7;
						num = num6;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return new LightStats
			{
				totalLights = num,
				totalNormalMapUsage = num2,
				totalVolumetricUsage = num3,
				blendStylesUsed = (uint)num4,
				blendStylesWithLights = (uint)num5
			};
		}

		public void SetupCulling(ref global::UnityEngine.Rendering.ScriptableCullingParameters cullingParameters, global::UnityEngine.Camera camera)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> list = m_VisibleLights;
			int count = list.Count;
			list.Clear();
			foreach (Light2D light in Light2DManager.lights)
			{
				if ((((uint)camera.cullingMask >> light.gameObject.layer) & 1) == 0)
				{
					continue;
				}
				if (light.lightType == Light2D.LightType.Global)
				{
					m_VisibleLights.Add(light);
					continue;
				}
				global::UnityEngine.Vector3 position = light.boundingSphere.position;
				int num = 0;
				while (true)
				{
					if (num < cullingParameters.cullingPlaneCount)
					{
						global::UnityEngine.Plane cullingPlane = cullingParameters.GetCullingPlane(num);
						global::Unity.Mathematics.float3 float5 = position;
						global::Unity.Mathematics.float3 float6 = cullingPlane.normal;
						float radius = light.boundingSphere.radius;
						if (cullingPlane.distance + (float5.z * float6.z + (float5.x * float6.x + float5.y * float6.y)) < -radius)
						{
							break;
						}
						num++;
						continue;
					}
					m_VisibleLights.Add(light);
					break;
				}
			}
			m_VisibleLights.Sort((Light2D l1, Light2D l2) => l1.lightOrder - l2.lightOrder);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> list2 = m_VisibleShadows;
			int count2 = list2.Count;
			list2.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D> shadowCasterGroups = ShadowCasterGroup2DManager.shadowCasterGroups;
			if (shadowCasterGroups == null)
			{
				return;
			}
			foreach (ShadowCasterGroup2D item in shadowCasterGroups)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D> shadowCasters = item.GetShadowCasters();
				if (shadowCasters == null)
				{
					continue;
				}
				foreach (ShadowCaster2D item2 in shadowCasters)
				{
					foreach (Light2D visibleLight in m_VisibleLights)
					{
						if (!item2.IsLit(visibleLight) || m_VisibleShadows.Contains(item))
						{
							continue;
						}
						m_VisibleShadows.Add(item);
						break;
					}
					if (!m_VisibleShadows.Contains(item))
					{
						continue;
					}
					break;
				}
			}
		}
	}
}
