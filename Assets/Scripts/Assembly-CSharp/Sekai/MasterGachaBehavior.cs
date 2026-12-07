using System;
using CP;
using CP.Extensions;
using MessagePack;
using Sekai.Constants;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public sealed class MasterGachaBehavior : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("gachaId")]
		public int gachaId;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("gachaBehaviorType")]
		public string gachaBehaviorType;

		[global::MessagePack.KeyAttribute("costResourceType")]
		public string costResourceType;

		[global::MessagePack.KeyAttribute("costResourceId")]
		public int costResourceId;

		[global::MessagePack.KeyAttribute("costResourceQuantity")]
		public int? costResourceQuantity;

		[global::MessagePack.KeyAttribute("spinCount")]
		public int spinCount;

		[global::MessagePack.KeyAttribute("executeLimit")]
		public int executeLimit;

		[global::MessagePack.KeyAttribute("gachaExtraId")]
		public int gachaExtraId;

		[global::MessagePack.KeyAttribute("resourceCategory")]
		public string resourceCategory;

		[global::MessagePack.KeyAttribute("gachaSpinnableType")]
		public string gachaSpinnableType;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public ResourceCategory ResourceCategory { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.Constants.ResourceType CostResourceType
		{
			get
			{
				if (string.IsNullOrEmpty(costResourceType))
				{
					return global::Sekai.Constants.ResourceType.none;
				}
				return costResourceType.TryGetEnum<global::Sekai.Constants.ResourceType>();
			}
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			
			
			ResourceCategory = resourceCategory.TryGetEnum<ResourceCategory>();
		}

		public bool IsAvailable()
		{
			int num = executeLimit;
			if (num != 0)
			{
				
				return num > (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetGacha(gachaId, id)?.count ?? 0);
			}
			return true;
		}

		public bool IsExecutable()
		{
			if (IsAvailable())
			{
				int valueOrDefault = ((int?)costResourceQuantity).GetValueOrDefault();
				
			}
			return false;
		}
	}
}
