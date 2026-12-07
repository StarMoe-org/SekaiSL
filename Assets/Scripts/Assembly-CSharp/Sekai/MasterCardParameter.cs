using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCardParameter : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("cardLevel")]
		public int cardLevel;

		[global::MessagePack.KeyAttribute("cardParameterType")]
		public string cardParameterType;

		[global::MessagePack.KeyAttribute("power")]
		public int power;

		[global::MessagePack.IgnoreMemberAttribute]
		public CardParameterType CardParameterType => global::CP.TextUtility.StringToEnum(cardParameterType, CardParameterType.param1);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref cardParameterType);
		}
	}
}
