using System;
using System.Collections.Generic;
using System.Diagnostics;
using JetBrains.Annotations;
using UnityEngine;

namespace CP
{
	public static class LogUtility
	{
		public delegate void OutputLogDelegateFormat(LogFilterType filterType, global::UnityEngine.LogType logType, string formatMessage, params object[] args);

		public delegate void OutputLogDelegate(LogFilterType filterType, global::UnityEngine.LogType logType, string formatMessage);

		public delegate void OutputErrorDelegate(string formatMessage, params object[] args);

		public delegate void OutputErrorReportDelegate(LogReportType reportType, string formatMessage);

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static ILogUtilityIO _io;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static ILogTimeGetter _logTimeGetter;

		public static uint CurrentFilter = uint.MaxValue;

		private static readonly string SETTING_FILE_PATH = global::UnityEngine.Application.persistentDataPath + "/logSettings";

		private static global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> logProcessMapFormat = new global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat>();

		private static global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> logProcessMap = new global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate>();

		public static global::System.Action<global::System.Exception> OnException = null;

		public static OutputErrorDelegate OnError = null;

		public static OutputErrorReportDelegate OnErrorReport = null;

		public static global::System.Action<global::UnityEngine.LogType> PlayLogSE = null;

		private const int MAX_LOG_LEHGTH = 8192;

		public static global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> LogProcessMap => logProcessMap;

		public static global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> LogProcessMapFormat => logProcessMapFormat;

		public static void Initialize(ILogUtilityIO io, ILogTimeGetter logTimeGetter)
		{
			_io = io;
			_logTimeGetter = logTimeGetter;
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void UpdateFilterRule()
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void SaveLogSettings()
		{
			_io?.SaveLogSettings();
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void LoadLogSettings()
		{
			_io?.LoadLogSettings();
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void RemoveFilter(LogFilterType filterType)
		{
			CurrentFilter &= (uint)(~filterType);
		}

		public static void RemoveFilters(LogFilterType[] filterTypes)
		{
			if (filterTypes.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				LogFilterType logFilterType = filterTypes[(nint)num];
				CurrentFilter &= (uint)(~logFilterType);
				if (num + 1L >= filterTypes.Length)
				{
					break;
				}
				num++;
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void AddFilter(LogFilterType filterType)
		{
			CurrentFilter |= (uint)filterType;
		}

		public static void AddFilters(LogFilterType[] filterTypes)
		{
			if (filterTypes.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				LogFilterType logFilterType = filterTypes[(nint)num];
				CurrentFilter |= (uint)logFilterType;
				if (num + 1L >= filterTypes.Length)
				{
					break;
				}
				num++;
			}
		}

		public static bool IsFilterEnabled(LogFilterType filterType)
		{
			return ((int)CurrentFilter & (int)filterType) != 0;
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void Log(LogFilterType filterType, string formatMessage, params object[] args)
		{
			global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> dictionary = logProcessMapFormat;
			try
			{
				(global::UnityEngine.LogType, LogFilterType) tuple = default;
				dictionary[(global::UnityEngine.LogType.Log, filterType)](filterType, global::UnityEngine.LogType.Log, formatMessage, args);
			}
			catch (global::System.Exception)
			{
				global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> dictionary2 = logProcessMapFormat;
				(global::UnityEngine.LogType, LogFilterType) tuple2 = default;
				dictionary2[(global::UnityEngine.LogType.Log, filterType)](filterType, global::UnityEngine.LogType.Log, formatMessage, args);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void Log(LogFilterType filterType, string formatMessage, global::UnityEngine.LogType logType, params object[] args)
		{
			global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> dictionary = logProcessMapFormat;
			try
			{
				(global::UnityEngine.LogType, LogFilterType) tuple = default;
				dictionary[(logType, filterType)](filterType, logType, formatMessage, args);
			}
			catch (global::System.Exception)
			{
				global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegateFormat> dictionary2 = logProcessMapFormat;
				(global::UnityEngine.LogType, LogFilterType) tuple2 = default;
				dictionary2[(logType, filterType)](filterType, logType, formatMessage, args);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void Log(LogFilterType filterType, string formatMessage)
		{
			global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary = logProcessMap;
			try
			{
				(global::UnityEngine.LogType, LogFilterType) tuple = default;
				dictionary[(global::UnityEngine.LogType.Log, filterType)](filterType, global::UnityEngine.LogType.Log, formatMessage);
			}
			catch (global::System.Exception)
			{
				global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary2 = logProcessMap;
				(global::UnityEngine.LogType, LogFilterType) tuple2 = default;
				dictionary2[(global::UnityEngine.LogType.Log, filterType)](filterType, global::UnityEngine.LogType.Log, formatMessage);
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void Log(string formatMessage)
		{
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void Log(LogFilterType filterType, global::UnityEngine.LogType logType, string formatMessage)
		{
			global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary = logProcessMap;
			try
			{
				(global::UnityEngine.LogType, LogFilterType) tuple = default;
				dictionary[(logType, filterType)](filterType, logType, formatMessage);
			}
			catch (global::System.Exception)
			{
				global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary2 = logProcessMap;
				(global::UnityEngine.LogType, LogFilterType) tuple2 = default;
				dictionary2[(logType, filterType)](filterType, logType, formatMessage);
			}
		}

		public static void WriteLog(LogFilterType filterType, string log, params object[] args)
		{
			WriteLogFile(ILogUtilityIO.LogType.Notice, log, args);
		}

		[global::System.Diagnostics.ConditionalAttribute("OUTPUT_LOG")]
		public static void LogWarning(string formatMessage, params object[] args)
		{
			global::UnityEngine.Debug.LogWarningFormat(GetErrorPrefix(2, "#FF8000") + formatMessage, args);
		}

		public static void LogError(string formatMessage, params object[] args)
		{
			WriteLogFile(ILogUtilityIO.LogType.Error, formatMessage, args);
			global::UnityEngine.Debug.LogErrorFormat(GetErrorPrefix(2) + formatMessage, args);
			if (OnError != null)
			{
				OnError(formatMessage, args);
			}
		}

		public static void LogError(LogFilterType filterType, string formatMessage, params object[] args)
		{
			LogError(formatMessage, args);
		}

		private static void AddLogProcessMap(global::UnityEngine.LogType logType, LogFilterType filterType, string formatMessage, params object[] args)
		{
			string text = string.Format(formatMessage, args);
			if (logProcessMap != null)
			{
				global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary = logProcessMap;
				(global::UnityEngine.LogType, LogFilterType) tuple = default;
				if (dictionary.ContainsKey((logType, filterType)))
				{
					global::System.Collections.Generic.Dictionary<(global::UnityEngine.LogType, global::CP.LogFilterType), global::CP.LogUtility.OutputLogDelegate> dictionary2 = logProcessMap;
					(global::UnityEngine.LogType, LogFilterType) tuple2 = default;
					dictionary2[(logType, filterType)](filterType, logType, text);
				}
				else
				{
					global::UnityEngine.Debug.LogError($"Key ({logType}, {filterType}) {text}");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError(text);
			}
		}

		public static void LogError(LogReportType reportType, string formatMessage, params object[] args)
		{
			WriteLogFile(ILogUtilityIO.LogType.Error, formatMessage, args);
			string errorPrefix = GetErrorPrefix(2);
			global::UnityEngine.Debug.LogErrorFormat(errorPrefix + formatMessage, args);
			OnError?.Invoke(formatMessage, args);
			string text = string.Format(formatMessage, args);
			OnErrorReport?.Invoke(reportType, errorPrefix + text);
		}

		public static void LogErrorNoPrefix(string formatMessage, params object[] args)
		{
			WriteLogFile(ILogUtilityIO.LogType.Error, formatMessage, args);
			global::UnityEngine.Debug.LogErrorFormat(formatMessage, args);
			if (OnError != null)
			{
				OnError(formatMessage, args);
			}
		}

		public static void WriteLogFile(ILogUtilityIO.LogType logType, string formatMessage, params object[] args)
		{
			_io?.WriteLog(logType, formatMessage, args);
		}

		public static void LogErrorNoPrefix(LogReportType reportType, string formatMessage, params object[] args)
		{
			string text = string.Format(formatMessage, args);
			global::UnityEngine.Debug.LogErrorFormat(text);
			OnError?.Invoke(formatMessage, args);
			OnErrorReport?.Invoke(reportType, text);
		}

		public static void LogException(global::System.Exception exception)
		{
			string errorPrefix = GetErrorPrefix(2);
			global::UnityEngine.Debug.LogErrorFormat($"{errorPrefix}{exception.GetType().ToString()}:{exception.Message}\n{exception.Source}\n{exception.StackTrace}");
			if (OnException != null)
			{
				OnException(exception);
			}
		}

		private static string GetErrorPrefix(int stackCount, string colorCode = "#FF0000")
		{
			try
			{
				global::System.Diagnostics.StackFrame stackFrame = new global::System.Diagnostics.StackFrame(stackCount);
				string text;
				string text2;
				if (stackFrame != null)
				{
					text = stackFrame.GetMethod()?.Name;
					if (text == null)
					{
						text = string.Empty;
					}
					text2 = stackFrame.GetMethod()?.ReflectedType?.FullName;
					if (text2 == null)
					{
						text2 = string.Empty;
					}
				}
				else
				{
					text2 = string.Empty;
					text = text2;
				}
				return string.Format("<color={0}>[{1}.{2}()]</color>", (!string.IsNullOrEmpty(colorCode)) ? colorCode : "#FF0000", text2, text);
			}
			catch (global::System.Exception exception)
			{
				global::UnityEngine.Debug.LogException(exception);
				return string.Empty;
			}
		}

		public static void DebugLogLongString(LogFilterType type, string message, string colorCode = "#00FF00")
		{
			if (message == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		private static string GetLogWritingTime()
		{
			if (_logTimeGetter != null)
			{
				return _logTimeGetter.GetTime();
			}
			return "";
		}
	}
}
