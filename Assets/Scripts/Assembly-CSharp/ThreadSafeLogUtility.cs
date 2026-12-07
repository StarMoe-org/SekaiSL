using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using CP;
using UnityEngine;

public class ThreadSafeLogUtility : global::UnityEngine.MonoBehaviour
{
	private class LogInfo
	{
		public string log;

		public global::UnityEngine.LogType type;
	}

	private const int MAIN_THREAD_ID = 1;

	public static ThreadSafeLogUtility Instance { get; private set; } = null;

	private static global::System.Collections.Generic.Queue<global::ThreadSafeLogUtility.LogInfo> _logInfos = new global::System.Collections.Generic.Queue<global::ThreadSafeLogUtility.LogInfo>();

	[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute]
	private static void Initialize()
	{
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	public static void Log(global::CP.LogFilterType filterType, string formatMessage, params object[] args)
	{
		if (global::System.Threading.Thread.CurrentThread.ManagedThreadId == 1)
		{
			global::UnityEngine.Debug.Log(string.Format(formatMessage, args));
		}
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	public static void Log(string formatMessage, params object[] args)
	{
		if (global::System.Threading.Thread.CurrentThread.ManagedThreadId == 1)
		{
			global::UnityEngine.Debug.Log(string.Format(formatMessage, args));
		}
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	public static void LogWarning(string formatMessage, params object[] args)
	{
		if (global::System.Threading.Thread.CurrentThread.ManagedThreadId == 1)
		{
			global::UnityEngine.Debug.LogWarning(string.Format(formatMessage, args));
		}
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	public static void LogError(string formatMessage, params object[] args)
	{
		if (global::System.Threading.Thread.CurrentThread.ManagedThreadId == 1)
		{
			global::UnityEngine.Debug.LogError(string.Format(formatMessage, args));
		}
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	private static void CreateInstance()
	{
		if (!(Instance != null))
		{
			global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("LogUtilityEx");
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			Instance = gameObject.AddComponent<ThreadSafeLogUtility>();
		}
	}

	[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
	private static void AddLog(LogInfo info)
	{
		global::System.Collections.Generic.Queue<global::ThreadSafeLogUtility.LogInfo> logInfos = _logInfos;
		bool lockTaken = default;
		try
		{
			lockTaken = false;
			global::System.Threading.Monitor.Enter(logInfos, ref lockTaken);
			_logInfos.Enqueue(info);
		}
		finally
		{
			if (lockTaken)
			{
				global::System.Threading.Monitor.Exit(logInfos);
			}
		}
	}
}
