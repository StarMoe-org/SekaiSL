using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardMysekaiCanvasBonus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardRarityType")]
		public string cardRarityType;

		[global::MessagePack.KeyAttribute("power1BonusFixed")]
		public int power1BonusFixed;

		[global::MessagePack.KeyAttribute("power2BonusFixed")]
		public int power2BonusFixed;

		[global::MessagePack.KeyAttribute("power3BonusFixed")]
		public int power3BonusFixed;

		[global::MessagePack.IgnoreMemberAttribute]
		public int TotalPowerBonus { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			int num = power1BonusFixed;
			TotalPowerBonus = power2BonusFixed + num + power3BonusFixed;
		}
	}
}
