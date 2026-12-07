using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterActionSet : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string TYPE_NORMAL = "normal";

		public const string TYPE_LIMITED = "limited";

		public const string TYPE_MUST_BE_UNIQUE_IN_AREA = "must_be_unique_in_area";

		public const string PIAPRO_UNIT_NOT_MIXED_IN_AREA = "piapro_unit_not_mixed_in_area";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("scriptId")]
		public string scriptId;

		[global::MessagePack.KeyAttribute("actionSetType")]
		public string actionSetType;

		[global::MessagePack.KeyAttribute("scenarioId")]
		public string scenarioId;

		[global::MessagePack.KeyAttribute("characterIds")]
		public int[] characterIds;

		[global::MessagePack.KeyAttribute("specialSeasonId")]
		public int specialSeasonId;

		[global::MessagePack.KeyAttribute("archivePublishedAt")]
		public long archivePublishedAt;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("isNextGrade")]
		public bool isNextGrade;

		[global::MessagePack.IgnoreMemberAttribute]
		public ArchiveDisplayType ArchiveDisplayType
		{
			get
			{
				if (string.IsNullOrEmpty(archiveDisplayType))
				{
					return ArchiveDisplayType.normal;
				}
				return global::CP.TextUtility.StringToEnum(archiveDisplayType, ArchiveDisplayType.normal);
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool ExistsScenario => !string.IsNullOrEmpty(scenarioId);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = actionSetType;
			actionSetType = ((text == null) ? null : string.Intern(text));
			string text2 = archiveDisplayType;
			archiveDisplayType = ((text2 == null) ? null : string.Intern(text2));
		}
	}
}
