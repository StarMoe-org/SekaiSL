using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLiveCheerMessage : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualLiveType")]
		public string virtualLiveType;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("fromCost")]
		public int fromCost;

		[global::MessagePack.KeyAttribute("toCost")]
		public int toCost;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("messageLengthLimit")]
		public int messageLengthLimit;

		[global::MessagePack.KeyAttribute("displaySec")]
		public float displaySec;

		[global::MessagePack.KeyAttribute("messageSize")]
		public string messageSize;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode;

		[global::MessagePack.KeyAttribute("virtualLiveCheerMessageDisplayLimitId")]
		public int virtualLiveCheerMessageDisplayLimitId;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public CheerMessageResourceType ResourceType { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
			
			ResourceType = global::CP.TextUtility.StringToEnum(resourceType, CheerMessageResourceType.jewel);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
