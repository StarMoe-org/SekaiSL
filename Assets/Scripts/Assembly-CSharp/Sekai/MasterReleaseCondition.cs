using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterReleaseCondition : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("sentence")]
		public string sentence;

		[global::MessagePack.KeyAttribute("releaseConditionType")]
		public string releaseConditionType;

		[global::MessagePack.KeyAttribute("releaseConditionTypeId")]
		public int releaseConditionTypeId;

		[global::MessagePack.KeyAttribute("releaseConditionTypeId2")]
		public int? releaseConditionTypeId2;

		[global::MessagePack.KeyAttribute("releaseConditionTypeLevel")]
		public int releaseConditionTypeLevel;

		[global::MessagePack.KeyAttribute("releaseConditionTypeQuantity")]
		public int releaseConditionTypeQuantity;

		[global::MessagePack.KeyAttribute("releaseConditionTypeDate")]
		public long releaseConditionTypeDate;

		[global::MessagePack.IgnoreMemberAttribute]
		public ReleaseConditionType ReleaseConditionType => global::CP.TextUtility.StringToEnum(releaseConditionType, ReleaseConditionType.none);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ReleaseConditionTypeDate => TimeUtility.TimestampToDateTime(releaseConditionTypeDate);

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = releaseConditionType;
			releaseConditionType = ((text == null) ? null : string.Intern(text));
		}
	}
}
