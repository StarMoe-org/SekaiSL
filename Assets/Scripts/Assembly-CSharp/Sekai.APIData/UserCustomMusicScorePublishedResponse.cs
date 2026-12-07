using System.Collections.Generic;
using CP;
using MessagePack;

namespace Sekai.ApiData
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCustomMusicScorePublishedResponse
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public bool isOfficialScore;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreInfoJson")]
		public UserCustomMusicScoreInfo userCustomMusicScoreInfoJson;

		[global::MessagePack.KeyAttribute("userCustomMusicScoreId")]
		public string userCustomMusicScoreId;

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("userName")]
		public string userName;

		[global::MessagePack.KeyAttribute("musicId")]
		public int musicId;

		[global::MessagePack.KeyAttribute("customMusicScoreTags")]
		public global::System.Collections.Generic.List<int> customMusicScoreTags;

		[global::MessagePack.KeyAttribute("musicDifficultyType")]
		public string musicDifficultyType;

		[global::MessagePack.KeyAttribute("playLevel")]
		public int playLevel;

		[global::MessagePack.KeyAttribute("description")]
		public string description;

		[global::MessagePack.KeyAttribute("isDerivativeAllowed")]
		public bool isDerivativeAllowed;

		[global::MessagePack.KeyAttribute("previewStartTimeSec")]
		public float previewStartTimeSec;

		[global::MessagePack.KeyAttribute("publishedAt")]
		public long publishedAt;

		[global::MessagePack.KeyAttribute("reviewCount")]
		public int reviewCount;

		[global::MessagePack.KeyAttribute("playCount")]
		public int playCount;

		[global::MessagePack.KeyAttribute("fullComboRate")]
		public float fullComboRate;

		[global::MessagePack.KeyAttribute("customMusicScoreSearchSortValue")]
		public float customMusicScoreSearchSortValue;

		[global::MessagePack.KeyAttribute("playResult")]
		public string playResult;

		[global::MessagePack.KeyAttribute("isReviewed")]
		public bool isReviewed;

		[global::MessagePack.KeyAttribute("isReviewAllowed")]
		public bool isReviewAllowed;

		[global::MessagePack.IgnoreMemberAttribute]
		public string ResolvedUserName
		{
			get
			{
				long num = userId;
				global::Sekai.UserAccountManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance;
				string text;
				if (instance is null)
				{
					text = null;
				}
				else
				{
					global::Sekai.UserAccountData data = instance.Data;
					if (data == null)
					{
						text = null;
					}
					else
					{
						long value = data.UserId;
						long? num2 = null;
						num2 = value;
						text = (num2.HasValue ? ((num == num2.GetValueOrDefault()) ? global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance?.Information?.UserName : null) : null);
					}
				}
				if (text == null)
				{
					text = userName;
				}
				return text;
			}
		}

		public global::Sekai.MusicClearStatus GetClearStatus()
		{
			return global::Sekai.MusicUtility.GetClearStatusFromPlayResult(playResult);
		}
	}
}
