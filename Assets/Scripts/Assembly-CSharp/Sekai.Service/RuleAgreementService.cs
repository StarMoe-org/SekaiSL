using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;

namespace Sekai.Service
{
	public sealed class RuleAgreementService
	{
		public global::Cysharp.Threading.Tasks.UniTask<global::Sekai.APICore<global::Sekai.UserAuth, global::Sekai.PostUserRuleAgreementResponse>> GetUserRuleAgreementsAsync()
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.APICore<global::Sekai.UserAuth, global::Sekai.PostUserRuleAgreementResponse>> completionSource = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.APICore<global::Sekai.UserAuth, global::Sekai.PostUserRuleAgreementResponse>>();
			global::Sekai.UserAuth userAuth = new global::Sekai.UserAuth();
			userAuth.credential = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.Credential;
			userAuth.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			userAuth.deviceId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.DeviceId;
			
			return completionSource.Task;
		}

		public global::Cysharp.Threading.Tasks.UniTask<global::Sekai.APICore<global::Sekai.RuleAgreementRequest, global::Sekai.SuiteUserCommonResponse>> PutUserRuleAgreementsAsync(global::Sekai.AgreementRuleType[] ruleTypes, global::System.Action onFailedAPI)
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.APICore<global::Sekai.RuleAgreementRequest, global::Sekai.SuiteUserCommonResponse>> completionSource = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<global::Sekai.APICore<global::Sekai.RuleAgreementRequest, global::Sekai.SuiteUserCommonResponse>>();
			global::Sekai.RuleAgreementRequest ruleAgreementRequest = new global::Sekai.RuleAgreementRequest();
			global::Sekai.UserAuth userAuth = new global::Sekai.UserAuth();
			userAuth.credential = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.Credential;
			userAuth.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId;
			userAuth.deviceId = global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.DeviceId;
			ruleAgreementRequest.userAuth = userAuth;
			ruleAgreementRequest.ruleTypes = ruleTypes.Select((global::Sekai.AgreementRuleType x) => x.ToString()).ToArray();
			
			
			return completionSource.Task;
		}
	}
}
