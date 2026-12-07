namespace Sekai
{
	public class APIResult
	{
		public APIState State { get; set; }

		public ClientErrorInfomation ClientErrorInfo { get; private set; }

		public APIResult(APIState state, ClientErrorResponse errorResponse)
		{
			State = state;
			ClientErrorInfo = new ClientErrorInfomation();
			ClientErrorInfo.Response = errorResponse;
		}
	}
}
