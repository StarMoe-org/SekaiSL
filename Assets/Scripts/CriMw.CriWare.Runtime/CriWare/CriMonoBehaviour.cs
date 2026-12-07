#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using UnityEngine;

namespace CriWare
{
	public abstract class CriMonoBehaviour : global::UnityEngine.MonoBehaviour
	{
		public global::System.Guid guid { get; private set; }

		public CriMonoBehaviour()
		{
			guid = global::System.Guid.NewGuid();
		}

		protected virtual void OnEnable()
		{
			CriMonoBehaviourManager.instance.Register(this);
		}

		protected virtual void OnDisable()
		{
			CriMonoBehaviourManager.UnRegister(this);
		}

		public abstract void CriInternalUpdate();

		public abstract void CriInternalLateUpdate();
	}
}

#endif
