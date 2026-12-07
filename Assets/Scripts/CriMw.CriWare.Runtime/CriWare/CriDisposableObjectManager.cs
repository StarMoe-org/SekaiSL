#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2017 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if !(UNITY_WEBGL || UNITY_SWITCH || UNITY_STADIA || ENABLE_IL2CPP)
#define CRIWARE_DISPOSABLEOBJECTMANAGER_USE_WEAKREF
#endif

using System;
using System.Collections.Generic;

namespace CriWare {

public abstract class CriDisposable : IDisposable
{
	public Guid guid;

	public CriDisposable()
	{
		guid = Guid.NewGuid();
	}

	public abstract void Dispose();
}

public static class CriDisposableObjectManager
{
	public enum ModuleType
	{
		Atom,
		AtomMic,
		Fs,
		FsWeb,
		Mana,
		Lips,
		Vip,
		Rtc,
	}

	public struct ObjectRef
	{
		public Guid guid;
		public ModuleType type;
	#if CRIWARE_DISPOSABLEOBJECTMANAGER_USE_WEAKREF
		public WeakReference weakRef;
	#else
		/* WeakReference with trackResurrection is not supported currently. */
		public CriDisposable disposable;
	#endif

	#if CRIWARE_DISPOSABLEOBJECTMANAGER_USE_WEAKREF
		public ObjectRef(Guid _guid, WeakReference _weakRef, ModuleType _type)
		{
			guid = _guid;
			type = _type;
			weakRef = _weakRef;
		}
	#else
		public ObjectRef(Guid _guid, CriDisposable _disposable, ModuleType _type)
		{
			guid = _guid;
			type = _type;
			disposable = _disposable;
		}
	#endif
	}

	private static List<ObjectRef> refList = new List<ObjectRef>();

	private static int SearchForDisposable(CriDisposable disposable){
		lock (refList) {
			int listCount = CriDisposableObjectManager.refList.Count;
			for (int i = listCount - 1; i >= 0; --i) {
				if (CriDisposableObjectManager.refList[i].guid == disposable.guid) {
					return i;
				}
			}
		}
		return -1;
	}

	public static void Register(CriDisposable disposable, ModuleType type)
	{
		if (CriDisposableObjectManager.SearchForDisposable(disposable) >= 0) {
			UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Duplicated object GUID");
			return;
		}

	#if CRIWARE_DISPOSABLEOBJECTMANAGER_USE_WEAKREF
		/* Keep weak reference until object finalized */
		var weakRef = new WeakReference(disposable, true);
		lock (refList) {
			CriDisposableObjectManager.refList.Add(new ObjectRef(disposable.guid, weakRef, type));
		}
	#else
		/* Keep reference directly */
		lock (refList) {
			CriDisposableObjectManager.refList.Add(new ObjectRef(disposable.guid, disposable, type));
		}
	#endif
	}

	public static bool Unregister(CriDisposable disposable)
	{
		lock (refList) {
			int index = CriDisposableObjectManager.SearchForDisposable(disposable);
			if (index >= 0) {
				CriDisposableObjectManager.refList.RemoveAt(index);
				return true;
			}
		}
		return false;
	}

	public static bool IsDisposed(CriDisposable disposable)
	{
		return (CriDisposableObjectManager.SearchForDisposable(disposable) < 0) ;
	}

	public static void CallOnModuleFinalization(ModuleType type)
	{
		CriDisposableObjectManager.DisposeAll(type);
	}

	private static int GetNextWithType(ModuleType type)
	{
		int listCount = CriDisposableObjectManager.refList.Count;
		for (int i = listCount - 1; i >= 0; --i) {
			if (CriDisposableObjectManager.refList[i].type == type) {
				return i;
			}
		}
		return -1;
	}

	public static void DisposeAll(ModuleType type)
	{
		lock (refList) {
			while (true) {
				int index = GetNextWithType(type);
				if (index < 0) {
					break;
				}
	#if CRIWARE_DISPOSABLEOBJECTMANAGER_USE_WEAKREF
				var target = (CriDisposable)CriDisposableObjectManager.refList[index].weakRef.Target;
	#else
				var target = CriDisposableObjectManager.refList[index].disposable;
	#endif
				if (target != null) {
					target.Dispose();
				} else {
					/* Unsafe fallback */
					UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Object disposal(Type:" +
												 CriDisposableObjectManager.refList[index].type.ToString() +
												 ") not handled by CriDisposableObjectManager; " +
												 "memory leak may have occured.");
					CriDisposableObjectManager.refList.RemoveAt(index);
				}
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
	public static class CriDisposableObjectManager
	{
		public enum ModuleType
		{
			Atom,
			AtomMic,
			Fs,
			FsWeb,
			Mana,
			Lips,
			Vip,
			Rtc
		}

		public struct ObjectRef
		{
			public global::System.Guid guid;

			public ModuleType type;

			public CriDisposable disposable;

			public ObjectRef(global::System.Guid _guid, CriDisposable _disposable, ModuleType _type)
			{
				guid = _guid;
				type = _type;
				disposable = _disposable;
			}
		}

		private static global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef> refList = new global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef>();

		private static int SearchForDisposable(CriDisposable disposable)
		{
			global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				int num = refList.Count;
				while (true)
				{
					if (num + -1 < 0)
					{
						return -1;
					}
					ObjectRef objectRef = refList[num + -1];
					global::System.Guid guid = disposable.guid;
					if (objectRef.guid == guid)
					{
						break;
					}
					num += -1;
				}
				return num + -1;
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static void Register(CriDisposable disposable, ModuleType type)
		{
			if ((uint)SearchForDisposable(disposable) >> 31 << 31 == 0)
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Duplicated object GUID");
				return;
			}
			global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				global::System.Guid guid = disposable.guid;
				refList.Add(new ObjectRef
				{
					guid = guid,
					type = type,
					disposable = disposable
				});
			}
			finally
			{
				if (lockTaken)
				{
					global::System.Threading.Monitor.Exit(obj);
				}
			}
		}

		public static bool Unregister(CriDisposable disposable)
		{
			global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				int num = SearchForDisposable(disposable);
				if ((uint)num >> 31 << 31 != 0)
				{
					return false;
				}
				refList.RemoveAt(num);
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

		public static bool IsDisposed(CriDisposable disposable)
		{
			return (uint)SearchForDisposable(disposable) >> 31 != 0;
		}

		public static void CallOnModuleFinalization(ModuleType type)
		{
			DisposeAll(type);
		}

		private static int GetNextWithType(ModuleType type)
		{
			int num = refList.Count;
			while (num + -1 >= 0)
			{
				if (refList[num + -1].type != type)
				{
					num += -1;
					continue;
				}
				return num + -1;
			}
			return -1;
		}

		public static void DisposeAll(ModuleType type)
		{
			global::System.Collections.Generic.List<global::CriWare.CriDisposableObjectManager.ObjectRef> obj = refList;
			bool lockTaken = default;
			try
			{
				lockTaken = false;
				global::System.Threading.Monitor.Enter(obj, ref lockTaken);
				while (true)
				{
					int nextWithType = GetNextWithType(type);
					if ((uint)nextWithType >> 31 << 31 != 0)
					{
						break;
					}
					ObjectRef objectRef = refList[nextWithType];
					if (objectRef.disposable != null)
					{
						objectRef.disposable.Dispose();
						continue;
					}
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Internal: Object disposal(Type:" + refList[nextWithType].type.ToString() + ") not handled by CriDisposableObjectManager; memory leak may have occured.");
					refList.RemoveAt(nextWithType);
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
