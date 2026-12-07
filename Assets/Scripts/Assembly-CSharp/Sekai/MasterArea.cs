using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterArea
	{
		public const string AREA_TYPE_REAL = "reality_world";

		public const string AREA_TYPE_SPIRIT = "spirit_world";

		public const int INVALID_RELEASE_CONDITION_ID = 0;

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("areaType")]
		public string areaType;

		[global::MessagePack.KeyAttribute("viewType")]
		public string viewType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("subName")]
		public string subName;

		[global::MessagePack.KeyAttribute("name2")]
		public string name2;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("releaseConditionId2")]
		public int releaseConditionId2;

		[global::MessagePack.KeyAttribute("evolveReleaseConditionId1")]
		public int evolveReleaseConditionId1;

		[global::MessagePack.KeyAttribute("evolveReleaseConditionId2")]
		public int evolveReleaseConditionId2;

		[global::MessagePack.KeyAttribute("label")]
		public string label = string.Empty;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("isBaseArea")]
		public bool isBaseArea;

		[global::MessagePack.KeyAttribute("groupId")]
		public int groupId;

		[global::MessagePack.KeyAttribute("displayTimelineType")]
		public string displayTimelineType;

		[global::MessagePack.KeyAttribute("additionalAreaType")]
		public string additionalAreaType;

		[global::MessagePack.KeyAttribute("unit")]
		public string unitType;

		[global::MessagePack.IgnoreMemberAttribute]
		public AreaViewType ViewType => global::CP.TextUtility.StringToEnum(viewType, AreaViewType.quarter_view);

		[global::MessagePack.IgnoreMemberAttribute]
		public AdditionalAreaType AdditionalAreaType => global::CP.TextUtility.StringToEnum(additionalAreaType, AdditionalAreaType.collaboration);

		[global::MessagePack.IgnoreMemberAttribute]
		public DisplayTimelineType DisplayTimelineType => global::CP.TextUtility.StringToEnum(displayTimelineType, DisplayTimelineType.all);

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => global::CP.TextUtility.StringToEnum(unitType, UnitType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsWishTreeArea => AdditionalAreaType == AdditionalAreaType.center_of_ring;
	}
}
