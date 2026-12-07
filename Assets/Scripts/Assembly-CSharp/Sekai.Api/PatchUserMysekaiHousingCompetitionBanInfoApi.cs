using System;

namespace Sekai.Api
{
	public sealed class PatchUserMysekaiHousingCompetitionBanInfoApi : global::Sekai.APICaller<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>
	{
		private readonly long userId;

		private readonly int mysekaiHousingCompetitionId;

		private readonly int seq;

		public PatchUserMysekaiHousingCompetitionBanInfoApi(long userId, int mysekaiHousingCompetitionId, int seq)
		{
			this.userId = userId;
			this.mysekaiHousingCompetitionId = mysekaiHousingCompetitionId;
			this.seq = seq;
		}

		public override string Execute(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
				if (obj is not null)
				{
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler onAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
					onFinishAPI = onAPIEventHandler;
					if (!(obj is global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse>.OnAPIEventHandler))
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					onFinishAPI = null;
				}
			}
			return Call($"user/{userId}/mysekai/housing-competition/{mysekaiHousingCompetitionId}/ban-info/{seq}", global::Sekai.APICoreParam.Method.PATCH, null, OnCallBack);
		}

		private void OnCallBack(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse> apiCore)
		{
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
