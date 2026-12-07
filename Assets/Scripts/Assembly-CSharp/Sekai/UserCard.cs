using System;
using CP;
using MessagePack;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class UserCard
	{
		public const string SPECIAL_TRAINING_DONE = "done";

		public const string SPECIAL_TRAINING_DO_NOTHING = "not_doing";

		public const string DEFAULT_IMAGE_ORIGINAL = "original";

		public const string DEFAULT_IMAGE_SPECIAL_TRAINING = "special_training";

		public const string DEFAULT_IMAGE_NORMAL = "normal";

		[global::MessagePack.KeyAttribute("userId")]
		public long userId;

		[global::MessagePack.KeyAttribute("cardId")]
		public int cardId;

		[global::MessagePack.KeyAttribute("level")]
		public int level;

		[global::MessagePack.KeyAttribute("exp")]
		public int exp;

		[global::MessagePack.KeyAttribute("totalExp")]
		public int totalExp;

		[global::MessagePack.KeyAttribute("skillLevel")]
		public int skillLevel;

		[global::MessagePack.KeyAttribute("skillExp")]
		public int skillExp;

		[global::MessagePack.KeyAttribute("totalSkillExp")]
		public int totalSkillExp;

		[global::MessagePack.KeyAttribute("masterRank")]
		public int masterRank;

		[global::MessagePack.KeyAttribute("specialTrainingStatus")]
		public string specialTrainingStatus;

		[global::MessagePack.KeyAttribute("defaultImage")]
		public string defaultImage;

		[global::MessagePack.KeyAttribute("duplicateCount")]
		public int duplicateCount;

		[global::MessagePack.KeyAttribute("createdAt")]
		public long createdAt;

		[global::MessagePack.KeyAttribute("episodes")]
		public UserCardEpisode[] episodes;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool DoneSpecialTraining => specialTrainingStatus == "done";

		[global::MessagePack.IgnoreMemberAttribute]
		public TrainingStatus TrainingStatus => global::CP.TextUtility.StringToEnum(specialTrainingStatus, TrainingStatus.normal);

		public UserCard(UserCard source)
		{
			userId = source.userId;
			int num = source.cardId;
			int num2 = source.level;
			int num3 = source.exp;
			int num4 = source.totalExp;
			cardId = num;
			level = num2;
			exp = num3;
			totalExp = num4;
			int num5 = source.skillLevel;
			int num6 = source.skillExp;
			int num7 = source.totalSkillExp;
			int num8 = source.masterRank;
			skillLevel = num5;
			skillExp = num6;
			totalSkillExp = num7;
			masterRank = num8;
			specialTrainingStatus = source.specialTrainingStatus;
			defaultImage = source.defaultImage;
			duplicateCount = source.duplicateCount;
			createdAt = source.createdAt;
			episodes = new UserCardEpisode[source.episodes?.Length ?? 0];
			UserCardEpisode[] array = episodes;
			long num9 = 4L;
			while (true)
			{
				if (num9 + -4L >= array.Length)
				{
					return;
				}
				UserCardEpisode userCardEpisode = new UserCardEpisode(source.episodes[(nint)(num9 + -4L)]);
				if (userCardEpisode != null)
				{
					object obj = userCardEpisode;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array[(nint)(num9 + -4L)] = userCardEpisode;
				array = episodes;
				num9++;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public UserCard(AnotherUserCard source)
		{
			userId = 0L;
			int num = source.cardId;
			int num2 = source.level;
			exp = 0;
			totalExp = 0;
			skillLevel = 0;
			skillExp = 0;
			totalSkillExp = 0;
			cardId = num;
			level = num2;
			masterRank = source.masterRank;
			specialTrainingStatus = source.specialTrainingStatus;
			defaultImage = source.defaultImage;
			duplicateCount = 0;
			createdAt = 0L;
			episodes = global::System.Array.Empty<UserCardEpisode>();
		}

		public UserCard()
		{
		}
	}
}
