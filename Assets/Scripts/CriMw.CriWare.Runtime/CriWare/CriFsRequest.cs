#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Collections;
using UnityEngine;

namespace CriWare
{
	public class CriFsRequest : CriDisposable
	{
		public delegate void DoneDelegate(CriFsRequest request);

		public DoneDelegate doneDelegate { get; protected set; }

		public bool isDone { get; private set; }

		public string error { get; protected set; }

		public bool isDisposed { get; protected set; }

		public override void Dispose()
		{
			if (!isDisposed)
			{
				Dispose(disposing: true);
				isDisposed = true;
				global::System.GC.SuppressFinalize(this);
			}
		}

		public virtual void Stop()
		{
		}

		public global::UnityEngine.YieldInstruction WaitForDone(global::UnityEngine.MonoBehaviour mb)
		{
			return mb.StartCoroutine(CheckDone());
		}

		protected virtual void Dispose(bool disposing)
		{
		}

		public virtual void Update()
		{
		}

		protected void Done()
		{
			DoneDelegate doneDelegate = this.doneDelegate;
			isDone = true;
			doneDelegate?.Invoke(this);
		}

		private global::System.Collections.IEnumerator CheckDone()
		{
			while (!isDone)
			{
				yield return null;
			}
		}

		~CriFsRequest()
		{
			if (!isDisposed)
			{
				try
				{
					Dispose(disposing: false);
					isDisposed = true;
					return;
				}
				finally
				{
				}
			}
		}
	}
}

#endif
