using Beebyte.Obfuscator;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PrivateRoomNumberPayload : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("privateRoomType")]
		public string privateRoomType;

		[global::MessagePack.KeyAttribute("roomNo")]
		public int roomNo;

		[global::MessagePack.KeyAttribute("roomId")]
		public string roomId;

		[global::MessagePack.KeyAttribute("createdAt")]
		public long createdAt;

		[global::MessagePack.KeyAttribute("multiLiveLobbyId")]
		public int? multiLiveLobbyId;

		[global::MessagePack.KeyAttribute("liveRuleType")]
		public string liveRuleType;

		[global::MessagePack.KeyAttribute("parameter")]
		public string parameter;

		[global::MessagePack.IgnoreMemberAttribute]
		public PrivateRoomType PrivateRoomType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public LiveRuleType LiveRuleType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			PrivateRoomType = privateRoomType.TryGetEnum(PrivateRoomType.multi_live);
			LiveRuleType = liveRuleType.TryGetEnum(LiveRuleType.normal);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
