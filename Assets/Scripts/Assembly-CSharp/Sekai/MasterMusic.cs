using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterMusic
	{
		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("releaseConditionId")]
		public int releaseConditionId;

		[global::MessagePack.KeyAttribute("title")]
		public string title;

		[global::MessagePack.KeyAttribute("pronunciation")]
		public string pronunciation;

		[global::MessagePack.KeyAttribute("creatorArtistId")]
		public int creatorArtistId;

		[global::MessagePack.KeyAttribute("lyricist")]
		public string lyricist;

		[global::MessagePack.KeyAttribute("composer")]
		public string composer;

		[global::MessagePack.KeyAttribute("arranger")]
		public string arranger;

		[global::MessagePack.KeyAttribute("dancerCount")]
		public int dancerCount;

		[global::MessagePack.KeyAttribute("selfDancerPosition")]
		public int selfDancerPosition;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("liveTalkBackgroundAssetbundleName")]
		public string liveTalkBackgroundAssetbundleName;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("publishedAt")]
		public long publishedAt;

		[global::MessagePack.KeyAttribute("releasedAt")]
		public long releasedAt;

		[global::MessagePack.KeyAttribute("liveStageId")]
		public int liveStageId;

		[global::MessagePack.KeyAttribute("fillerSec")]
		public float fillerSec;

		[global::MessagePack.KeyAttribute("musicCollaborationId")]
		public int musicCollaborationId;

		[global::MessagePack.KeyAttribute("isNewlyWrittenMusic")]
		public bool isNewlyWrittenMusic;

		[global::MessagePack.KeyAttribute("isFullLength")]
		public bool isFullLength;

		[global::MessagePack.KeyAttribute("secForMusicScoreMaker")]
		public int secForMusicScoreMaker;

		[global::MessagePack.KeyAttribute("isAvailableForMusicScoreMaker")]
		public bool isAvailableForMusicScoreMaker;

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime PublishedTime => TimeUtility.TimestampToDateTime(publishedAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime ReleasedTime => TimeUtility.TimestampToDateTime(releasedAt);

		[global::MessagePack.IgnoreMemberAttribute]
		public MusicCategory[] Categories
		{
			get
			{
				if (!(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance == null))
				{
					if (!global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.IsMusicCategoriesMasterAvailable())
					{
						return global::System.Array.Empty<MusicCategory>();
					}
					return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetPublishedMusicCategoryNames(id).ToArray();
				}
				return global::System.Array.Empty<MusicCategory>();
			}
		}
	}
}
