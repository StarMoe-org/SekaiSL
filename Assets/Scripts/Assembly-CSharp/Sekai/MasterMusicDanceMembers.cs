using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicDanceMembers
	{
		public const string MUSIC_DANCEMEMBER_UNIT_PIAPRO = "piapro";

		public const string MUSIC_DANCEMEMBER_UNIT_PARK = "theme_park";

		public const string MUSIC_DANCEMEMBER_UNIT_IDOL = "idol";

		public const string MUSIC_DANCEMEMBER_UNIT_STREET = "street";

		public const string MUSIC_DANCEMEMBER_UNIT_LIGHT = "light_sound";

		public const string MUSIC_DANCEMEMBER_UNIT_REFUSAL = "scool_refusal";

		public const string MUSIC_DANCEMEMBER_UNIT_NONE = "none";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("defaultMusicType")]
		public string defaultMusicType;

		[global::MessagePack.KeyAttribute("characterId1")]
		public int characterId1;

		[global::MessagePack.KeyAttribute("characterId2")]
		public int characterId2;

		[global::MessagePack.KeyAttribute("characterId3")]
		public int characterId3;

		[global::MessagePack.KeyAttribute("characterId4")]
		public int characterId4;

		[global::MessagePack.KeyAttribute("characterId5")]
		public int characterId5;

		[global::MessagePack.KeyAttribute("unit1")]
		public string unit1;

		[global::MessagePack.KeyAttribute("unit2")]
		public string unit2;

		[global::MessagePack.KeyAttribute("unit3")]
		public string unit3;

		[global::MessagePack.KeyAttribute("unit4")]
		public string unit4;

		[global::MessagePack.KeyAttribute("unit5")]
		public string unit5;

		[global::MessagePack.IgnoreMemberAttribute]
		public DefaultMusicType DefaultMusicType => global::CP.TextUtility.StringToEnum(defaultMusicType, DefaultMusicType.sekai);
	}
}
