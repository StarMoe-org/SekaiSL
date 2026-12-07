using Sekai.Live;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public class NoteVariation
	{
		public global::Sekai.Live.NoteCategory Category { get; }

		public global::Sekai.Live.NoteType Type { get; }

		public global::Sekai.Live.NoteDirection Direction { get; }

		public global::Sekai.Live.NoteLineType LineType { get; }

		public bool IsSkip { get; }

		public NoteVariation(global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, global::Sekai.Live.NoteDirection direction, global::Sekai.Live.NoteLineType lineType, bool isSkip = false)
		{
			Category = category;
			Type = type;
			Direction = direction;
			LineType = lineType;
			IsSkip = isSkip;
		}
	}
}
