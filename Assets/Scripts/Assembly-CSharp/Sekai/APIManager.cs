using System;
using System.Collections;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class APIManager : global::CP.SingletonMonoBehaviour<global::Sekai.APIManager>
	{
		private const float WAIT_TIMEOUT = 10f;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.APICoreParam> executingAPI;

		private global::System.Collections.Generic.List<global::Sekai.APICoreParam> serialAPIExecuteQueue;

		private static readonly byte[] dummydata = new byte[16]
		{
			103, 50, 102, 99, 67, 48, 90, 99, 122, 78,
			57, 77, 84, 74, 54, 49
		};

		private static readonly byte[] stab = new byte[16]
		{
			109, 115, 120, 51, 73, 86, 48, 105, 57, 88,
			69, 53, 117, 89, 90, 49
		};

		private global::CP.FastAESCrypt crypt;

		public global::CP.FastAESCrypt Crypt => crypt;

		public int ExecuteAPICount => executingAPI.Count;

		public int ExecuteSerialAPICount => serialAPIExecuteQueue.Count;

		public string SessionToken { get; set; }

		public static global::CP.FastAESCrypt CreateCrypt()
		{
			return new global::CP.FastAESCrypt(dummydata, stab);
		}

		public override void OnInitialize()
		{
			executingAPI = new global::System.Collections.Generic.Dictionary<string, global::Sekai.APICoreParam>();
			serialAPIExecuteQueue = new global::System.Collections.Generic.List<global::Sekai.APICoreParam>();
			crypt = new global::CP.FastAESCrypt(dummydata, stab);
		}

		public string CallAPI<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, global::System.Collections.Generic.Dictionary<string, string> optionalHeader = null)
		{
			APICore<A, B> aPICore = new APICore<A, B>(EnvironmentConfig.ApiUrlBase + api, method, request);
			aPICore.OnAPICallBackReponse += OnAPICallBackReponse;
			aPICore.OnAPICallBackReponse += onCallBackResponse;
			aPICore.OnAPICompleted += OnAPICompleted;
			aPICore.OnAPIPrepareReponse += OnAPIPrepareReponse;
			aPICore.IsStub = false;
			aPICore.IsUnarchive = isUnarchive;
			aPICore.OptionalRequestHeader = optionalHeader;
			aPICore.ExecuteBehaviourParam = executeBehaviourParam;
			RegisterExecuteAPI(aPICore);
			if ((uint)(aPICore.CurrentState + -17) >= 2u)
			{
				executingAPI.Add(aPICore.ApiID, aPICore);
			}
			return aPICore.ApiID;
		}

		public string CallAPIFirst<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, global::System.Collections.Generic.Dictionary<string, string> optionalHeader = null)
		{
			APICore<A, B> aPICore = new APICore<A, B>(EnvironmentConfig.ApiUrlBase + api, method, request);
			aPICore.OnAPICallBackReponse += OnAPICallBackReponse;
			aPICore.OnAPICallBackReponse += onCallBackResponse;
			aPICore.OnAPICompleted += OnAPICompleted;
			aPICore.OnAPIPrepareReponse += OnAPIPrepareReponse;
			aPICore.IsStub = false;
			aPICore.IsUnarchive = isUnarchive;
			aPICore.OptionalRequestHeader = optionalHeader;
			aPICore.ExecuteBehaviourParam = executeBehaviourParam;
			RegisterExecuteAPIFirst(aPICore);
			if ((uint)(aPICore.CurrentState + -17) >= 2u)
			{
				executingAPI.Add(aPICore.ApiID, aPICore);
			}
			return aPICore.ApiID;
		}

		public string CallAPIFull<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse, bool isUnarchive, APIExecuteBehaviourParam executeBehaviourParam, APICore<A, B>.OnAPIEventHandler onAPIPreProcess = null, global::System.Collections.Generic.Dictionary<string, string> headers = null)
		{
			APICore<A, B> aPICore = new APICore<A, B>(api, method, request);
			aPICore.OnAPICallBackReponse += OnAPICallBackReponse;
			aPICore.OnAPICallBackReponse += onCallBackResponse;
			aPICore.OnAPICompleted += OnAPICompleted;
			aPICore.OnAPIPrepareReponse += OnAPIPrepareReponse;
			aPICore.OnAPIPreProcess += onAPIPreProcess;
			aPICore.IsStub = false;
			aPICore.IsUnarchive = isUnarchive;
			aPICore.OptionalRequestHeader = headers;
			aPICore.ExecuteBehaviourParam = executeBehaviourParam;
			RegisterExecuteAPI(aPICore);
			if ((uint)(aPICore.CurrentState + -17) >= 2u)
			{
				executingAPI.Add(aPICore.ApiID, aPICore);
			}
			return aPICore.ApiID;
		}

		public string CallStubAPI<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse)
		{
			APICore<A, B> aPICore = new APICore<A, B>($"file:///{(global::UnityEngine.Application.streamingAssetsPath)}/Stub/" + api, method, request);
			aPICore.OnAPICallBackReponse += OnAPICallBackReponse;
			aPICore.OnAPICallBackReponse += onCallBackResponse;
			aPICore.OnAPICompleted += OnAPICompleted;
			aPICore.OnAPIPrepareReponse += OnAPIPrepareReponse;
			aPICore.IsStub = true;
			RegisterStubExecuteAPI(aPICore);
			executingAPI.Add(aPICore.ApiID, aPICore);
			return aPICore.ApiID;
		}

		public string CallStubAPIFullPath<A, B>(string api, APICoreParam.Method method, A request, APICore<A, B>.OnAPIEventHandler onCallBackResponse)
		{
			APICore<A, B> aPICore = new APICore<A, B>($"file:///{(global::UnityEngine.Application.streamingAssetsPath)}/" + api, method, request);
			aPICore.OnAPICallBackReponse += OnAPICallBackReponse;
			aPICore.OnAPICallBackReponse += onCallBackResponse;
			aPICore.OnAPICompleted += OnAPICompleted;
			aPICore.OnAPIPrepareReponse += OnAPIPrepareReponse;
			aPICore.IsStub = true;
			RegisterStubExecuteAPI(aPICore);
			executingAPI.Add(aPICore.ApiID, aPICore);
			return aPICore.ApiID;
		}

		private void RegisterExecuteAPI<A, B>(APICore<A, B> core)
		{
			bool isRequireTokenAPI = core.IsRequireTokenAPI;
			core.StartRequest(core.SendRequest(this, core.IsUnarchive));
			if (isRequireTokenAPI)
			{
				EnqueueSerialExecuteAPI(core);
			}
			else
			{
				StartCoroutine(core.RequestCoroutineID);
			}
		}

		private void RegisterExecuteAPIFirst<A, B>(APICore<A, B> core)
		{
			bool isRequireTokenAPI = core.IsRequireTokenAPI;
			core.StartRequest(core.SendRequest(this, core.IsUnarchive));
			if (isRequireTokenAPI)
			{
				EnqueueSerialExecuteAPIFirst(core);
			}
			else
			{
				StartCoroutine(core.RequestCoroutineID);
			}
		}

		private void RegisterStubExecuteAPI<A, B>(APICore<A, B> core)
		{
			core.StartRequest(core.SendStubRequest(this));
			StartCoroutine(core.RequestCoroutineID);
		}

		private void EnqueueSerialExecuteAPI(APICoreParam core)
		{
			serialAPIExecuteQueue.Add(core);
			if (!IsExecutingSerialAPI())
			{
				DequeueSerialExecuteAPI();
			}
		}

		private void EnqueueSerialExecuteAPIFirst(APICoreParam core)
		{
			serialAPIExecuteQueue.Insert(0, core);
			if (!IsExecutingSerialAPI())
			{
				DequeueSerialExecuteAPI();
			}
		}

		private void DequeueSerialExecuteAPI()
		{
			global::System.Collections.Generic.List<global::Sekai.APICoreParam> list = serialAPIExecuteQueue;
			if (list.Count >= 1)
			{
				APICoreParam aPICoreParam = list[0];
				serialAPIExecuteQueue.RemoveAt(0);
				StartCoroutine(aPICoreParam.RequestCoroutineID);
			}
		}

		public void CallRetry<A, B>(APICore<A, B> core)
		{
			core.ResetStatus();
			RegisterExecuteAPIFirst(core);
			if ((uint)(core.CurrentState + -17) < 2u)
			{
				return;
			}
			try
			{
				bool flag = executingAPI.ContainsKey(core.ApiID);
				global::System.Collections.Generic.Dictionary<string, global::Sekai.APICoreParam> dictionary = executingAPI;
				string apiID = core.ApiID;
				if (flag)
				{
					dictionary[apiID] = core;
				}
				else
				{
					dictionary.Add(apiID, core);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnAPICallBackReponse<A, B>(APICore<A, B> core)
		{
		}

		private void OnAPIPrepareReponse<A, B>(APICore<A, B> core)
		{
		}

		private void OnAPICompleted<A, B>(APICore<A, B> core)
		{
			if (core.IsRequireTokenAPI)
			{
				DequeueSerialExecuteAPI();
			}
			if (executingAPI.ContainsKey(core.ApiID))
			{
				executingAPI.Remove(core.ApiID);
			}
		}

		public APICoreParam GetExecutingAPI(string apiId)
		{
			if (executingAPI.ContainsKey(apiId))
			{
				return executingAPI[apiId];
			}
			return null;
		}

		public bool IsAnyAPIExecuting()
		{
			return executingAPI?.Any() ?? false;
		}

		public bool IsExecutingAPI(string apiId)
		{
			return executingAPI.ContainsKey(apiId);
		}

		public bool IsExecutingSerialAPI()
		{
			using global::System.Collections.Generic.Dictionary<string, global::Sekai.APICoreParam>.ValueCollection.Enumerator enumerator = executingAPI.Values.GetEnumerator();
			return enumerator.MoveNext();
		}

		public bool IsExecutingSerialAPI(string ignoreApiId)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.Dictionary<string, global::Sekai.APICoreParam>.ValueCollection.Enumerator enumerator = executingAPI.Values.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						flag = false;
						num = 6;
						break;
					}
					APICoreParam current = enumerator.Current;
					if (!(ignoreApiId == current.ApiID))
					{
						switch (current.CurrentState)
						{
						case APIState.Sent:
							flag = true;
							num = 5;
							goto end_IL_0030;
						case APIState.WaitResponse:
							flag = true;
							num = 5;
							goto end_IL_0030;
						}
					}
					continue;
					end_IL_0030:
					break;
				}
			}
			return flag && num == 5;
		}

		public global::System.Collections.IEnumerator WaitFinishSerialAPI()
		{
			float t = 0f;
			while (IsExecutingSerialAPI())
			{
				float num = t;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				t = num + deltaTime;
				if (num + deltaTime >= 10f)
				{
					break;
				}
				yield return null;
			}
		}

		public global::System.Collections.IEnumerator WaitFinishSerialAPI(string ignoreApiId)
		{
			float t = 0f;
			while (IsExecutingSerialAPI(ignoreApiId))
			{
				float num = t;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				t = num + deltaTime;
				if (num + deltaTime >= 10f)
				{
					break;
				}
				yield return null;
			}
		}

		public global::System.Collections.IEnumerator WaitFinishAllAPI(float timeout = 10f)
		{
			float time = 0f;
			while (executingAPI.Count > 0)
			{
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= timeout)
				{
					break;
				}
				yield return null;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask WaitAllAPIFinished(float timeout = 10f)
		{
			float time = 0f;
			while (executingAPI.Count > 0)
			{
				float num = time;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				time = num + deltaTime;
				if (num + deltaTime >= timeout && timeout > 0f)
				{
					break;
				}
				await global::Cysharp.Threading.Tasks.UniTask.Yield();
			}
		}
	}
}
