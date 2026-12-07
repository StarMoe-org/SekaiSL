using System.Collections.Generic;
using System.Linq;
using CP.Extensions;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserMysekaiConvertSlot : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("slotId")]
		public int slotId;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemId")]
		public int mysekaiConvertItemId;

		[global::MessagePack.KeyAttribute("choiceId")]
		public int choiceId;

		[global::MessagePack.KeyAttribute("convertStartAt")]
		public long convertStartAt;

		[global::MessagePack.KeyAttribute("onceConvertMinutes")]
		public int onceConvertMinutes;

		[global::MessagePack.KeyAttribute("convertCount")]
		public int convertCount;

		[global::MessagePack.KeyAttribute("receivedProgress")]
		public int receivedProgress;

		[global::MessagePack.KeyAttribute("mysekaiConvertSlotStatus")]
		public string mysekaiConvertSlotStatus;

		[global::MessagePack.KeyAttribute("userMysekaiConvertObtainResources")]
		public global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiConvertObtainResource> userMysekaiConvertObtainResources;

		

		public global::Sekai.UserResource[] GetObtainResources(int progress)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			foreach (UserMysekaiConvertObtainResource userMysekaiConvertObtainResource in userMysekaiConvertObtainResources)
			{
				if (userMysekaiConvertObtainResource.progress == progress)
				{
					list.Add(new global::Sekai.UserResource(type: userMysekaiConvertObtainResource.resourceType, id: userMysekaiConvertObtainResource.resourceId, level: 1, amount: userMysekaiConvertObtainResource.quantity));
				}
			}
			return list.ToArray();
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.UserResource[]> ConvertObtainResourcesToDictionary()
		{
			return (from resource in userMysekaiConvertObtainResources
				group resource by resource.progress).ToDictionary((global::System.Linq.IGrouping<int, global::Sekai.ApiData.UserMysekaiConvertObtainResource> group) => group.Key, (global::System.Linq.IGrouping<int, global::Sekai.ApiData.UserMysekaiConvertObtainResource> group) => (from resource in @group
				orderby resource.seq
				select new global::Sekai.UserResource(type: resource.resourceType, id: resource.resourceId, level: 1, amount: resource.quantity)).ToArray());
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
		}
	}
}
