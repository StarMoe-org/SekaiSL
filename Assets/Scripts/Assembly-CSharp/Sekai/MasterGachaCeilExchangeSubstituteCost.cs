using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterGachaCeilExchangeSubstituteCost
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("substituteQuantity")]
		public int substituteQuantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceType => resourceType.TryGetEnum<global::Sekai.Constants.ResourceType>();
	}
}
