using System;
using ReSekai.Decompiler;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class FlickNoteView : BaseNoteView
	{
		protected static readonly float ScrollCount = 2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] defaultArrowSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] slanArrowSprites;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer defaultArrow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer slanArrow;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform defaultMoveRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform slanMoveRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform slanRoot;

		protected global::UnityEngine.SpriteRenderer currentArrow;

		protected global::UnityEngine.Transform currentMoveRoot;

		public override void Spawn(global::Sekai.Live.INote note, float posZ)
		{
			base.Spawn(note, posZ);
			int laneEnd = note.LaneEnd;
			int laneStart = note.LaneStart;
			int num = defaultArrowSprites.Length;
			global::UnityEngine.Transform transform = defaultArrow.transform;
			float x;
			float y;
			float z;
			if (note.Direction != global::Sekai.Live.NoteDirection.Default)
			{
				x = global::UnityEngine.Vector3.zero.x;
				y = global::UnityEngine.Vector3.zero.y;
				z = global::UnityEngine.Vector3.zero.z;
			}
			else
			{
				x = global::UnityEngine.Vector3.one.x;
				y = global::UnityEngine.Vector3.one.y;
				z = global::UnityEngine.Vector3.one.z;
			}
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
			global::UnityEngine.Transform transform2 = slanArrow.transform;
			float x2;
			float y2;
			float z2;
			if (note.Direction != global::Sekai.Live.NoteDirection.Default)
			{
				x2 = global::UnityEngine.Vector3.one.x;
				y2 = global::UnityEngine.Vector3.one.y;
				z2 = global::UnityEngine.Vector3.one.z;
			}
			else
			{
				x2 = global::UnityEngine.Vector3.zero.x;
				y2 = global::UnityEngine.Vector3.zero.y;
				z2 = global::UnityEngine.Vector3.zero.z;
			}
			transform2.localScale = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z2
			};
			global::UnityEngine.Sprite[] array = defaultArrowSprites;
			defaultArrow.sprite = ((array == null) ? null : ((array.Length != 0) ? array[(laneEnd - laneStart >= 0) ? ((laneEnd - laneStart <= num + -1) ? (laneEnd - laneStart) : (num + -1)) : 0] : null));
			global::UnityEngine.Sprite[] array2 = slanArrowSprites;
			slanArrow.sprite = ((array2 == null) ? null : ((array2.Length != 0) ? array2[(laneEnd - laneStart >= 0) ? ((laneEnd - laneStart <= num + -1) ? (laneEnd - laneStart) : (num + -1)) : 0] : null));
			currentArrow = ((note.Direction != global::Sekai.Live.NoteDirection.Default) ? slanArrow : defaultArrow);
			currentMoveRoot = ((note.Direction != global::Sekai.Live.NoteDirection.Default) ? slanMoveRoot : defaultMoveRoot);
			global::UnityEngine.Transform transform3 = slanRoot.transform;
			float x3;
			float y3;
			float z3;
			if (note.Direction == global::Sekai.Live.NoteDirection.Left)
			{
				transform3.localScale = LiveUtility.Vector3One;
				x3 = LiveUtility.FlickLeftEulerAngles.x;
				y3 = LiveUtility.FlickLeftEulerAngles.y;
				z3 = LiveUtility.FlickLeftEulerAngles.z;
			}
			else
			{
				transform3.localScale = LiveUtility.Vector3OneMinusX;
				x3 = LiveUtility.FlickRightEulerAngles.x;
				y3 = LiveUtility.FlickRightEulerAngles.y;
				z3 = LiveUtility.FlickRightEulerAngles.z;
			}
			transform3.localEulerAngles = new global::UnityEngine.Vector3
			{
				x = x3,
				y = y3,
				z = z3
			};
		}

		public override void Move()
		{
			base.Move();
			float num = global::ReSekai.Decompiler.NativeImports.fmodf(global::Sekai.Live.MusicScore.CurrentFrameInfo.time * ScrollCount, 1f);
			global::UnityEngine.Transform transform = currentMoveRoot;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			float x = global::UnityEngine.Vector3.up.x;
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = (((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f))) * x,
				y = (((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f))) * y,
				z = (((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f))) * z
			};
			global::UnityEngine.SpriteRenderer spriteRenderer = currentArrow;
			global::UnityEngine.Color wHITE_ALPHA_ = ColorUtility.WHITE_ALPHA_0;
			global::UnityEngine.Color wHITE_ALPHA_2 = ColorUtility.WHITE_ALPHA_1;
			global::UnityEngine.Color color = default;
			float r = wHITE_ALPHA_2.r;
			float num2 = wHITE_ALPHA_.r - wHITE_ALPHA_2.r;
			float num8;
			if (!(((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f < 0f))
			{
				float num3 = ((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f;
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
			color.r = r + num2 * ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10))))));
			float g = wHITE_ALPHA_2.g;
			float num13 = wHITE_ALPHA_.g - wHITE_ALPHA_2.g;
			float num19;
			if (!(((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f < 0f))
			{
				float num14 = ((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f;
				float num15 = 1f;
				float num16 = num14;
				uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
				num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
			}
			else
			{
				num19 = 0f;
			}
			float num20 = 0f;
			float num21 = num19;
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
			uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			color.g = g + num13 * ((num21 == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 & num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(num21 > num20)) ? num20 : num21))))));
			float b = wHITE_ALPHA_2.b;
			float num24 = wHITE_ALPHA_.b - wHITE_ALPHA_2.b;
			float num30;
			if (!(((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f < 0f))
			{
				float num25 = ((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f;
				float num26 = 1f;
				float num27 = num25;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
				num30 = ((num27 == num26) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(num27 < num26)) ? num26 : num27))))));
			}
			else
			{
				num30 = 0f;
			}
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			color.b = b + num24 * ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 > num31)) ? num31 : num32))))));
			float a = wHITE_ALPHA_2.a;
			float num35 = wHITE_ALPHA_.a - wHITE_ALPHA_2.a;
			float num41;
			if (!(((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f < 0f))
			{
				float num36 = ((!(num < 0f)) ? num : (num + 1f)) + ((!(num < 0f)) ? num : (num + 1f)) + -1f;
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
			float num42 = 0f;
			float num43 = num41;
			uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
			uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
			color.a = a + num35 * ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 & num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 > num42)) ? num42 : num43))))));
			spriteRenderer.color = color;
		}
	}
}
