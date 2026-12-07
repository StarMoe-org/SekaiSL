using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Image))]
	public class ImageFilled : global::UnityEngine.UI.BaseMeshEffect
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _fillAmount;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.GridLayoutGroup.Axis _axis;

		[global::UnityEngine.SerializeField]
		private bool isReverse;

		private global::System.Collections.Generic.List<global::UnityEngine.UIVertex> _vertexList = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();

		public float FillAmount
		{
			get
			{
				return _fillAmount;
			}
			set
			{
				float fillAmount;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					fillAmount = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					fillAmount = 0f;
				}
				_fillAmount = fillAmount;
				graphic.SetVerticesDirty();
			}
		}

		public override void ModifyMesh(global::UnityEngine.UI.VertexHelper helper)
		{
			float z2 = default;
			float y2 = default;
			float x5 = default;
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> vertexList = _vertexList;
			vertexList.Clear();
			helper.GetUIVertexStream(vertexList);
			int axisIndex = (int)_axis;
			float num = _vertexList.Select((global::UnityEngine.UIVertex v) => axisIndex switch
			{
				0 => v.position.x, 
				1 => v.position.y, 
				2 => v.position.z, 
				_ => throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!"), 
			}).Min();
			float num2 = _vertexList.Select((global::UnityEngine.UIVertex v) => axisIndex switch
			{
				0 => v.position.x, 
				1 => v.position.y, 
				2 => v.position.z, 
				_ => throw new global::System.IndexOutOfRangeException("Invalid Vector3 index!"), 
			}).Max();
			bool flag = isReverse;
			float fillAmount = _fillAmount;
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> vertexList2 = _vertexList;
			for (int num3 = 0; num3 < vertexList2.Count; vertexList2 = _vertexList, num3 += 6)
			{
				global::UnityEngine.UIVertex uIVertex = vertexList2[num3];
				int num4 = axisIndex;
				float num5;
				global::System.IndexOutOfRangeException ex;
				float num7;
				float num9;
				float num11;
				if ((uint)num4 <= 3u)
				{
					num5 = num4 switch
					{
						0 => uIVertex.uv0.x, 
						3 => uIVertex.uv0.w, 
						2 => uIVertex.uv0.z, 
						1 => uIVertex.uv0.y, 
						_ => uIVertex.uv0.x, 
					};
					global::UnityEngine.UIVertex uIVertex2 = _vertexList[num3];
					int num6 = axisIndex;
					if ((uint)num6 > 3u)
					{
						ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
					}
					else
					{
						num7 = num6 switch
						{
							0 => uIVertex2.uv0.x, 
							3 => uIVertex2.uv0.w, 
							2 => uIVertex2.uv0.z, 
							1 => uIVertex2.uv0.y, 
							_ => uIVertex2.uv0.x, 
						};
						global::UnityEngine.UIVertex uIVertex3 = _vertexList[num3];
						int num8 = axisIndex;
						if (num8 != 0)
						{
							if (num8 != 2)
							{
								if (num8 != 1)
								{
									ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
									throw ex;
								}
								num9 = uIVertex3.position.y;
							}
							else
							{
								num9 = uIVertex3.position.z;
							}
						}
						else
						{
							num9 = uIVertex3.position.x;
						}
						global::UnityEngine.UIVertex uIVertex4 = _vertexList[num3];
						int num10 = axisIndex;
						if (num10 != 0)
						{
							if (num10 != 2)
							{
								if (num10 != 1)
								{
									ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
									throw ex;
								}
								num11 = uIVertex4.position.y;
							}
							else
							{
								num11 = uIVertex4.position.z;
							}
						}
						else
						{
							num11 = uIVertex4.position.x;
						}
						int num12 = 1;
						while (true)
						{
							global::UnityEngine.UIVertex uIVertex5 = _vertexList[num3 + num12];
							int num13 = axisIndex;
							if ((uint)num13 > 3u)
							{
								break;
							}
							if (num5 > num13 switch
							{
								0 => uIVertex5.uv0.x, 
								3 => uIVertex5.uv0.w, 
								2 => uIVertex5.uv0.z, 
								1 => uIVertex5.uv0.y, 
								_ => uIVertex5.uv0.x, 
							})
							{
								global::UnityEngine.UIVertex uIVertex6 = _vertexList[num3 + num12];
								int num14 = axisIndex;
								if ((uint)num14 > 3u)
								{
									ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
									throw ex;
								}
								num5 = num14 switch
								{
									0 => uIVertex6.uv0.x, 
									3 => uIVertex6.uv0.w, 
									2 => uIVertex6.uv0.z, 
									1 => uIVertex6.uv0.y, 
									_ => uIVertex6.uv0.x, 
								};
							}
							global::UnityEngine.UIVertex uIVertex7 = _vertexList[num3 + num12];
							int num15 = axisIndex;
							if ((uint)num15 > 3u)
							{
								ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
								throw ex;
							}
							if (num7 < num15 switch
							{
								0 => uIVertex7.uv0.x, 
								3 => uIVertex7.uv0.w, 
								2 => uIVertex7.uv0.z, 
								1 => uIVertex7.uv0.y, 
								_ => uIVertex7.uv0.x, 
							})
							{
								global::UnityEngine.UIVertex uIVertex8 = _vertexList[num3 + num12];
								int num16 = axisIndex;
								if ((uint)num16 > 3u)
								{
									ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
									throw ex;
								}
								num7 = num16 switch
								{
									0 => uIVertex8.uv0.x, 
									3 => uIVertex8.uv0.w, 
									2 => uIVertex8.uv0.z, 
									1 => uIVertex8.uv0.y, 
									_ => uIVertex8.uv0.x, 
								};
							}
							global::UnityEngine.UIVertex uIVertex9 = _vertexList[num3 + num12];
							int num17 = axisIndex;
							float num18;
							if (num17 != 0)
							{
								if (num17 != 2)
								{
									if (num17 != 1)
									{
										ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
										throw ex;
									}
									num18 = uIVertex9.position.y;
								}
								else
								{
									num18 = uIVertex9.position.z;
								}
							}
							else
							{
								num18 = uIVertex9.position.x;
							}
							if (num9 > num18)
							{
								global::UnityEngine.UIVertex uIVertex10 = _vertexList[num3 + num12];
								int num19 = axisIndex;
								if (num19 != 0)
								{
									if (num19 != 2)
									{
										if (num19 != 1)
										{
											ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
											throw ex;
										}
										num9 = uIVertex10.position.y;
									}
									else
									{
										num9 = uIVertex10.position.z;
									}
								}
								else
								{
									num9 = uIVertex10.position.x;
								}
							}
							global::UnityEngine.UIVertex uIVertex11 = _vertexList[num3 + num12];
							int num20 = axisIndex;
							float num21;
							if (num20 != 0)
							{
								if (num20 != 2)
								{
									if (num20 != 1)
									{
										ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
										throw ex;
									}
									num21 = uIVertex11.position.y;
								}
								else
								{
									num21 = uIVertex11.position.z;
								}
							}
							else
							{
								num21 = uIVertex11.position.x;
							}
							if (num11 < num21)
							{
								global::UnityEngine.UIVertex uIVertex12 = _vertexList[num3 + num12];
								int num22 = axisIndex;
								if (num22 != 0)
								{
									if (num22 != 2)
									{
										if (num22 != 1)
										{
											ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
											throw ex;
										}
										num11 = uIVertex12.position.y;
									}
									else
									{
										num11 = uIVertex12.position.z;
									}
								}
								else
								{
									num11 = uIVertex12.position.x;
								}
							}
							if (num12 + 1 == 6)
							{
								goto IL_0c8e;
							}
							num12++;
						}
						ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
					}
				}
				else
				{
					ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
				}
				throw ex;
				IL_0c8e:
				int num23 = 0;
				while (true)
				{
					global::UnityEngine.UIVertex uIVertex13 = _vertexList[num3 + num23];
					int num24 = axisIndex;
					float fillAmount2 = _fillAmount;
					float num25;
					if (num24 == 0)
					{
						num25 = uIVertex13.position.x;
					}
					else if (num24 == 2)
					{
						num25 = uIVertex13.position.z;
					}
					else
					{
						if (num24 != 1)
						{
							break;
						}
						num25 = uIVertex13.position.y;
					}
					float num26;
					if ((flag ? num2 : num) == (flag ? num : num2))
					{
						num26 = 0f;
					}
					else if ((num25 - (flag ? num2 : num)) / ((flag ? num : num2) - (flag ? num2 : num)) < 0f)
					{
						num26 = 0f;
					}
					else
					{
						float num27 = (num25 - (flag ? num2 : num)) / ((flag ? num : num2) - (flag ? num2 : num));
						float num28 = 1f;
						float num29 = num27;
						uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
						uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
						num26 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
					}
					float z;
					float y;
					float x2;
					if (fillAmount2 < num26)
					{
						if (num24 != 2)
						{
							if (num24 == 1)
							{
								if (num24 == 0)
								{
									float x = uIVertex13.position.x;
									float num32 = (flag ? num2 : num);
									float num33 = (flag ? num : num2) - (flag ? num2 : num);
									float num38;
									if (!(fillAmount < 0f))
									{
										float num34 = 1f;
										float num35 = fillAmount;
										uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
										uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
										num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(num35 < num34)) ? num34 : num35))))));
									}
									else
									{
										num38 = 0f;
									}
									float num39 = num32 + num33 * num38;
									z = uIVertex13.position.z;
									y = num39;
									x2 = x;
									goto IL_282b;
								}
								float x3 = uIVertex13.position.x;
								float num40 = (flag ? num2 : num);
								float num41 = (flag ? num : num2) - (flag ? num2 : num);
								float num46;
								if (!(fillAmount < 0f))
								{
									float num42 = 1f;
									float num43 = fillAmount;
									uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
									uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
									num46 = ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
								}
								else
								{
									num46 = 0f;
								}
								float num47 = num40 + num41 * num46;
								z = uIVertex13.position.z;
								y = num47;
								x2 = x3;
								goto IL_1871;
							}
							if (num24 != 0)
							{
								ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
								throw ex;
							}
							float num48 = (flag ? num2 : num);
							float num49 = (flag ? num : num2) - (flag ? num2 : num);
							float num54;
							if (!(fillAmount < 0f))
							{
								float num50 = 1f;
								float num51 = fillAmount;
								uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
								uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
								num54 = ((num51 == num50) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : ((!(num51 < num50)) ? num50 : num51))))));
							}
							else
							{
								num54 = 0f;
							}
							float num55 = num48 + num49 * num54;
							z = uIVertex13.position.z;
							x2 = num55;
						}
						else
						{
							float x4 = uIVertex13.position.x;
							float num56 = (flag ? num2 : num);
							float num57 = (flag ? num : num2) - (flag ? num2 : num);
							float num62;
							if (!(fillAmount < 0f))
							{
								float num58 = 1f;
								float num59 = fillAmount;
								uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
								uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
								num62 = ((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 < num58)) ? num58 : num59))))));
							}
							else
							{
								num62 = 0f;
							}
							z = num56 + num57 * num62;
							x2 = x4;
						}
						if (num24 != 0)
						{
							y = uIVertex13.position.y;
							goto IL_1871;
						}
						y = uIVertex13.position.y;
						goto IL_282b;
					}
					IL_30a9:
					if (num23 + 1 == 6)
					{
						goto IL_30e2;
					}
					num23++;
					continue;
					IL_2fe5:
					global::System.Collections.Generic.List<global::UnityEngine.UIVertex> vertexList3 = _vertexList;
					global::UnityEngine.UIVertex value = uIVertex13;
					value.position = new global::UnityEngine.Vector3
					{
						x = x2,
						y = y,
						z = z
					};
					value.uv0 = new global::UnityEngine.Vector4
					{
						x = x5,
						y = y2,
						z = z2,
						w = uIVertex13.uv0.w
					};
					vertexList3[num3 + num23] = value;
					goto IL_30a9;
					IL_1871:
					if (num24 != 2)
					{
						if (num24 != 1)
						{
							ex = new global::System.IndexOutOfRangeException("Invalid Vector4 index!");
							throw ex;
						}
						float x6 = uIVertex13.uv0.x;
						float num63 = (flag ? num7 : num5);
						float num64 = (flag ? num5 : num7) - (flag ? num7 : num5);
						float num65 = (flag ? num2 : num);
						float num66 = (flag ? num : num2) - (flag ? num2 : num);
						float num71;
						if (!(fillAmount < 0f))
						{
							float num67 = 1f;
							float num68 = fillAmount;
							uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
							uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
							num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 < num67)) ? num67 : num68))))));
						}
						else
						{
							num71 = 0f;
						}
						float num72;
						if ((num65 + num66 * num71 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9)) < 0f || (flag ? num11 : num9) == (flag ? num9 : num11))
						{
							num72 = 0f;
						}
						else
						{
							float num73 = (flag ? num2 : num);
							float num74 = (flag ? num : num2) - (flag ? num2 : num);
							float num79;
							if (!(fillAmount < 0f))
							{
								float num75 = 1f;
								float num76 = fillAmount;
								uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num76);
								uint num78 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
								num79 = ((num76 == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | num78)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040 && (num78 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num78 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num78 | 0x400000)) : ((!(num76 < num75)) ? num75 : num76))))));
							}
							else
							{
								num79 = 0f;
							}
							float num80 = (num73 + num74 * num79 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9));
							float num81 = 1f;
							float num82 = num80;
							uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
							uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
							num72 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 < num81)) ? num81 : num82))))));
						}
						float num85 = 0f;
						float num86 = num72;
						uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
						uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
						float num89 = num63 + num64 * ((num86 == num85) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 & num88)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : ((!(num86 > num85)) ? num85 : num86))))));
						z2 = uIVertex13.uv0.z;
						y2 = num89;
						x5 = x6;
					}
					else
					{
						float x7 = uIVertex13.uv0.x;
						float y3 = uIVertex13.uv0.y;
						float num90 = (flag ? num7 : num5);
						float num91 = (flag ? num5 : num7) - (flag ? num7 : num5);
						float num92 = (flag ? num2 : num);
						float num93 = (flag ? num : num2) - (flag ? num2 : num);
						float num98;
						if (!(fillAmount < 0f))
						{
							float num94 = 1f;
							float num95 = fillAmount;
							uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
							uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
							num98 = ((num95 == num94) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : ((!(num95 < num94)) ? num94 : num95))))));
						}
						else
						{
							num98 = 0f;
						}
						float num99;
						if ((num92 + num93 * num98 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9)) < 0f || (flag ? num11 : num9) == (flag ? num9 : num11))
						{
							num99 = 0f;
						}
						else
						{
							float num100 = (flag ? num2 : num);
							float num101 = (flag ? num : num2) - (flag ? num2 : num);
							float num106;
							if (!(fillAmount < 0f))
							{
								float num102 = 1f;
								float num103 = fillAmount;
								uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
								uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
								num106 = ((num103 == num102) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | num105)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : ((!(num103 < num102)) ? num102 : num103))))));
							}
							else
							{
								num106 = 0f;
							}
							float num107 = (num100 + num101 * num106 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9));
							float num108 = 1f;
							float num109 = num107;
							uint num110 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
							uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num108);
							num99 = ((num109 == num108) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | num111)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : ((!(num109 < num108)) ? num108 : num109))))));
						}
						float num112 = 0f;
						float num113 = num99;
						uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
						uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
						z2 = num90 + num91 * ((num113 == num112) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 & num115)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : ((!(num113 > num112)) ? num112 : num113))))));
						y2 = y3;
						x5 = x7;
					}
					goto IL_2fe5;
					IL_282b:
					float num116 = (flag ? num7 : num5);
					float num117 = (flag ? num5 : num7) - (flag ? num7 : num5);
					float num118 = (flag ? num2 : num);
					float num119 = (flag ? num : num2) - (flag ? num2 : num);
					float num124;
					if (!(fillAmount < 0f))
					{
						float num120 = 1f;
						float num121 = fillAmount;
						uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num121);
						uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
						num124 = ((num121 == num120) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | num123)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : ((!(num121 < num120)) ? num120 : num121))))));
					}
					else
					{
						num124 = 0f;
					}
					float num125;
					if ((num118 + num119 * num124 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9)) < 0f || (flag ? num11 : num9) == (flag ? num9 : num11))
					{
						num125 = 0f;
					}
					else
					{
						float num126 = (flag ? num2 : num);
						float num127 = (flag ? num : num2) - (flag ? num2 : num);
						float num132;
						if (!(fillAmount < 0f))
						{
							float num128 = 1f;
							float num129 = fillAmount;
							uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
							uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
							num132 = ((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 < num128)) ? num128 : num129))))));
						}
						else
						{
							num132 = 0f;
						}
						float num133 = (num126 + num127 * num132 - (flag ? num11 : num9)) / ((flag ? num9 : num11) - (flag ? num11 : num9));
						float num134 = 1f;
						float num135 = num133;
						uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
						uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
						num125 = ((num135 == num134) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | num137)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : ((!(num135 < num134)) ? num134 : num135))))));
					}
					float num138 = 0f;
					float num139 = num125;
					uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
					uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
					float num142 = num116 + num117 * ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 & num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : ((!(num139 > num138)) ? num138 : num139))))));
					float y4 = uIVertex13.uv0.y;
					z2 = uIVertex13.uv0.z;
					y2 = y4;
					x5 = num142;
					goto IL_2fe5;
				}
				ex = new global::System.IndexOutOfRangeException("Invalid Vector3 index!");
				throw ex;
				IL_30e2:;
			}
			helper.Clear();
			helper.AddUIVertexTriangleStream(_vertexList);
		}
	}
}
