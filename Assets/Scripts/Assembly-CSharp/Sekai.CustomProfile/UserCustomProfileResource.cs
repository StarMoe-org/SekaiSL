using CP;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomProfileResource
	{
		[global::MessagePack.KeyAttribute("customProfileResourceId")]
		public int customProfileResourceId;

		[global::MessagePack.KeyAttribute("customProfileResourceType")]
		public string customProfileResourceType = string.Empty;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceType ResourceType => global::CP.TextUtility.StringToEnum(customProfileResourceType, ResourceType.player_info);

		public UserCustomProfileResource()
		{
			customProfileResourceId = 0;
			customProfileResourceType = string.Empty;
			quantity = 0;
			characterId = 0;
		}

		public UserCustomProfileResource(UserCustomProfileResource userResource)
		{
			customProfileResourceId = userResource.customProfileResourceId;
			customProfileResourceType = userResource.customProfileResourceType;
			int num = userResource.quantity;
			int num2 = userResource.characterId;
			quantity = num;
			characterId = num2;
		}
	}
}
