using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicVocalModel
	{
		public MasterMusicVocal MasterMusicVocal;

		public int Id => MasterMusicVocal.id;

		public int MusicId => MasterMusicVocal.musicId;

		public MusicVocalType MusicVocalType { get; }

		public int Seq => MasterMusicVocal.seq;

		public int ReleaseConditionId => MasterMusicVocal.releaseConditionId;

		public string Caption => MasterMusicVocal.caption;

		public global::System.Collections.Generic.List<global::Sekai.MasterMusicVocalCharacterModel> Characters { get; }

		public string AssetBundleName => MasterMusicVocal.assetbundleName;

		public int SpecialSeasonId => MasterMusicVocal.specialSeasonId;

		public long ArchivePublishedAt => MasterMusicVocal.archivePublishedAt;

		public ArchiveDisplayType ArchiveDisplayType { get; }

		public bool IsStreamingLiveVersion => MusicVocalType == MusicVocalType.streaming_live;

		public string VocalText { get; }

		public bool IsVirtualSingerVer
		{
			get
			{
				MusicVocalType musicVocalType = MusicVocalType;
				return ((int)(musicVocalType & MusicVocalType.sekai) | (int)((uint)musicVocalType >> 2 << 2)) == 0;
			}
		}

		public bool ExistsCharacterByUnitType(UnitType unitType)
		{
			return Characters.Any((MasterMusicVocalCharacterModel x) => x.GetUnitType() == unitType);
		}

		public MasterMusicVocalModel(MasterMusicVocal masterMusicVocal)
		{
			if (masterMusicVocal != null)
			{
				MasterMusicVocal = masterMusicVocal;
				MusicVocalType musicVocalType;
				if (global::System.Enum.TryParse<MusicVocalType>(MasterMusicVocal.musicVocalType, out var result))
				{
					musicVocalType = result;
				}
				else
				{
					global::UnityEngine.Debug.LogError("invalid music vocal type: " + MasterMusicVocal.musicVocalType);
					musicVocalType = MusicVocalType.original_song;
				}
				MasterMusicVocal masterMusicVocal2 = MasterMusicVocal;
				MusicVocalType = musicVocalType;
				ArchiveDisplayType archiveDisplayType;
				if (global::System.Enum.TryParse<ArchiveDisplayType>(masterMusicVocal2.archiveDisplayType, out var result2))
				{
					archiveDisplayType = result2;
				}
				else
				{
					string archiveDisplayType2 = MasterMusicVocal.archiveDisplayType;
					if (archiveDisplayType2 != null)
					{
						global::CP.LogUtility.LogError("不正なタグ種別です > " + archiveDisplayType2);
					}
					archiveDisplayType = ArchiveDisplayType.normal;
				}
				MasterMusicVocal masterMusicVocal3 = MasterMusicVocal;
				ArchiveDisplayType = archiveDisplayType;
				Characters = masterMusicVocal3.characters.Select((MasterMusicVocalCharacter musicVocal) => new MasterMusicVocalCharacterModel(musicVocal)).ToList();
				VocalText = GetVocalText();
			}
			else
			{
				global::UnityEngine.Debug.LogError("master music vocal is null");
			}
		}

		private string GetVocalText()
		{
			if (MusicVocalType == MusicVocalType.instrumental)
			{
				return WordingManager.Get("WORD_INSTRUMENTLE_VERSION");
			}
			return GetVocalInfoStr();
		}

		private string GetVocalInfoStr()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			foreach (MasterMusicVocalCharacterModel item in Characters.OrderBy((MasterMusicVocalCharacterModel x) => x._masterMusicVocalCharacter.seq))
			{
				string arg;
				global::System.Text.StringBuilder stringBuilder2;
				switch (item.CharacterType)
				{
				case CharacterType.outside_character:
				{
					MasterOutsideCharacter masterOutsideCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterOutsideCharacter(item._masterMusicVocalCharacter.characterId);
					if (masterOutsideCharacter != null)
					{
						arg = masterOutsideCharacter.name;
						goto IL_021b;
					}
					global::UnityEngine.Debug.LogError($"not found character: {item._masterMusicVocalCharacter.characterId}");
					break;
				}
				default:
					arg = string.Empty;
					goto IL_021b;
				case CharacterType.game_character:
					{
						MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(item._masterMusicVocalCharacter.characterId);
						if (masterGameCharacter != null)
						{
							arg = masterGameCharacter.FullName;
							goto IL_021b;
						}
						global::UnityEngine.Debug.LogError($"not found character: {item._masterMusicVocalCharacter.characterId}");
						break;
					}
					IL_021b:
					stringBuilder2 = stringBuilder.AppendFormat("{0}、", arg);
					break;
				}
			}
			string text = stringBuilder.ToString();
			if (string.IsNullOrEmpty(text))
			{
				global::CP.LogUtility.LogError("MusicUtility.GetVocalInfoStr ヴォーカルキャラクター名が設定されていません");
			}
			else
			{
				text = text.Substring(0, text.Length + -1);
			}
			return text;
		}
	}
}
