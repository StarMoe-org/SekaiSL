using System;
using System.Diagnostics;
using UnityEngine;

namespace SRF.Components
{
	public abstract class SRAutoSingleton<T> : global::SRF.SRMonoBehaviour where T : SRAutoSingleton<T>
	{
		private static T _instance;

		public static T Instance
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				if (_instance == null)
				{
					if (!global::UnityEngine.Application.isPlaying)
					{
						return _instance;
					}
					T val = new global::UnityEngine.GameObject("_" + typeof(T).Name).AddComponent<T>();
				}
				return _instance;
			}
		}

		public static bool HasInstance => _instance != null;

		protected virtual void Awake()
		{
			if (_instance != null)
			{
				object[] array = new object[1];
				string text = typeof(T).Name;
				if (text != null)
				{
					array[0] = text;
					global::UnityEngine.Debug.LogWarning("More than one singleton object of type {0} exists.".Fmt(array));
				}
				else
				{
					array[0] = text;
					global::UnityEngine.Debug.LogWarning("More than one singleton object of type {0} exists.".Fmt(array));
				}
				return;
			}
			T val;
			if (this is not null)
			{
				val = this as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			_instance = val;
			if (this is null || this is T)
			{
				return;
			}
			throw new global::System.InvalidCastException();
		}

		protected virtual void OnEnable()
		{
		}

		private void OnApplicationQuit()
		{
			_instance = null;
		}
	}
}
