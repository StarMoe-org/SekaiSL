using CP;
using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("virtualItemCategory")]
		public string virtualItemCategory;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("priority")]
		public int priority;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("costVirtualCoin")]
		public int costVirtualCoin;

		[global::MessagePack.KeyAttribute("costJewel")]
		public int costJewel;

		[global::MessagePack.KeyAttribute("effectAssetbundleName")]
		public string effectAssetbundleName;

		[global::MessagePack.KeyAttribute("effectExpressionType")]
		public string effectExpressionType;

		[global::MessagePack.KeyAttribute("virtualItemLabelType")]
		public string virtualItemLabelType;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long? endAt;

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.KeyAttribute("subGameCharacterId")]
		public int subGameCharacterId;

		[global::MessagePack.KeyAttribute("virtualItemType")]
		public string virtualItemType;

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualItemCategory VirtualItemCategory => global::CP.TextUtility.StringToEnum(virtualItemCategory, VirtualItemCategory.normal);

		[global::MessagePack.IgnoreMemberAttribute]
		public EffectExpressionType EffectExpressionType => global::CP.TextUtility.StringToEnum(effectExpressionType, EffectExpressionType.throw_effect);

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualItemLabelType VirtualItemLabelType => virtualItemLabelType.TryGetEnum<VirtualItemLabelType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => unit.TryGetEnum<UnitType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public VirtualItemType VirtualItemType => virtualItemType.TryGetEnum<VirtualItemType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsCharacterUniqueItem
		{
			get
			{
				if (gameCharacterUnitId == 0)
				{
					if (subGameCharacterId != 0)
					{
						return true;
					}
					return UnitType != UnitType.none;
				}
				return true;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsOtherItem
		{
			get
			{
				if (gameCharacterUnitId == 0)
				{
					if (subGameCharacterId != 0)
					{
						return false;
					}
					return UnitType == UnitType.none;
				}
				return false;
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			global::CP.TextUtility.Intern(ref virtualItemCategory);
			global::CP.TextUtility.Intern(ref effectAssetbundleName);
			global::CP.TextUtility.Intern(ref effectExpressionType);
			global::CP.TextUtility.Intern(ref virtualItemLabelType);
			global::CP.TextUtility.Intern(ref unit);
			global::CP.TextUtility.Intern(ref virtualItemType);
		}
	}
}
