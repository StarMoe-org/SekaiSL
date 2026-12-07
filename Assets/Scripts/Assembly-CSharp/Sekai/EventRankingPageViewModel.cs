using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public sealed class EventRankingPageViewModel
	{
		public enum RankingPageType
		{
			NormalRanking,
			RankingBorder
		}

		

		public UserRankingStatus UserRankingStatus { get; }

		public EventRankingAPIType EventRankingType { get; }

		public UserRanking[] CommonEventUserRankings { get; }

		public bool IsEventAggregate { get; }

		public bool ShouldShowOwnFrame => PageType == RankingPageType.NormalRanking;

		public RankingPageType PageType { get; }

		

		

		

		

		

		public bool ExistsCommonRanking()
		{
			return !CommonEventUserRankings.IsNullOrEmpty();
		}

		public bool IsAggregateWorldBloomChapter(int characterId)
		{
			
			
			global::CP.LogUtility.LogError($"キャラクターに紐づくチャプターが存在しません > characterId : {characterId}");
			return false;
		}

		

		public UserRanking[] GetUserRankings(int? gameCharacterId = null)
		{
			if (gameCharacterId.HasValue)
			{
				
			}
			return CommonEventUserRankings;
		}

		public bool ExistsWorldBloomRankings(int gameCharacterId)
		{
			
			return false;
		}

		

		public UserRanking GetOwnRanking()
		{
			return CommonEventUserRankings?.FirstOrDefault((UserRanking ranking) => ranking.userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId);
		}
	}
}
