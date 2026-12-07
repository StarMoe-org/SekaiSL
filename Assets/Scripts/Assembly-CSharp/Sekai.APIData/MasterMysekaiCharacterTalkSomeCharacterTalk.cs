using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiCharacterTalkSomeCharacterTalk : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiCharacterTalkId")]
		public int mysekaiCharacterTalkId;

		[global::MessagePack.KeyAttribute("mainGameCharacterUnitId")]
		public int mainGameCharacterUnitId;

		public MasterMysekaiCharacterTalk GetMasterMysekaiCharacterTalk()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiCharacterTalk(mysekaiCharacterTalkId);
		}

		public MasterMysekaiCharacterTalkCondition GetMysekaiCharacterTalkCondition()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCharacterTalkCondition(mysekaiCharacterTalkId);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
