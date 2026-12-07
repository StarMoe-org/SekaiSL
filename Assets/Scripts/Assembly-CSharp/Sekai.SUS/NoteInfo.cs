using Sekai.Live;

namespace Sekai.SUS
{
	public class NoteInfo
	{
		public int Bar { get; private set; }

		public float BarProgress { get; private set; }

		public int Lane { get; private set; }

		public int LongNo { get; private set; }

		public global::Sekai.Live.NoteCategory Category { get; private set; }

		public global::Sekai.Live.NoteType Type { get; private set; }

		public global::Sekai.Live.NoteDirection Direction { get; private set; }

		public global::Sekai.Live.NoteLineType LineType { get; private set; }

		public int Width { get; private set; }

		public bool IsSkip { get; private set; }

		public float SpeedRatio { get; set; }

		public NoteInfo(int bar, float barProgress, int lane, int width, global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, global::Sekai.Live.NoteDirection direction, global::Sekai.Live.NoteLineType lineType, float speedRatio, int longNo = -1)
		{
			Bar = bar;
			BarProgress = barProgress;
			Lane = lane;
			LongNo = longNo;
			Category = category;
			Type = type;
			LineType = lineType;
			Width = width;
			Direction = direction;
			IsSkip = category == global::Sekai.Live.NoteCategory.Skip;
			SpeedRatio = speedRatio;
		}

		public void Update(global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, global::Sekai.Live.NoteDirection direction, global::Sekai.Live.NoteLineType lineType, float speedRatio, int longNo = -1)
		{
			if (category != global::Sekai.Live.NoteCategory.Normal)
			{
				global::Sekai.Live.NoteCategory noteCategory = Category;
				Category = ((category == global::Sekai.Live.NoteCategory.Long && noteCategory == global::Sekai.Live.NoteCategory.Friction) ? global::Sekai.Live.NoteCategory.FrictionLong : ((category != global::Sekai.Live.NoteCategory.Flick || noteCategory != global::Sekai.Live.NoteCategory.Friction) ? ((noteCategory != global::Sekai.Live.NoteCategory.FrictionHide || category != global::Sekai.Live.NoteCategory.Long) ? category : global::Sekai.Live.NoteCategory.FrictionHideLong) : global::Sekai.Live.NoteCategory.FrictionFlick));
			}
			if (type != global::Sekai.Live.NoteType.Default)
			{
				Type = type;
			}
			if (direction != global::Sekai.Live.NoteDirection.Default)
			{
				Direction = direction;
			}
			if (lineType != global::Sekai.Live.NoteLineType.Linear)
			{
				LineType = lineType;
			}
			float num = speedRatio;
			if (!num.Equals(1f))
			{
				SpeedRatio = num;
			}
			if (longNo != -1)
			{
				LongNo = longNo;
			}
		}
	}
}
