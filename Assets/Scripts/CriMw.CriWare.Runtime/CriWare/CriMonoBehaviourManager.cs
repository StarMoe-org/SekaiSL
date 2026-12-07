#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace CriWare {

public abstract class CriMonoBehaviour : MonoBehaviour
{
    public Guid guid { get; private set; }

    public CriMonoBehaviour()
    {
        guid = Guid.NewGuid();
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

public class CriMonoBehaviourManager : MonoBehaviour
{
    private static CriMonoBehaviourManager _instance = null;
    private static List<CriMonoBehaviour> criMonoBehaviourList = new List<CriMonoBehaviour>();

    public static CriMonoBehaviourManager instance
    {
        get {
            CreateInstance();
            return _instance;
        }
    }

    public static void CreateInstance()
    {
        if (_instance == null) {
            CriWare.Common.managerObject.AddComponent<CriMonoBehaviourManager>();
        }
    }

    private static int GetIndex(CriMonoBehaviour criMonoBehaviour)
    {
        for (int i = 0; i < criMonoBehaviourList.Count; i++) {
            if (criMonoBehaviourList[i].guid == criMonoBehaviour.guid) {
                return i;
            }
        }
        return -1;
    }

    public bool Register(CriMonoBehaviour criMonoBehaviour)
    {
        lock (criMonoBehaviourList) {
            if (GetIndex(criMonoBehaviour) >= 0) {
                UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Duplicated CriMonoBehaviour GUID");
                return false;
            }
            criMonoBehaviourList.Add(criMonoBehaviour);
        }
        return true;
    }

    public static bool UnRegister(CriMonoBehaviour criMonoBehaviour)
    {
        lock (criMonoBehaviourList) {
            int index = GetIndex(criMonoBehaviour);
            if (index < 0) {
                return false;
            }
            criMonoBehaviourList.RemoveAt(index);
        }
        return true;
    }

    private void Awake()
    {
        if (_instance == null) {
            _instance = this;
        } else {
            Destroy(this);
        }
    }

    private void Update()
    {
        lock (criMonoBehaviourList) {
            for (int i = 0; i < criMonoBehaviourList.Count; i++) {
                criMonoBehaviourList[i].CriInternalUpdate();
            }
        }
    }

    private void LateUpdate()
    {
        lock (criMonoBehaviourList) {
            for (int i = 0; i < criMonoBehaviourList.Count; i++) {
                criMonoBehaviourList[i].CriInternalLateUpdate();
            }
        }
    }
}

} //namespace CriWare
#else
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace CriWare
{
	public class CriMonoBehaviourManager : global::UnityEngine.MonoBehaviour
	{
		private static CriMonoBehaviourManager _instance = null;

		private static global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour> criMonoBehaviourList = new global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour>();

		public static CriMonoBehaviourManager instance
		{
			get
			{
				CreateInstance();
				return _instance;
			}
		}

		public static void CreateInstance()
		{
			if (_instance == null)
			{
				Common.managerObject.AddComponent<CriMonoBehaviourManager>();
			}
		}

		private static int GetIndex(CriMonoBehaviour criMonoBehaviour)
		{
			int num = 0;
			while (true)
			{
				if (num < criMonoBehaviourList.Count)
				{
					CriMonoBehaviour criMonoBehaviour2 = criMonoBehaviourList[num];
					if (criMonoBehaviour is null)
					{
						throw new global::System.NullReferenceException();
					}
					if (criMonoBehaviour2.guid == criMonoBehaviour.guid)
					{
						break;
					}
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		public bool Register(CriMonoBehaviour criMonoBehaviour)
		{
			global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				if ((uint)GetIndex(criMonoBehaviour) >> 31 << 31 == 0)
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Duplicated CriMonoBehaviour GUID");
					return false;
				}
				criMonoBehaviourList.Add(criMonoBehaviour);
				return true;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static bool UnRegister(CriMonoBehaviour criMonoBehaviour)
		{
			global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				int index = GetIndex(criMonoBehaviour);
				if ((uint)index >> 31 << 31 != 0)
				{
					return false;
				}
				criMonoBehaviourList.RemoveAt(index);
				return true;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private void Awake()
		{
			if (_instance == null)
			{
				_instance = this;
			}
			else
			{
				UnityEngine.Object.Destroy(this);
			}
		}

		private void Update()
		{
			global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				for (int num = 0; num < criMonoBehaviourList.Count; num++)
				{
					criMonoBehaviourList[num].CriInternalUpdate();
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		private void LateUpdate()
		{
			global::System.Collections.Generic.List<global::CriWare.CriMonoBehaviour> obj = criMonoBehaviourList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				for (int num = 0; num < criMonoBehaviourList.Count; num++)
				{
					criMonoBehaviourList[num].CriInternalLateUpdate();
				}
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}
	}
}

#endif
