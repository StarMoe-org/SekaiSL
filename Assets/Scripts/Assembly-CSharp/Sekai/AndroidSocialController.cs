using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;

using JWT;


using UnityEngine;

namespace Sekai
{
	public class AndroidSocialController : global::CP.SocialController
	{
		public struct GooglePlayGamesSignature
		{
			public string AuthCode { get; set; }

			public string Sub { get; set; }
		}

		private GooglePlayGamesSignature gpgsSignature;

		public override void Initialize()
		{
			base.Initialize();
			gpgsSignature = default;
			
			
			
			
			
			
		}

		public override void GetSignature(global::System.Action<bool> onFinished)
		{
			GetAuthCodeAsync().Forget();
			async global::Cysharp.Threading.Tasks.UniTask GetAuthCodeAsync()
			{
				try
				{
					
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS GetSignature::Success");
					AndroidSocialController androidSocialController = this;
					
					
					onFinished?.Invoke(obj: true);
				}
				catch (global::System.Exception)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS GetSignature::Failed");
					onFinished?.Invoke(obj: false);
				}
			}
		}

		public override void Login(global::System.Action<bool> onFinished)
		{
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.Login;
			LoginAsync().Forget();
			async global::Cysharp.Threading.Tasks.UniTask LoginAsync()
			{
				try
				{
					
					global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool> tcs = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<bool>();
					GetSignature((bool success) =>
					{
						tcs.TrySetResult(success);
					});
					if (!(await tcs.Task))
					{
						throw new global::System.Exception("Google Play Games Auth Failed");
					}
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "GPGS Authenticate::Success");
					
					
					AndroidSocialController androidSocialController = this;
					string authCode = ((GooglePlayGamesSignature)androidSocialController.gpgsSignature).AuthCode;
					androidSocialController.CurrentLoginStatus = global::CP.SocialController.LoginStatus.GetSignature;
					string text = await androidSocialController.GetSub(authCode);
					gpgsSignature.Sub = text;
					PlatformCredentialId = text;
					CurrentLoginStatus = global::CP.SocialController.LoginStatus.Complete;
					onFinished?.Invoke(obj: true);
				}
				catch (global::System.Exception arg)
				{
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"GPGS Authenticate::Failed error: {arg}");
					AndroidSocialController androidSocialController2 = this;
					androidSocialController2.CurrentLoginStatus = global::CP.SocialController.LoginStatus.Failed;
					androidSocialController2.SocialId = string.Empty;
					onFinished?.Invoke(obj: false);
				}
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask<string> GetSub(string authCode)
		{
			global::Cysharp.Threading.Tasks.UniTaskCompletionSource<string> tcs = new global::Cysharp.Threading.Tasks.UniTaskCompletionSource<string>();
			GetAndroidGpgsSub caller = new GetAndroidGpgsSub(authCode);
			APIExecutor.Instance.Execute(caller, OnCallBackResponse, null, APICoreParam.AfterErrorDetectionType.Ok, APICoreParam.AfterInterruptionType.Stay);
			string text = await tcs.Task;
			bool flag = string.IsNullOrEmpty(text);
			if (flag)
			{
				throw new global::System.Exception("GetSub API failed!!");
			}
			return (!flag) ? text : null;
			void OnCallBackResponse(APICore<EmptyRequest, GetAndroidGpgsSubResponse> core)
			{
				APIState state = core.Result.State;
				tcs.TrySetResult((state != APIState.SuccessComplete) ? string.Empty : core.Response.sub);
			}
		}

		public override void Logout(global::System.Action<bool> onFinished)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SocialManager>.Instance.StartCoroutine(LogoutCore(onFinished));
		}

		private global::System.Collections.IEnumerator LogoutCore(global::System.Action<bool> onFinished)
		{
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.Logout;
			yield return new global::UnityEngine.WaitForSecondsRealtime(2f);
			CurrentLoginStatus = global::CP.SocialController.LoginStatus.None;
			onFinished?.Invoke(obj: true);
		}

		public override string GetInheritVerifyToken()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "Application.identifier:{0}", global::UnityEngine.Application.identifier);
			string text;
			if (IsLoginCompleted)
			{
				global::System.Collections.Generic.Dictionary<string, object> dictionary = new global::System.Collections.Generic.Dictionary<string, object>();
				dictionary.Add("authCode", ((GooglePlayGamesSignature)gpgsSignature).AuthCode);
				dictionary.Add("sub", ((GooglePlayGamesSignature)gpgsSignature).Sub);
				text = global::CP.JWTSerializer.Encode(dictionary, "dRmS5U3jP9XJDFzoI7eeXhzT826v2qJRO9n14h9JR1phTL6so3v7YBiODRdrrfMOl3Y8FOI3pS5UTYC5", global::JWT.JwtHashAlgorithm.HS256);
				object[] array = new object[1];
				if (text != null)
				{
					array[0] = text;
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "InheritVerifyToken:{0}", array);
				}
				else
				{
					array[0] = text;
					global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "InheritVerifyToken:{0}", array);
				}
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}
	}
}
