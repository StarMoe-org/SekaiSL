using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MysekaiHousingCompetitionBackNumber
	{
		[global::MessagePack.KeyAttribute("mysekaiHousingCompetitionId")]
		public int mysekaiHousingCompetitionId;

		[global::MessagePack.KeyAttribute("resultAnnouncedAt")]
		public long resultAnnouncedAt;
	}
}
