using CP;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterResource
	{
		[global::MessagePack.KeyAttribute("customProfileResourceType")]
		public string customProfileResourceType = string.Empty;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name = string.Empty;

		[global::MessagePack.KeyAttribute("resourceLoadType")]
		public string resourceLoadType = string.Empty;

		[global::MessagePack.KeyAttribute("resourceLoadVal")]
		public string resourceLoadVal = string.Empty;

		[global::MessagePack.KeyAttribute("fileName")]
		public string fileName = string.Empty;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("customProfileResourceCollectionType")]
		public string customProfileResourceCollectionType = string.Empty;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("tag")]
		public string tag;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceType ResourceType => global::CP.TextUtility.StringToEnum(customProfileResourceType, ResourceType.player_info);

		

		
	}
}
