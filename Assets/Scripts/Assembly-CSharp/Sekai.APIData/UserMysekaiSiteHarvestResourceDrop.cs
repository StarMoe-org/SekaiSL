using CP;
using MessagePack;
using Sekai.Constants;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiSiteHarvestResourceDrop : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("resourceType")]
		public string resourceType;

		[global::MessagePack.KeyAttribute("resourceId")]
		public int resourceId;

		[global::MessagePack.KeyAttribute("positionX")]
		public int positionX;

		[global::MessagePack.KeyAttribute("positionZ")]
		public int positionZ;

		[global::MessagePack.KeyAttribute("hp")]
		public int hp;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestResourceDropStatus")]
		public string mysekaiSiteHarvestResourceDropStatus;

		[global::MessagePack.KeyAttribute("quantity")]
		public int quantity;

		[global::MessagePack.KeyAttribute("mysekaiSiteHarvestSpawnLimitedRelationGroupId")]
		public int mysekaiSiteHarvestSpawnLimitedRelationGroupId;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType ResourceTypeEnum { get; private set; }

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			ResourceTypeEnum = global::CP.TextUtility.StringToEnum(resourceType, global::Sekai.Constants.ResourceType.coin);
			
		}
	}
}
