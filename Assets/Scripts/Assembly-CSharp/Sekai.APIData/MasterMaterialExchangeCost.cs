using System;
using CP;
using MessagePack;
using Sekai.Constants;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMaterialExchangeCost : global::System.IEquatable<global::Sekai.ApiData.MasterMaterialExchangeCost>
	{
		[global::MessagePack.KeyAttribute("materialExchangeId")]
		public int materialExchangeId;

		[global::MessagePack.KeyAttribute("costGroupId")]
		public int costGroupId;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceType => global::CP.TextUtility.StringToEnum(resourceType, global::Sekai.Constants.ResourceType.coin);

		public bool Equals(MasterMaterialExchangeCost other)
		{
			if (materialExchangeId == other.materialExchangeId)
			{
				if (costGroupId != other.costGroupId)
				{
					return false;
				}
				return seq == other.seq;
			}
			return false;
		}
	}
}
