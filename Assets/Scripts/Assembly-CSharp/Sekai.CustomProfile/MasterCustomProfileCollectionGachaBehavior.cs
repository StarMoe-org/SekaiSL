using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai.CustomProfile
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterCustomProfileCollectionGachaBehavior
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("customProfileGachaId")]
		public int customProfileGachaId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("costResourceType")]
		public string costResourceType;

		[global::MessagePack.KeyAttribute("costResourceId")]
		public int costResourceId;

		[global::MessagePack.KeyAttribute("costResourceQuantity")]
		public int costResourceQuantity;

		[global::MessagePack.KeyAttribute("spinCount")]
		public int spinCount;

		[global::MessagePack.KeyAttribute("executeLimit")]
		public int executeLimit;

		[global::MessagePack.IgnoreMemberAttribute]
		public Sekai.Constants.ResourceType CostResourceType => costResourceType.TryGetEnum<Sekai.Constants.ResourceType>();
	}
}
