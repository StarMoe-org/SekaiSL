using CP;
using Sekai.ApiData;

namespace Sekai
{
	public sealed class UserMysekaiHousingCompetitionDataModel
	{
		private readonly global::Sekai.ApiData.UserMysekaiHousingCompetition _userMysekaiHousingCompetition;

		public string Name => _userMysekaiHousingCompetition?.name;

		public string ThumbnailPath => _userMysekaiHousingCompetition?.thumbnailPath;

		public string SearchId => _userMysekaiHousingCompetition?.mysekaiHousingCompetitionSearchId;

		public string Comment => _userMysekaiHousingCompetition?.word;

		public bool IsValid => _userMysekaiHousingCompetition != null;

		public UserMysekaiHousingCompetitionDataModel(int mysekaiHousingCompetitionId)
		{
			_userMysekaiHousingCompetition = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetMysekaiHousingCompetition(mysekaiHousingCompetitionId);
		}
	}
}
