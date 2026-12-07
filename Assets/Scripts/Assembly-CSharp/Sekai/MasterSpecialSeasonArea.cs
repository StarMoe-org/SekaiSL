using CP.Extensions;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterSpecialSeasonArea : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("specialSeasonId")]
		public int specialSeasonId;

		[global::MessagePack.KeyAttribute("areaId")]
		public int areaId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("fileName")]
		public string fileName;

		[global::MessagePack.KeyAttribute("specialSeasonAreaUseType")]
		public string specialSeasonAreaUseType;

		[global::MessagePack.IgnoreMemberAttribute]
		public SpecialSeasonAreaUseType Type { get; private set; }

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			Type = specialSeasonAreaUseType.TryGetEnum(SpecialSeasonAreaUseType.none);
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}
	}
}
