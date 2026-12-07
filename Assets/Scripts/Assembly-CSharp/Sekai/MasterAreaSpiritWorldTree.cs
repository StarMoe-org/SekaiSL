using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterAreaSpiritWorldTree : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("worldTreeType")]
		public string worldTreeType;

		[global::MessagePack.KeyAttribute("displayAssetbundleName")]
		public string displayAssetbundleName;

		[global::MessagePack.KeyAttribute("releaseConditionId1")]
		public int releaseConditionId1;

		[global::MessagePack.KeyAttribute("releaseConditionId2")]
		public int releaseConditionId2;

		[global::MessagePack.KeyAttribute("areaSpiritWorldTreeReactionLotteries")]
		public MasterAreaSpiritWorldTreeReactionLottery[] areaSpiritWorldTreeReactionLotteries;

		[global::MessagePack.IgnoreMemberAttribute]
		public WorldTreeType TreeType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			TreeType = global::CP.TextUtility.StringToEnum(worldTreeType, WorldTreeType.bud);
		}
	}
}
