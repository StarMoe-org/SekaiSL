using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UiEffect
{
	[global::UnityEngine.AddComponentMenu("UI/Effects/Gradient Alpha")]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
	public class GradientAlpha : global::UnityEngine.UI.BaseMeshEffect
	{
		private const int ONE_TEXT_VERTEX = 6;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_alphaTop = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_alphaBottom = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_alphaLeft = 1f;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_alphaRight = 1f;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_gradientOffsetVertical;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		[global::UnityEngine.SerializeField]
		private float m_gradientOffsetHorizontal;

		[global::UnityEngine.SerializeField]
		private bool m_splitTextGradient;

		public float alphaTop
		{
			get
			{
				return m_alphaTop;
			}
			set
			{
				if (m_alphaTop != value)
				{
					float num4;
					if (!(value < 0f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = 0f;
					}
					m_alphaTop = num4;
					Refresh();
				}
			}
		}

		public float alphaBottom
		{
			get
			{
				return m_alphaBottom;
			}
			set
			{
				if (m_alphaBottom != value)
				{
					float num4;
					if (!(value < 0f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = 0f;
					}
					m_alphaBottom = num4;
					Refresh();
				}
			}
		}

		public float alphaLeft
		{
			get
			{
				return m_alphaLeft;
			}
			set
			{
				if (m_alphaLeft != value)
				{
					float num4;
					if (!(value < 0f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = 0f;
					}
					m_alphaLeft = num4;
					Refresh();
				}
			}
		}

		public float alphaRight
		{
			get
			{
				return m_alphaRight;
			}
			set
			{
				if (m_alphaRight != value)
				{
					float num4;
					if (!(value < 0f))
					{
						float num = 1f;
						uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
						num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
					}
					else
					{
						num4 = 0f;
					}
					m_alphaRight = num4;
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
				float num18 = m_alphaTop;
				float num19 = m_alphaBottom;
				float num20 = ((num2 > 0f) ? ((uIVertex6.position.y - num4) / num2) : 0f);
				float num21 = m_alphaRight;
				float num22 = m_gradientOffsetVertical;
				float num23 = m_alphaLeft;
				float num24 = ((num3 > 0f) ? ((uIVertex6.position.x - num5) / num3) : 0f);
				float num25 = m_gradientOffsetHorizontal;
				int index = num;
				global::UnityEngine.UIVertex value = new global::UnityEngine.UIVertex
				{
					position = uIVertex6.position,
					normal = uIVertex6.normal,
					tangent = uIVertex6.tangent,
					color = 
					{
						r = (byte)((uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) & 0xFF),
						g = (byte)(((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 8) & 0xFF),
						b = (byte)(((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 16) & 0xFF)
					}
				};
				ref global::UnityEngine.Color32 color = ref value.color;
				float num26 = (float)((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 24) / 255f;
				float num27 = num18 - num19;
				float num33;
				if (!(num20 + num22 < 0f))
				{
					float num28 = num20 + num22;
					float num29 = 1f;
					float num30 = num28;
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
					uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num33 = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 < num29)) ? num29 : num30))))));
				}
				else
				{
					num33 = 0f;
				}
				float num34 = num26 * (num19 + num27 * num33);
				float num35 = num21 - num23;
				float num41;
				if (!(num24 + num25 < 0f))
				{
					float num36 = num24 + num25;
					float num37 = 1f;
					float num38 = num36;
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
				}
				else
				{
					num41 = 0f;
				}
				float num63;
				if (!(num34 * (num23 + num35 * num41) < 0f))
				{
					float num42 = (float)((uint)(uIVertex6.color.r | (uIVertex6.color.g << 8) | (uIVertex6.color.b << 16) | (uIVertex6.color.a << 24)) >> 24) / 255f;
					float num43 = num18 - num19;
					float num49;
					if (!(num20 + num22 < 0f))
					{
						float num44 = num20 + num22;
						float num45 = 1f;
						float num46 = num44;
						uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
						uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
						num49 = ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 < num45)) ? num45 : num46))))));
					}
					else
					{
						num49 = 0f;
					}
					float num50 = num42 * (num19 + num43 * num49);
					float num51 = num21 - num23;
					float num57;
					if (!(num24 + num25 < 0f))
					{
						float num52 = num24 + num25;
						float num53 = 1f;
						float num54 = num52;
						uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
						uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
						num57 = ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 < num53)) ? num53 : num54))))));
					}
					else
					{
						num57 = 0f;
					}
					float num58 = num50 * (num23 + num51 * num57);
					float num59 = 1f;
					float num60 = num58;
					uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
					uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
					num63 = ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 < num59)) ? num59 : num60)))))) * 255f;
				}
				else
				{
					num63 = 0f;
				}
				float num64 = num63;
				color.a = (byte)(((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0) & 0xFF);
				value.uv0 = uIVertex6.uv0;
				value.uv1 = uIVertex6.uv1;
				value.uv2 = uIVertex6.uv2;
				value.uv3 = uIVertex6.uv3;
				vList[index] = value;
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
