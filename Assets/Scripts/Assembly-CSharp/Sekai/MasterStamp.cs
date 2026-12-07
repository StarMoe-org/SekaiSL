using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterStamp
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("stampType")]
		public string stampType;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("balloonAssetbundleName")]
		public string balloonAssetbundleName;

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

		[global::MessagePack.KeyAttribute("gameCharacterUnitId")]
		public int gameCharacterUnitId;

		[global::MessagePack.KeyAttribute("archivePublishedAt")]
		public long archivePublishedAt;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.IgnoreMemberAttribute]
		public int[] CharacterIds
		{
			get
			{
				int[] array = new int[5];
				int num = array.Length;
				array[0] = characterId1;
				array[1] = characterId2;
				array[2] = characterId3;
				array[3] = characterId4;
				array[4] = characterId5;
				return array;
			}
		}
	}
}
