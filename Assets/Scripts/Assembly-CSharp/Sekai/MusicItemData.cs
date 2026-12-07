using System;
using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public class MusicItemData
	{
		private global::System.Collections.Generic.Dictionary<int, int> PlayLevelTable;

		public int MusicId { get; private set; }

		public MasterMusic MusicData { get; private set; }

		public MasterMusicVocalModel VocalData { get; private set; }

		public MusicSettingData MusicSettingData { get; private set; }

		public string CreatorName { get; private set; }

		public string VocalName { get; private set; }

		public global::System.DateTime PublishTime { get; private set; }

		public bool IsPublished { get; private set; }

		public bool IsReleasedMusic { get; private set; }

		public MasterMusicCollaboration MasterMusicCollaboration { get; private set; }

		public bool IsCollaboration => MasterMusicCollaboration != null;

		public MusicItemData(int musicId)
		{
			MusicId = musicId;
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			MusicData = masterMusicAll.music;
			MusicSettingData = MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(MusicId);
			MasterMusicVocalModel masterMusicVocalModel = MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(masterMusicAll), ApplicationLocalSettings.LoadFromStorage().DefaultMusicType);
			int vocalId;
			if (MusicSettingData.VocalId != 0)
			{
				if (MusicData == null)
				{
					vocalId = masterMusicVocalModel.Id;
				}
				else
				{
					int num = SpecialSeasonUtility.GetCurrentSpecialSeason()?.id ?? 0;
					MasterMusicVocal masterMusicVocal = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(MusicSettingData.VocalId);
					vocalId = (SpecialSeasonUtility.IsAprilFool() ? MusicSettingData.VocalId : ((num != masterMusicVocal.specialSeasonId) ? masterMusicVocalModel.Id : MusicSettingData.VocalId));
				}
			}
			else
			{
				vocalId = masterMusicVocalModel.Id;
			}
			ChangeMusicVocal(vocalId);
			CreatorName = MusicUtility.GetCreatorInfoStr(masterMusicAll.ArtistName);
			VocalName = MusicUtility.GetVocalText(VocalData);
			PublishTime = TimeUtility.TimestampToDateTime(masterMusicAll.music.publishedAt);
			IsPublished = TimeUtility.IsPassedCurrentTime(masterMusicAll.music.publishedAt);
			MasterMusicCollaboration = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicCollaboration(MusicData.musicCollaborationId);
			CheckReleasedMusic();
			InitializePlayLevelTable();
		}

		private void InitializePlayLevelTable()
		{
			PlayLevelTable = new global::System.Collections.Generic.Dictionary<int, int>(MusicUtility.MusicDifficultySize());
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			MasterMusicDifficulty[] musicDifficulties = masterMusicAll.musicDifficulties;
			int num = 0;
			long num2 = 0L;
			while (num < musicDifficulties.Length)
			{
				MasterMusicDifficulty masterMusicDifficulty = musicDifficulties[(nint)num2];
				MusicDifficulty musicDifficulty = masterMusicDifficulty.MusicDifficulty;
				bool flag = PlayLevelTable.ContainsKey((int)musicDifficulty);
				global::System.Collections.Generic.Dictionary<int, int> playLevelTable = PlayLevelTable;
				int playLevel = masterMusicDifficulty.playLevel;
				if (flag)
				{
					playLevelTable[(int)musicDifficulty] = playLevel;
				}
				else
				{
					playLevelTable.Add((int)musicDifficulty, playLevel);
				}
				musicDifficulties = masterMusicAll.musicDifficulties;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void ChangeMusicVocal(int vocalId)
		{
			VocalData = new MasterMusicVocalModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(vocalId));
		}

		public void ChangeMusicVocal(DefaultMusicType musicType)
		{
			if (MusicSettingData.VocalId == 0 || !IsReleasedMusic)
			{
				ChangeMusicVocal(MusicUtility.GetMasterMusicVocal(new MasterMusicAllModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId)), musicType).Id);
			}
		}

		private void CheckReleasedMusic()
		{
			IsReleasedMusic = false;
			global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserMusicVocal> userMusicVocals = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMusicVocals(MusicId);
			if (userMusicVocals == null || VocalData == null)
			{
				return;
			}
			if (userMusicVocals.FirstOrDefault((UserMusicVocal x) =>
			{
				MasterMusicVocalModel masterMusicVocalModel = VocalData;
				return x.musicVocalId == masterMusicVocalModel.Id;
			}) == null)
			{
				if (VocalData.SpecialSeasonId >= 1)
				{
					IsReleasedMusic = true;
				}
			}
			else
			{
				IsReleasedMusic = true;
			}
		}

		public void UpdateVocalName()
		{
			int vocalId = MusicSettingData.VocalId;
			if (vocalId != 0)
			{
				VocalName = MusicUtility.GetVocalText(new MasterMusicVocalModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicVocal(vocalId)));
			}
		}

		public bool ExistsDifficulty(MusicDifficulty difficultyType)
		{
			return PlayLevelTable.ContainsKey((int)difficultyType);
		}

		public int GetPlayLevel(MusicDifficulty difficultyType)
		{
			if (PlayLevelTable.TryGetValue((int)difficultyType, out var value))
			{
				return value;
			}
			if (difficultyType != MusicDifficulty.none)
			{
				return 0;
			}
			MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicId);
			object[] array = new object[2] { masterMusicAll.id, null };
			object obj = MusicDifficulty.none;
			if (obj != null)
			{
				array[1] = obj;
				global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
				return -1;
			}
			array[1] = obj;
			global::CP.LogUtility.LogError("定義外の楽曲難易度. musicId.{0} difficultyType.{1}", array);
			return -1;
		}

		public bool IsReleased()
		{
			return global::System.Array.Find(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicList.userMusics, (UserMusic t) => t.musicId == MusicId) != null;
		}
	}
}
