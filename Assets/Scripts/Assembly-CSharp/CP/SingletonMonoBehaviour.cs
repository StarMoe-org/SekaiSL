using System;
using UnityEngine;

namespace CP
{
	public class SingletonMonoBehaviour<T> : global::UnityEngine.MonoBehaviour, ISingletonMonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		private static T instance;

		public static T Instance
		{
			get
			{
				T val;
				if (!(instance != null))
				{
					if (SingletonMonoBehaviour<SingletonManager>.ExistsInstance)
					{
						SingletonMonoBehaviour<SingletonManager>.Instance.Create<T>();
						val = instance;
					}
					else
					{
						SingletonManager singletonManager = SingletonManager.CreateManager();
						if (!(typeof(T) == typeof(SingletonManager)))
						{
							singletonManager.Create<T>();
							val = instance;
						}
						else if (singletonManager is T val2)
						{
							val = val2;
							if (val is null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							val = null;
						}
					}
				}
				else
				{
					val = instance;
				}
				return val;
			}
		}

		public static bool ExistsInstance => instance != null;

		public global::UnityEngine.MonoBehaviour MonoBehaviour => this;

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

		public void SetupInstance()
		{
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
			SetupInstance(val);
		}

		private void SetupInstance(T target)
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
				UnityEngine.Object.DestroyImmediate(target.gameObject);
			}
		}

		private void Initialize(T target)
		{
			SetupInstance(target);
		}

		private void Destroyed(T target)
		{
			if (instance == target)
			{
				instance = null;
			}
		}

		private void Awake()
		{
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
			SetupInstance(val);
		}

		protected virtual void OnDestroy()
		{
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
			Destroyed(val);
		}

		private void OnApplicationQuit()
		{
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
			Destroyed(val);
		}
	}
}
