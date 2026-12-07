using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterWorldBloomSupportDeckCharacterBonus : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("worldBloomSupportDeckCharacterType")]
		public string worldBloomSupportDeckCharacterType;

		[global::MessagePack.KeyAttribute("bonusRate")]
		public float bonusRate;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.WorldBloomSupportDeckCharacterType SupportDeckCharacterType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			SupportDeckCharacterType = worldBloomSupportDeckCharacterType.TryGetEnum(ignoreCase: true, global::Sekai.Constants.WorldBloomSupportDeckCharacterType.Undefined);
		}
	}
}
