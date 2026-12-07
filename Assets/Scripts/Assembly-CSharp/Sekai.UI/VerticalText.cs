using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Text))]
	public class VerticalText : global::UnityEngine.EventSystems.UIBehaviour, global::UnityEngine.UI.IMeshModifier
	{
		[global::System.SerializableAttribute]
		internal class CahracterOffsetInfo
		{
			public char target;

			public global::UnityEngine.Vector2 offset;

			public float angle;

			public CahracterOffsetInfo(char target, global::UnityEngine.Vector2 offset, float angle)
			{
				this.target = target;
				this.offset = offset;
				this.angle = angle;
			}
		}

		private const int VERTEX_COUNT_PER_CHAR = 6;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Text text;

		[global::UnityEngine.SerializeField]
		private bool ignoreAlphabetOrDigit = true;

		private string noEscapeStr = string.Empty;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.VerticalText.CahracterOffsetInfo> offsetInfo = new global::System.Collections.Generic.List<global::Sekai.UI.VerticalText.CahracterOffsetInfo>
		{
			new CahracterOffsetInfo('ゃ', new global::UnityEngine.Vector2
			{
				y = 3f
			}, 0f),
			new CahracterOffsetInfo('ゅ', new global::UnityEngine.Vector2
			{
				y = 3f
			}, 0f),
			new CahracterOffsetInfo('ょ', new global::UnityEngine.Vector2
			{
				y = 3f
			}, 0f),
			new CahracterOffsetInfo('っ', new global::UnityEngine.Vector2
			{
				y = 3f
			}, 0f),
			new CahracterOffsetInfo('、', new global::UnityEngine.Vector2
			{
				y = 8f
			}, 90f)
		};

		[global::UnityEngine.SerializeField]
		private char[] ignoreCharList = new char[8] { '[', ']', '「', '」', 'ー', '。', '、', ',' };

		public string Text
		{
			get
			{
				return text.text;
			}
			set
			{
				text.text = value;
				UpdateNoEscapeStr();
			}
		}

		public void SetIgnoreChars(char[] chars)
		{
			ignoreCharList = chars;
		}

		public void SetIgnoreChars(string str)
		{
			ignoreCharList = str.ToCharArray();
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
				ModifyVertices(list);
				verts.Clear();
				verts.AddUIVertexTriangleStream(list);
			}
		}

		private void ModifyVertices(global::System.Collections.Generic.List<global::UnityEngine.UIVertex> vertexList)
		{
			if (vertexList.Count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				int num2 = (int)((ulong)(num * 715827883L) >> 32) + (int)((ulong)(num * 715827883L) >> 63);
				int charIndex = num2;
				if (noEscapeStr.Length > num2)
				{
					global::UnityEngine.UIVertex uIVertex = vertexList[num];
					global::UnityEngine.UIVertex uIVertex2 = vertexList[num + 3];
					int num3 = 0;
					global::System.Predicate<global::Sekai.UI.VerticalText.CahracterOffsetInfo> predicate2 = default;
					while (true)
					{
						global::UnityEngine.UIVertex uIVertex3 = vertexList[num + num3];
						float z;
						float num4;
						float num5;
						if (IgnoreRotate(noEscapeStr[charIndex]))
						{
							float x = uIVertex3.position.x;
							float y = uIVertex3.position.y;
							z = uIVertex3.position.z;
							num4 = y;
							num5 = x;
						}
						else
						{
							float num6 = uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f + (-4.371139E-08f * (uIVertex3.position.x - (uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f)) - (uIVertex3.position.y - (uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f)));
							float num7 = uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f + (uIVertex3.position.x - (uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f) + -4.371139E-08f * (uIVertex3.position.y - (uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f)));
							z = 0f;
							num4 = num7;
							num5 = num6;
						}
						global::System.Predicate<global::Sekai.UI.VerticalText.CahracterOffsetInfo> predicate = predicate2;
						global::System.Collections.Generic.List<global::Sekai.UI.VerticalText.CahracterOffsetInfo> list = offsetInfo;
						if (predicate == null)
						{
							predicate = (predicate2 = (CahracterOffsetInfo cahracterOffsetInfo2) =>
							{
								string text = noEscapeStr;
								return cahracterOffsetInfo2.target == text[charIndex];
							});
						}
						int num8 = list.FindIndex(predicate);
						if ((uint)num8 >> 31 << 31 == 0)
						{
							float num9 = global::ReSekai.Decompiler.NativeImports.cosf(offsetInfo[num8].angle * ((float)3.141592653589793 / 180f));
							float num10 = global::ReSekai.Decompiler.NativeImports.sinf(offsetInfo[num8].angle * ((float)3.141592653589793 / 180f));
							float num11 = global::ReSekai.Decompiler.NativeImports.sinf(offsetInfo[num8].angle * ((float)3.141592653589793 / 180f));
							float num12 = global::ReSekai.Decompiler.NativeImports.cosf(offsetInfo[num8].angle * ((float)3.141592653589793 / 180f));
							CahracterOffsetInfo cahracterOffsetInfo = offsetInfo[num8];
							float x2 = cahracterOffsetInfo.offset.x;
							float y2 = cahracterOffsetInfo.offset.y;
							float num13 = uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f + ((num5 - (uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f)) * num9 - (num4 - (uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f)) * num10) + x2;
							float num14 = uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f + ((num5 - (uIVertex.position.x + (uIVertex2.position.x - uIVertex.position.x) * 0.5f)) * num11 + (num4 - (uIVertex.position.y + (uIVertex2.position.y - uIVertex.position.y) * 0.5f)) * num12) + y2;
							z = 0f;
							num4 = num14;
							num5 = num13;
						}
						global::UnityEngine.UIVertex value = uIVertex3;
						value.position = new global::UnityEngine.Vector3
						{
							x = num5,
							y = num4,
							z = z
						};
						vertexList[num + num3] = value;
						if (num3 + 1 == 6)
						{
							break;
						}
						num3++;
					}
				}
				if (num + 6 >= vertexList.Count)
				{
					break;
				}
				num += 6;
			}
		}

		private bool IgnoreRotate(char target)
		{
			char target2 = target;
			if (!target.IsHiragana())
			{
				if (target2.IsKatakana())
				{
					return false;
				}
				if (target2.IsKanji())
				{
					return false;
				}
				if (ignoreAlphabetOrDigit)
				{
					return true;
				}
				return ignoreCharList.Any((char x) => target2 == x);
			}
			return false;
		}

		private void UpdateNoEscapeStr()
		{
			noEscapeStr = text.text.Replace("\n", string.Empty).Replace("\r", string.Empty).Replace(" ", string.Empty);
			text.SetVerticesDirty();
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			UpdateNoEscapeStr();
		}
	}
}
