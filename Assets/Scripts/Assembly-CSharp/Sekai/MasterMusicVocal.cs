using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusicVocal : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("musicVocalType")]
		public string musicVocalType;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("caption")]
		public string caption;

		[global::MessagePack.KeyAttribute("characters")]
		public MasterMusicVocalCharacter[] characters;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("specialSeasonId")]
		public int specialSeasonId;

		[global::MessagePack.KeyAttribute("archivePublishedAt")]
		public long archivePublishedAt;

		[global::MessagePack.KeyAttribute("archiveDisplayType")]
		public string archiveDisplayType;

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
		public MusicVocalType MusicVocalType => global::CP.TextUtility.StringToEnum(musicVocalType, MusicVocalType.original_song);

		public bool ExistsCharacterByUnitType(UnitType unitType)
		{
			return characters.Any((MasterMusicVocalCharacter x) => x.GetUnitType() == unitType);
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			string text = musicVocalType;
			musicVocalType = ((text == null) ? null : string.Intern(text));
			string text2 = caption;
			caption = ((text2 == null) ? null : string.Intern(text2));
		}
	}
}
