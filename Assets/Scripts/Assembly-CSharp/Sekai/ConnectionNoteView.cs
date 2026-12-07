using System;
using ReSekai.Decompiler;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class ConnectionNoteView : BaseNoteView
	{
		public override void Move()
		{
			if (!(base.note.Progress <= 0f))
			{
				float progress = global::Sekai.Live.LiveConfig.GetNoteViewProgress(base.note.Progress);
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
				base.transform.localPosition = CalcNotePosition(ref progress);
				int laneStart = base.note.LaneStart;
				int laneEnd = base.note.LaneEnd;
				int laneEnd2 = base.note.LaneEnd;
				int laneStart2 = base.note.LaneStart;
				global::UnityEngine.Vector2[] array = judgmentPositions;
				global::UnityEngine.SpriteRenderer spriteRenderer = base.spriteRenderer;
				int num = array.Length;
				global::UnityEngine.Color color = spriteRenderer.color;
				base.spriteRenderer.color = new global::UnityEngine.Color
				{
					r = ((float)(laneEnd + laneStart) * 0.5f + 0.5f) / (float)num,
					g = ((float)(laneEnd2 - laneStart2) + 0.5f) / (float)num,
					b = progress,
					a = color.a
				};
				if (base.note.Category == global::Sekai.Live.NoteCategory.Long || base.note.Category == global::Sekai.Live.NoteCategory.FrictionLong || base.note.Category == global::Sekai.Live.NoteCategory.FrictionHideLong)
				{
					global::Sekai.Live.INote note = base.note;
					base.spriteRenderer.size = LiveUtility.CalcSpriteRendererSize(note.LaneEndF - base.note.LaneStartF);
				}
			}
			else
			{
				base.transform.localScale = global::UnityEngine.Vector3.zero;
			}
		}

		protected override global::UnityEngine.Vector3 CalcNotePosition(ref float progress)
		{
			global::Sekai.Live.INote note = base.note;
			global::UnityEngine.Vector2[] array = judgmentPositions;
			float laneStartF = note.LaneStartF;
			int num = array.Length;
			int num2;
			if ((float)global::System.Math.Floor(laneStartF) == float.PositiveInfinity)
			{
				num2 = int.MinValue;
			}
			else
			{
				float num3 = (float)global::System.Math.Floor(laneStartF);
				num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			if ((uint)num2 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.Live.INote note2 = base.note;
			if (note2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num4;
			if ((float)global::System.Math.Floor(laneStartF) == float.PositiveInfinity)
			{
				num4 = int.MinValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Floor(laneStartF);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
			}
			global::UnityEngine.Vector2 vector = array[num4];
			global::UnityEngine.Vector2[] array2 = judgmentPositions;
			float laneStartF2 = note2.LaneStartF;
			int num6 = array2.Length;
			int num7;
			if ((float)global::System.Math.Ceiling(laneStartF2) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Ceiling(laneStartF2);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			if ((uint)num7 >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.Live.INote note3 = base.note;
			if (note3 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num9;
			if ((float)global::System.Math.Ceiling(laneStartF2) == float.PositiveInfinity)
			{
				num9 = int.MinValue;
			}
			else
			{
				float num10 = (float)global::System.Math.Ceiling(laneStartF2);
				num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
			}
			global::UnityEngine.Vector2 vector2 = array2[num9];
			float num11 = global::ReSekai.Decompiler.NativeImports.fmodf(note3.LaneStartF, 1f);
			global::Sekai.Live.INote note4 = base.note;
			global::UnityEngine.Vector2[] array3 = judgmentPositions;
			float laneEndF = note4.LaneEndF;
			int num12 = array3.Length;
			int num13;
			if ((float)global::System.Math.Floor(laneEndF) == float.PositiveInfinity)
			{
				num13 = int.MinValue;
			}
			else
			{
				float num14 = (float)global::System.Math.Floor(laneEndF);
				num13 = ((num14 == num14) ? ((!(num14 < 2.1474836E+09f)) ? int.MaxValue : ((num14 > -2.1474836E+09f) ? ((int)num14) : int.MinValue)) : 0);
			}
			if ((uint)num13 >= (uint)num12)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.Live.INote note5 = base.note;
			if (note5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num15;
			if ((float)global::System.Math.Floor(laneEndF) == float.PositiveInfinity)
			{
				num15 = int.MinValue;
			}
			else
			{
				float num16 = (float)global::System.Math.Floor(laneEndF);
				num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
			}
			global::UnityEngine.Vector2 vector3 = array3[num15];
			global::UnityEngine.Vector2[] array4 = judgmentPositions;
			float laneEndF2 = note5.LaneEndF;
			int num17 = array4.Length;
			int num18;
			if ((float)global::System.Math.Ceiling(laneEndF2) == float.PositiveInfinity)
			{
				num18 = int.MinValue;
			}
			else
			{
				float num19 = (float)global::System.Math.Ceiling(laneEndF2);
				num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0);
			}
			if ((uint)num18 >= (uint)num17)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::Sekai.Live.INote note6 = base.note;
			if (note6 == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num20;
			if ((float)global::System.Math.Ceiling(laneEndF2) == float.PositiveInfinity)
			{
				num20 = int.MinValue;
			}
			else
			{
				float num21 = (float)global::System.Math.Ceiling(laneEndF2);
				num20 = ((num21 == num21) ? ((!(num21 < 2.1474836E+09f)) ? int.MaxValue : ((num21 > -2.1474836E+09f) ? ((int)num21) : int.MinValue)) : 0);
			}
			global::UnityEngine.Vector2 vector4 = array4[num20];
			float num22 = global::ReSekai.Decompiler.NativeImports.fmodf(note6.LaneEndF, 1f);
			global::UnityEngine.Vector2 vector5 = spawnPosition;
			float num23 = progress;
			float z = posZ;
			global::UnityEngine.Vector3 result = default;
			float x = vector5.x;
			float x2 = vector.x;
			float num24 = vector2.x - vector.x;
			float num29;
			if (!(num11 < 0f))
			{
				float num25 = 1f;
				float num26 = num11;
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
			}
			else
			{
				num29 = 0f;
			}
			float num30 = x2 + num24 * num29;
			float x3 = vector3.x;
			float num31 = vector4.x - vector3.x;
			float num36;
			if (!(num22 < 0f))
			{
				float num32 = 1f;
				float num33 = num22;
				uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
				num36 = ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 < num32)) ? num32 : num33))))));
			}
			else
			{
				num36 = 0f;
			}
			float num37 = x3 + num31 * num36;
			float x4 = vector.x;
			float num38 = vector2.x - vector.x;
			float num43;
			if (!(num11 < 0f))
			{
				float num39 = 1f;
				float num40 = num11;
				uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
				num43 = ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 < num39)) ? num39 : num40))))));
			}
			else
			{
				num43 = 0f;
			}
			result.x = x + (num30 + (num37 - (x4 + num38 * num43)) * 0.5f - vector5.x) * num23;
			float y = vector5.y;
			float y2 = vector.y;
			float num44 = vector2.y - vector.y;
			float num49;
			if (!(num11 < 0f))
			{
				float num45 = 1f;
				float num46 = num11;
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				num49 = ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 < num45)) ? num45 : num46))))));
			}
			else
			{
				num49 = 0f;
			}
			float num50 = y2 + num44 * num49;
			float y3 = vector3.y;
			float num51 = vector4.y - vector3.y;
			float num56;
			if (!(num22 < 0f))
			{
				float num52 = 1f;
				float num53 = num22;
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
				uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				num56 = ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 < num52)) ? num52 : num53))))));
			}
			else
			{
				num56 = 0f;
			}
			float num57 = y3 + num51 * num56;
			float y4 = vector.y;
			float num58 = vector2.y - vector.y;
			float num63;
			if (!(num11 < 0f))
			{
				float num59 = 1f;
				float num60 = num11;
				uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
				num63 = ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 < num59)) ? num59 : num60))))));
			}
			else
			{
				num63 = 0f;
			}
			result.y = y + (num50 + (num57 - (y4 + num58 * num63)) * 0.5f - vector5.y) * num23;
			result.z = z;
			return result;
		}
	}
}
