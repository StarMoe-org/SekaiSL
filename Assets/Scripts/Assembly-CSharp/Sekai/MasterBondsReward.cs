using CP;
using CP.Extensions;
using MessagePack;


namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterBondsReward : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("bondsGroupId")]
		public int bondsGroupId;

		[global::MessagePack.KeyAttribute("rank")]
		public int rank;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("bondsRewardType")]
		public string bondsRewardType;

		[global::MessagePack.KeyAttribute("resourceBoxId")]
		public int resourceBoxId;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref bondsRewardType);
		}
	}
}
