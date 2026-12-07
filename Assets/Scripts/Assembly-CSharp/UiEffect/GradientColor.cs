using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UiEffect
{
	[global::UnityEngine.AddComponentMenu("UI/Effects/Gradient Color")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
	public class GradientColor : global::UnityEngine.UI.BaseMeshEffect
	{
		private const int ONE_TEXT_VERTEX = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_colorTop = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_colorBottom = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_colorLeft = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_colorRight = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_gradientOffsetVertical;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		private float m_gradientOffsetHorizontal;

		[global::UnityEngine.SerializeField]
		private bool m_splitTextGradient;

		public global::UnityEngine.Color colorTop
		{
			get
			{
				return m_colorTop;
			}
			set
			{
				float r = m_colorTop.r;
				float g = m_colorTop.g;
				float b = m_colorTop.b;
				float a = m_colorTop.a;
				if (!((a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f))
				{
					m_colorTop = value;
					Refresh();
				}
			}
		}

		public global::UnityEngine.Color colorBottom
		{
			get
			{
				return m_colorBottom;
			}
			set
			{
				float r = m_colorBottom.r;
				float g = m_colorBottom.g;
				float b = m_colorBottom.b;
				float a = m_colorBottom.a;
				if (!((a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f))
				{
					m_colorBottom = value;
					Refresh();
				}
			}
		}

		public global::UnityEngine.Color colorLeft
		{
			get
			{
				return m_colorLeft;
			}
			set
			{
				float r = m_colorLeft.r;
				float g = m_colorLeft.g;
				float b = m_colorLeft.b;
				float a = m_colorLeft.a;
				if (!((a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f))
				{
					m_colorLeft = value;
					Refresh();
				}
			}
		}

		public global::UnityEngine.Color colorRight
		{
			get
			{
				return m_colorRight;
			}
			set
			{
				float r = m_colorRight.r;
				float g = m_colorRight.g;
				float b = m_colorRight.b;
				float a = m_colorRight.a;
				if (!((a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f))
				{
					m_colorRight = value;
					Refresh();
				}
			}
		}

		public float gradientOffsetVertical
		{
			get
			{
				return m_gradientOffsetVertical;
			}
			set
			{
				if (m_gradientOffsetVertical != value)
				{
					float num4;
					if (!(value < -1f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = -1f;
					}
					m_gradientOffsetVertical = num4;
					Refresh();
				}
			}
		}

		public float gradientOffsetHorizontal
		{
			get
			{
				return m_gradientOffsetHorizontal;
			}
			set
			{
				if (m_gradientOffsetHorizontal != value)
				{
					float num4;
					if (!(value < -1f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = -1f;
					}
					m_gradientOffsetHorizontal = num4;
					Refresh();
				}
			}
		}

		public bool splitTextGradient
		{
			get
			{
				return m_splitTextGradient;
			}
			set
			{
				if (m_splitTextGradient != value)
				{
					m_splitTextGradient = value;
					Refresh();
				}
			}
		}

		public override void ModifyMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			if (IsActive())
			{
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = UiEffectListPool<global::UnityEngine.UIVertex>.Get();
				vh.GetUIVertexStream(list);
				ModifyVertices(list);
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
				UiEffectListPool<global::UnityEngine.UIVertex>.Release(list);
			}
		}

		private void ModifyVertices(global::System.Collections.Generic.List<global::UnityEngine.UIVertex> vList)
		{
			bool flag = IsActive();
			if (vList == null || !flag || vList.Count < 1)
			{
				return;
			}
			int num = 0;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			while (true)
			{
				if (num == 0 || ((uint)((int)((uint)(num * -1431655765) >> 1) | ((num & 1) << 31)) <= 715827882u && m_splitTextGradient))
				{
					global::UnityEngine.UIVertex uIVertex = vList[num];
					global::UnityEngine.UIVertex uIVertex2 = vList[num];
					global::UnityEngine.UIVertex uIVertex3 = vList[num];
					global::UnityEngine.UIVertex uIVertex4 = vList[num];
					int num6 = ((!m_splitTextGradient) ? vList.Count : (num + 6));
					float num7;
					float num8;
					if (num >= num6)
					{
						float y = uIVertex4.position.y;
						float y2 = uIVertex2.position.y;
						float x = uIVertex3.position.x;
						num5 = uIVertex.position.x;
						num7 = x;
						num4 = y2;
						num8 = y;
					}
					else
					{
						int num9 = num;
						float y3 = uIVertex4.position.y;
						float y4 = uIVertex2.position.y;
						float x2 = uIVertex3.position.x;
						num5 = uIVertex.position.x;
						num7 = x2;
						num4 = y4;
						num8 = y3;
						int num10 = num9;
						while (num10 < vList.Count)
						{
							global::UnityEngine.UIVertex uIVertex5 = vList[num10];
							if (num6 == num10 + 1)
							{
								float num11 = ((!(num8 > uIVertex5.position.y)) ? uIVertex5.position.y : num8);
								float num12 = ((!(num4 < uIVertex5.position.y)) ? uIVertex5.position.y : num4);
								float num13 = ((!(num7 > uIVertex5.position.x)) ? uIVertex5.position.x : num7);
								num5 = ((!(num5 < uIVertex5.position.x)) ? uIVertex5.position.x : num5);
								num7 = num13;
								num4 = num12;
								num8 = num11;
								break;
							}
							int num14 = num10 + 1;
							float num15 = ((!(num8 > uIVertex5.position.y)) ? uIVertex5.position.y : num8);
							float num16 = ((!(num4 < uIVertex5.position.y)) ? uIVertex5.position.y : num4);
							float num17 = ((!(num7 > uIVertex5.position.x)) ? uIVertex5.position.x : num7);
							num5 = ((!(num5 < uIVertex5.position.x)) ? uIVertex5.position.x : num5);
							num7 = num17;
							num4 = num16;
							num8 = num15;
							num10 = num14;
						}
					}
					num2 = num8 - num4;
					num3 = num7 - num5;
				}
				global::UnityEngine.UIVertex uIVertex6 = vList[num];
				global::UnityEngine.Color color = m_colorBottom;
				global::UnityEngine.Color color2 = m_colorTop;
				float num18 = ((num2 > 0f) ? ((uIVertex6.position.y - num4) / num2) : 0f);
				float num19 = m_gradientOffsetVertical;
				global::UnityEngine.Color color3 = m_colorLeft;
				global::UnityEngine.Color color4 = m_colorRight;
				float num20 = ((num3 > 0f) ? ((uIVertex6.position.x - num5) / num3) : 0f);
				float num21 = m_gradientOffsetHorizontal;
				global::UnityEngine.Color color5 = default;
				float num22 = (float)(uint)((uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) & 0xFF) / 255f;
				float r = color.r;
				float num23 = color2.r - color.r;
				float num29;
				if (!(num18 + num19 < 0f))
				{
					float num24 = num18 + num19;
					float num25 = 1f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
				}
				else
				{
					num29 = 0f;
				}
				float num30 = num22 * (r + num23 * num29);
				float r2 = color3.r;
				float num31 = color4.r - color3.r;
				float num37;
				if (!(num20 + num21 < 0f))
				{
					float num32 = num20 + num21;
					float num33 = 1f;
					float num34 = num32;
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					num37 = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 < num33)) ? num33 : num34))))));
				}
				else
				{
					num37 = 0f;
				}
				color5.r = num30 * (r2 + num31 * num37);
				float num38 = (float)(((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 8) & 0xFF) / 255f;
				float g = color.g;
				float num39 = color2.g - color.g;
				float num45;
				if (!(num18 + num19 < 0f))
				{
					float num40 = num18 + num19;
					float num41 = 1f;
					float num42 = num40;
					uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
					uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
					num45 = ((num42 == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | num44)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : ((!(num42 < num41)) ? num41 : num42))))));
				}
				else
				{
					num45 = 0f;
				}
				float num46 = num38 * (g + num39 * num45);
				float g2 = color3.g;
				float num47 = color4.g - color3.g;
				float num53;
				if (!(num20 + num21 < 0f))
				{
					float num48 = num20 + num21;
					float num49 = 1f;
					float num50 = num48;
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
					uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
				}
				else
				{
					num53 = 0f;
				}
				color5.g = num46 * (g2 + num47 * num53);
				float num54 = (float)(((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 16) & 0xFF) / 255f;
				float b = color.b;
				float num55 = color2.b - color.b;
				float num61;
				if (!(num18 + num19 < 0f))
				{
					float num56 = num18 + num19;
					float num57 = 1f;
					float num58 = num56;
					uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
					uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
					num61 = ((num58 == num57) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | num60)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : ((!(num58 < num57)) ? num57 : num58))))));
				}
				else
				{
					num61 = 0f;
				}
				float num62 = num54 * (b + num55 * num61);
				float b2 = color3.b;
				float num63 = color4.b - color3.b;
				float num69;
				if (!(num20 + num21 < 0f))
				{
					float num64 = num20 + num21;
					float num65 = 1f;
					float num66 = num64;
					uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
					uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
					num69 = ((num66 == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(num66 < num65)) ? num65 : num66))))));
				}
				else
				{
					num69 = 0f;
				}
				color5.b = num62 * (b2 + num63 * num69);
				float num70 = (float)((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 24) / 255f;
				float a = color.a;
				float num71 = color2.a - color.a;
				float num77;
				if (!(num18 + num19 < 0f))
				{
					float num72 = num18 + num19;
					float num73 = 1f;
					float num74 = num72;
					uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
					uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
					num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 < num73)) ? num73 : num74))))));
				}
				else
				{
					num77 = 0f;
				}
				float num78 = num70 * (a + num71 * num77);
				float a2 = color3.a;
				float num79 = color4.a - color3.a;
				float num85;
				if (!(num20 + num21 < 0f))
				{
					float num80 = num20 + num21;
					float num81 = 1f;
					float num82 = num80;
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
					uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					num85 = ((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : ((!(num82 < num81)) ? num81 : num82))))));
				}
				else
				{
					num85 = 0f;
				}
				color5.a = num78 * (a2 + num79 * num85);
				global::UnityEngine.Color32 color6 = color5;
				vList[num] = new global::UnityEngine.UIVertex
				{
					position = uIVertex6.position,
					normal = uIVertex6.normal,
					tangent = uIVertex6.tangent,
					color = color6,
					uv0 = uIVertex6.uv0,
					uv1 = uIVertex6.uv1,
					uv2 = uIVertex6.uv2,
					uv3 = uIVertex6.uv3
				};
				if (num + 1 >= vList.Count)
				{
					break;
				}
				num++;
			}
		}

		private void Refresh()
		{
			if (graphic != null)
			{
				graphic.SetVerticesDirty();
			}
		}
	}
}
