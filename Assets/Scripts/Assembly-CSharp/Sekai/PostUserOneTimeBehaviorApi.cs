using CP;

namespace Sekai
{
	public sealed class PostUserOneTimeBehaviorApi : APICaller<EmptyRequest, SuiteUserCommonResponse>
	{
		private OneTimeBehaviorType type;

		public PostUserOneTimeBehaviorApi(OneTimeBehaviorType type)
		{
			this.type = type;
		}

		public override string Execute(APICore<EmptyRequest, SuiteUserCommonResponse>.OnAPIEventHandler onCallBackResponse)
		{
			if (onCallBackResponse != null)
			{
				AddCallback(onCallBackResponse);
			}
			return Call($"user/{(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId)}/one-time-behavior/{type.ToString().ToUpper()}", APICoreParam.Method.POST, null, OnCallBack);
		}

		private void OnCallBack(APICore<EmptyRequest, SuiteUserCommonResponse> apiCore)
		{
			if (apiCore.Result.State == APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
			}
			onFinishAPI?.Invoke(apiCore);
		}
	}
}
