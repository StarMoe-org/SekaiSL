using System;
using Sekai.ApiData;

namespace Sekai.Api
{
	public sealed class GetUserMysekaiHousingCompetitionListApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse>
	{
		private readonly long _userId;

		private readonly int _mysekaiHousingCompetitionId;

		private readonly bool _isLottery;

		public GetUserMysekaiHousingCompetitionListApi(long userId, int mysekaiHousingCompetitionId, bool isLottery)
		{
			_userId = userId;
			_mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			_isLottery = isLottery;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{_userId}/mysekai/housing-competition/{_mysekaiHousingCompetitionId}/list?isLottery={_isLottery}", global::Sekai.APICoreParam.Method.GET, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiHousingCompetitionGetResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
