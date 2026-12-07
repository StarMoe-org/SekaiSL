using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal static class Light2DManager
	{
		private static global::UnityEngine.SortingLayer[] s_SortingLayers;

		public static global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D> lights { get; } = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D>();

		public static void RegisterLight(Light2D light)
		{
			lights.Add(light);
			ErrorIfDuplicateGlobalLight(light);
		}

		public static void DeregisterLight(Light2D light)
		{
			lights.Remove(light);
		}

		public static void ErrorIfDuplicateGlobalLight(Light2D light)
		{
			if (light.lightType != Light2D.LightType.Global)
			{
				return;
			}
			int[] affectedSortingLayers = light.affectedSortingLayers;
			if (affectedSortingLayers.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int num2 = affectedSortingLayers[(nint)num];
				if (ContainsDuplicateGlobalLight(num2, light.blendStyleIndex))
				{
					global::UnityEngine.Debug.LogError("More than one global light on layer " + global::UnityEngine.SortingLayer.IDToName(num2) + " for light blend style index " + light.blendStyleIndex);
				}
				if (num + 1L >= affectedSortingLayers.Length)
				{
					break;
				}
				num++;
			}
		}

		public static bool GetGlobalColor(int sortingLayerIndex, int blendStyleIndex, out global::UnityEngine.Color color)
		{
			color = new global::UnityEngine.Color
			{
				a = 1f
			};
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D>.Enumerator enumerator = lights.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 6;
						break;
					}
					Light2D current = enumerator.Current;
					if (current.lightType != Light2D.LightType.Global || current.blendStyleIndex != blendStyleIndex || !current.IsLitLayer(sortingLayerIndex))
					{
						continue;
					}
					global::UnityEngine.Color color2 = current.color;
					float intensity = current.intensity;
					color = new global::UnityEngine.Color
					{
						r = color2.r * intensity,
						g = color2.g * intensity,
						b = color2.b * intensity,
						a = color2.a * intensity
					};
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		private static bool ContainsDuplicateGlobalLight(int sortingLayerIndex, int blendStyleIndex)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.Light2D>.Enumerator enumerator = lights.GetEnumerator();
			bool flag = true;
			bool flag2;
			int num;
			try
			{
				while (true)
				{
					flag2 = enumerator.MoveNext();
					if (!flag2)
					{
						num = 6;
						break;
					}
					Light2D current = enumerator.Current;
					if (current.lightType == Light2D.LightType.Global && current.blendStyleIndex == blendStyleIndex && current.IsLitLayer(sortingLayerIndex))
					{
						if (!flag)
						{
							num = 5;
							break;
						}
						flag = false;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			return flag2 && num == 5;
		}

		public static global::UnityEngine.SortingLayer[] GetCachedSortingLayer()
		{
			if (s_SortingLayers == null)
			{
				s_SortingLayers = global::UnityEngine.SortingLayer.layers;
			}
			return s_SortingLayers;
		}
	}
}
