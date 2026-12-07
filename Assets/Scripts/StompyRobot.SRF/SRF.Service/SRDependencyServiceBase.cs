using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;

namespace SRF.Service
{
	public abstract class SRDependencyServiceBase<T> : SRServiceBase<T>, IAsyncService where T : class
	{
		private bool _isLoaded;

		protected abstract global::System.Type[] Dependencies { get; }

		public bool IsLoaded => _isLoaded;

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
			StartCoroutine(LoadDependencies());
		}

		protected virtual void OnLoaded()
		{
		}

		private global::System.Collections.IEnumerator LoadDependencies()
		{
			SRServiceManager.LoadingCount++;
			global::System.Type[] dependencies = Dependencies;
			int num = 0;
			int num2 = 0;
			long num3 = 0L;
			global::System.Type type;
			while (true)
			{
				global::System.Type[] array = dependencies;
				if (num2 >= array.Length)
				{
					_isLoaded = true;
					SRServiceManager.LoadingCount += -1;
					OnLoaded();
					yield break;
				}
				type = array[(nint)num3];
				if (!SRServiceManager.HasService(type))
				{
					object service = SRServiceManager.GetService(type);
					if (service == null)
					{
						break;
					}
					IAsyncService a = service as IAsyncService;
					IAsyncService asyncService = a;
					if (asyncService != null)
					{
						while (!asyncService.IsLoaded)
						{
							yield return new global::UnityEngine.WaitForEndOfFrame();
							asyncService = a;
						}
					}
				}
				int num4 = num;
				num = num4 + 1;
				num2 = num4 + 1;
				num3 = (uint)(num4 + 1);
			}
			global::UnityEngine.Debug.LogError("[Service] Could not resolve dependency ({0})".Fmt(type.Name));
			enabled = false;
		}
	}
}
