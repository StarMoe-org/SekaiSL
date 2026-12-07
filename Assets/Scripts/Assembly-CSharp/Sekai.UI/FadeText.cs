using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Text))]
	[global::UnityEngine.ExecuteInEditMode]
	public class FadeText : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.UI.IMeshModifier
	{
		private const int VERTEX_COUNT_PER_CHAR = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text text;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float progress = 1f;

		private float prevProgress = float.MinValue;

		public string Text
		{
			get
			{
				return text.text;
			}
			set
			{
				text.text = value;
			}
		}

		public void ModifyMesh(global::UnityEngine.Mesh mesh)
		{
		}

		public void ModifyMesh(global::UnityEngine.UI.VertexHelper verts)
		{
			if (IsActive())
			{
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
				verts.GetUIVertexStream(list);
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> stream = list;
				OnModifyInternal(ref stream);
				verts.Clear();
				verts.AddUIVertexTriangleStream(list);
			}
		}

		private void OnModifyInternal(ref global::System.Collections.Generic.List<global::UnityEngine.UIVertex> stream)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = stream;
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int num2 = (int)((ulong)((long)(uint)num * 2863311531L) >> 34) + 1;
				uint num3 = (uint)((int)((ulong)(count * 715827883L) >> 32) + (int)((ulong)(count * 715827883L) >> 63));
				global::UnityEngine.UIVertex uIVertex = list[num];
				float num4 = progress;
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list2 = stream;
				int index = num;
				global::UnityEngine.UIVertex value = new global::UnityEngine.UIVertex
				{
					position = uIVertex.position,
					normal = uIVertex.normal,
					tangent = uIVertex.tangent,
					color = 
					{
						r = (byte)((uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) & 0xFF),
						g = (byte)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 8) & 0xFF),
						b = (byte)(((uint)(uIVertex.color.r | (uIVertex.color.g << 8) | (uIVertex.color.b << 16) | (uIVertex.color.a << 24)) >> 16) & 0xFF)
					}
				};
				ref global::UnityEngine.Color32 color = ref value.color;
				float num10;
				if (!(num4 / (1f / (float)(int)num3 * (float)num2) < 0f))
				{
					float num5 = num4 / (1f / (float)(int)num3 * (float)num2);
					float num6 = 1f;
					float num7 = num5;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))))) * 255f;
				}
				else
				{
					num10 = 0f;
				}
				float num11 = num10;
				color.a = (byte)(((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0) & 0xFF);
				value.uv0 = uIVertex.uv0;
				value.uv1 = uIVertex.uv1;
				value.uv2 = uIVertex.uv2;
				value.uv3 = uIVertex.uv3;
				list2[index] = value;
				list = stream;
				if (num + 1 >= list.Count)
				{
					break;
				}
				num++;
			}
		}

		private void LateUpdate()
		{
			float num = progress;
			global::UnityEngine.UI.Text text = this.text;
			prevProgress = num;
			text.SetVerticesDirty();
		}
	}
}
