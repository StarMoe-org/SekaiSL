using CP;
using MessagePack;
using Sekai.CustomProfile;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileUserInterfaceIconResource : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("customProfileResourceType")]
		public string customProfileResourceType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("production")]
		public string production;

		[global::MessagePack.KeyAttribute("resourceLoadType")]
		public string resourceLoadType = string.Empty;

		[global::MessagePack.KeyAttribute("resourceLoadVal")]
		public string resourceLoadVal = string.Empty;

		[global::MessagePack.KeyAttribute("fileName")]
		public string fileName = string.Empty;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.CustomProfile.ResourceType ResourceType { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			ResourceType = global::CP.TextUtility.StringToEnum(customProfileResourceType, global::Sekai.CustomProfile.ResourceType.player_info);
		}
	}
}
