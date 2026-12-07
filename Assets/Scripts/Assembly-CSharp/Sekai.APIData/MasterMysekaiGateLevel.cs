using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiGateLevel : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiGateId")]
		public int mysekaiGateId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("mysekaiGateMaterialGroupId")]
		public int mysekaiGateMaterialGroupId;

		[global::MessagePack.KeyAttribute("mysekaiGateCharacterVisitCountRateId")]
		public int mysekaiGateCharacterVisitCountRateId;

		[global::MessagePack.KeyAttribute("powerBonusRate")]
		public float powerBonusRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public float PowerBonusRate { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			PowerBonusRate = powerBonusRate / 100f;
		}
	}
}
