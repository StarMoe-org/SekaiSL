using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SRF.Service
{
	public abstract class SRSceneServiceBase<T, TImpl> : SRServiceBase<T>, IAsyncService where T : class where TImpl : global::UnityEngine.Component
	{
		private TImpl _rootObject;

		protected abstract string SceneName { get; }

		protected TImpl RootObject => _rootObject;

		public bool IsLoaded => _rootObject != null;

		[global::System.Diagnostics.ConditionalAttribute("ENABLE_LOGGING")]
		private void Log(string msg, UnityEngine.Object target)
		{
			global::UnityEngine.Debug.Log(msg, target);
		}

		protected override void Start()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Start();
			StartCoroutine(LoadCoroutine());
		}

		protected override void OnDestroy()
		{
			if (IsLoaded)
			{
				TImpl rootObject = _rootObject;
				UnityEngine.Object.Destroy(rootObject.gameObject);
			}
			base.OnDestroy();
		}

		protected virtual void OnLoaded()
		{
		}

		private global::System.Collections.IEnumerator LoadCoroutine()
		{
			if (_rootObject != null)
			{
				yield break;
			}
			SRServiceManager.LoadingCount++;
			if (!global::UnityEngine.SceneManagement.SceneManager.GetSceneByName(SceneName).isLoaded)
			{
				yield return global::UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(SceneName, global::UnityEngine.SceneManagement.LoadSceneMode.Additive);
			}
			global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find(SceneName);
			if (!(gameObject == null))
			{
				TImpl component = gameObject.GetComponent<TImpl>();
				if (!(component == null))
				{
					_rootObject = component;
					TImpl rootObject = _rootObject;
					rootObject.transform.parent = CachedTransform;
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					global::UnityEngine.Debug.Log("[Service] Loading {0} complete. (Scene: {1})".Fmt(GetType().Name, SceneName), this);
					SRServiceManager.LoadingCount += -1;
					OnLoaded();
					yield break;
				}
			}
			SRServiceManager.LoadingCount += -1;
			global::UnityEngine.Debug.LogError("[Service] Root object ({0}) not found".Fmt(SceneName), this);
			enabled = false;
		}
	}
}
