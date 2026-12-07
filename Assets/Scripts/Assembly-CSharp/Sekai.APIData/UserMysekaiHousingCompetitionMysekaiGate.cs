using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiHousingCompetitionMysekaiGate
	{
		[global::MessagePack.KeyAttribute("mysekaiGateId")]
		public int mysekaiGateId;

		[global::MessagePack.KeyAttribute("mysekaiGateSkinId")]
		public int mysekaiGateSkinId;
	}
}
