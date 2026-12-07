using CP.Extensions;
using MessagePack;
using UnityEngine;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterPenlightColor
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("colorCode")]
		public string colorCode;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("characterId")]
		public int characterId;

		[global::MessagePack.KeyAttribute("unit")]
		public string unit;

		[global::MessagePack.IgnoreMemberAttribute]
		public UnitType UnitType => unit.TryGetEnum<UnitType>();

		[global::MessagePack.IgnoreMemberAttribute]
		public global::UnityEngine.Color Color => ColorUtility.Create(colorCode);
	}
}
