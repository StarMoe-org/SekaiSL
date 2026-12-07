using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCeilItem
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("convertStartAt")]
		public long convertStartAt;

		public bool IsEnableHeaderExchangeButton()
		{
			long num = TimeUtility.ConvertDateTimeToToUnixTimeSeconds(TimeUtility.ConvertYYYYMMDDHHmmssToDateTime(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToString("gacha_seal_ticket_exchange_to_gacha_seal_unable_at")));
			MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummaryByGachaCeilExchangeId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGachaCeilExchangeSummaryByGachaCeilExchangeId(id);
			if (masterGachaCeilExchangeSummaryByGachaCeilExchangeId == null)
			{
				return false;
			}
			return masterGachaCeilExchangeSummaryByGachaCeilExchangeId.startAt <= num;
		}
	}
}
