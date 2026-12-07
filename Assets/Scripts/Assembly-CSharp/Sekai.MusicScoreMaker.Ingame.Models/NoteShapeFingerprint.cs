using System;
using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public struct NoteShapeFingerprint : global::System.IEquatable<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint>
	{
		public int LaneStart;

		public int LaneEnd;

		public global::Sekai.Live.NoteCategory Category;

		public global::Sekai.Live.NoteType Type;

		public MusicScoreNoteBase.NoteBaseType NoteBaseType;

		public global::Sekai.Live.NoteDirection Direction;

		public float SpeedRatio;

		public global::Sekai.Live.NoteLineType NoteLineType;

		public bool IsSkip;

		public NoteShapeFingerprint(int laneStart, int laneEnd, global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, MusicScoreNoteBase.NoteBaseType noteBaseType, global::Sekai.Live.NoteDirection direction, float speedRatio, global::Sekai.Live.NoteLineType noteLineType, bool isSkip)
		{
			LaneStart = laneStart;
			LaneEnd = laneEnd;
			Category = category;
			Type = type;
			NoteBaseType = noteBaseType;
			Direction = direction;
			SpeedRatio = speedRatio;
			NoteLineType = noteLineType;
			IsSkip = isSkip;
		}

		public static NoteShapeFingerprint FromNote(MusicScoreNoteBase note)
		{
			int laneStart = note.laneStart;
			int laneEnd = note.laneEnd;
			global::Sekai.Live.NoteCategory category = note.category;
			global::Sekai.Live.NoteType type = note.type;
			global::Sekai.Live.NoteDirection direction = note.direction;
			float speedRatio = note.speedRatio;
			global::Sekai.Live.NoteLineType noteLineType = note.noteLineType;
			MusicScoreNoteBase.NoteBaseType noteBaseType = note.noteBaseType;
			bool isSkip = note.isSkip;
			return new NoteShapeFingerprint
			{
				LaneStart = laneStart,
				LaneEnd = laneEnd,
				Category = category,
				Type = type,
				NoteBaseType = noteBaseType,
				Direction = direction,
				SpeedRatio = speedRatio,
				NoteLineType = noteLineType,
				IsSkip = isSkip
			};
		}

		public NoteShapeFingerprint ToPositionOnly()
		{
			int laneStart = LaneStart;
			int laneEnd = LaneEnd;
			return new NoteShapeFingerprint
			{
				LaneStart = laneStart,
				LaneEnd = laneEnd,
				SpeedRatio = 1f
			};
		}

		public NoteShapeFingerprint Mirror(int laneCount)
		{
			MusicScoreNoteBase.NoteBaseType noteBaseType = NoteBaseType;
			global::Sekai.Live.NoteDirection direction = Direction;
			int laneStart = LaneStart;
			int laneEnd = LaneEnd;
			global::Sekai.Live.NoteCategory category = Category;
			global::Sekai.Live.NoteType type = Type;
			global::Sekai.Live.NoteLineType noteLineType = NoteLineType;
			float speedRatio = SpeedRatio;
			bool isSkip = IsSkip;
			return new NoteShapeFingerprint
			{
				LaneStart = laneCount + -1 - laneEnd,
				LaneEnd = laneCount + -1 - laneStart,
				Category = category,
				Type = type,
				NoteBaseType = noteBaseType,
				Direction = direction switch
				{
					global::Sekai.Live.NoteDirection.Left => global::Sekai.Live.NoteDirection.Right, 
					global::Sekai.Live.NoteDirection.Right => global::Sekai.Live.NoteDirection.Left, 
					_ => direction, 
				},
				SpeedRatio = speedRatio,
				NoteLineType = noteLineType,
				IsSkip = isSkip
			};
		}

		public bool Equals(NoteShapeFingerprint other)
		{
			if (LaneStart == other.LaneStart && LaneEnd == other.LaneEnd && Category == other.Category && Type == other.Type && NoteBaseType == other.NoteBaseType && Direction == other.Direction && global::System.BitConverter.SingleToInt32Bits(SpeedRatio) == global::System.BitConverter.SingleToInt32Bits(other.SpeedRatio) && NoteLineType == other.NoteLineType)
			{
				return IsSkip == other.IsSkip;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is NoteShapeFingerprint)
			{
				return Equals((NoteShapeFingerprint)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			int laneStart = LaneStart;
			int laneEnd = LaneEnd;
			int num = (((((laneStart & 0xFFF) << 5) - (laneStart & 0x1FFFF)) & 0x1FFFF) + (laneEnd & 0x1FFFF)) & 0x1FFFF;
			int num2 = (((((laneStart & 0x7F) << 5) - (laneStart & 0xFFF)) & 0xFFF) + (laneEnd & 0xFFF)) & 0xFFF;
			int num3 = (((((laneStart & 3) << 5) - (laneStart & 0x7F)) & 0x7F) + (laneEnd & 0x7F)) & 0x7F;
			int num4 = (((0 - (laneStart & 3)) & 3) + (laneEnd & 3)) & 3;
			global::Sekai.Live.NoteCategory category = Category;
			int num5 = (int)(((((num2 << 5) - num) & 0x1FFFF) + (category & (global::Sekai.Live.NoteCategory)0x1FFFF)) & (global::Sekai.Live.NoteCategory)0x1FFFF);
			int num6 = (int)(((((num3 << 5) - num2) & 0xFFF) + (category & (global::Sekai.Live.NoteCategory)0xFFF)) & (global::Sekai.Live.NoteCategory)0xFFF);
			int num7 = (int)(((((num4 << 5) - num3) & 0x7F) + (category & (global::Sekai.Live.NoteCategory)0x7F)) & (global::Sekai.Live.NoteCategory)0x7F);
			global::Sekai.Live.NoteType type = Type;
			int num8 = (int)(((((num6 << 5) - num5) & 0x1FFFF) + (type & (global::Sekai.Live.NoteType)0x1FFFF)) & (global::Sekai.Live.NoteType)0x1FFFF);
			int num9 = (int)(((((num7 << 5) - num6) & 0xFFF) + (type & (global::Sekai.Live.NoteType)0xFFF)) & (global::Sekai.Live.NoteType)0xFFF);
			MusicScoreNoteBase.NoteBaseType noteBaseType = NoteBaseType;
			int num10 = (int)(((((num9 << 5) - num8) & 0x1FFFF) + (noteBaseType & (MusicScoreNoteBase.NoteBaseType)0x1FFFF)) & (MusicScoreNoteBase.NoteBaseType)0x1FFFF);
			global::Sekai.Live.NoteDirection direction = Direction;
			float speedRatio = SpeedRatio;
			global::Sekai.Live.NoteLineType noteLineType = NoteLineType;
			bool isSkip = IsSkip;
			int num11 = (((((laneStart & 0x1FFFF) << 5) - (laneStart & 0x3FFFFF)) & 0x3FFFFF) + (laneEnd & 0x3FFFFF)) & 0x3FFFFF;
			int num12 = (int)(((((num << 5) - num11) & 0x3FFFFF) + (category & (global::Sekai.Live.NoteCategory)0x3FFFFF)) & (global::Sekai.Live.NoteCategory)0x3FFFFF);
			int num13 = (int)(((((num5 << 5) - num12) & 0x3FFFFF) + (type & (global::Sekai.Live.NoteType)0x3FFFFF)) & (global::Sekai.Live.NoteType)0x3FFFFF);
			int num14 = (int)(((((num8 << 5) - num13) & 0x3FFFFF) + (noteBaseType & (MusicScoreNoteBase.NoteBaseType)0x3FFFFF)) & (MusicScoreNoteBase.NoteBaseType)0x3FFFFF);
			int num15 = (int)(((((num10 << 5) - num14) & 0x3FFFFF) + (direction & (global::Sekai.Live.NoteDirection)0x3FFFFF)) & (global::Sekai.Live.NoteDirection)0x3FFFFF);
			int num16 = (((((laneStart & 0x3FFFFF) << 5) - (laneStart & 0x7FFFFFF)) & 0x7FFFFFF) + (laneEnd & 0x7FFFFFF)) & 0x7FFFFFF;
			int num17 = (int)(((((num11 << 5) - num16) & 0x7FFFFFF) + (category & (global::Sekai.Live.NoteCategory)0x7FFFFFF)) & (global::Sekai.Live.NoteCategory)0x7FFFFFF);
			int num18 = (int)(((((num12 << 5) - num17) & 0x7FFFFFF) + (type & (global::Sekai.Live.NoteType)0x7FFFFFF)) & (global::Sekai.Live.NoteType)0x7FFFFFF);
			int num19 = (int)(((((num13 << 5) - num18) & 0x7FFFFFF) + (noteBaseType & (MusicScoreNoteBase.NoteBaseType)0x7FFFFFF)) & (MusicScoreNoteBase.NoteBaseType)0x7FFFFFF);
			int num20 = (int)(((((num14 << 5) - num19) & 0x7FFFFFF) + (direction & (global::Sekai.Live.NoteDirection)0x7FFFFFF)) & (global::Sekai.Live.NoteDirection)0x7FFFFFF);
			int num21 = ((num15 << 5) - num20) & 0x7FFFFFF;
			return (int)(((int)(((((((((((int)((((((int)((((((int)((((((int)((((0 - num4) & 3) + (category & global::Sekai.Live.NoteCategory.Flick)) & global::Sekai.Live.NoteCategory.Flick) << 5) - num7) & 0x7F) + (type & (global::Sekai.Live.NoteType)0x7F)) & (global::Sekai.Live.NoteType)0x7F) << 5) - num9) & 0xFFF) + (noteBaseType & (MusicScoreNoteBase.NoteBaseType)0xFFF)) & (MusicScoreNoteBase.NoteBaseType)0xFFF) << 5) - num10) & 0x1FFFF) + (direction & (global::Sekai.Live.NoteDirection)0x1FFFF)) & (global::Sekai.Live.NoteDirection)0x1FFFF) << 5) - num15) & 0x3FFFFF) + (global::System.BitConverter.SingleToInt32Bits(speedRatio) & 0x3FFFFF)) & 0x3FFFFF) << 5) - ((num21 + (global::System.BitConverter.SingleToInt32Bits(speedRatio) & 0x7FFFFFF)) & 0x7FFFFFF)) & 0x7FFFFFF) + (noteLineType & (global::Sekai.Live.NoteLineType)0x7FFFFFF)) & (global::Sekai.Live.NoteLineType)0x7FFFFFF) << 5) - ((((num21 + (global::System.BitConverter.SingleToInt32Bits(speedRatio) & 0x7FFFFFF)) & 0x7FFFFFF) << 5) - ((num20 << 5) - ((int)((num19 << 5) - ((num18 << 5) - ((int)((num17 << 5) - ((num16 << 5) - (((laneStart & 0x7FFFFFF) << 5) - laneStart + laneEnd) + category)) + (int)type) + noteBaseType)) + (int)direction) + global::System.BitConverter.SingleToInt32Bits(speedRatio)) + noteLineType)) + (isSkip ? 1 : 0) + 954237711;
		}

		public static bool operator ==(NoteShapeFingerprint left, NoteShapeFingerprint right)
		{
			return ((NoteShapeFingerprint)left).Equals(right);
		}

		public static bool operator !=(NoteShapeFingerprint left, NoteShapeFingerprint right)
		{
			return !((NoteShapeFingerprint)left).Equals(right);
		}
	}
}
