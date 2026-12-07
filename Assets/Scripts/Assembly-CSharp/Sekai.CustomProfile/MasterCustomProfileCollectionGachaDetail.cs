using CP;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileCollectionGachaDetail
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("customProfileGachaId")]
		public int customProfileGachaId;

		[global::MessagePack.KeyAttribute("customProfileResourceType")]
		public string customProfileResourceType;

		[global::MessagePack.KeyAttribute("customProfileResourceId")]
		public int customProfileResourceId;

		[global::MessagePack.KeyAttribute("customProfileResourceQuantity")]
		public int customProfileResourceQuantity;

		[global::MessagePack.KeyAttribute("weight")]
		public int weight;

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceType CustomProfileResourceType => global::CP.TextUtility.StringToEnum(customProfileResourceType, ResourceType.player_info);
	}
}
