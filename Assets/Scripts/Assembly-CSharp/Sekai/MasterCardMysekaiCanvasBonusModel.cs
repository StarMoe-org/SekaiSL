using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class MasterCardMysekaiCanvasBonusModel
	{
		private readonly global::Sekai.ApiData.MasterCardMysekaiCanvasBonus _master;

		public int Id => _master.id;

		public CardRarityType CardRarityType { get; }

		public int Power1BonusFixed => _master.power1BonusFixed;

		public int Power2BonusFixed => _master.power2BonusFixed;

		public int Power3BonusFixed => _master.power3BonusFixed;

		public int TotalPowerBonusFixed => _master.TotalPowerBonus;

		public bool Exist => _master != null;

		public MasterCardMysekaiCanvasBonusModel(global::Sekai.ApiData.MasterCardMysekaiCanvasBonus master)
		{
			if (master != null)
			{
				_master = master;
				CardRarityType = global::CP.TextUtility.StringToEnum(_master.cardRarityType, CardRarityType.undefined);
			}
			else
			{
				global::CP.LogUtility.LogError("MasterCardMysekaiCanvasBonusがnullです");
			}
		}
	}
}
