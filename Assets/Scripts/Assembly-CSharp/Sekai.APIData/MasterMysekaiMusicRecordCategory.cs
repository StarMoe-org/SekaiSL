using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMysekaiMusicRecordCategory : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("mysekaiMusicTrackType")]
		public string mysekaiMusicTrackType;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.UnitType UnitType { get; private set; }

		

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			UnitType = global::CP.TextUtility.StringToEnum(unit, global::Sekai.UnitType.none);
			
		}
	}
}
