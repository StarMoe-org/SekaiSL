using System;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::System.SerializableAttribute]
	public class MusicScoreNoteWaypoint
	{
		public long ticks;

		public float lane;

		public MusicScoreNoteWaypoint()
		{
		}

		public MusicScoreNoteWaypoint(long ticks, float lane)
		{
			this.ticks = ticks;
			this.lane = lane;
		}
	}
}
