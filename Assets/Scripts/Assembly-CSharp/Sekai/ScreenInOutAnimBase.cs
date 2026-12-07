using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public abstract class ScreenInOutAnimBase : global::UnityEngine.MonoBehaviour, IScreenInOutAnim
	{
		protected global::UnityEngine.GameObject attachObject;

		protected global::System.Action callback;

		public virtual void Play(global::System.Action callback)
		{
		}

		public virtual global::Cysharp.Threading.Tasks.UniTask Play(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			return global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		public virtual void Setup(global::UnityEngine.GameObject obj)
		{
		}

		public virtual void SetVector(global::UnityEngine.Vector3 start, global::UnityEngine.Vector3 end)
		{
		}

		public virtual void SetValue(float start, float end)
		{
		}

		public virtual void Destory()
		{
		}

		protected void OnFinished()
		{
			global::CP.SystemUtility.SafeCallback(callback);
		}
	}
}
