namespace Sekai
{
	public class UserOfflineEventService
	{
		public static void PostUserOfflineEvent(long userId, int offlineEventId, APICore<EmptyRequest, PostUserOfflineEventApiResponse>.OnAPIEventHandler callBack = null)
		{
			PostUserOfflineEventApi caller = new PostUserOfflineEventApi(userId, offlineEventId);
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, callBack, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Stay);
		}
	}
}
