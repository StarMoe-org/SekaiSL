namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public class InvalidTimeSignaturePlacementInfo
	{
		public int EventId { get; set; }

		public long Ticks { get; set; }

		public long CorrectBarStartTicks { get; set; }
	}
}
