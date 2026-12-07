using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai
{
	public class MasterMusicModel
	{
		public int Id => MasterMusic.id;

		public int Seq => MasterMusic.seq;

		public int ReleaseConditionId => MasterMusic.releaseConditionId;

		public string Title => MasterMusic.title;

		public string Pronunciation => MasterMusic.pronunciation;

		public int CreatorArtistId => MasterMusic.creatorArtistId;

		public string Lyricist => MasterMusic.lyricist;

		public string Composer => MasterMusic.composer;

		public string Arranger => MasterMusic.arranger;

		public int DancerCount => MasterMusic.dancerCount;

		public int SelfDancerPosition => MasterMusic.selfDancerPosition;

		public string AssetBundleName => MasterMusic.assetbundleName;

		public string LiveTalkBackgroundAssetbundleName => MasterMusic.liveTalkBackgroundAssetbundleName;

		public string Description => MasterMusic.description;

		public long PublishedAt => MasterMusic.publishedAt;

		public long ReleasedAt => MasterMusic.releasedAt;

		public int LiveStageId => MasterMusic.liveStageId;

		public float FillerSec => MasterMusic.fillerSec;

		public int MusicCollaborationId => MasterMusic.musicCollaborationId;

		public bool IsNewlyWrittenMusic => MasterMusic.isNewlyWrittenMusic;

		public bool IsAvailableForMusicScoreMaker => MasterMusic.isAvailableForMusicScoreMaker;

		public global::System.DateTime PublishedTime { get; }

		public global::System.DateTime ReleasedTime { get; }

		public global::System.Collections.Generic.List<global::Sekai.MusicCategory> Categories { get; }

		public bool HasAnyMusicVideo
		{
			get
			{
				if (!HasMusicVideo)
				{
					if (Has2DMusicVideo)
					{
						return true;
					}
					return HasOriginalMusicVideo;
				}
				return true;
			}
		}

		public bool HasMusicVideo { get; }

		public bool Has2DMusicVideo { get; }

		public bool HasOriginalMusicVideo { get; }

		public MasterMusic MasterMusic { get; }

		public bool IsFullLength => MasterMusic.isFullLength;

		public MasterMusicModel(MasterMusic masterMusic)
		{
			if (masterMusic != null)
			{
				MasterMusic = masterMusic;
				PublishedTime = masterMusic.PublishedTime;
				ReleasedTime = masterMusic.ReleasedTime;
				Categories = BuildCategories(masterMusic);
				HasMusicVideo = Categories.Any((MusicCategory x) => x == MusicCategory.mv);
				Has2DMusicVideo = Categories.Any((MusicCategory x) => x == MusicCategory.mv_2d);
				HasOriginalMusicVideo = Categories.Any((MusicCategory x) => x == MusicCategory.original);
			}
			else
			{
				global::UnityEngine.Debug.LogError("MasterMusic is null");
			}
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicCategory> BuildCategories(MasterMusic masterMusic)
		{
			if (!(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null))
			{
				if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.IsMusicCategoriesMasterAvailable())
				{
					return new global::System.Collections.Generic.List<global::Sekai.MusicCategory>();
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetPublishedMusicCategoryNames(masterMusic.id);
			}
			return new global::System.Collections.Generic.List<global::Sekai.MusicCategory>();
		}
	}
}
