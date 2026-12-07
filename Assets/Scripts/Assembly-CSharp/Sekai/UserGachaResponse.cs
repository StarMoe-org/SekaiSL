using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserGachaResponse
	{
		[global::MessagePack.KeyAttribute("consumedCosts")]
		public UserResource[] consumedCosts;

		[global::MessagePack.KeyAttribute("obtainPrizes")]
		public UserGachaSpinObtainPrize[] obtainPrizes;

		[global::MessagePack.KeyAttribute("obtainGachaCeilItems")]
		public UserResource[] obtainGachaCeilItems;

		[global::MessagePack.KeyAttribute("obtainGachaBonusItems")]
		public UserResource[] obtainGachaBonusItems;

		[global::MessagePack.KeyAttribute("obtainGachaExtras")]
		public UserResource[] obtainGachaExtras;

		[global::MessagePack.KeyAttribute("obtainGachaFreebies")]
		public UserGachaFreebie[] obtainGachaFreebies;

		[global::MessagePack.KeyAttribute("userGacha")]
		public UserGacha userGacha;

		[global::MessagePack.KeyAttribute("updatedResources")]
		public SuiteUser updatedResources;

		[global::MessagePack.KeyAttribute("obtainCharacterAllBonuses")]
		public global::Sekai.ApiData.GachaCharacterAllBonusObtain[] obtainCharacterAllBonuses;

		[global::MessagePack.KeyAttribute("obtainCharacterRepeatedBonuses")]
		public global::Sekai.ApiData.GachaCharacterRepeatedBonusObtain[] obtainCharacterRepeatedBonuses;
	}
}
