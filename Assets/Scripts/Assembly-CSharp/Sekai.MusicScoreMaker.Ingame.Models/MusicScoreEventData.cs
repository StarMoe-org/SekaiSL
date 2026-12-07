using MessagePack;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicScoreEventData
	{
		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public MusicScoreEventType eventType;

		[global::MessagePack.KeyAttribute(2)]
		public long ticks;

		[global::MessagePack.KeyAttribute(3)]
		public object changeValue;

		public void SetData(EventOperation eventData)
		{
			ticks = eventData.Ticks;
		}

		public EventOperation GetData()
		{
			return new EventOperation(id, ticks);
		}

		public MusicScoreEventData Clone()
		{
			MusicScoreEventData musicScoreEventData = new MusicScoreEventData();
			musicScoreEventData.ticks = ticks;
			musicScoreEventData.eventType = eventType;
			musicScoreEventData.changeValue = changeValue;
			return musicScoreEventData;
		}
	}
}
