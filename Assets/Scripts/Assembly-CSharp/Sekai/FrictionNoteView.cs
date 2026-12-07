using System;
using ReSekai.Decompiler;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class FrictionNoteView : BaseNoteView
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.SpriteRenderer centerIconRenderer;

		public override void Move()
		{
			if (!(base.note.Progress <= 0f))
			{
				float progress = CalcProgress();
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
				if (base.note.ChildNote != null)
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
			global::Sekai.Live.INote note7 = base.note;
			global::UnityEngine.Vector2 vector5 = spawnPosition;
			float num23 = progress;
			global::Sekai.Live.NoteState state = note7.State;
			float num24 = posZ;
			global::UnityEngine.Vector3 result = default;
			float x = vector5.x;
			float x2 = vector.x;
			float num25 = vector2.x - vector.x;
			float num30;
			if (!(num11 < 0f))
			{
				float num26 = 1f;
				float num27 = num11;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
			}
			else
			{
				num30 = 0f;
			}
			float num31 = x2 + num25 * num30;
			float x3 = vector3.x;
			float num32 = vector4.x - vector3.x;
			float num37;
			if (!(num22 < 0f))
			{
				float num33 = 1f;
				float num34 = num22;
				uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
				num37 = ((num34 == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | num36)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : ((!(num34 < num33)) ? num33 : num34))))));
			}
			else
			{
				num37 = 0f;
			}
			float num38 = x3 + num32 * num37;
			float x4 = vector.x;
			float num39 = vector2.x - vector.x;
			float num44;
			if (!(num11 < 0f))
			{
				float num40 = 1f;
				float num41 = num11;
				uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
				uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
				num44 = ((num41 == num40) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(num41 < num40)) ? num40 : num41))))));
			}
			else
			{
				num44 = 0f;
			}
			result.x = x + (num31 + (num38 - (x4 + num39 * num44)) * 0.5f - vector5.x) * num23;
			float y = vector5.y;
			float y2 = vector.y;
			float num45 = vector2.y - vector.y;
			float num50;
			if (!(num11 < 0f))
			{
				float num46 = 1f;
				float num47 = num11;
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
				uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				num50 = ((num47 == num46) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | num49)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : ((!(num47 < num46)) ? num46 : num47))))));
			}
			else
			{
				num50 = 0f;
			}
			float num51 = y2 + num45 * num50;
			float y3 = vector3.y;
			float num52 = vector4.y - vector3.y;
			float num57;
			if (!(num22 < 0f))
			{
				float num53 = 1f;
				float num54 = num22;
				uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
				uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
				num57 = ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 < num53)) ? num53 : num54))))));
			}
			else
			{
				num57 = 0f;
			}
			float num58 = y3 + num52 * num57;
			float y4 = vector.y;
			float num59 = vector2.y - vector.y;
			float num64;
			if (!(num11 < 0f))
			{
				float num60 = 1f;
				float num61 = num11;
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				num64 = ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(num61 < num60)) ? num60 : num61))))));
			}
			else
			{
				num64 = 0f;
			}
			result.y = y + (num51 + (num58 - (y4 + num59 * num64)) * 0.5f - vector5.y) * num23;
			result.z = ((state >= global::Sekai.Live.NoteState.InputBegan) ? (3f - num24) : num24);
			return result;
		}

		private float CalcProgress()
		{
			return global::Sekai.Live.LiveConfig.GetNoteViewProgress((note.ChildNote == null) ? note.Progress : ((!(note.Progress >= 1f)) ? note.Progress : 1f));
		}
	}
}
