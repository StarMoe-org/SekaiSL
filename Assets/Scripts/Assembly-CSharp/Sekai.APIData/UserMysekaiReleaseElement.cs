using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiReleaseElement : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("mysekaiReleaseElementType")]
		public string mysekaiReleaseElementType;

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
