namespace Sekai
{
	public sealed class PostUserStoryAPIResult
	{
		public enum ResultType
		{
			Success,
			InvalidTerm,
			UndefinedError
		}

		public ResultType Result { get; }

		public PostUserStoryAPIResult(APIResult apiResult)
		{
			Result = ((apiResult.State != APIState.SuccessComplete) ? GetAPIError(apiResult.ClientErrorInfo.Response) : ResultType.Success);
		}

		private ResultType GetAPIError(ClientErrorResponse clientErrorResponse)
		{
			if (clientErrorResponse != null)
			{
				if (clientErrorResponse.HttpStatus != 403)
				{
					return ResultType.UndefinedError;
				}
				return (clientErrorResponse.ErrorCode == "invalid_term") ? ResultType.InvalidTerm : ResultType.UndefinedError;
			}
			return ResultType.UndefinedError;
		}
	}
}
