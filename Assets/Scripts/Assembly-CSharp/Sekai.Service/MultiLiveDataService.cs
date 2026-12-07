using System.Collections.Generic;
using Cysharp.Threading.Tasks;


namespace Sekai.Service
{
	public class MultiLiveDataService : ServiceBase
	{
		

		private void OnFinishComboCutinReceiveAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserMultiIngameCutins> apiCore)
		{
			Status status;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
			base.status = status;
		}
	}
}
