using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogManager : global::UnityEngine.MonoBehaviour
{
	private static DialogManager _instance;

	private global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> _delegates;

	public static DialogManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new global::UnityEngine.GameObject("DialogManager").AddComponent<DialogManager>();
				UnityEngine.Object.DontDestroyOnLoad(_instance.gameObject);
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_delegates = new global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>>();
		SetLabel("YES", "NO", "CLOSE");
	}

	private void OnDestroy()
	{
		global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> delegates = _delegates;
		if (delegates != null)
		{
			delegates.Clear();
			_delegates = null;
		}
	}

	public int ShowSelectDialog(string msg, global::System.Action<bool> del)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		int result = default;
		int num;
		global::System.Exception ex3;
		try
		{
			result = 0;
			object[] array = new object[1];
			result = 0;
			if (msg != null)
			{
				object obj = msg as object;
				result = 0;
				if (obj == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex;
				}
			}
			result = 0;
			array[0] = msg;
			result = 0;
			result = 0;
			result = 0;
			num = androidJavaClass.CallStatic<int>("ShowSelectDialog", array);
			global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> delegates = _delegates;
			result = num;
			result = num;
			delegates.Add(num, del);
		}
		catch (global::System.Exception ex2)
		{
			ex3 = ex2;
			if (androidJavaClass == null)
			{
				goto IL_015f;
			}
			goto IL_0150;
		}
		ex3 = null;
		result = num;
		goto IL_0150;
		IL_015f:
		if (ex3 == null)
		{
			return result;
		}
		throw ex3;
		IL_0150:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_015f;
#else
		del?.Invoke(true);
		return 0;
#endif
	}

	public int ShowSelectDialog(string title, string msg, global::System.Action<bool> del)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		int result = default;
		int num;
		global::System.Exception ex4;
		try
		{
			result = 0;
			object[] array = new object[2];
			result = 0;
			if (title != null)
			{
				object obj = title as object;
				result = 0;
				if (obj == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex;
				}
			}
			result = 0;
			array[0] = title;
			result = 0;
			if (msg != null)
			{
				object obj2 = msg as object;
				result = 0;
				if (obj2 == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex2 = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex2;
				}
			}
			result = 0;
			array[1] = msg;
			result = 0;
			result = 0;
			result = 0;
			num = androidJavaClass.CallStatic<int>("ShowSelectTitleDialog", array);
			global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> delegates = _delegates;
			result = num;
			result = num;
			delegates.Add(num, del);
		}
		catch (global::System.Exception ex3)
		{
			ex4 = ex3;
			if (androidJavaClass == null)
			{
				goto IL_01ea;
			}
			goto IL_01db;
		}
		ex4 = null;
		result = num;
		goto IL_01db;
		IL_01ea:
		if (ex4 == null)
		{
			return result;
		}
		throw ex4;
		IL_01db:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_01ea;
#else
		del?.Invoke(true);
		return 0;
#endif
	}

	public int ShowSubmitDialog(string msg, global::System.Action<bool> del)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		int result = default;
		int num;
		global::System.Exception ex3;
		try
		{
			result = 0;
			object[] array = new object[1];
			result = 0;
			if (msg != null)
			{
				object obj = msg as object;
				result = 0;
				if (obj == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex;
				}
			}
			result = 0;
			array[0] = msg;
			result = 0;
			result = 0;
			result = 0;
			num = androidJavaClass.CallStatic<int>("ShowSubmitDialog", array);
			global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> delegates = _delegates;
			result = num;
			result = num;
			delegates.Add(num, del);
		}
		catch (global::System.Exception ex2)
		{
			ex3 = ex2;
			if (androidJavaClass == null)
			{
				goto IL_015f;
			}
			goto IL_0150;
		}
		ex3 = null;
		result = num;
		goto IL_0150;
		IL_015f:
		if (ex3 == null)
		{
			return result;
		}
		throw ex3;
		IL_0150:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_015f;
#else
		del?.Invoke(true);
		return 0;
#endif
	}

	public int ShowSubmitDialog(string title, string msg, global::System.Action<bool> del)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		int result = default;
		int num;
		global::System.Exception ex4;
		try
		{
			result = 0;
			object[] array = new object[2];
			result = 0;
			if (title != null)
			{
				object obj = title as object;
				result = 0;
				if (obj == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex;
				}
			}
			result = 0;
			array[0] = title;
			result = 0;
			if (msg != null)
			{
				object obj2 = msg as object;
				result = 0;
				if (obj2 == null)
				{
					result = 0;
					global::System.ArrayTypeMismatchException ex2 = new global::System.ArrayTypeMismatchException();
					result = 0;
					throw ex2;
				}
			}
			result = 0;
			array[1] = msg;
			result = 0;
			result = 0;
			result = 0;
			num = androidJavaClass.CallStatic<int>("ShowSubmitTitleDialog", array);
			global::System.Collections.Generic.Dictionary<int, global::System.Action<bool>> delegates = _delegates;
			result = num;
			result = num;
			delegates.Add(num, del);
		}
		catch (global::System.Exception ex3)
		{
			ex4 = ex3;
			if (androidJavaClass == null)
			{
				goto IL_01ea;
			}
			goto IL_01db;
		}
		ex4 = null;
		result = num;
		goto IL_01db;
		IL_01ea:
		if (ex4 == null)
		{
			return result;
		}
		throw ex4;
		IL_01db:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_01ea;
#else
		del?.Invoke(true);
		return 0;
#endif
	}

	public void DissmissDialog(int id)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		global::System.Exception ex2;
		try
		{
			androidJavaClass.CallStatic("DissmissDialog", id);
		}
		catch (global::System.Exception ex)
		{
			ex2 = ex;
			if (androidJavaClass == null)
			{
				goto IL_00e4;
			}
			goto IL_00d5;
		}
		ex2 = null;
		goto IL_00d5;
		IL_00e4:
		if (ex2 == null)
		{
			if (_delegates.ContainsKey(id))
			{
				_delegates[id](obj: false);
				bool flag = _delegates.Remove(id);
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("undefined id:" + (int)id);
			}
			return;
		}
		throw ex2;
		IL_00d5:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_00e4;
#endif
	}

	public void SetLabel(string decide, string cancel, string close)
	{
#if UNITY_ANDROID && !UNITY_EDITOR
		global::UnityEngine.AndroidJavaClass androidJavaClass = new global::UnityEngine.AndroidJavaClass("unity.plugins.dialog.DialogManager");
		global::System.Exception ex2;
		try
		{
			androidJavaClass.CallStatic("SetLabel", decide, cancel, close);
		}
		catch (global::System.Exception ex)
		{
			ex2 = ex;
			if (androidJavaClass == null)
			{
				goto IL_0193;
			}
			goto IL_0184;
		}
		ex2 = null;
		goto IL_0184;
		IL_0193:
		if (ex2 == null)
		{
			return;
		}
		throw ex2;
		IL_0184:
		((global::System.IDisposable)androidJavaClass).Dispose();
		goto IL_0193;
#endif
	}

	public void OnSubmit(string idStr)
	{
		int key = int.Parse(idStr);
		if (_delegates.ContainsKey(key))
		{
			_delegates[key](obj: true);
			_delegates.Remove(key);
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("undefined id:" + idStr);
		}
	}

	public void OnCancel(string idStr)
	{
		int key = int.Parse(idStr);
		if (_delegates.ContainsKey(key))
		{
			_delegates[key](obj: false);
			_delegates.Remove(key);
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("undefined id:" + idStr);
		}
	}
}
