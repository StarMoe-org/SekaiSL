using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	internal static class LayerUtility
	{
		private static LayerBatch[] s_LayerBatches;

		public static uint maxTextureCount { get; private set; }

		public static void InitializeBudget(uint maxTextureCount)
		{
			LayerUtility.maxTextureCount = ((maxTextureCount <= 4) ? 4u : maxTextureCount);
		}

		private static bool CanBatchLightsInLayer(int layerIndex1, int layerIndex2, global::UnityEngine.SortingLayer[] sortingLayers, ILight2DCullResult lightCullResult)
		{
			if ((uint)layerIndex1 >= (uint)sortingLayers.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int id = sortingLayers[layerIndex1].id;
			if ((uint)layerIndex2 >= (uint)sortingLayers.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int id2 = sortingLayers[layerIndex2].id;
			foreach (Light2D visibleLight in lightCullResult.visibleLights)
			{
				if (visibleLight.IsLitLayer(id) == visibleLight.IsLitLayer(id2))
				{
					continue;
				}
				return false;
			}
			bool flag;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCasterGroup2D>.Enumerator enumerator2 = lightCullResult.visibleShadows.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator2.MoveNext())
					{
						return true;
					}
					using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ShadowCaster2D>.Enumerator enumerator3 = enumerator2.Current.GetShadowCasters().GetEnumerator())
					{
						while (true)
						{
							flag = enumerator3.MoveNext();
							if (!flag)
							{
								break;
							}
							ShadowCaster2D current2 = enumerator3.Current;
							if (current2.IsShadowedLayer(id) == current2.IsShadowedLayer(id2))
							{
								continue;
							}
							goto end_IL_015f;
						}
					}
					continue;
					end_IL_015f:
					break;
				}
			}
			if (flag)
			{
				return false;
			}
			return true;
		}

		private static int FindUpperBoundInBatch(int startLayerIndex, global::UnityEngine.SortingLayer[] sortingLayers, ILight2DCullResult lightCullResult)
		{
			int num = startLayerIndex;
			int num2;
			while (true)
			{
				num2 = sortingLayers.Length;
				if (num + 1 >= num2)
				{
					break;
				}
				if (CanBatchLightsInLayer(startLayerIndex, num + 1, sortingLayers, lightCullResult))
				{
					num++;
					continue;
				}
				num2 = num + 1;
				break;
			}
			return num2 + -1;
		}

		private static void InitializeBatchInfos(global::UnityEngine.SortingLayer[] cachedSortingLayers)
		{
			if (cachedSortingLayers == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (s_LayerBatches != null)
			{
				return;
			}
			s_LayerBatches = new LayerBatch[cachedSortingLayers.Length];
			LayerBatch[] array = s_LayerBatches;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				int num3 = array.Length;
				if (num >= num3)
				{
					return;
				}
				if ((uint)num >= (uint)num3)
				{
					break;
				}
				array[(nint)num].InitRTIds(num2);
				array = s_LayerBatches;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public static LayerBatch[] CalculateBatches(ILight2DCullResult lightCullResult, out int batchCount)
		{
			global::UnityEngine.SortingLayer[] cachedSortingLayer = Light2DManager.GetCachedSortingLayer();
			InitializeBatchInfos(cachedSortingLayer);
			batchCount = 0;
			int num = cachedSortingLayer.Length;
			if (num >= 1)
			{
				global::UnityEngine.Rendering.SortingLayerRange layerRange = default;
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					if ((uint)num3 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int id = cachedSortingLayer[(nint)num2].id;
					LightStats lightStatsByLayer = lightCullResult.GetLightStatsByLayer(id);
					int num4 = batchCount;
					LayerBatch[] array = s_LayerBatches;
					batchCount = num4 + 1;
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						num6 = cachedSortingLayer.Length;
						if (num5 + 1 < num6)
						{
							if (CanBatchLightsInLayer(num3, num5 + 1, cachedSortingLayer, lightCullResult))
							{
								num5++;
								continue;
							}
							num6 = cachedSortingLayer.Length;
							num7 = num5 + 1;
							break;
						}
						num7 = num6;
						break;
					}
					if ((uint)num3 >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int value = cachedSortingLayer[(nint)num2].value;
					if ((uint)num4 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num8 = cachedSortingLayer.Length;
					int value2 = cachedSortingLayer[num7 + -1].value;
					layerRange = new global::UnityEngine.Rendering.SortingLayerRange(upperBound: (short)(ushort)(((num7 != cachedSortingLayer.Length) ? value2 : 32767) & 0xFFFF), lowerBound: (short)(ushort)(((num3 != 0) ? value : (-32768)) & 0xFFFF));
					array[num4].startLayerID = id;
					array[num4].endLayerValue = (short)(ushort)(value2 & 0xFFFF);
					array[num4].layerRange = layerRange;
					array[num4].lightStats = lightStatsByLayer;
					num = cachedSortingLayer.Length;
					if (num7 >= num)
					{
						break;
					}
					num3 = num7;
					num2 = (uint)num7;
				}
				return s_LayerBatches;
			}
			return s_LayerBatches;
		}
	}
}
