using System.Collections.Generic;
using System.Linq;
using CP;

namespace Sekai
{
	public class UserCardModel
	{
		private const string SPECIAL_TRAINING_DONE = "done";

		private UserCard userData;

		public long UserId => userData?.userId ?? 0L;

		public int CardId => userData?.cardId ?? 0;

		public int Level => userData?.level ?? 0;

		public int Exp => userData?.exp ?? 0;

		public int TotalExp => userData?.totalExp ?? 0;

		public int SkillLevel => userData?.skillLevel ?? 0;

		public int SkillExp => userData?.skillExp ?? 0;

		public int TotalSkillExp => userData?.totalSkillExp ?? 0;

		public int MasterRank => userData?.masterRank ?? 0;

		public string SpecialTrainingStatus
		{
			get
			{
				string text = userData?.specialTrainingStatus;
				return (text != null) ? text : "";
			}
		}

		public CardTrainingType TrainingType { get; }

		public string DefaultImage
		{
			get
			{
				string text = userData?.defaultImage;
				return (text != null) ? text : "";
			}
		}

		public int DuplicateCount => userData?.duplicateCount ?? 0;

		public long CreatedAt => userData?.createdAt ?? 0L;

		public global::System.Collections.Generic.List<global::Sekai.UserCardEpisode> Episodes { get; }

		public UserCardEpisodeModel EpisodeFirst { get; }

		public UserCardEpisodeModel EpisodeLast { get; }

		public bool DoneSpecialTraining
		{
			get
			{
				string text = userData?.specialTrainingStatus;
				return ((text != null) ? text : "") == "done";
			}
		}

		public bool Exists => userData != null;

		public UserCardModel(UserCard userData)
		{
			this.userData = userData;
			UserCardEpisode userCardEpisode;
			if (userData != null)
			{
				string text = this.userData?.specialTrainingStatus;
				TrainingType = ((((text != null) ? text : "") == "done") ? CardTrainingType.AfterTraining : CardTrainingType.Normal);
				global::System.Collections.Generic.List<global::Sekai.UserCardEpisode> list = userData.episodes?.Select((UserCardEpisode episode) => new UserCardEpisode(episode)).ToList();
				if (list == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.UserCardEpisode>();
				}
				Episodes = list;
				EpisodeFirst = new UserCardEpisodeModel((!Episodes.Any()) ? null : Episodes[0]);
				userCardEpisode = ((Episodes.Count() <= 1) ? null : Episodes[1]);
			}
			else
			{
				Episodes = new global::System.Collections.Generic.List<global::Sekai.UserCardEpisode>();
				EpisodeFirst = new UserCardEpisodeModel(null);
				userCardEpisode = null;
			}
			EpisodeLast = new UserCardEpisodeModel(userCardEpisode);
		}

		public UserCardModel(int id)
			: this(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetCard(id))
		{
		}
	}
}
