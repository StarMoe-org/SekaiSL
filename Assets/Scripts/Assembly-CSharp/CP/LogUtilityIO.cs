using Sekai;
using UnityEngine;

namespace CP
{
	public class LogUtilityIO : ILogUtilityIO
	{
		private static readonly string SETTING_FILE_PATH = global::UnityEngine.Application.persistentDataPath + "/logSettings";

		public void SaveLogSettings()
		{
		}

		public void LoadLogSettings()
		{
		}

		public void Log(global::UnityEngine.LogType logType, LogFilterType filterType, string formatMessage)
		{
		}

		public void WriteLog(ILogUtilityIO.LogType logType, string formatMessage, params object[] args)
		{
			if (SingletonMonoBehaviour<global::Sekai.ApplicationLogger>.ExistsInstance)
			{
				SingletonMonoBehaviour<global::Sekai.ApplicationLogger>.Instance.WriteLog(logType, formatMessage, args);
			}
		}
	}
}
