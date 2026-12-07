using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiHousingCompetitionBackNumberTopResponse : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionId")]
		public int mysekaiHousingCompetitionId;

		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionBackNumberStatus")]
		public string mysekaiHousingCompetitionBackNumberStatus;

		[global::MessagePack.KeyAttribute("isNewArrival")]
		public bool isNewArrival;

		[global::MessagePack.KeyAttribute("resultAnnouncedAt")]
		public long resultAnnouncedAt;

		[global::MessagePack.KeyAttribute("thumbnailPath")]
		public string thumbnailPath;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
