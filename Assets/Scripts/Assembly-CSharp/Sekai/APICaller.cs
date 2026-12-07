using System;
using System.Collections.Generic;
using CP;

namespace Sekai
{
	public abstract class APICaller<A, B> : IAPICaller<A, B>
	{
		protected static readonly EmptyRequest RequestEmpty = new EmptyRequest();

		protected APICore<A, B>.OnAPIEventHandler onFinishAPI;

		protected APIExecuteBehaviourParam executeBehaviourParam;

		protected string Call(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true, global::System.Collections.Generic.Dictionary<string, string> optionalHeader = null)
		{
			APIManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
			APIExecuteBehaviourParam aPIExecuteBehaviourParam = executeBehaviourParam;
			if (instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			return instance.CallAPI(api, method, request, onCallBackResponse, isUnarchive, aPIExecuteBehaviourParam, optionalHeader);
		}

		protected string CallFirst(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true, global::System.Collections.Generic.Dictionary<string, string> optionalHeader = null)
		{
			APIManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
			APIExecuteBehaviourParam aPIExecuteBehaviourParam = executeBehaviourParam;
			if (instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			return instance.CallAPIFirst(api, method, request, onCallBackResponse, isUnarchive, aPIExecuteBehaviourParam, optionalHeader);
		}

		protected string CallFullURL(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, APICore<A, B>.OnAPIEventHandler onPreProcess = null, bool isUnarchive = true, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			APIManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance;
			APIExecuteBehaviourParam aPIExecuteBehaviourParam = executeBehaviourParam;
			if (instance is null)
			{
				throw new global::System.NullReferenceException();
			}
			return instance.CallAPIFull(api, method, request, onCallBackResponse, isUnarchive, aPIExecuteBehaviourParam, onPreProcess, headers);
		}

		protected string StubCall(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.CallStubAPI(api, method, request, onCallBackResponse);
		}

		protected string StubCallFullPath(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive = true)
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>.Instance.CallStubAPIFullPath(api, method, request, onCallBackResponse);
		}

		public abstract string Execute(APICore<A, B>.OnAPIEventHandler onCallBackResponse);

		public virtual string ExecuteFirst(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
		{
			return string.Empty;
		}

		public virtual void AddCallback(APICore<A, B>.OnAPIEventHandler onCallBackResponse)
		{
			global::System.Delegate obj = global::System.Delegate.Combine(onFinishAPI, onCallBackResponse);
			APICore<A, B>.OnAPIEventHandler onAPIEventHandler;
			if (obj is not null)
			{
				onAPIEventHandler = obj as APICore<A, B>.OnAPIEventHandler;
				if (onAPIEventHandler == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				onAPIEventHandler = null;
			}
			onFinishAPI = onAPIEventHandler;
			if (obj is not null && !(obj is APICore<A, B>.OnAPIEventHandler))
			{
				throw new global::System.InvalidCastException();
			}
		}

		public virtual void AddExecuteBehaviour(APIExecuteBehaviourParam param)
		{
			executeBehaviourParam = param;
		}

		public virtual void ClearCallBack()
		{
			onFinishAPI = null;
		}
	}
}
