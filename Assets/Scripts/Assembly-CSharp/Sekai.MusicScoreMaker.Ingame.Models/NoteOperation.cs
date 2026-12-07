namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public struct NoteOperation
	{
		public int Id { get; }

		public int StartLane { get; }

		public int EndLane { get; }

		public long Ticks { get; }

		public NoteOperation(int id, int startLane, int endLane, long ticks)
		{
			Id = id;
			StartLane = startLane;
			EndLane = endLane;
			Ticks = ticks;
		}

		public static bool operator ==(NoteOperation left, NoteOperation right)
		{
			if (left.Id == right.Id && left.StartLane == right.StartLane && left.EndLane == right.EndLane)
			{
				return left.Ticks == right.Ticks;
			}
			return false;
		}

		public static bool operator !=(NoteOperation left, NoteOperation right)
		{
			if (left.Id != right.Id)
			{
				return true;
			}
			if (left.StartLane != right.StartLane)
			{
				return true;
			}
			if (left.EndLane != right.EndLane)
			{
				return true;
			}
			return left.Ticks != right.Ticks;
		}
	}
}
