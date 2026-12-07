using System;
using CP;
using CP.API;
using JetBrains.Annotations;

namespace Sekai.Account
{
	public abstract class AccountDeleteServiceBase
	{
		private readonly global::System.Action _onSucceeded;

		private readonly global::System.Action _onFailed;

		protected AccountDeleteServiceBase(global::System.Action onSucceeded, global::System.Action onFailed)
		{
			_onSucceeded = onSucceeded;
			_onFailed = onFailed;
		}

		protected abstract void PrepareLinkedAccountConfirmation([global::JetBrains.Annotations.NotNullAttribute] global::System.Action<bool> onFinish);

		public void DeleteAccount()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.IsPlatformLinked())
			{
				PrepareLinkedAccountConfirmation(ExecuteGetPlatformGameDataAPI);
			}
			else
			{
				DeleteUser(null);
			}
		}

		private void ExecuteGetPlatformGameDataAPI(bool isSucceededPreparation)
		{
			if (isSucceededPreparation)
			{
				
				
			}
			else
			{
				_onFailed?.Invoke();
			}
		}

		private global::Sekai.APIErrorHandleActionAssign ErrorHandledPlatformGamedata(global::CP.UnityWebRequestClient httpInfo, global::Sekai.ClientErrorInfomation clientErrorInfo)
		{
			if ((uint)(httpInfo.ResultInfo.StatusCode + -403) <= 1u)
			{
				DeleteUser(null);
				return new global::Sekai.APIErrorHandleActionAssign("not link gamedata", global::Sekai.APICoreParam.AfterErrorDetectionType.Through, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}

		private void ExecuteLinkRelease(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserGamedata> param)
		{
			if (param.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				
				
			}
		}

		private void DeleteUser(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserInheritResponse> param)
		{
			
			
		}

		private void ExecuteUserDeactivate(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.EmptyResponse> param)
		{
			if (param.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				_onSucceeded?.Invoke();
			}
		}
	}
}
