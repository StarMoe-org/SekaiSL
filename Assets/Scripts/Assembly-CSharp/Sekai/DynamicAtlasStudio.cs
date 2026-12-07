using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class DynamicAtlasStudio : global::UnityEngine.MonoBehaviour
	{
		public class RendererInfo
		{
			public int Index { get; }

			public global::UnityEngine.GameObject Obj { get; }

			public global::UnityEngine.Rect UVRect { get; }

			public global::UnityEngine.Vector2 CenterUVOffset { get; }

			public RendererInfo(int index, global::UnityEngine.GameObject obj, global::UnityEngine.Rect uvRect, global::UnityEngine.Vector2 centerUVOffset)
			{
				Obj = obj;
				Index = index;
				UVRect = uvRect;
				CenterUVOffset = centerUVOffset;
			}
		}

		private const int CALC_ACCURACY = 250;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera renderCamera;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform contentRoot;

		private global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> rendererInfo;

		public global::UnityEngine.RenderTexture TargetTexture => renderCamera.targetTexture;

		public int RenderLayerId => renderCamera.gameObject.layer;

		public global::UnityEngine.Transform ContentRoot => contentRoot;

		public global::UnityEngine.Camera RenderCamera => renderCamera;

		public static RendererInfo CreateRendererInfo(ref global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> referenceeRendererInfo, global::UnityEngine.Camera renderCamera, global::UnityEngine.Transform contentRoot, global::UnityEngine.GameObject obj, global::UnityEngine.Vector3 minWorldPoint, global::UnityEngine.Vector3 maxWorldPoint, global::UnityEngine.Vector3 centerWorldPosition)
		{
			int num = SafeGetInvalidIndex(ref referenceeRendererInfo);
			if ((uint)num >> 31 << 31 != 0)
			{
				num = referenceeRendererInfo.Count;
			}
			global::UnityEngine.Vector3 vector = renderCamera.WorldToViewportPoint(minWorldPoint);
			global::UnityEngine.Vector3 vector2 = renderCamera.WorldToViewportPoint(maxWorldPoint);
			global::UnityEngine.Vector3 vector3 = renderCamera.WorldToViewportPoint(centerWorldPosition);
			if (!TryGetEmptySpaceUV(ref referenceeRendererInfo, new global::UnityEngine.Vector2
			{
				x = vector2.x - vector.x,
				y = vector2.y - vector.y
			}, out var uv))
			{
				global::CP.LogUtility.LogError("アトラス画像に空きがないので作成できません");
			}
			RendererInfo rendererInfo = new RendererInfo(num, obj, new global::UnityEngine.Rect(uv.x, uv.y, vector2.x - vector.x, vector2.y - vector.y), new global::UnityEngine.Vector2
			{
				x = vector3.x - vector.x,
				y = vector3.y - vector.y
			});
			float x = rendererInfo.UVRect.x;
			float y = rendererInfo.UVRect.y;
			global::UnityEngine.Vector3 vector4 = renderCamera.ViewportToWorldPoint(new global::UnityEngine.Vector3
			{
				x = vector3.x - vector.x + x,
				y = vector3.y - vector.y + y
			});
			global::UnityEngine.Vector3 position = contentRoot.transform.position;
			rendererInfo.Obj.transform.position = new global::UnityEngine.Vector3
			{
				x = vector4.x,
				y = vector4.y,
				z = position.z
			};
			return rendererInfo;
		}

		public static bool TryGetEmptySpaceUV(ref global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> referenceInfo, global::UnityEngine.Vector2 objUVSize, out global::UnityEngine.Vector2 uv)
		{
			int num = global::UnityEngine.Vector2Int.zero.x;
			int num2 = global::UnityEngine.Vector2Int.zero.y;
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = referenceInfo;
			bool flag = list.Count < 1;
			bool result;
			while (true)
			{
				if (!flag)
				{
					if (1 == 0)
					{
						list = referenceInfo;
					}
					bool flag2 = true;
					int num3 = 0;
					while (true)
					{
						int count = list.Count;
						if (!flag2 || num3 >= count)
						{
							break;
						}
						if (list[num3] != null)
						{
							RendererInfo rendererInfo = referenceInfo[num3];
							float x = rendererInfo.UVRect.x;
							float y = rendererInfo.UVRect.y;
							float width = rendererInfo.UVRect.width;
							float height = rendererInfo.UVRect.height;
							long num4;
							if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
							{
								num4 = 2147483648L;
							}
							else
							{
								float num5 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
								num4 = (uint)((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
							}
							long num6 = num4;
							int num7;
							if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
							{
								num7 = int.MinValue;
							}
							else
							{
								float num8 = (float)global::System.Math.Floor(objUVSize.y * 250f);
								num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
							}
							int num9;
							if (num7 >= 0)
							{
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num9 = int.MinValue;
								}
								else
								{
									float num10 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
								}
							}
							else
							{
								int num11;
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num11 = int.MinValue;
								}
								else
								{
									float num12 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
								}
								num9 = num11 + 1;
							}
							ulong num13 = (ulong)num6 - ((ulong)(uint)(((int)((uint)num9 >> 1 << 1) >> 1) + num2) << 32);
							long num14;
							if ((float)global::System.Math.Floor((y + height * 0.5f) * 250f) == float.PositiveInfinity)
							{
								num14 = long.MinValue;
							}
							else
							{
								float num15 = (float)global::System.Math.Floor((y + height * 0.5f) * 250f);
								num14 = (long)((ulong)(uint)((num15 == num15) ? ((!(num15 < 2.1474836E+09f)) ? int.MaxValue : ((num15 > -2.1474836E+09f) ? ((int)num15) : int.MinValue)) : 0) << 32);
							}
							uint num28;
							if ((int)((ulong)((long)num13 + num14) >> 32) >= 0)
							{
								long num16;
								if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
								{
									num16 = 2147483648L;
								}
								else
								{
									float num17 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
									num16 = (uint)((num17 == num17) ? ((!(num17 < 2.1474836E+09f)) ? int.MaxValue : ((num17 > -2.1474836E+09f) ? ((int)num17) : int.MinValue)) : 0);
								}
								long num18 = num16;
								int num19;
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num19 = int.MinValue;
								}
								else
								{
									float num20 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
								}
								int num21;
								if (num19 >= 0)
								{
									if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
									{
										num21 = int.MinValue;
									}
									else
									{
										float num22 = (float)global::System.Math.Floor(objUVSize.y * 250f);
										num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
									}
								}
								else
								{
									int num23;
									if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
									{
										num23 = int.MinValue;
									}
									else
									{
										float num24 = (float)global::System.Math.Floor(objUVSize.y * 250f);
										num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
									}
									num21 = num23 + 1;
								}
								ulong num25 = (ulong)num18 - ((ulong)(uint)(((int)((uint)num21 >> 1 << 1) >> 1) + num2) << 32);
								long num26;
								if ((float)global::System.Math.Floor((y + height * 0.5f) * 250f) == float.PositiveInfinity)
								{
									num26 = long.MinValue;
								}
								else
								{
									float num27 = (float)global::System.Math.Floor((y + height * 0.5f) * 250f);
									num26 = (long)((ulong)(uint)((num27 == num27) ? ((!(num27 < 2.1474836E+09f)) ? int.MaxValue : ((num27 > -2.1474836E+09f) ? ((int)num27) : int.MinValue)) : 0) << 32);
								}
								num28 = (uint)((ulong)((long)num25 + num26) >> 32);
							}
							else
							{
								long num29;
								if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
								{
									num29 = 2147483648L;
								}
								else
								{
									float num30 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
									num29 = (uint)((num30 == num30) ? ((!(num30 < 2.1474836E+09f)) ? int.MaxValue : ((num30 > -2.1474836E+09f) ? ((int)num30) : int.MinValue)) : 0);
								}
								long num31 = num29;
								int num32;
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num32 = int.MinValue;
								}
								else
								{
									float num33 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
								}
								int num34;
								if (num32 >= 0)
								{
									if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
									{
										num34 = int.MinValue;
									}
									else
									{
										float num35 = (float)global::System.Math.Floor(objUVSize.y * 250f);
										num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
									}
								}
								else
								{
									int num36;
									if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
									{
										num36 = int.MinValue;
									}
									else
									{
										float num37 = (float)global::System.Math.Floor(objUVSize.y * 250f);
										num36 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
									}
									num34 = num36 + 1;
								}
								ulong num38 = (ulong)num31 - ((ulong)(uint)(((int)((uint)num34 >> 1 << 1) >> 1) + num2) << 32);
								long num39;
								if ((float)global::System.Math.Floor((y + height * 0.5f) * 250f) == float.PositiveInfinity)
								{
									num39 = long.MinValue;
								}
								else
								{
									float num40 = (float)global::System.Math.Floor((y + height * 0.5f) * 250f);
									num39 = (long)((ulong)(uint)((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0) << 32);
								}
								num28 = (uint)(-(int)((ulong)((long)num38 + num39) >> 32));
							}
							int num41;
							if ((float)global::System.Math.Floor(height * 250f) == float.PositiveInfinity)
							{
								num41 = int.MinValue;
							}
							else
							{
								float num42 = (float)global::System.Math.Floor(height * 250f);
								num41 = ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
							}
							int num43 = num41;
							int num44;
							if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
							{
								num44 = int.MinValue;
							}
							else
							{
								float num45 = (float)global::System.Math.Floor(objUVSize.y * 250f);
								num44 = ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0);
							}
							int num51;
							if (num43 + num44 >= 0)
							{
								int num46;
								if ((float)global::System.Math.Floor(height * 250f) == float.PositiveInfinity)
								{
									num46 = int.MinValue;
								}
								else
								{
									float num47 = (float)global::System.Math.Floor(height * 250f);
									num46 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
								}
								int num48 = num46;
								int num49;
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num49 = int.MinValue;
								}
								else
								{
									float num50 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num49 = ((num50 == num50) ? ((!(num50 < 2.1474836E+09f)) ? int.MaxValue : ((num50 > -2.1474836E+09f) ? ((int)num50) : int.MinValue)) : 0);
								}
								num51 = num48 + num49;
							}
							else
							{
								int num52;
								if ((float)global::System.Math.Floor(height * 250f) == float.PositiveInfinity)
								{
									num52 = int.MinValue;
								}
								else
								{
									float num53 = (float)global::System.Math.Floor(height * 250f);
									num52 = ((num53 == num53) ? ((!(num53 < 2.1474836E+09f)) ? int.MaxValue : ((num53 > -2.1474836E+09f) ? ((int)num53) : int.MinValue)) : 0);
								}
								int num54 = num52;
								int num55;
								if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
								{
									num55 = int.MinValue;
								}
								else
								{
									float num56 = (float)global::System.Math.Floor(objUVSize.y * 250f);
									num55 = ((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0);
								}
								num51 = num54 + num55 + 1;
							}
							int num104;
							if ((int)num28 < (int)((uint)num51 >> 1 << 1) >> 1)
							{
								long num57;
								if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
								{
									num57 = 2147483648L;
								}
								else
								{
									float num58 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
									num57 = (uint)((num58 == num58) ? ((!(num58 < 2.1474836E+09f)) ? int.MaxValue : ((num58 > -2.1474836E+09f) ? ((int)num58) : int.MinValue)) : 0);
								}
								uint num59 = (uint)(num57 & 0xFFFFFFFFL);
								int num60 = num;
								int num61;
								if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
								{
									num61 = int.MinValue;
								}
								else
								{
									float num62 = (float)global::System.Math.Floor(objUVSize.x * 250f);
									num61 = ((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0);
								}
								int num63;
								if (num61 >= 0)
								{
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num63 = int.MinValue;
									}
									else
									{
										float num64 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num63 = ((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0);
									}
								}
								else
								{
									int num65;
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num65 = int.MinValue;
									}
									else
									{
										float num66 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num65 = ((num66 == num66) ? ((!(num66 < 2.1474836E+09f)) ? int.MaxValue : ((num66 > -2.1474836E+09f) ? ((int)num66) : int.MinValue)) : 0);
									}
									num63 = num65 + 1;
								}
								uint num77;
								if ((int)num59 - (num60 + ((int)((uint)num63 >> 1 << 1) >> 1)) >= 0)
								{
									long num67;
									if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
									{
										num67 = 2147483648L;
									}
									else
									{
										float num68 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
										num67 = (uint)((num68 == num68) ? ((!(num68 < 2.1474836E+09f)) ? int.MaxValue : ((num68 > -2.1474836E+09f) ? ((int)num68) : int.MinValue)) : 0);
									}
									uint num69 = (uint)(num67 & 0xFFFFFFFFL);
									int num70 = num;
									int num71;
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num71 = int.MinValue;
									}
									else
									{
										float num72 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num71 = ((num72 == num72) ? ((!(num72 < 2.1474836E+09f)) ? int.MaxValue : ((num72 > -2.1474836E+09f) ? ((int)num72) : int.MinValue)) : 0);
									}
									int num73;
									if (num71 >= 0)
									{
										if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
										{
											num73 = int.MinValue;
										}
										else
										{
											float num74 = (float)global::System.Math.Floor(objUVSize.x * 250f);
											num73 = ((num74 == num74) ? ((!(num74 < 2.1474836E+09f)) ? int.MaxValue : ((num74 > -2.1474836E+09f) ? ((int)num74) : int.MinValue)) : 0);
										}
									}
									else
									{
										int num75;
										if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
										{
											num75 = int.MinValue;
										}
										else
										{
											float num76 = (float)global::System.Math.Floor(objUVSize.x * 250f);
											num75 = ((num76 == num76) ? ((!(num76 < 2.1474836E+09f)) ? int.MaxValue : ((num76 > -2.1474836E+09f) ? ((int)num76) : int.MinValue)) : 0);
										}
										num73 = num75 + 1;
									}
									num77 = num69 - (uint)(num70 + ((int)((uint)num73 >> 1 << 1) >> 1));
								}
								else
								{
									long num78;
									if ((float)global::System.Math.Floor((x + width * 0.5f) * 250f) == float.PositiveInfinity)
									{
										num78 = 2147483648L;
									}
									else
									{
										float num79 = (float)global::System.Math.Floor((x + width * 0.5f) * 250f);
										num78 = (uint)((num79 == num79) ? ((!(num79 < 2.1474836E+09f)) ? int.MaxValue : ((num79 > -2.1474836E+09f) ? ((int)num79) : int.MinValue)) : 0);
									}
									uint num80 = (uint)(num78 & 0xFFFFFFFFL);
									int num81 = num;
									int num82;
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num82 = int.MinValue;
									}
									else
									{
										float num83 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num82 = ((num83 == num83) ? ((!(num83 < 2.1474836E+09f)) ? int.MaxValue : ((num83 > -2.1474836E+09f) ? ((int)num83) : int.MinValue)) : 0);
									}
									int num84;
									if (num82 >= 0)
									{
										if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
										{
											num84 = int.MinValue;
										}
										else
										{
											float num85 = (float)global::System.Math.Floor(objUVSize.x * 250f);
											num84 = ((num85 == num85) ? ((!(num85 < 2.1474836E+09f)) ? int.MaxValue : ((num85 > -2.1474836E+09f) ? ((int)num85) : int.MinValue)) : 0);
										}
									}
									else
									{
										int num86;
										if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
										{
											num86 = int.MinValue;
										}
										else
										{
											float num87 = (float)global::System.Math.Floor(objUVSize.x * 250f);
											num86 = ((num87 == num87) ? ((!(num87 < 2.1474836E+09f)) ? int.MaxValue : ((num87 > -2.1474836E+09f) ? ((int)num87) : int.MinValue)) : 0);
										}
										num84 = num86 + 1;
									}
									num77 = (uint)(-((int)num80 - (num81 + ((int)((uint)num84 >> 1 << 1) >> 1))));
								}
								int num88;
								if ((float)global::System.Math.Floor(width * 250f) == float.PositiveInfinity)
								{
									num88 = int.MinValue;
								}
								else
								{
									float num89 = (float)global::System.Math.Floor(width * 250f);
									num88 = ((num89 == num89) ? ((!(num89 < 2.1474836E+09f)) ? int.MaxValue : ((num89 > -2.1474836E+09f) ? ((int)num89) : int.MinValue)) : 0);
								}
								int num90 = num88;
								int num91;
								if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
								{
									num91 = int.MinValue;
								}
								else
								{
									float num92 = (float)global::System.Math.Floor(objUVSize.x * 250f);
									num91 = ((num92 == num92) ? ((!(num92 < 2.1474836E+09f)) ? int.MaxValue : ((num92 > -2.1474836E+09f) ? ((int)num92) : int.MinValue)) : 0);
								}
								int num98;
								if (num90 + num91 >= 0)
								{
									int num93;
									if ((float)global::System.Math.Floor(width * 250f) == float.PositiveInfinity)
									{
										num93 = int.MinValue;
									}
									else
									{
										float num94 = (float)global::System.Math.Floor(width * 250f);
										num93 = ((num94 == num94) ? ((!(num94 < 2.1474836E+09f)) ? int.MaxValue : ((num94 > -2.1474836E+09f) ? ((int)num94) : int.MinValue)) : 0);
									}
									int num95 = num93;
									int num96;
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num96 = int.MinValue;
									}
									else
									{
										float num97 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num96 = ((num97 == num97) ? ((!(num97 < 2.1474836E+09f)) ? int.MaxValue : ((num97 > -2.1474836E+09f) ? ((int)num97) : int.MinValue)) : 0);
									}
									num98 = num95 + num96;
								}
								else
								{
									int num99;
									if ((float)global::System.Math.Floor(width * 250f) == float.PositiveInfinity)
									{
										num99 = int.MinValue;
									}
									else
									{
										float num100 = (float)global::System.Math.Floor(width * 250f);
										num99 = ((num100 == num100) ? ((!(num100 < 2.1474836E+09f)) ? int.MaxValue : ((num100 > -2.1474836E+09f) ? ((int)num100) : int.MinValue)) : 0);
									}
									int num101 = num99;
									int num102;
									if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
									{
										num102 = int.MinValue;
									}
									else
									{
										float num103 = (float)global::System.Math.Floor(objUVSize.x * 250f);
										num102 = ((num103 == num103) ? ((!(num103 < 2.1474836E+09f)) ? int.MaxValue : ((num103 > -2.1474836E+09f) ? ((int)num103) : int.MinValue)) : 0);
									}
									num98 = num101 + num102 + 1;
								}
								if ((int)num77 < (int)((uint)num98 >> 1 << 1) >> 1)
								{
									num104 = 0;
									flag2 = (byte)num104 != 0;
									goto IL_1ea9;
								}
							}
							num104 = (flag2 ? 1 : 0);
							flag2 = (byte)num104 != 0;
						}
						IL_1ea9:
						list = referenceInfo;
						num3++;
						continue;
					}
					if (!flag2)
					{
						int num105 = num;
						int num106;
						if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
						{
							num106 = int.MinValue;
						}
						else
						{
							float num107 = (float)global::System.Math.Floor(objUVSize.x * 250f);
							num106 = ((num107 == num107) ? ((!(num107 < 2.1474836E+09f)) ? int.MaxValue : ((num107 > -2.1474836E+09f) ? ((int)num107) : int.MinValue)) : 0);
						}
						if (num105 + num106 < 250)
						{
							int num108 = num;
							int num109;
							if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
							{
								num109 = int.MinValue;
							}
							else
							{
								float num110 = (float)global::System.Math.Floor(objUVSize.x * 250f);
								num109 = ((num110 == num110) ? ((!(num110 < 2.1474836E+09f)) ? int.MaxValue : ((num110 > -2.1474836E+09f) ? ((int)num110) : int.MinValue)) : 0);
							}
							num = num108 + num109;
							flag = false;
							continue;
						}
						int num111 = num2;
						int num112;
						if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
						{
							num112 = int.MinValue;
						}
						else
						{
							float num113 = (float)global::System.Math.Floor(objUVSize.y * 250f);
							num112 = ((num113 == num113) ? ((!(num113 < 2.1474836E+09f)) ? int.MaxValue : ((num113 > -2.1474836E+09f) ? ((int)num113) : int.MinValue)) : 0);
						}
						if (num111 + num112 <= 249)
						{
							int num114 = num2;
							int num115;
							if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
							{
								num115 = int.MinValue;
							}
							else
							{
								float num116 = (float)global::System.Math.Floor(objUVSize.y * 250f);
								num115 = ((num116 == num116) ? ((!(num116 < 2.1474836E+09f)) ? int.MaxValue : ((num116 > -2.1474836E+09f) ? ((int)num116) : int.MinValue)) : 0);
							}
							int num117 = num114 + num115;
							num = 0;
							flag = false;
							num2 = num117;
							continue;
						}
						result = false;
						break;
					}
					int num118 = num2;
					int num119;
					if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
					{
						num119 = int.MinValue;
					}
					else
					{
						float num120 = (float)global::System.Math.Floor(objUVSize.y * 250f);
						num119 = ((num120 == num120) ? ((!(num120 < 2.1474836E+09f)) ? int.MaxValue : ((num120 > -2.1474836E+09f) ? ((int)num120) : int.MinValue)) : 0);
					}
					if (num118 + num119 < 250)
					{
						int num121 = num;
						int num122;
						if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
						{
							num122 = int.MinValue;
						}
						else
						{
							float num123 = (float)global::System.Math.Floor(objUVSize.x * 250f);
							num122 = ((num123 == num123) ? ((!(num123 < 2.1474836E+09f)) ? int.MaxValue : ((num123 > -2.1474836E+09f) ? ((int)num123) : int.MinValue)) : 0);
						}
						if (num121 + num122 < 250)
						{
							result = true;
							break;
						}
					}
					if (num2 > 250 && num > 250)
					{
						result = true;
						break;
					}
					int num124 = num;
					int num125;
					if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
					{
						num125 = int.MinValue;
					}
					else
					{
						float num126 = (float)global::System.Math.Floor(objUVSize.x * 250f);
						num125 = ((num126 == num126) ? ((!(num126 < 2.1474836E+09f)) ? int.MaxValue : ((num126 > -2.1474836E+09f) ? ((int)num126) : int.MinValue)) : 0);
					}
					int num127;
					if (num124 + num125 < 251)
					{
						num127 = 0;
					}
					else if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
					{
						num127 = int.MinValue;
					}
					else
					{
						float num128 = (float)global::System.Math.Floor(objUVSize.y * 250f);
						num127 = ((num128 == num128) ? ((!(num128 < 2.1474836E+09f)) ? int.MaxValue : ((num128 > -2.1474836E+09f) ? ((int)num128) : int.MinValue)) : 0);
					}
					int num129 = num127 + num2;
					int num130;
					if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
					{
						num130 = int.MinValue;
					}
					else
					{
						float num131 = (float)global::System.Math.Floor(objUVSize.y * 250f);
						num130 = ((num131 == num131) ? ((!(num131 < 2.1474836E+09f)) ? int.MaxValue : ((num131 > -2.1474836E+09f) ? ((int)num131) : int.MinValue)) : 0);
					}
					if (num129 + num130 < 251)
					{
						int num132 = num;
						int num133;
						if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
						{
							num133 = int.MinValue;
						}
						else
						{
							float num134 = (float)global::System.Math.Floor(objUVSize.x * 250f);
							num133 = ((num134 == num134) ? ((!(num134 < 2.1474836E+09f)) ? int.MaxValue : ((num134 > -2.1474836E+09f) ? ((int)num134) : int.MinValue)) : 0);
						}
						int num135;
						if (num132 + num133 < 251)
						{
							num135 = 0;
						}
						else if ((float)global::System.Math.Floor(objUVSize.y * 250f) == float.PositiveInfinity)
						{
							num135 = int.MinValue;
						}
						else
						{
							float num136 = (float)global::System.Math.Floor(objUVSize.y * 250f);
							num135 = ((num136 == num136) ? ((!(num136 < 2.1474836E+09f)) ? int.MaxValue : ((num136 > -2.1474836E+09f) ? ((int)num136) : int.MinValue)) : 0);
						}
						int num137 = num135 + num2;
						int num138 = num;
						int num139;
						if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
						{
							num139 = int.MinValue;
						}
						else
						{
							float num140 = (float)global::System.Math.Floor(objUVSize.x * 250f);
							num139 = ((num140 == num140) ? ((!(num140 < 2.1474836E+09f)) ? int.MaxValue : ((num140 > -2.1474836E+09f) ? ((int)num140) : int.MinValue)) : 0);
						}
						bool flag3 = num138 + num139 < 251;
						int num141 = num;
						int num142;
						if ((float)global::System.Math.Floor(objUVSize.x * 250f) == float.PositiveInfinity)
						{
							num142 = int.MinValue;
						}
						else
						{
							float num143 = (float)global::System.Math.Floor(objUVSize.x * 250f);
							num142 = ((num143 == num143) ? ((!(num143 < 2.1474836E+09f)) ? int.MaxValue : ((num143 > -2.1474836E+09f) ? ((int)num143) : int.MinValue)) : 0);
						}
						num = ((num141 + num142 < 251) ? num : 0);
						flag = flag3;
						num2 = num137;
						continue;
					}
					global::UnityEngine.Vector2Int one = global::UnityEngine.Vector2Int.one;
					int num144 = (0 - one.x) * 250;
					int num145 = (0 - one.y) * 250;
					result = false;
					num2 = num145;
					num = num144;
					break;
				}
				result = true;
				break;
			}
			uv = new global::UnityEngine.Vector2
			{
				x = (float)num / 250f,
				y = (float)num2 / 250f
			};
			return result;
		}

		public void Setup(global::UnityEngine.Vector2Int renderTargetSize, float cameraSize)
		{
			renderCamera.orthographicSize = cameraSize;
			renderCamera.targetTexture = global::UnityEngine.RenderTexture.GetTemporary(renderTargetSize.x, renderTargetSize.y);
			rendererInfo = new global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo>(128);
		}

		public void Release()
		{
			rendererInfo = null;
			global::UnityEngine.RenderTexture.ReleaseTemporary(renderCamera.targetTexture);
			renderCamera.targetTexture = null;
		}

		public int AddTarget(global::UnityEngine.GameObject obj, global::UnityEngine.Vector3 minWorldPoint, global::UnityEngine.Vector3 maxWorldPoint, global::UnityEngine.Vector3 centerWorldPosition)
		{
			RendererInfo rendererInfo = CreateRendererInfo(renderCamera: renderCamera, contentRoot: contentRoot, referenceeRendererInfo: ref this.rendererInfo, obj: obj, minWorldPoint: minWorldPoint, maxWorldPoint: maxWorldPoint, centerWorldPosition: centerWorldPosition);
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = this.rendererInfo;
			int count = list.Count;
			int index = rendererInfo.Index;
			if (count > index)
			{
				list[index] = rendererInfo;
			}
			else
			{
				list.Add(rendererInfo);
			}
			return rendererInfo.Index;
		}

		public void AddRenderInfo(RendererInfo info)
		{
			rendererInfo.Add(info);
		}

		public void AddRangeRenderInfo(global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> info)
		{
			rendererInfo.AddRange(info);
		}

		public void RemoveInfo(RendererInfo info)
		{
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = rendererInfo;
			int count = list.Count;
			int index = info.Index;
			if (count > index)
			{
				list[index] = null;
			}
		}

		public void ClearRendererInfo()
		{
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = rendererInfo;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
		}

		public void GetRendererInfo(out global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> rendererInfo)
		{
			rendererInfo = this.rendererInfo;
		}

		public RendererInfo GetRenderInfoIndexOf(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = rendererInfo;
			if (list.Count > index)
			{
				return list[index];
			}
			return null;
		}

		private static int SafeGetInvalidIndex(ref global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> referenceRendererInfo)
		{
			global::System.Collections.Generic.List<global::Sekai.DynamicAtlasStudio.RendererInfo> list = referenceRendererInfo;
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (list[num] == null)
					{
						break;
					}
					list = referenceRendererInfo;
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}
	}
}
