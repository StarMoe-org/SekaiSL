using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiConvertItem : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemTabId")]
		public int mysekaiConvertItemTabId;

		[global::MessagePack.KeyAttribute("consumeResourceBoxId")]
		public int consumeResourceBoxId;

		[global::MessagePack.KeyAttribute("mysekaiConvertItemObtainType")]
		public string mysekaiConvertItemObtainType;

		[global::MessagePack.KeyAttribute("externalId")]
		public int externalId;

		[global::MessagePack.KeyAttribute("requiredConvertFixtureLevel")]
		public int requiredConvertFixtureLevel;

		[global::MessagePack.KeyAttribute("convertMinutes")]
		public int convertMinutes;

		[global::MessagePack.KeyAttribute("refreshCycle")]
		public string refreshCycle;

		[global::MessagePack.KeyAttribute("convertLimit")]
		public int convertLimit;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("onceConvertLimit")]
		public int onceConvertLimit;

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.RefreshType RefreshType { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsResetItem { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasConvertLimit => convertLimit > 0;

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			
			IsResetItem = (RefreshType = global::CP.TextUtility.StringToEnum(refreshCycle, global::Sekai.RefreshType.none)) != global::Sekai.RefreshType.none;
		}
	}
}
