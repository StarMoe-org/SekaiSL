namespace Sekai.Service
{
	public abstract class ServiceBase
	{
		protected internal enum Status
		{
			None = 1,
			Success,
			Error
		}

		public const int PURCHASE_LIMIT_OVER_CODE = 429;

		public const int HTTP_STATUS_CODE_RULE_AGREEMENT = 406;

		protected int httpStatusCode { get; set; } = 200;

		protected internal Status status = Status.None;

		protected void Check()
		{
			if (status != Status.Error)
			{
				return;
			}
			int num = httpStatusCode;
			throw new ServiceException(num, "HttpStatusCode : " + (int)num + " Message: API Error");
		}
	}
}
