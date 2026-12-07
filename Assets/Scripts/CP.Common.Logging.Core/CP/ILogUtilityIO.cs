namespace CP
{
	public interface ILogUtilityIO
	{
		public enum LogType
		{
			Error,
			Notice
		}

		void WriteLog(LogType logType, string formatMessage, object[] args);

		void LoadLogSettings();

		void SaveLogSettings();
	}
}
