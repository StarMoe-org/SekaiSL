using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace UnityEngine.UI
{
	[global::UnityEngine.AddComponentMenu("UI/Effects/Letter Spacing", 15)]
	public class LetterSpacing : BaseMeshEffect
	{
		private const string SupportedTagRegexPattersn = "<b>|</b>|<i>|</i>|<size=.*?>|</size>|<color=.*?>|</color>|<material=.*?>|</material>";

		[global::UnityEngine.SerializeField]
		private bool useRichText;

		[global::UnityEngine.SerializeField]
		private float m_spacing;

		public float spacing
		{
			get
			{
				return m_spacing;
			}
			set
			{
				if (m_spacing != value)
				{
					m_spacing = value;
					if (graphic != null)
					{
						graphic.SetVerticesDirty();
					}
				}
			}
		}

		protected LetterSpacing()
		{
		}

		public override void ModifyMesh(VertexHelper vh)
		{
			if (IsActive())
			{
				global::System.Collections.Generic.List<global::UnityEngine.UIVertex> list = new global::System.Collections.Generic.List<global::UnityEngine.UIVertex>();
				vh.GetUIVertexStream(list);
				ModifyVertices(list);
				vh.Clear();
				vh.AddUIVertexTriangleStream(list);
			}
		}

		public void ModifyVertices(global::System.Collections.Generic.List<global::UnityEngine.UIVertex> verts)
		{
			if (!IsActive())
			{
				return;
			}
			Text component = GetComponent<Text>();
			string text = component.text;
			global::System.Collections.Generic.IList<global::UnityEngine.UILineInfo> lines = component.cachedTextGenerator.lines;
			int count = lines.Count;
			if (count + -1 >= 1)
			{
				int num = count + -1;
				while (true)
				{
					text = text.Insert(lines[num].startCharIdx, "\n").Remove(lines[num].startCharIdx + -1, 1);
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
			}
			string[] array = text.Split('\n');
			if (component == null)
			{
				global::UnityEngine.Debug.LogWarning("LetterSpacing: Missing Text component");
				return;
			}
			float num2 = m_spacing;
			int fontSize = component.fontSize;
			bool flag = !useRichText || !component.supportRichText;
			global::UnityEngine.TextAnchor alignment = component.alignment;
			int value = (((uint)(alignment + -1) <= 7u) ? ((alignment + -1 == global::UnityEngine.TextAnchor.UpperLeft) ? 1056964608 : ((alignment + -1 == global::UnityEngine.TextAnchor.UpperCenter) ? 1065353216 : ((alignment + -1 != global::UnityEngine.TextAnchor.UpperRight) ? ((alignment + -1 == global::UnityEngine.TextAnchor.MiddleLeft) ? 1056964608 : ((alignment + -1 == global::UnityEngine.TextAnchor.MiddleCenter) ? 1065353216 : ((alignment + -1 != global::UnityEngine.TextAnchor.MiddleRight) ? ((alignment + -1 != global::UnityEngine.TextAnchor.LowerLeft) ? 1065353216 : 1056964608) : 0))) : 0))) : 0);
			if (array.Length < 1)
			{
				return;
			}
			int num3 = 0;
			int num4 = 0;
			long num5 = 0L;
			global::System.Text.RegularExpressions.Match match = null;
			global::System.Collections.IEnumerator enumerator = null;
			while (true)
			{
				string text2 = array[num3];
				int num6 = text2.Length;
				if (!flag)
				{
					enumerator = GetRegexMatchedTagCollection(text2, out var lineLengthWithoutTags);
					if (enumerator.MoveNext())
					{
						object current = enumerator.Current;
						if (current == null)
						{
							num6 = lineLengthWithoutTags;
							match = null;
						}
						else
						{
							bool flag2 = current is global::System.Text.RegularExpressions.Match;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
							match = current as global::System.Text.RegularExpressions.Match;
							if (!flag2)
							{
								throw new global::System.InvalidCastException();
							}
							num6 = lineLengthWithoutTags;
						}
					}
					else
					{
						num6 = lineLengthWithoutTags;
						match = null;
					}
				}
				if (text2.Length >= 1)
				{
					int num7 = 0;
					global::System.Collections.IEnumerator enumerator2 = enumerator;
					int num8 = 0;
					while (true)
					{
						if (!flag && match != null && match.Index == num7)
						{
							int length = match.Length;
							if (enumerator2.MoveNext())
							{
								object current2 = enumerator2.Current;
								if (current2 == null)
								{
									num7 = num7 + length + -1;
									match = null;
									num5 = (uint)(length + num4);
									num4 = length + num4;
									num8 += -1;
								}
								else
								{
									bool flag3 = current2 is global::System.Text.RegularExpressions.Match;
									if (!flag3)
									{
										throw new global::System.InvalidCastException();
									}
									match = current2 as global::System.Text.RegularExpressions.Match;
									if (!flag3)
									{
										throw new global::System.InvalidCastException();
									}
									num7 = num7 + length + -1;
									num5 = (uint)(length + num4);
									num4 = length + num4;
									num8 += -1;
								}
							}
							else
							{
								num7 = num7 + length + -1;
								match = null;
								num5 = (uint)(length + num4);
								num4 = length + num4;
								num8 += -1;
							}
						}
						else
						{
							if (num4 * 6 + 5 > verts.Count + -1)
							{
								return;
							}
							int index = 1 | ((((int)(num5 & 0x7FFFFFFFL) * 3) & 0x7FFFFFFF) << 1);
							global::UnityEngine.UIVertex uIVertex = verts[num4 * 6];
							global::UnityEngine.UIVertex uIVertex2 = verts[index];
							global::UnityEngine.UIVertex uIVertex3 = verts[num4 * 6 + 2];
							global::UnityEngine.UIVertex uIVertex4 = verts[num4 * 6 + 3];
							global::UnityEngine.UIVertex uIVertex5 = verts[num4 * 6 + 4];
							global::UnityEngine.UIVertex uIVertex6 = verts[num4 * 6 + 5];
							float x = global::UnityEngine.Vector3.right.x;
							float y = global::UnityEngine.Vector3.right.y;
							float z = global::UnityEngine.Vector3.right.z;
							global::UnityEngine.UIVertex value2 = uIVertex;
							value2.position = new global::UnityEngine.Vector3
							{
								x = uIVertex.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[num4 * 6] = value2;
							global::UnityEngine.UIVertex value3 = uIVertex2;
							value3.position = new global::UnityEngine.Vector3
							{
								x = uIVertex2.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex2.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex2.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[index] = value3;
							global::UnityEngine.UIVertex value4 = uIVertex3;
							value4.position = new global::UnityEngine.Vector3
							{
								x = uIVertex3.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex3.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex3.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[num4 * 6 + 2] = value4;
							global::UnityEngine.UIVertex value5 = uIVertex4;
							value5.position = new global::UnityEngine.Vector3
							{
								x = uIVertex4.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex4.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex4.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[num4 * 6 + 3] = value5;
							global::UnityEngine.UIVertex value6 = uIVertex5;
							value6.position = new global::UnityEngine.Vector3
							{
								x = uIVertex5.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex5.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex5.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[num4 * 6 + 4] = value6;
							global::UnityEngine.UIVertex value7 = uIVertex6;
							value7.position = new global::UnityEngine.Vector3
							{
								x = uIVertex6.position.x + x * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								y = uIVertex6.position.y + y * (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))),
								z = uIVertex6.position.z + (num2 * (float)fontSize / 100f * (float)num8 - global::System.BitConverter.Int32BitsToSingle(value) * (num2 * (float)fontSize / 100f * (float)(num6 + -1))) * z
							};
							verts[num4 * 6 + 5] = value7;
							enumerator2 = enumerator;
							num5 = (uint)(num4 + 1);
							num4++;
						}
						if (num7 + 1 >= text2.Length)
						{
							break;
						}
						num7++;
						num8++;
					}
					enumerator = enumerator2;
				}
				if (num3 + 1 >= array.Length)
				{
					break;
				}
				num3++;
				num5 = (uint)(num4 + 1);
				num4++;
			}
		}

		private global::System.Collections.IEnumerator GetRegexMatchedTagCollection(string line, out int lineLengthWithoutTags)
		{
			global::System.Text.RegularExpressions.MatchCollection matchCollection = global::System.Text.RegularExpressions.Regex.Matches(line, "<b>|</b>|<i>|</i>|<size=.*?>|</size>|<color=.*?>|</color>|<material=.*?>|</material>");
			lineLengthWithoutTags = 0;
			if (matchCollection.Count >= 1)
			{
				int num;
				{
					global::System.Collections.IEnumerator enumerator = matchCollection.GetEnumerator();
					try
					{
						num = 0;
						num = 0;
						while (enumerator.MoveNext())
						{
							num = ((global::System.Text.RegularExpressions.Match)enumerator.Current).Length + num;
						}
					}
					finally
					{
						global::System.IDisposable disposable = enumerator as global::System.IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				lineLengthWithoutTags = line.Length - num;
				return matchCollection.GetEnumerator();
			}
			lineLengthWithoutTags = line.Length - 0;
			return matchCollection.GetEnumerator();
		}
	}
}
