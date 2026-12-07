using System.Collections;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public class APICoreParam
	{
		public delegate APIErrorHandleActionAssign ApiErrorHandlingMessageChangeHandler(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo);

		public enum Method
		{
			GET,
			POST,
			PUT,
			PATCH,
			DELETE
		}

		public enum AfterErrorDetectionType
		{
			Ok,
			RetryCancel,
			Through,
			SubWindow
		}

		public enum AfterModuleMaintenanceType
		{
			Normal,
			SubWindow
		}

		public enum AfterInterruptionType
		{
			Stay,
			Restart
		}

		protected string api;

		protected Method method;

		protected global::CP.UnityWebRequestClient http;

		protected string apiID;

		protected global::System.Collections.IEnumerator requestCoroutineID;

		protected APIState currentState;

		protected AppState currentAppState;

		protected APIResult result;

		protected ClientErrorResponse convertedErrorResponse;

		protected APIExecuteBehaviourParam executeBehaviourParam;

		private static uint apiindex;

		public string ApiID => apiID;

		public string Name => api;

		public Method CallMethod => method;

		public bool IsRequireTokenAPI => true;

		public global::System.Collections.IEnumerator RequestCoroutineID => requestCoroutineID;

		public APIResult Result => result;

		public APIState CurrentState => currentState;

		public APIState ErrorCause { get; protected set; }

		public AppState CurrentAppState => currentAppState;

		public bool IsUnarchive { get; set; }

		public bool IsStub { get; set; }

		public APIExecuteBehaviourParam ExecuteBehaviourParam
		{
			get
			{
				return executeBehaviourParam;
			}
			set
			{
				executeBehaviourParam = value;
			}
		}

		public global::System.Collections.Generic.Dictionary<string, string> OptionalRequestHeader { get; set; }

		public ApiErrorHandlingMessageChangeHandler ErrorHandlingMessageChange
		{
			get
			{
				return ((APIExecuteBehaviourParam)executeBehaviourParam).ErrorHandlingMessageChange;
			}
			set
			{
				executeBehaviourParam.ErrorHandlingMessageChange = value;
			}
		}

		public AfterModuleMaintenanceType ModuleMaintenanceType
		{
			get
			{
				return ((APIExecuteBehaviourParam)executeBehaviourParam).ModuleMaintenanceType;
			}
			set
			{
				executeBehaviourParam.ModuleMaintenanceType = value;
			}
		}

		public ClientErrorResponse ConvertedErrorResponse => convertedErrorResponse;

		public APICoreParam(string api, Method method)
		{
			this.api = api;
			this.method = method;
			apiID = api + "-" + apiindex;
			InitParam();
			apiindex++;
		}

		public APICoreParam()
		{
			apiID = "nothing";
			InitParam();
		}

		private void InitParam()
		{
			OptionalRequestHeader = null;
			currentState = APIState.Ready;
			currentAppState = AppState.OK;
			executeBehaviourParam.OnInterruption = null;
			executeBehaviourParam.ShowIndicator = true;
			executeBehaviourParam.AfterErrorDetaction = AfterErrorDetectionType.Ok;
			executeBehaviourParam.AfterInterruption = AfterInterruptionType.Restart;
			executeBehaviourParam.ErrorHandlingMessageChange = null;
			executeBehaviourParam.ModuleMaintenanceType = AfterModuleMaintenanceType.Normal;
			executeBehaviourParam.OnRetry = null;
		}

		public void StartRequest(global::System.Collections.IEnumerator request)
		{
			requestCoroutineID = request;
		}

		public void SetCurrentStatusForce(APIState state)
		{
			currentState = state;
		}
	}
}
