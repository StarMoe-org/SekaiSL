using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI.Book
{
	public class UITessellator : global::UnityEngine.UI.BaseMeshEffect
	{
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		[global::UnityEngine.SerializeField]
		private int Level = 2;

		public override void ModifyMesh(global::UnityEngine.UI.VertexHelper vh)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list2 = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
			vh.GetUIVertexStream(list);
			if (list.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					list2.AddRange(TessellateTriangleStream(list[num], list[num + 1], list[num + 2], Level));
					if (num + 3 >= list.Count)
					{
						break;
					}
					num += 3;
				}
				vh.Clear();
				vh.AddUIVertexTriangleStream(list2);
			}
			else
			{
				vh.Clear();
				vh.AddUIVertexTriangleStream(list2);
			}
		}

		private global::System.Collections.Generic.List<global::UnityEngine.UIVertex> TessellateTriangleStream(global::UnityEngine.UIVertex a, global::UnityEngine.UIVertex b, global::UnityEngine.UIVertex c, int depth)
		{
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list2;
			if (depth > 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = TessellateTriangle(a, b, c);
				list2 = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
				if (list.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						list2.AddRange(TessellateTriangleStream(list[num], list[num + 1], list[num + 2], depth + -1));
						if (num + 3 >= list.Count)
						{
							break;
						}
						num += 3;
					}
				}
			}
			else
			{
				list2 = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
				list2.Add(a);
				list2.Add(b);
				list2.Add(c);
			}
			return list2;
		}

		private global::System.Collections.Generic.List<global::UnityEngine.UIVertex> TessellateTriangle(global::UnityEngine.UIVertex a, global::UnityEngine.UIVertex b, global::UnityEngine.UIVertex c)
		{
			global::UnityEngine.UIVertex item = Lerp(a, b, 0.5f);
			global::UnityEngine.UIVertex item2 = Lerp(b, c, 0.5f);
			global::UnityEngine.UIVertex item3 = Lerp(c, a, 0.5f);
			global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
			list.Add(a);
			list.Add(item);
			list.Add(item3);
			list.Add(item);
			list.Add(item2);
			list.Add(item3);
			list.Add(item);
			list.Add(b);
			list.Add(item2);
			list.Add(item3);
			list.Add(item2);
			list.Add(c);
			return list;
		}

		private global::UnityEngine.UIVertex Lerp(global::UnityEngine.UIVertex a, global::UnityEngine.UIVertex b, float t)
		{
			global::UnityEngine.Color color = default;
			float num = (float)(uint)((a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) & 0xFF) / 255f;
			float num2 = (float)(uint)((b.color.r | (b.color.g << 8) | (b.color.b << 16) | (b.color.a << 24)) & 0xFF) / 255f - (float)(uint)((a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) & 0xFF) / 255f;
			float num6;
			if (!(t < 0f))
			{
				float num3 = 1f;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				num6 = ((t == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(t < num3)) ? num3 : t))))));
			}
			else
			{
				num6 = 0f;
			}
			color.r = num + num2 * num6;
			float num7 = (float)(((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 8) & 0xFF) / 255f;
			float num8 = (float)(((uint)(b.color.r | (b.color.g << 8) | (b.color.b << 16) | (b.color.a << 24)) >> 8) & 0xFF) / 255f - (float)(((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 8) & 0xFF) / 255f;
			float num12;
			if (!(t < 0f))
			{
				float num9 = 1f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num12 = ((t == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(t < num9)) ? num9 : t))))));
			}
			else
			{
				num12 = 0f;
			}
			color.g = num7 + num8 * num12;
			float num13 = (float)(((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 16) & 0xFF) / 255f;
			float num14 = (float)(((uint)(b.color.r | (b.color.g << 8) | (b.color.b << 16) | (b.color.a << 24)) >> 16) & 0xFF) / 255f - (float)(((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 16) & 0xFF) / 255f;
			float num18;
			if (!(t < 0f))
			{
				float num15 = 1f;
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num18 = ((t == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(t < num15)) ? num15 : t))))));
			}
			else
			{
				num18 = 0f;
			}
			color.b = num13 + num14 * num18;
			float num19 = (float)((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 24) / 255f;
			float num20 = (float)((uint)(b.color.r | (b.color.g << 8) | (b.color.b << 16) | (b.color.a << 24)) >> 24) / 255f - (float)((uint)(a.color.r | (a.color.g << 8) | (a.color.b << 16) | (a.color.a << 24)) >> 24) / 255f;
			float num24;
			if (!(t < 0f))
			{
				float num21 = 1f;
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num24 = ((t == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(t < num21)) ? num21 : t))))));
			}
			else
			{
				num24 = 0f;
			}
			color.a = num19 + num20 * num24;
			global::UnityEngine.Color32 color2 = color;
			global::UnityEngine.UIVertex result = default;
			ref global::UnityEngine.Vector3 position = ref result.position;
			float x = a.position.x;
			float num25 = b.position.x - a.position.x;
			float num29;
			if (!(t < 0f))
			{
				float num26 = 1f;
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num29 = ((t == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(t < num26)) ? num26 : t))))));
			}
			else
			{
				num29 = 0f;
			}
			position.x = x + num25 * num29;
			ref global::UnityEngine.Vector3 position2 = ref result.position;
			float y = a.position.y;
			float num30 = b.position.y - a.position.y;
			float num34;
			if (!(t < 0f))
			{
				float num31 = 1f;
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				num34 = ((t == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(t < num31)) ? num31 : t))))));
			}
			else
			{
				num34 = 0f;
			}
			position2.y = y + num30 * num34;
			ref global::UnityEngine.Vector3 position3 = ref result.position;
			float z = a.position.z;
			float num35 = b.position.z - a.position.z;
			float num39;
			if (!(t < 0f))
			{
				float num36 = 1f;
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
				num39 = ((t == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | num38)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : ((!(t < num36)) ? num36 : t))))));
			}
			else
			{
				num39 = 0f;
			}
			position3.z = z + num35 * num39;
			ref global::UnityEngine.Vector3 normal = ref result.normal;
			float x2 = a.normal.x;
			float num40 = b.normal.x - a.normal.x;
			float num44;
			if (!(t < 0f))
			{
				float num41 = 1f;
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
				num44 = ((t == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(t < num41)) ? num41 : t))))));
			}
			else
			{
				num44 = 0f;
			}
			normal.x = x2 + num40 * num44;
			ref global::UnityEngine.Vector3 normal2 = ref result.normal;
			float y2 = a.normal.y;
			float num45 = b.normal.y - a.normal.y;
			float num49;
			if (!(t < 0f))
			{
				float num46 = 1f;
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				num49 = ((t == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(t < num46)) ? num46 : t))))));
			}
			else
			{
				num49 = 0f;
			}
			normal2.y = y2 + num45 * num49;
			ref global::UnityEngine.Vector3 normal3 = ref result.normal;
			float z2 = a.normal.z;
			float num50 = b.normal.z - a.normal.z;
			float num54;
			if (!(t < 0f))
			{
				float num51 = 1f;
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				num54 = ((t == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : ((!(t < num51)) ? num51 : t))))));
			}
			else
			{
				num54 = 0f;
			}
			normal3.z = z2 + num50 * num54;
			ref global::UnityEngine.Vector4 tangent = ref result.tangent;
			float x3 = a.tangent.x;
			float num55 = b.tangent.x - a.tangent.x;
			float num59;
			if (!(t < 0f))
			{
				float num56 = 1f;
				uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
				num59 = ((t == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(t < num56)) ? num56 : t))))));
			}
			else
			{
				num59 = 0f;
			}
			tangent.x = x3 + num55 * num59;
			ref global::UnityEngine.Vector4 tangent2 = ref result.tangent;
			float y3 = a.tangent.y;
			float num60 = b.tangent.y - a.tangent.y;
			float num64;
			if (!(t < 0f))
			{
				float num61 = 1f;
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				num64 = ((t == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(t < num61)) ? num61 : t))))));
			}
			else
			{
				num64 = 0f;
			}
			tangent2.y = y3 + num60 * num64;
			ref global::UnityEngine.Vector4 tangent3 = ref result.tangent;
			float z3 = a.tangent.z;
			float num68;
			if (!(t < 0f))
			{
				float num65 = 1f;
				uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(num65);
				num68 = ((t == num65) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | num67)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : ((!(t < num65)) ? num65 : t))))));
			}
			else
			{
				num68 = 0f;
			}
			tangent3.z = z3 + num68 * (b.tangent.z - a.tangent.z);
			result.color = color2;
			ref global::UnityEngine.Vector4 uv = ref result.uv0;
			float x4 = a.uv0.x;
			float num69 = b.uv0.x - a.uv0.x;
			float num73;
			if (!(t < 0f))
			{
				float num70 = 1f;
				uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
				num73 = ((t == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : ((!(t < num70)) ? num70 : t))))));
			}
			else
			{
				num73 = 0f;
			}
			uv.x = x4 + num69 * num73;
			ref global::UnityEngine.Vector4 uv2 = ref result.uv0;
			float y4 = a.uv0.y;
			float num74 = b.uv0.y - a.uv0.y;
			float num78;
			if (!(t < 0f))
			{
				float num75 = 1f;
				uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
				num78 = ((t == num75) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(t < num75)) ? num75 : t))))));
			}
			else
			{
				num78 = 0f;
			}
			uv2.y = y4 + num74 * num78;
			ref global::UnityEngine.Vector4 uv3 = ref result.uv1;
			float x5 = a.uv1.x;
			float num79 = b.uv1.x - a.uv1.x;
			float num83;
			if (!(t < 0f))
			{
				float num80 = 1f;
				uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
				num83 = ((t == num80) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(t < num80)) ? num80 : t))))));
			}
			else
			{
				num83 = 0f;
			}
			uv3.x = x5 + num79 * num83;
			ref global::UnityEngine.Vector4 uv4 = ref result.uv1;
			float y5 = a.uv1.y;
			float num84 = b.uv1.y - a.uv1.y;
			float num88;
			if (!(t < 0f))
			{
				float num85 = 1f;
				uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
				num88 = ((t == num85) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(t < num85)) ? num85 : t))))));
			}
			else
			{
				num88 = 0f;
			}
			uv4.y = y5 + num84 * num88;
			ref global::UnityEngine.Vector4 uv5 = ref result.uv2;
			float x6 = a.uv2.x;
			float num89 = b.uv2.x - a.uv2.x;
			float num93;
			if (!(t < 0f))
			{
				float num90 = 1f;
				uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
				num93 = ((t == num90) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | num92)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : ((!(t < num90)) ? num90 : t))))));
			}
			else
			{
				num93 = 0f;
			}
			uv5.x = x6 + num89 * num93;
			ref global::UnityEngine.Vector4 uv6 = ref result.uv2;
			float y6 = a.uv2.y;
			float num94 = b.uv2.y - a.uv2.y;
			float num98;
			if (!(t < 0f))
			{
				float num95 = 1f;
				uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
				num98 = ((t == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : ((!(t < num95)) ? num95 : t))))));
			}
			else
			{
				num98 = 0f;
			}
			uv6.y = y6 + num94 * num98;
			ref global::UnityEngine.Vector4 uv7 = ref result.uv3;
			float x7 = a.uv3.x;
			float num99 = b.uv3.x - a.uv3.x;
			float num103;
			if (!(t < 0f))
			{
				float num100 = 1f;
				uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
				num103 = ((t == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | num102)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : ((!(t < num100)) ? num100 : t))))));
			}
			else
			{
				num103 = 0f;
			}
			uv7.x = x7 + num99 * num103;
			ref global::UnityEngine.Vector4 uv8 = ref result.uv3;
			float y7 = a.uv3.y;
			float num104 = b.uv3.y - a.uv3.y;
			float num108;
			if (!(t < 0f))
			{
				float num105 = 1f;
				uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
				uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
				num108 = ((t == num105) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | num107)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : ((!(t < num105)) ? num105 : t))))));
			}
			else
			{
				num108 = 0f;
			}
			uv8.y = y7 + num104 * num108;
			return result;
		}
	}
}
