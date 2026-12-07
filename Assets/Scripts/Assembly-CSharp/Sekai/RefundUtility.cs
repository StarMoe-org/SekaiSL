using CP;

namespace Sekai
{
	public class RefundUtility
	{
		public static APIErrorHandleActionAssign ErrorHandledRefund(global::CP.UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
		{
			if (httpInfo.ResultInfo.StatusCode == 409)
			{
				return new APIErrorHandleActionAssign(WordingManager.Get("MSG_BILLING_REFUND_ERROR"), APICoreParam.AfterErrorDetectionType.Through, APICoreParam.AfterInterruptionType.Stay);
			}
			return null;
		}
	}
}
