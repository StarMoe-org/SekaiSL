using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CP;
using UnityEngine;

namespace Sekai
{
	public class ApplicationLogger : global::CP.SingletonMonoBehaviour<global::Sekai.ApplicationLogger>
	{
		public enum LogWritingType
		{
			Immediate,
			Buffering
		}

		public const string LOG_BIN_FILE_NAME = "log.bin";

		private const string LOG_FILE_DIRECTORY_NAME = "ApplicationLog";

		private const string LOG_FILE_NAME_PREFIX = "ApplicationLog";

		private static readonly byte[] _aesKey = new byte[16]
		{
			80, 117, 116, 105, 75, 57, 115, 76, 109, 100,
			116, 57, 109, 109, 98, 87
		};

		private static readonly byte[] _aesIv = new byte[16]
		{
			98, 114, 122, 101, 67, 117, 82, 56, 107, 112,
			116, 77, 103, 112, 71, 72
		};

		private const long LOG_BIN_FILE_SIZE_MAX = 18874368L;

		private const int LOG_FILE_MAX_COUNT = 2;

		private string _logFileDirectoryPath;

		private ApplicationLogFile _logFileWriter;

		private LogWritingType _logWritingType;

		private global::System.Text.StringBuilder _bufferingLogBuilder;

		private global::System.DateTime _logFileCreatedDate;

		private string _userInformationFormat;

		private string _bufferingLogFormat;

		private string _logFileHeaderFormat;

		private string _logFileFooterFormat;

		private string _logTooLargeMessage;

		private string _logFileDatetimeFormat;

		public string LogBinFilePath { get; private set; }

		public override void OnFinalize()
		{
			global::UnityEngine.Application.logMessageReceived -= LogMessageReceived;
		}

		public void WriteLog(global::CP.ILogUtilityIO.LogType logType, string message, params object[] args)
		{
			WriteLog(CreateLogMessage(logType, message, global::UnityEngine.StackTraceUtility.ExtractStackTrace(), args));
		}

		public void SetLogWritingType(LogWritingType logWritingType)
		{
			_logWritingType = logWritingType;
			if (logWritingType == LogWritingType.Immediate)
			{
				WriteBufferingLog();
			}
		}

		public void CreateLogBinFile()
		{
			if (global::CP.FileUtility.Exists(LogBinFilePath))
			{
				global::CP.FileUtility.DeleteFile(LogBinFilePath);
			}
			ApplicationLogFile applicationLogFile = new ApplicationLogFile(LogBinFilePath);
			byte[] array = AesEncrypt(GetUserInformation());
			applicationLogFile.Write(array);
			int num = array.Length;
			using global::System.Collections.Generic.IEnumerator<string> enumerator = (from filePath in GetApplicationLogFilePaths()
				orderby filePath descending
				select filePath).GetEnumerator();
			long num2 = num;
			while (true)
			{
				if (!enumerator.MoveNext())
				{
					return;
				}
				string current = enumerator.Current;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::System.IO.Path).TypeHandle);
				string fileName = global::System.IO.Path.GetFileName(current);
				byte[] array2 = AesEncrypt(string.Format(_logFileHeaderFormat, fileName));
				applicationLogFile.Write(array2);
				int num3 = array2.Length;
				long num4;
				bool flag;
				using (global::System.Collections.Generic.IEnumerator<byte[]> enumerator2 = new ApplicationLogFile(current).ReadDesc().GetEnumerator())
				{
					num4 = num3 + num2;
					num4 = num3 + num2;
					while (true)
					{
						flag = enumerator2.MoveNext();
						if (!flag)
						{
							flag = false;
							break;
						}
						byte[] current2 = enumerator2.Current;
						if (current2.Length + num4 >= 18874368L)
						{
							break;
						}
						applicationLogFile.Write(current2);
						num4 = current2.Length + num4;
					}
				}
				if (flag)
				{
					break;
				}
				byte[] array3 = AesEncrypt(string.Format(_logFileFooterFormat, fileName));
				applicationLogFile.Write(array3);
				num2 = array3.Length + num4;
			}
			applicationLogFile.Write(AesEncrypt(_logTooLargeMessage));
		}

		public override void OnInitialize()
		{
			base.OnInitialize();
			_logFileDirectoryPath = GetLogFileDirectoryPath() + "/ApplicationLog";
			if (!global::CP.FileUtility.Exists(_logFileDirectoryPath))
			{
				global::CP.FileUtility.CreateDirectory(_logFileDirectoryPath);
			}
			LogBinFilePath = _logFileDirectoryPath + "/log.bin";
			_logWritingType = LogWritingType.Immediate;
			_bufferingLogBuilder = new global::System.Text.StringBuilder();
			_logFileWriter = new ApplicationLogFile(CreateLogFilePath(_logFileCreatedDate = global::System.DateTime.Now));
			InitializeWording();
			DeleteExceededFile();
			global::UnityEngine.Application.logMessageReceived += LogMessageReceived;
		}

		private void InitializeWording()
		{
			_userInformationFormat = WordingManager.Get("WORD_CONTACT_LOG_USER_INFO_FORMAT");
			_bufferingLogFormat = WordingManager.Get("WORD_CONTACT_LOG_BUFFERING_LOG_FORMAT");
			_logFileHeaderFormat = WordingManager.Get("WORD_CONTACT_LOG_FILE_HEADER_FORMAT");
			_logFileFooterFormat = WordingManager.Get("WORD_CONTACT_LOG_FILE_FOOTER_FORMAT");
			_logTooLargeMessage = WordingManager.Get("WORD_CONTACT_LOG_TOO_LARGE_MESSAGE");
			_logFileDatetimeFormat = WordingManager.Get("WORD_CONTACT_LOG_FILE_DATETIME_FORMAT");
		}

		private void WriteLog(string logMessage)
		{
			byte[] logBytes = AesEncrypt(logMessage);
			LogWritingType logWritingType = _logWritingType;
			switch (logWritingType)
			{
			case LogWritingType.Immediate:
				WriteLogFile(logBytes);
				break;
			default:
				WriteLogFile(AesEncrypt($"ログ書き込み種別が不正です : {logWritingType}"));
				break;
			case LogWritingType.Buffering:
				_bufferingLogBuilder.Insert(0, logMessage);
				break;
			}
		}

		private void WriteLogFile(byte[] logBytes)
		{
			global::System.DateTime now = global::System.DateTime.Now;
			if (!IsMatchDate(now))
			{
				_logFileCreatedDate = now;
				_logFileWriter = new ApplicationLogFile(CreateLogFilePath(now));
				DeleteExceededFile();
			}
			_logFileWriter.Write(logBytes);
		}

		private string[] GetApplicationLogFilePaths()
		{
			return global::CP.FileUtility.GetFilePaths(_logFileDirectoryPath, "ApplicationLog*");
		}

		private string GetLogFileDirectoryPath()
		{
			return global::UnityEngine.Application.persistentDataPath;
		}

		private string CreateLogMessage(global::CP.ILogUtilityIO.LogType logType, string message, string stackTrance, params object[] args)
		{
			global::System.DateTime now = global::System.DateTime.Now;
			global::System.DateTime currentTime = TimeUtility.GetCurrentTime();
			string text = ((args.Length != 0) ? string.Format(message, args) : message);
			return $"[{logType} {now.ToString(_logFileDatetimeFormat)}(MASTER DATE:{currentTime.ToString(_logFileDatetimeFormat)})]\n" + text + "\n" + stackTrance + "\n";
		}

		private string GetUserInformation()
		{
			UserInformationModel information = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information;
			string userInformationFormat = _userInformationFormat;
			object[] array = new object[6]
			{
				(information.userRegistration == null) ? WordingManager.Get("WORD_NOT_LOGIN") : ((object)information.UserId),
				(information.userGamedata == null) ? WordingManager.Get("WORD_NOT_LOGIN") : information.UserName,
				EnvironmentConfig.ClientVersion,
				global::UnityEngine.SystemInfo.operatingSystem,
				global::UnityEngine.SystemInfo.graphicsDeviceName,
				null
			};
			string deviceModel = global::UnityEngine.SystemInfo.deviceModel;
			if (deviceModel != null)
			{
				array[5] = deviceModel;
				return string.Format(userInformationFormat, array);
			}
			array[5] = deviceModel;
			return string.Format(userInformationFormat, array);
		}

		private void WriteBufferingLog()
		{
			if (_bufferingLogBuilder.Length >= 1)
			{
				WriteLog(global::CP.ILogUtilityIO.LogType.Notice, string.Format(_bufferingLogFormat, _bufferingLogBuilder));
				_bufferingLogBuilder.Clear();
			}
		}

		private void DeleteExceededFile()
		{
			string[] applicationLogFilePaths = GetApplicationLogFilePaths();
			if (applicationLogFilePaths.Length < 3)
			{
				return;
			}
			global::System.IO.FileInfo[] array = (from filePath in applicationLogFilePaths
				select new global::System.IO.FileInfo(filePath) into fileInfo
				orderby fileInfo.CreationTime
				select fileInfo).Take(applicationLogFilePaths.Length + -2).ToArray();
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::CP.FileUtility.DeleteFile(array[(nint)num].FullName);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private byte[] AesEncrypt(string plainText)
		{
			return new global::CP.FastAESCrypt(_aesKey, _aesIv).Encrypt(global::System.Text.Encoding.UTF8.GetBytes(plainText));
		}

		private string CreateLogFilePath(global::System.DateTime date)
		{
			return string.Format("{0}/{1}{2:yyyy-MM-dd}.bin", _logFileDirectoryPath, "ApplicationLog", ((global::System.DateTime)date).Date);
		}

		private bool IsMatchDate(global::System.DateTime date)
		{
			int year = _logFileCreatedDate.Year;
			global::System.DateTime dateTime = date;
			if (year == dateTime.Year)
			{
				if (_logFileCreatedDate.Month != dateTime.Month)
				{
					return false;
				}
				return _logFileCreatedDate.Day == dateTime.Day;
			}
			return false;
		}

		private void LogMessageReceived(string body, string stackTrace, global::UnityEngine.LogType unityLogType)
		{
			if ((uint)unityLogType >> 1 << 1 != 2)
			{
				WriteLog(CreateLogMessage(message: $"<{unityLogType}> {body}", stackTrance: $"{(new global::System.Diagnostics.StackTrace(fNeedFileInfo: true))}\n", args: global::System.Array.Empty<object>(), logType: global::CP.ILogUtilityIO.LogType.Error));
			}
		}
	}
}
