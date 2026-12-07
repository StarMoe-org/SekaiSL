using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UiEffect
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
	[global::UnityEngine.AddComponentMenu("UI/Effects/Blend Color")]
	public class BlendColor : global::UnityEngine.UI.BaseMeshEffect
	{
		public enum BlendMode
		{
			Multiply,
			Additive,
			Subtractive,
			Override
		}

		[global::UnityEngine.SerializeField]
		private BlendMode m_blendMode;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color m_color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public BlendMode blendMode
		{
			get
			{
				return m_blendMode;
			}
			set
			{
				if (m_blendMode != value)
				{
					m_blendMode = value;
					Refresh();
				}
			}
		}

		public global::UnityEngine.Color color
		{
			get
			{
				return m_color;
			}
			set
			{
				float r = m_color.r;
				float g = m_color.g;
				float b = m_color.b;
				float a = m_color.a;
				if (!((a - value.a) * (a - value.a) + ((b - value.b) * (b - value.b) + ((r - value.r) * (r - value.r) + (g - value.g) * (g - value.g))) < 9.9999994E-11f))
				{
					m_color = value;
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
			while (true)
			{
				global::UnityEngine.UIVertex uIVertex = vList[num];
				BlendMode blendMode = m_blendMode;
				byte b3;
				byte g;
				byte r;
				if ((uint)blendMode <= 3u)
				{
					global::UnityEngine.Color color2;
					switch (blendMode)
					{
					case BlendMode.Override:
						color2 = m_color;
						break;
					case BlendMode.Subtractive:
					{
						global::UnityEngine.Color color4 = m_color;
						color2 = new global::UnityEngine.Color
						{
							r = (float)(uint)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF) / 255f - color4.r,
							g = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF) / 255f - color4.g,
							b = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF) / 255f - color4.b,
							a = (float)((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 24) / 255f - color4.a
						};
						break;
					}
					case BlendMode.Additive:
					{
						global::UnityEngine.Color color3 = m_color;
						color2 = new global::UnityEngine.Color
						{
							r = (float)(uint)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF) / 255f + color3.r,
							g = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF) / 255f + color3.g,
							b = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF) / 255f + color3.b,
							a = (float)((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 24) / 255f + color3.a
						};
						break;
					}
					default:
					{
						global::UnityEngine.Color color = m_color;
						color2 = new global::UnityEngine.Color
						{
							r = (float)(uint)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF) / 255f * color.r,
							g = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF) / 255f * color.g,
							b = (float)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF) / 255f * color.b,
							a = (float)((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 24) / 255f * color.a
						};
						break;
					}
					}
					global::UnityEngine.Color32 color5 = color2;
					int num2 = (color5.r | (color5.g << 8) | (color5.b << 16) | (color5.a << 24)) & 0xFFFFFF;
					byte b = (byte)((color5.r | (color5.g << 8) | (color5.b << 16) | (color5.a << 24)) & 0xFF);
					byte b2 = (byte)(((uint)(color5.r | (color5.g << 8) | (color5.b << 16) | (color5.a << 24)) >> 8) & 0xFF);
					b3 = (byte)(((uint)(color5.r | (color5.g << 8) | (color5.b << 16) | (color5.a << 24)) >> 16) & 0xFF);
					g = b2;
					r = b;
					int num3 = num2;
				}
				else
				{
					int num4 = (uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFFFFFF;
					byte b4 = (byte)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF);
					byte b5 = (byte)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF);
					b3 = (byte)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF);
					g = b5;
					r = b4;
					int num3 = num4;
				}
				vList[num] = new global::UnityEngine.UIVertex
				{
					position = uIVertex.position,
					normal = uIVertex.normal,
					tangent = uIVertex.tangent,
					color = 
					{
						r = r,
						g = g,
						b = b3,
						a = (byte)((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 24)
					},
					uv0 = uIVertex.uv0,
					uv1 = uIVertex.uv1,
					uv2 = uIVertex.uv2,
					uv3 = uIVertex.uv3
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
