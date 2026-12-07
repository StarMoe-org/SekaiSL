namespace Sekai
{
	public class APIErrorHandleActionAssign
	{
		public string Message { get; private set; }

		public APICoreParam.AfterErrorDetectionType ErrorDetectionType { get; private set; }

		public APICoreParam.AfterInterruptionType InterruptionType { get; private set; }

		public DialogSize DialogSize { get; private set; }

		public APIErrorHandleActionAssign(string message, APICoreParam.AfterErrorDetectionType afterErrorDetectionType, APICoreParam.AfterInterruptionType afterInterruptionType)
		{
			Message = message;
			ErrorDetectionType = afterErrorDetectionType;
			InterruptionType = afterInterruptionType;
			DialogSize = DialogSize.Manual;
		}

		public APIErrorHandleActionAssign(string message, APICoreParam.AfterErrorDetectionType afterErrorDetectionType, APICoreParam.AfterInterruptionType afterInterruptionType, DialogSize dialogSize)
		{
			Message = message;
			ErrorDetectionType = afterErrorDetectionType;
			InterruptionType = afterInterruptionType;
			DialogSize = dialogSize;
		}
	}
}
