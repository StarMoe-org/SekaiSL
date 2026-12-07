using Cysharp.Threading.Tasks;
using Sekai.ApiData;

namespace Sekai.Service
{
	public class UserDataService : ServiceBase
	{
		private global::Sekai.UserBillableLimitAgeReceiveResponse userBillableLimitAgeReceiveResponse;

		private global::Sekai.UserColorfulPassReceiveResponse userColorfulPassReceiveResponse;

		private global::Sekai.ApiData.UserMysekaiColorfulPass userMysekaiColorfulPass;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserBillableLimitAgeReceiveResponse> CheckAge(int year, int month, int day)
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userBillableLimitAgeReceiveResponse;
		}

		private void OnFinishBillableLimitAgeAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserBillableLimitAgeReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userBillableLimitAgeReceiveResponse = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateAge(int year, int month, int day)
		{
			status = Status.None;
			global::Sekai.UserRegistration userRegistration = new global::Sekai.UserRegistration();
			userRegistration.yearOfBirth = year;
			userRegistration.monthOfBirth = month;
			userRegistration.dayOfBirth = day;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
		}

		private void OnFinishBillableLimitAgeUpdateAPI(global::Sekai.APICore<global::Sekai.UserBillableLimitAgeAPIRequest, global::Sekai.SuiteUserCommonResponse> apiCore)
		{
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.UserColorfulPassReceiveResponse> LoadColorfulPass()
		{
			status = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
			Check();
			return userColorfulPassReceiveResponse;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.ApiData.UserMysekaiColorfulPass> LoadMysekaiColorfulPass()
		{
			Status apiStatus = Status.None;
			
			
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)apiStatus >> 1 << 1 == 2);
			Check();
			return userMysekaiColorfulPass;
		}

		private void OnFinishColorfulPassAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserColorfulPassReceiveResponse> apiCore)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				userColorfulPassReceiveResponse = apiCore.Response;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private Status OnFinishMysekaiColorfulPassAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.ApiData.UserMysekaiColorfulPass> apiCore, Status apiStatus)
		{
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				userMysekaiColorfulPass = apiCore.Response;
				return Status.Success;
			}
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			return Status.Error;
		}
	}
}
