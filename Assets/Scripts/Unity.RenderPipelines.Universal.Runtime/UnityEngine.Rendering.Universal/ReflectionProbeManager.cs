using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Mathematics;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal struct ReflectionProbeManager : global::System.IDisposable
	{
		private struct CachedProbe
		{
			public uint updateCount;

			public global::UnityEngine.Hash128 imageContentsHash;

			public int size;

			public int mipCount;

			public unsafe fixed int dataIndices[7];

			public unsafe fixed int levels[7];

			public global::UnityEngine.Texture texture;

			public int lastUsed;

			public global::UnityEngine.Vector4 hdrData;
		}

		private static class ShaderProperties
		{
			public static readonly int BoxMin = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_BoxMin");

			public static readonly int BoxMax = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_BoxMax");

			public static readonly int ProbePosition = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_ProbePosition");

			public static readonly int MipScaleOffset = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_MipScaleOffset");

			public static readonly int Count = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_Count");

			public static readonly int Atlas = global::UnityEngine.Shader.PropertyToID("urp_ReflProbes_Atlas");
		}

		private global::Unity.Mathematics.int2 m_Resolution;

		private global::UnityEngine.RenderTexture m_AtlasTexture0;

		private global::UnityEngine.RenderTexture m_AtlasTexture1;

		private BuddyAllocator m_AtlasAllocator;

		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.Universal.ReflectionProbeManager.CachedProbe> m_Cache;

		private global::System.Collections.Generic.Dictionary<int, int> m_WarningCache;

		private global::System.Collections.Generic.List<int> m_NeedsUpdate;

		private global::System.Collections.Generic.List<int> m_NeedsRemove;

		private global::UnityEngine.Vector4[] m_BoxMax;

		private global::UnityEngine.Vector4[] m_BoxMin;

		private global::UnityEngine.Vector4[] m_ProbePosition;

		private global::UnityEngine.Vector4[] m_MipScaleOffset;

		private const int k_MaxMipCount = 7;

		public global::UnityEngine.RenderTexture atlasRT => m_AtlasTexture0;

		public static ReflectionProbeManager Create()
		{
			ReflectionProbeManager result = default;
			result.Init();
			return result;
		}

		private void Init()
		{
			int maxVisibleReflectionProbes = UniversalRenderPipeline.maxVisibleReflectionProbes;
			m_Resolution = new global::Unity.Mathematics.int2
			{
				x = 1,
				y = 1
			};
			bool flag = global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32, global::UnityEngine.Experimental.Rendering.FormatUsage.Render);
			global::Unity.Mathematics.int2 resolution = m_Resolution;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = new global::UnityEngine.RenderTextureDescriptor
			{
				width = resolution.x,
				height = resolution.y,
				volumeDepth = 1,
				dimension = global::UnityEngine.Rendering.TextureDimension.Tex2D
			};
			renderTextureDescriptor.graphicsFormat = ((!flag) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16G16B16A16_SFloat : global::UnityEngine.Experimental.Rendering.GraphicsFormat.B10G11R11_UFloatPack32);
			renderTextureDescriptor.useMipMap = false;
			global::UnityEngine.RenderTextureDescriptor desc = renderTextureDescriptor;
			desc.msaaSamples = 1;
			m_AtlasTexture0 = new global::UnityEngine.RenderTexture(desc);
			m_AtlasTexture0.name = "URP Reflection Probe Atlas";
			m_AtlasTexture0.filterMode = global::UnityEngine.FilterMode.Bilinear;
			m_AtlasTexture0.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			bool flag2 = m_AtlasTexture0.Create();
			m_AtlasTexture1 = new global::UnityEngine.RenderTexture(m_AtlasTexture0.descriptor);
			m_AtlasTexture1.name = "URP Reflection Probe Atlas";
			m_AtlasTexture1.filterMode = global::UnityEngine.FilterMode.Bilinear;
			m_AtlasTexture1.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			int maxTextureSize = global::UnityEngine.SystemInfo.maxTextureSize;
			uint levelCount = ((maxTextureSize == 0) ? 4294967293u : ((uint)((int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits((uint)maxTextureSize) >> 52 << 52) >> 52) & 0xFFFFFFFFL) + -1025)));
			BuddyAllocator buddyAllocator = default;
			m_AtlasAllocator = new BuddyAllocator((int)levelCount, 2);
			m_Cache = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.Universal.ReflectionProbeManager.CachedProbe>(maxVisibleReflectionProbes);
			m_WarningCache = new global::System.Collections.Generic.Dictionary<int, int>(maxVisibleReflectionProbes);
			m_NeedsUpdate = new global::System.Collections.Generic.List<int>(maxVisibleReflectionProbes);
			m_NeedsRemove = new global::System.Collections.Generic.List<int>(maxVisibleReflectionProbes);
			m_BoxMax = new global::UnityEngine.Vector4[maxVisibleReflectionProbes];
			m_BoxMin = new global::UnityEngine.Vector4[maxVisibleReflectionProbes];
			m_ProbePosition = new global::UnityEngine.Vector4[maxVisibleReflectionProbes];
			m_MipScaleOffset = new global::UnityEngine.Vector4[((maxVisibleReflectionProbes & 0x1FFFFFFF) << 3) - maxVisibleReflectionProbes];
		}

		public unsafe void UpdateGpuData(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
			int item = default;
			CachedProbe cachedProbe = default;
			CachedProbe value = default;
			CachedProbe value2 = default;
			CachedProbe cachedProbe2 = default;
			global::Unity.Collections.NativeArray<global::UnityEngine.Rendering.VisibleReflectionProbe> visibleReflectionProbes = renderingData.cullResults.visibleReflectionProbes;
			int maxVisibleReflectionProbes = UniversalRenderPipeline.maxVisibleReflectionProbes;
			int renderedFrameCount = global::UnityEngine.Time.renderedFrameCount;
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::UnityEngine.Rendering.Universal.ReflectionProbeManager.CachedProbe> item2 in m_Cache)
			{
				(item, cachedProbe) = item2;
				int lastUsed = cachedProbe.lastUsed;
				if ((uint)((lastUsed - renderedFrameCount < 0) ? (-(lastUsed - renderedFrameCount)) : (lastUsed - renderedFrameCount)) <= 1u && (bool)cachedProbe.texture)
				{
					global::UnityEngine.Texture texture = cachedProbe.texture;
					if (cachedProbe.size == texture.width)
					{
						continue;
					}
				}
				m_NeedsRemove.Add(item);
				long num2 = -28L;
				while (true)
				{
					int num3 = *(int*)((byte*)cachedProbe.dataIndices + (num2 + 28L));
					if (num3 != -1)
					{
						int level = *(int*)((byte*)cachedProbe.levels + (num2 + 28L));
						BuddyAllocation buddyAllocation = default;
						buddyAllocation = new BuddyAllocation(level, num3);
						m_AtlasAllocator.Free(buddyAllocation);
					}
					if (num2 + 4L == 0L)
					{
						break;
					}
					num2 += 4L;
				}
			}
			foreach (int item3 in m_NeedsRemove)
			{
				bool flag = m_Cache.Remove(item3);
			}
			m_NeedsRemove.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, int> item4 in m_WarningCache)
			{
				item4.Deconstruct(out var key, out var value3);
				if ((uint)((value3 - renderedFrameCount < 0) ? (-(value3 - renderedFrameCount)) : (value3 - renderedFrameCount)) >= 2u)
				{
					m_NeedsRemove.Add(key);
				}
			}
			foreach (int item5 in m_NeedsRemove)
			{
				bool flag2 = m_WarningCache.Remove(item5);
			}
			m_NeedsRemove.Clear();
			uint num5;
			uint num6;
			bool flag3;
			if (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) >= 1)
			{
				long num4 = 0L;
				num5 = 0u;
				num6 = 0u;
				flag3 = false;
				while (true)
				{
					global::UnityEngine.Rendering.VisibleReflectionProbe visibleReflectionProbe = *(global::UnityEngine.Rendering.VisibleReflectionProbe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(visibleReflectionProbes) + num4 * (uint)sizeof(global::UnityEngine.Rendering.VisibleReflectionProbe));
					global::UnityEngine.Texture texture2 = visibleReflectionProbe.texture;
					int instanceID = visibleReflectionProbe.reflectionProbe.GetInstanceID();
					bool flag4 = m_Cache.TryGetValue(instanceID, out value);
					if (texture2)
					{
						if (flag4)
						{
							if (value.updateCount == texture2.updateCount)
							{
								goto IL_1e06;
							}
						}
						else
						{
							int width = texture2.width;
							uint num7 = (uint)(((width & 0x3FFFFFFF) << 2) + -1);
							value.size = width;
							int levelCount = m_AtlasAllocator.levelCount;
							value.mipCount = (int)(((int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num7) >> 52 << 52) >> 52) & 0xFFFFFFFFL) >= 1028) ? 1028 : (((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num7) >> 52 << 52) >> 52) & 0xFFFFFFFFL)) + -1021;
							value.texture = texture2;
							long num10;
							if (value.mipCount >= 1)
							{
								int num8 = 0;
								long num9 = 0L;
								num10 = 0L;
								int mipCount;
								while (true)
								{
									uint num11 = (uint)(((width & 0x3FFFFFFF) << 2) + -1);
									int levelCount2 = m_AtlasAllocator.levelCount;
									if (m_AtlasAllocator.TryAllocate((levelCount - (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num11) >> 52 << 52) >> 52) & 0xFFFFFFFFL) + 1023 + num8 >= levelCount2 + -1) ? (levelCount2 + -1) : (levelCount - (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num11) >> 52 << 52) >> 52) & 0xFFFFFFFFL) + 1023 + num8), out var allocation))
									{
										*(int*)((byte*)value.levels + num9) = allocation.level;
										*(int*)((byte*)value.dataIndices + num9) = allocation.index;
										global::Unity.Mathematics.float4 scaleOffset = GetScaleOffset((levelCount - (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num11) >> 52 << 52) >> 52) & 0xFFFFFFFFL) + 1023 + num8 >= levelCount2 + -1) ? (levelCount2 + -1) : (levelCount - (int)(((long)((ulong)global::System.BitConverter.DoubleToInt64Bits(num11) >> 52 << 52) >> 52) & 0xFFFFFFFFL) + 1023 + num8), allocation.index, includePadding: true);
										int x = m_Resolution.x;
										int y = m_Resolution.y;
										mipCount = value.mipCount;
										if (num10 + 1L < mipCount)
										{
											int num12 = num8 + 1;
											long num13 = num9 + 4L;
											long num14 = num10 + 1L;
											uint num15 = num5;
											long num16;
											if (scaleOffset.x * (float)x == float.PositiveInfinity)
											{
												num16 = 2147483648L;
											}
											else
											{
												float num17 = scaleOffset.x * (float)x;
												num16 = (uint)((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
											}
											uint num18 = (uint)(num16 & 0xFFFFFFFFL);
											long num19;
											if (scaleOffset.z * (float)x == float.PositiveInfinity)
											{
												num19 = 2147483648L;
											}
											else
											{
												float num20 = scaleOffset.z * (float)x;
												num19 = (uint)((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
											}
											long num21;
											if ((int)num15 > (int)num18 + (int)(num19 & 0xFFFFFFFFL))
											{
												num21 = num5;
											}
											else
											{
												long num22;
												if (scaleOffset.x * (float)x == float.PositiveInfinity)
												{
													num22 = 2147483648L;
												}
												else
												{
													float num23 = scaleOffset.x * (float)x;
													num22 = (uint)((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0);
												}
												long num24 = num22;
												long num25;
												if (scaleOffset.z * (float)x == float.PositiveInfinity)
												{
													num25 = 2147483648L;
												}
												else
												{
													float num26 = scaleOffset.z * (float)x;
													num25 = (uint)((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
												}
												num21 = num24 + num25;
											}
											uint num27 = (uint)(num21 & 0xFFFFFFFFL);
											uint num28 = num6;
											long num29;
											if (scaleOffset.w * (float)y == float.PositiveInfinity)
											{
												num29 = long.MinValue;
											}
											else
											{
												float num30 = scaleOffset.w * (float)y;
												num29 = (long)((ulong)(uint)((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0) << 32);
											}
											long num31 = num29;
											long num32;
											if (scaleOffset.z * (float)x == float.PositiveInfinity)
											{
												num32 = 2147483648L;
											}
											else
											{
												float num33 = scaleOffset.z * (float)x;
												num32 = (uint)((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
											}
											long num34 = num31 | num32;
											long num35;
											if (scaleOffset.y * (float)y == float.PositiveInfinity)
											{
												num35 = long.MinValue;
											}
											else
											{
												float num36 = scaleOffset.y * (float)y;
												num35 = (long)((ulong)(uint)((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0) << 32);
											}
											long num37;
											if ((int)num28 > (int)((ulong)(num34 + num35) >> 32))
											{
												num37 = num6;
											}
											else
											{
												long num38;
												if (scaleOffset.w * (float)y == float.PositiveInfinity)
												{
													num38 = long.MinValue;
												}
												else
												{
													float num39 = scaleOffset.w * (float)y;
													num38 = (long)((ulong)(uint)((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0) << 32);
												}
												long num40 = num38;
												long num41;
												if (scaleOffset.z * (float)x == float.PositiveInfinity)
												{
													num41 = 2147483648L;
												}
												else
												{
													float num42 = scaleOffset.z * (float)x;
													num41 = (uint)((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
												}
												long num43 = num40 | num41;
												long num44;
												if (scaleOffset.y * (float)y == float.PositiveInfinity)
												{
													num44 = long.MinValue;
												}
												else
												{
													float num45 = scaleOffset.y * (float)y;
													num44 = (long)((ulong)(uint)((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0) << 32);
												}
												num37 = (long)((ulong)(num43 + num44) >> 32);
											}
											num6 = (uint)(num37 & 0xFFFFFFFFL);
											num5 = num27;
											num10 = num14;
											num9 = num13;
											num8 = num12;
											continue;
										}
										int num46 = num8 + 1;
										long num47 = num10 + 1L;
										uint num48 = num5;
										long num49;
										if (scaleOffset.x * (float)x == float.PositiveInfinity)
										{
											num49 = 2147483648L;
										}
										else
										{
											float num50 = scaleOffset.x * (float)x;
											num49 = (uint)((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
										}
										uint num51 = (uint)(num49 & 0xFFFFFFFFL);
										long num52;
										if (scaleOffset.z * (float)x == float.PositiveInfinity)
										{
											num52 = 2147483648L;
										}
										else
										{
											float num53 = scaleOffset.z * (float)x;
											num52 = (uint)((num53 == num53) ? ((!(num53 < 2.1474836E+09f)) ? int.MaxValue : ((num53 > -2.1474836E+09f) ? ((int)num53) : int.MinValue)) : 0);
										}
										long num54;
										if ((int)num48 > (int)num51 + (int)(num52 & 0xFFFFFFFFL))
										{
											num54 = num5;
										}
										else
										{
											long num55;
											if (scaleOffset.x * (float)x == float.PositiveInfinity)
											{
												num55 = 2147483648L;
											}
											else
											{
												float num56 = scaleOffset.x * (float)x;
												num55 = (uint)((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0);
											}
											long num57 = num55;
											long num58;
											if (scaleOffset.z * (float)x == float.PositiveInfinity)
											{
												num58 = 2147483648L;
											}
											else
											{
												float num59 = scaleOffset.z * (float)x;
												num58 = (uint)((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0);
											}
											num54 = num57 + num58;
										}
										uint num60 = (uint)(num54 & 0xFFFFFFFFL);
										uint num61 = num6;
										long num62;
										if (scaleOffset.w * (float)y == float.PositiveInfinity)
										{
											num62 = long.MinValue;
										}
										else
										{
											float num63 = scaleOffset.w * (float)y;
											num62 = (long)((ulong)(uint)((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0) << 32);
										}
										long num64 = num62;
										long num65;
										if (scaleOffset.z * (float)x == float.PositiveInfinity)
										{
											num65 = 2147483648L;
										}
										else
										{
											float num66 = scaleOffset.z * (float)x;
											num65 = (uint)((num66 == num66) ? ((!(num66 < 2.1474836E+09f)) ? int.MaxValue : ((num66 > -2.1474836E+09f) ? ((int)num66) : int.MinValue)) : 0);
										}
										long num67 = num64 | num65;
										long num68;
										if (scaleOffset.y * (float)y == float.PositiveInfinity)
										{
											num68 = long.MinValue;
										}
										else
										{
											float num69 = scaleOffset.y * (float)y;
											num68 = (long)((ulong)(uint)((num69 == num69) ? ((!(num69 < 2.1474836E+09f)) ? int.MaxValue : ((num69 > -2.1474836E+09f) ? ((int)num69) : int.MinValue)) : 0) << 32);
										}
										long num70;
										if ((int)num61 > (int)((ulong)(num67 + num68) >> 32))
										{
											num70 = num6;
										}
										else
										{
											long num71;
											if (scaleOffset.w * (float)y == float.PositiveInfinity)
											{
												num71 = long.MinValue;
											}
											else
											{
												float num72 = scaleOffset.w * (float)y;
												num71 = (long)((ulong)(uint)((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0) << 32);
											}
											long num73 = num71;
											long num74;
											if (scaleOffset.z * (float)x == float.PositiveInfinity)
											{
												num74 = 2147483648L;
											}
											else
											{
												float num75 = scaleOffset.z * (float)x;
												num74 = (uint)((num75 == num75) ? ((!(num75 < 2.1474836E+09f)) ? int.MaxValue : ((num75 > -2.1474836E+09f) ? ((int)num75) : int.MinValue)) : 0);
											}
											long num76 = num73 | num74;
											long num77;
											if (scaleOffset.y * (float)y == float.PositiveInfinity)
											{
												num77 = long.MinValue;
											}
											else
											{
												float num78 = scaleOffset.y * (float)y;
												num77 = (long)((ulong)(uint)((num78 == num78) ? ((!(num78 < 2.1474836E+09f)) ? int.MaxValue : ((num78 > -2.1474836E+09f) ? ((int)num78) : int.MinValue)) : 0) << 32);
											}
											num70 = (long)((ulong)(num76 + num77) >> 32);
										}
										num6 = (uint)(num70 & 0xFFFFFFFFL);
										num5 = num60;
										num10 = num47;
										num8 = num46;
										break;
									}
									mipCount = value.mipCount;
									break;
								}
								if (mipCount > num8)
								{
									bool flag5 = m_WarningCache.ContainsKey(instanceID);
									m_WarningCache[instanceID] = renderedFrameCount;
									if (num8 >= 1)
									{
										long num79 = 0L;
										while (true)
										{
											int level2 = *(int*)((byte*)value.levels + num79);
											int index = *(int*)((byte*)value.dataIndices + num79);
											BuddyAllocation buddyAllocation2 = default;
											buddyAllocation2 = new BuddyAllocation(level2, index);
											m_AtlasAllocator.Free(buddyAllocation2);
											if (num10 == 1L)
											{
												break;
											}
											num79 += 4L;
											num10 += -1L;
										}
									}
									long num80 = 0L;
									long num81 = -32L;
									long num82 = 1L;
									while (true)
									{
										if (7uL > (ulong)num80)
										{
											*(int*)((byte*)value.dataIndices + (num81 + 32L)) = -1;
										}
										if (7uL > (ulong)num82)
										{
											*(int*)((byte*)value.dataIndices + (num81 + 36L)) = -1;
										}
										if (num81 + 8L == 0L)
										{
											break;
										}
										num80 += 2L;
										num81 += 8L;
										num82 += 2L;
									}
									flag3 = flag3 || !flag5;
									goto IL_1e8f;
								}
								if (num8 > 6)
								{
									goto IL_1dcf;
								}
							}
							else
							{
								num10 = 0L;
							}
							long num83 = 0L;
							long num84 = (num10 & 0x3FFFFFFFFFFFFFFFL) * 4L;
							while (true)
							{
								if ((ulong)(6L - num10) >= (ulong)num83)
								{
									*(int*)((byte*)value.dataIndices + num84) = -1;
								}
								if ((ulong)(6L - num10) >= (1L | ((ulong)num83 >> 1 << 1)))
								{
									*(int*)((byte*)value.dataIndices + (num84 + 4L)) = -1;
								}
								if ((ulong)(8L - num10) >> 1 << 1 == (ulong)(num83 + 2L))
								{
									break;
								}
								num83 += 2L;
								num84 += 8L;
							}
						}
						goto IL_1dcf;
						IL_1e06:
						value.lastUsed = ((visibleReflectionProbe.reflectionProbe.refreshMode == global::UnityEngine.Rendering.ReflectionProbeRefreshMode.EveryFrame) ? (-1) : renderedFrameCount);
						value.hdrData = visibleReflectionProbe.hdrData;
						m_Cache[instanceID] = value;
						goto IL_1e8f;
						IL_1dcf:
						value.updateCount = texture2.updateCount;
						m_NeedsUpdate.Add(instanceID);
						goto IL_1e06;
					}
					IL_1e8f:
					if (num4 + 1L == ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? ((uint)maxVisibleReflectionProbes) : ((uint)visibleReflectionProbes.Length)))
					{
						break;
					}
					num4++;
				}
			}
			else
			{
				num5 = 0u;
				num6 = 0u;
				flag3 = false;
			}
			global::Unity.Mathematics.int2 resolution = m_Resolution;
			if (((uint)((((int)num5 > resolution.x) ? 1 : 0) & 1) | ((ulong)(uint)((((int)num6 > resolution.y) ? 1 : 0) & 1) << 8)) != 0L)
			{
				int num85 = (int)((uint)((int)num6 + -1) >> 1 << 1) >> 1;
				int num86 = (int)(((((uint)((int)num6 + -1) >> 2) | ((uint)num85 >> 2)) & 0x3FFFFFFF) << 2) >> 2;
				int num87 = (int)(((((((uint)((int)num6 + -1) >> 4) | ((uint)num85 >> 4)) & 0xFFFFFFF) | ((uint)num86 >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num88 = (((int)num6 + -1) | num85 | num86 | num87 | ((int)(((((((((uint)((int)num6 + -1) >> 8) | ((uint)num85 >> 8)) & 0xFFFFFF) | ((uint)num86 >> 8)) & 0xFFFFFF) | ((uint)num87 >> 8)) & 0xFFFFFF) << 8) >> 8) | (short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)((int)num6 + -1) >> 16) | (ushort)((uint)num85 >> 16)) | (ushort)((uint)num86 >> 16)) | (ushort)((uint)num87 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)((int)num6 + -1) >> 24) | (byte)((uint)num85 >> 24)) | (byte)((uint)num86 >> 24)) | (byte)((uint)num87 >> 24)))) + 1;
				int num89 = (int)((uint)((int)num5 + -1) >> 1 << 1) >> 1;
				int num90 = (int)(((((uint)((int)num5 + -1) >> 2) | ((uint)num89 >> 2)) & 0x3FFFFFFF) << 2) >> 2;
				int num91 = (int)(((((((uint)((int)num5 + -1) >> 4) | ((uint)num89 >> 4)) & 0xFFFFFFF) | ((uint)num90 >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num92 = (((int)num5 + -1) | num89 | num90 | num91 | ((int)(((((((((uint)((int)num5 + -1) >> 8) | ((uint)num89 >> 8)) & 0xFFFFFF) | ((uint)num90 >> 8)) & 0xFFFFFF) | ((uint)num91 >> 8)) & 0xFFFFFF) << 8) >> 8) | (short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)((int)num5 + -1) >> 16) | (ushort)((uint)num89 >> 16)) | (ushort)((uint)num90 >> 16)) | (ushort)((uint)num91 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)((int)num5 + -1) >> 24) | (byte)((uint)num89 >> 24)) | (byte)((uint)num90 >> 24)) | (byte)((uint)num91 >> 24)))) + 1;
				global::UnityEngine.RenderTextureDescriptor descriptor = m_AtlasTexture0.descriptor;
				m_AtlasTexture1.width = ((resolution.x <= num92) ? num92 : resolution.x);
				m_AtlasTexture1.height = ((resolution.y <= num88) ? num88 : resolution.y);
				bool flag6 = m_AtlasTexture1.Create();
				if (m_AtlasTexture0.width != 1)
				{
					global::UnityEngine.Rendering.CopyTextureSupport copyTextureSupport = global::UnityEngine.SystemInfo.copyTextureSupport;
					global::UnityEngine.RenderTexture atlasTexture = m_AtlasTexture0;
					if (copyTextureSupport != global::UnityEngine.Rendering.CopyTextureSupport.None)
					{
						global::UnityEngine.Graphics.CopyTexture(atlasTexture, 0, 0, 0, 0, m_Resolution.x, m_Resolution.y, m_AtlasTexture1, 0, 0, 0, 0);
					}
					else
					{
						int x2 = m_Resolution.x;
						int y2 = m_Resolution.y;
						global::UnityEngine.Graphics.Blit(atlasTexture, m_AtlasTexture1, new global::Unity.Mathematics.float2
						{
							x = (float)x2 / (float)((resolution.x <= num92) ? num92 : resolution.x),
							y = (float)y2 / (float)((resolution.y <= num88) ? num88 : resolution.y)
						}, global::UnityEngine.Vector2.zero);
					}
				}
				int num93 = (int)((uint)((int)num6 + -1) >> 1 << 1) >> 1;
				int num94 = (int)(((((uint)((int)num6 + -1) >> 2) | ((uint)num93 >> 2)) & 0x3FFFFFFF) << 2) >> 2;
				int num95 = (int)(((((((uint)((int)num6 + -1) >> 4) | ((uint)num93 >> 4)) & 0xFFFFFFF) | ((uint)num94 >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num96 = (((int)num6 + -1) | num93 | num94 | num95 | ((int)(((((((((uint)((int)num6 + -1) >> 8) | ((uint)num93 >> 8)) & 0xFFFFFF) | ((uint)num94 >> 8)) & 0xFFFFFF) | ((uint)num95 >> 8)) & 0xFFFFFF) << 8) >> 8) | (short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)((int)num6 + -1) >> 16) | (ushort)((uint)num93 >> 16)) | (ushort)((uint)num94 >> 16)) | (ushort)((uint)num95 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)((int)num6 + -1) >> 24) | (byte)((uint)num93 >> 24)) | (byte)((uint)num94 >> 24)) | (byte)((uint)num95 >> 24)))) + 1;
				int num97 = (int)((uint)((int)num5 + -1) >> 1 << 1) >> 1;
				int num98 = (int)(((((uint)((int)num5 + -1) >> 2) | ((uint)num97 >> 2)) & 0x3FFFFFFF) << 2) >> 2;
				int num99 = (int)(((((((uint)((int)num5 + -1) >> 4) | ((uint)num97 >> 4)) & 0xFFFFFFF) | ((uint)num98 >> 4)) & 0xFFFFFFF) << 4) >> 4;
				int num100 = (((int)num5 + -1) | num97 | num98 | num99 | ((int)(((((((((uint)((int)num5 + -1) >> 8) | ((uint)num97 >> 8)) & 0xFFFFFF) | ((uint)num98 >> 8)) & 0xFFFFFF) | ((uint)num99 >> 8)) & 0xFFFFFF) << 8) >> 8) | (short)(ushort)((ushort)((ushort)((ushort)((ushort)((uint)((int)num5 + -1) >> 16) | (ushort)((uint)num97 >> 16)) | (ushort)((uint)num98 >> 16)) | (ushort)((uint)num99 >> 16)) | (ushort)(sbyte)(byte)((byte)((byte)((byte)((uint)((int)num5 + -1) >> 24) | (byte)((uint)num97 >> 24)) | (byte)((uint)num98 >> 24)) | (byte)((uint)num99 >> 24)))) + 1;
				m_AtlasTexture0.Release();
				global::UnityEngine.RenderTexture atlasTexture2 = m_AtlasTexture0;
				m_AtlasTexture0 = m_AtlasTexture1;
				m_AtlasTexture1 = atlasTexture2;
				m_Resolution = new global::Unity.Mathematics.int2
				{
					x = ((resolution.x <= num100) ? num100 : resolution.x),
					y = ((resolution.y <= num96) ? num96 : resolution.y)
				};
			}
			if (((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length) >= 1)
			{
				long num101 = 0L;
				int num102 = 0;
				while (true)
				{
					global::UnityEngine.Rendering.VisibleReflectionProbe visibleReflectionProbe2 = *(global::UnityEngine.Rendering.VisibleReflectionProbe*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(visibleReflectionProbes) + num101 * (uint)sizeof(global::UnityEngine.Rendering.VisibleReflectionProbe));
					int instanceID2 = visibleReflectionProbe2.reflectionProbe.GetInstanceID();
					if (m_Cache.TryGetValue(instanceID2, out value2))
					{
						global::UnityEngine.Vector4[] boxMax = m_BoxMax;
						global::UnityEngine.Bounds bounds = visibleReflectionProbe2.bounds;
						global::UnityEngine.Bounds bounds2 = visibleReflectionProbe2.bounds;
						global::UnityEngine.Bounds bounds3 = visibleReflectionProbe2.bounds;
						float blendDistance = visibleReflectionProbe2.blendDistance;
						boxMax[(nint)num101] = new global::UnityEngine.Vector4
						{
							x = bounds.center.x + bounds.extents.x,
							y = bounds2.center.y + bounds2.extents.y,
							z = bounds3.center.z + bounds3.extents.z,
							w = blendDistance
						};
						global::UnityEngine.Vector4[] boxMin = m_BoxMin;
						global::UnityEngine.Bounds bounds4 = visibleReflectionProbe2.bounds;
						global::UnityEngine.Bounds bounds5 = visibleReflectionProbe2.bounds;
						global::UnityEngine.Bounds bounds6 = visibleReflectionProbe2.bounds;
						int importance = visibleReflectionProbe2.importance;
						boxMin[(nint)num101] = new global::UnityEngine.Vector4
						{
							x = bounds4.center.x - bounds4.extents.x,
							y = bounds5.center.y - bounds5.extents.y,
							z = bounds6.center.z - bounds6.extents.z,
							w = importance
						};
						global::UnityEngine.Vector4[] probePosition = m_ProbePosition;
						global::UnityEngine.Matrix4x4 localToWorldMatrix = visibleReflectionProbe2.localToWorldMatrix;
						global::UnityEngine.Matrix4x4 localToWorldMatrix2 = visibleReflectionProbe2.localToWorldMatrix;
						global::UnityEngine.Matrix4x4 localToWorldMatrix3 = visibleReflectionProbe2.localToWorldMatrix;
						bool isBoxProjection = visibleReflectionProbe2.isBoxProjection;
						int mipCount2 = value2.mipCount;
						probePosition[(nint)num101] = new global::UnityEngine.Vector4
						{
							x = localToWorldMatrix.m03,
							y = localToWorldMatrix2.m13,
							z = localToWorldMatrix3.m23,
							w = ((!isBoxProjection) ? (-mipCount2) : mipCount2)
						};
						if (value2.mipCount >= 1)
						{
							long num103 = 0L;
							long num104 = 0L;
							int num105 = num102;
							while (true)
							{
								int level3 = *(int*)((byte*)value2.levels + num103);
								int dataIndex = *(int*)((byte*)value2.dataIndices + num103);
								global::UnityEngine.Vector4[] mipScaleOffset = m_MipScaleOffset;
								global::UnityEngine.Vector4 vector = GetScaleOffset(level3, dataIndex, includePadding: false);
								if ((uint)((uint)num102 + num104) >= (uint)mipScaleOffset.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								mipScaleOffset[num105] = vector;
								if (num104 + 1L >= value2.mipCount)
								{
									break;
								}
								num103 += 4L;
								num104++;
								num105++;
							}
						}
					}
					if (num101 + 1L == ((maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? ((uint)maxVisibleReflectionProbes) : ((uint)visibleReflectionProbes.Length)))
					{
						break;
					}
					num101++;
					num102 += 7;
				}
			}
			if (flag3)
			{
				global::UnityEngine.Debug.LogWarning("A number of reflection probes have been skipped due to the reflection probe atlas being full.\nTo fix this, you can decrease the number or resolution of probes.");
			}
			global::UnityEngine.Rendering.ProfilingSampler sampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.UpdateReflectionProbeAtlas);
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			profilingScope = new global::UnityEngine.Rendering.ProfilingScope(cmd, sampler);
			global::UnityEngine.RenderTexture atlasTexture3 = m_AtlasTexture0;
			try
			{
				cmd.SetRenderTarget(atlasTexture3);
				foreach (int item6 in m_NeedsUpdate)
				{
					cachedProbe2 = m_Cache[item6];
					if (cachedProbe2.mipCount < 1)
					{
						continue;
					}
					long num106 = 0L;
					int num107 = 0;
					long num108 = 0L;
					while (true)
					{
						int num109 = *(int*)((byte*)cachedProbe2.levels + num106);
						global::Unity.Mathematics.float4 scaleOffset2 = GetScaleOffset(num109, *(int*)((byte*)cachedProbe2.dataIndices + num106), includePadding: true);
						int num110 = (1 << m_AtlasAllocator.levelCount - num109 + 1) + -2;
						global::UnityEngine.Texture texture3 = cachedProbe2.texture;
						global::UnityEngine.Vector4 scaleBiasRT = scaleOffset2;
						global::UnityEngine.Vector4 hdrData = cachedProbe2.hdrData;
						global::UnityEngine.Vector4? vector2 = null;
						global::UnityEngine.Rendering.Blitter.BlitCubeToOctahedral2DQuadWithPadding(cmd, texture3, new global::UnityEngine.Vector2
						{
							x = num110,
							y = num110
						}, scaleBiasRT, num107, true, 2, hdrData);
						if (num108 + 1L >= cachedProbe2.mipCount)
						{
							break;
						}
						num106 += 4L;
						num107++;
						num108++;
					}
				}
				cmd.SetGlobalVectorArray(ShaderProperties.BoxMin, m_BoxMin);
				cmd.SetGlobalVectorArray(ShaderProperties.BoxMax, m_BoxMax);
				cmd.SetGlobalVectorArray(ShaderProperties.ProbePosition, m_ProbePosition);
				cmd.SetGlobalVectorArray(ShaderProperties.MipScaleOffset, m_MipScaleOffset);
				cmd.SetGlobalFloat(ShaderProperties.Count, (maxVisibleReflectionProbes <= visibleReflectionProbes.Length) ? maxVisibleReflectionProbes : visibleReflectionProbes.Length);
				cmd.SetGlobalTexture(ShaderProperties.Atlas, m_AtlasTexture0);
			}
			finally
			{
				profilingScope.Dispose();
			}
			m_NeedsUpdate.Clear();
		}

		private global::Unity.Mathematics.float4 GetScaleOffset(int level, int dataIndex, bool includePadding)
		{
			int num = 1 << m_AtlasAllocator.levelCount - level + 1;
			global::Unity.Mathematics.uint2 uint5 = SpaceFillingCurves.DecodeMorton2D((uint)dataIndex);
			int x = m_Resolution.x;
			int y = m_Resolution.y;
			return new global::Unity.Mathematics.float4
			{
				x = (float)(num + ((!includePadding) ? (-2) : 0)) / (float)x,
				y = (float)(num + ((!includePadding) ? (-2) : 0)) / (float)y,
				z = (((!includePadding) ? 1f : 0f) + (float)uint5.x * (float)num) / (float)x,
				w = (((!includePadding) ? 1f : 0f) + (float)uint5.y * (float)num) / (float)y
			};
		}

		public void Dispose()
		{
			if ((bool)m_AtlasTexture0)
			{
				m_AtlasTexture0.Release();
			}
			this = default;
		}
	}
}
