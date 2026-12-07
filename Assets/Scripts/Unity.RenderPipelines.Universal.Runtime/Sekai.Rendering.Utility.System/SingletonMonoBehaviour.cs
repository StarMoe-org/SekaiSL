using System;
using UnityEngine;

namespace Sekai.Rendering.Utility.System
{
	public class SingletonMonoBehaviour<T> : global::UnityEngine.MonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		private static T instance;

		public static T Instance
		{
			get
			{
				if (!(instance != null))
				{
					global::System.Type typeFromHandle = typeof(T);
					UnityEngine.Object obj = UnityEngine.Object.FindObjectOfType(typeFromHandle);
					T val;
					if (obj is not null)
					{
						val = obj as T;
						if (val is null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						val = null;
					}
					instance = val;
					if (obj is not null && !(obj is T))
					{
						throw new global::System.InvalidCastException();
					}
					if (instance == null)
					{
						string text = typeFromHandle.ToString();
						instance = new global::UnityEngine.GameObject(text, typeFromHandle).GetComponent<T>();
						if (!(instance == null))
						{
							T val2 = instance;
							val2.OnInitialize();
						}
						else
						{
							global::UnityEngine.Debug.LogError("create singleton error:" + text);
						}
					}
					else
					{
						T val2 = instance;
						val2.OnInitialize();
					}
				}
				return instance;
			}
		}

		public static bool IsExistInstance => instance != null;

		public static void DestroyInstance()
		{
			if (!(instance == null))
			{
				T val = instance;
				UnityEngine.Object.Destroy(val.gameObject);
				instance = null;
			}
		}

		public virtual void OnInitialize()
		{
		}

		public virtual void OnFinalize()
		{
		}

		public virtual bool IsDontDestroy()
		{
			return true;
		}

		private static void Initialize(T target)
		{
			if (instance == null)
			{
				instance = target;
				T val = instance;
				val.OnInitialize();
				T val2 = instance;
				if (val2.IsDontDestroy())
				{
					T val3 = instance;
					UnityEngine.Object.DontDestroyOnLoad(val3.gameObject);
				}
			}
			else if (instance != target)
			{
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				global::UnityEngine.GameObject obj = target.gameObject;
				if (isPlaying)
				{
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
			}
		}

		private static void Destroyed(T target)
		{
			if (instance == target)
			{
				T val = instance;
				val.OnFinalize();
				instance = null;
			}
		}

		private void Awake()
		{
			T val2;
			if (this is T val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			Initialize(val2);
		}

		private void OnDestroy()
		{
			T val2;
			if (this is T val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			Destroyed(val2);
		}

		private void OnApplicationQuit()
		{
			T val2;
			if (this is T val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			Destroyed(val2);
		}
	}
}
