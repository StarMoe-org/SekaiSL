using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserFixCostume : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			UnitType = global::CP.TextUtility.StringToEnum(unit, UnitType.none);
		}
	}
}
