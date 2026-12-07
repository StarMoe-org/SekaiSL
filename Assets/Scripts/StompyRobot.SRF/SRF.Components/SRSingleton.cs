using System;
using System.Diagnostics;
using UnityEngine;

namespace SRF.Components
{
	public abstract class SRSingleton<T> : global::SRF.SRMonoBehaviour where T : SRSingleton<T>
	{
		private static T _instance;

		public static T Instance
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				if (!(_instance == null))
				{
					return _instance;
				}
				object[] array = new object[1];
				string text = typeof(T).Name;
				if (text != null)
				{
					array[0] = text;
					throw new global::System.InvalidOperationException("No instance of {0} present in scene".Fmt(array));
				}
				array[0] = text;
				throw new global::System.InvalidOperationException("No instance of {0} present in scene".Fmt(array));
			}
		}

		public static bool HasInstance
		{
			[global::System.Diagnostics.DebuggerStepThroughAttribute]
			get
			{
				return _instance != null;
			}
		}

		private void Register()
		{
			if (_instance != null)
			{
				global::UnityEngine.Debug.LogWarning("More than one singleton object of type {0} exists.".Fmt(typeof(T).Name));
				UnityEngine.Object.Destroy((GetComponents<global::UnityEngine.Component>().Length != 2) ? ((UnityEngine.Object)this) : ((UnityEngine.Object)gameObject));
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

		protected virtual void Awake()
		{
			Register();
		}

		protected virtual void OnEnable()
		{
			if (_instance == null)
			{
				Register();
			}
		}

		private void OnApplicationQuit()
		{
			_instance = null;
		}
	}
}
