using System;
using ReSekai.Decompiler;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class FrictionFlickNoteView : FlickNoteView
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.SpriteRenderer centerIconRenderer;

		public new virtual void Move()
		{
			if (!(note.Progress <= 0f))
			{
				float progress = global::Sekai.Live.LiveConfig.GetNoteViewProgress(note.Progress);
				base.transform.localPosition = CalcNotePosition(ref progress);
				global::UnityEngine.Transform transform = base.transform;
				float y = global::UnityEngine.Vector3.one.y;
				float z = global::UnityEngine.Vector3.one.z;
				float x = global::UnityEngine.Vector3.one.x;
				transform.localScale = new global::UnityEngine.Vector3
				{
					x = progress * x,
					y = progress * y,
					z = progress * z
				};
				int laneStart = note.LaneStart;
				int laneEnd = note.LaneEnd;
				int laneEnd2 = note.LaneEnd;
				int laneStart2 = note.LaneStart;
				global::UnityEngine.Vector2[] array = judgmentPositions;
				global::UnityEngine.SpriteRenderer spriteRenderer = base.spriteRenderer;
				int num = array.Length;
				global::UnityEngine.Color color = spriteRenderer.color;
				base.spriteRenderer.color = new global::UnityEngine.Color
				{
					r = (((float)laneStart + (float)laneEnd) * 0.5f + 0.5f) / (float)num,
					g = ((float)laneEnd2 - (float)laneStart2 + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
				centerIconRenderer.color = new global::UnityEngine.Color
				{
					r = (((float)laneStart + (float)laneEnd) * 0.5f + 0.5f) / (float)num,
					g = ((float)laneEnd2 - (float)laneStart2 + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
				float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::Sekai.Live.MusicScore.CurrentFrameInfo.time * FlickNoteView.ScrollCount, 1f);
				global::UnityEngine.Transform transform2 = currentMoveRoot;
				float y2 = global::UnityEngine.Vector3.up.y;
				float z2 = global::UnityEngine.Vector3.up.z;
				float x2 = global::UnityEngine.Vector3.up.x;
				transform2.localPosition = new global::UnityEngine.Vector3
				{
					x = (((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f))) * x2,
					y = (((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f))) * y2,
					z = (((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f))) * z2
				};
				global::UnityEngine.SpriteRenderer spriteRenderer2 = currentArrow;
				global::UnityEngine.Color color2 = default;
				float num8;
				if (!(((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f < 0f))
				{
					float num3 = ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f;
					float num4 = 1f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5))))));
				}
				else
				{
					num8 = 0f;
				}
				float num9 = 0f;
				float num10 = num8;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				color2.r = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10)))))) * 0f + 1f;
				float num18;
				if (!(((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f < 0f))
				{
					float num13 = ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f;
					float num14 = 1f;
					float num15 = num13;
					uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
					uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
					num18 = ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 < num14)) ? num14 : num15))))));
				}
				else
				{
					num18 = 0f;
				}
				float num19 = 0f;
				float num20 = num18;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				color2.g = ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20)))))) * 0f + 1f;
				float num28;
				if (!(((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f < 0f))
				{
					float num23 = ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f;
					float num24 = 1f;
					float num25 = num23;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
					num28 = ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 < num24)) ? num24 : num25))))));
				}
				else
				{
					num28 = 0f;
				}
				float num29 = 0f;
				float num30 = num28;
				uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
				color2.b = ((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : ((!(num30 > num29)) ? num29 : num30)))))) * 0f + 1f;
				float num38;
				if (!(((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f < 0f))
				{
					float num33 = ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + ((!(num2 < 0f)) ? num2 : (num2 + 1f)) + -1f;
					float num34 = 1f;
					float num35 = num33;
					uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
					uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
					num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : ((!(num35 < num34)) ? num34 : num35))))));
				}
				else
				{
					num38 = 0f;
				}
				float num39 = 0f;
				float num40 = num38;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				color2.a = 1f - ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 > num39)) ? num39 : num40))))));
				spriteRenderer2.color = color2;
			}
			else
			{
				base.transform.localScale = global::UnityEngine.Vector3.zero;
			}
		}
	}
}
