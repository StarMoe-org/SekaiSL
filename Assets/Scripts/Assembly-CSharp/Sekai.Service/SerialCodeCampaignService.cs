using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Api;
using Sekai.ApiData;
using Sekai.Constants;

namespace Sekai.Service
{
	public class SerialCodeCampaignService : ServiceBase
	{
		public class Response
		{
			public int AlreadyProcessedCount { get; }

			public int ProcessedCount { get; }

			public global::Sekai.MasterSerialCodeCampaignRewardModel[] Rewards { get; }

			public bool HasReceivedArea { get; }

			public global::Sekai.ReleasedActionSets[] ReceivedActionSets { get; }

			public global::Sekai.UserResource[] ReceivedCostume3DUserResourcesWithoutHairStyle { get; private set; }

			public global::Sekai.UserResource[] ReceivedHairStyleUserResources { get; private set; }

			public Response(int alreadyProcessedCount, int processedCount, global::Sekai.MasterSerialCodeCampaignRewardModel[] rewards, bool hasReceivedArea, global::Sekai.ReleasedActionSets[] receivedActionSets, global::Sekai.UserResource[] receivedCostume3DUserResourcesWithoutHairStyle, global::Sekai.UserResource[] receivedHairStyleUserResources)
			{
				AlreadyProcessedCount = alreadyProcessedCount;
				ProcessedCount = processedCount;
				Rewards = rewards;
				HasReceivedArea = hasReceivedArea;
				ReceivedActionSets = receivedActionSets;
				ReceivedCostume3DUserResourcesWithoutHairStyle = receivedCostume3DUserResourcesWithoutHairStyle;
				ReceivedHairStyleUserResources = receivedHairStyleUserResources;
			}
		}

		private long _currentTime;

		private global::Sekai.ApiData.UserSerialCodeProcessResponse _apiResponse;

		public async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Service.SerialCodeCampaignService.Response> ExecuteReceiveAPI(int campaignId, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			_apiResponse = null;
			_currentTime = 0L;
			global::Sekai.ApiData.UserSerialCodeProcessRequest userSerialCodeProcessRequest = new global::Sekai.ApiData.UserSerialCodeProcessRequest();
			userSerialCodeProcessRequest.serialCodeCampaignId = campaignId;
			global::Sekai.APIExecutor.Instance.Execute(new global::Sekai.Api.PutUserSerialCodeApi(global::CP.SingletonMonoBehaviour<global::Sekai.UserAccountManager>.Instance.Data.UserId, userSerialCodeProcessRequest), OnFinishAPI, null, global::Sekai.APICoreParam.AfterErrorDetectionType.RetryCancel, global::Sekai.APICoreParam.AfterInterruptionType.Stay);
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, ct);
			return (status != Status.Success) ? null : CreateResponse(campaignId, _apiResponse, _currentTime);
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.ApiData.UserSerialCodeProcessRequest, global::Sekai.ApiData.UserSerialCodeProcessResponse> apiCore)
		{
			_apiResponse = apiCore.Response;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				status = Status.Success;
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				_currentTime = global::Sekai.TimeUtility.GetCurrentTimestamp();
			}
			else
			{
				httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
				status = Status.Error;
			}
		}

		private Response CreateResponse(int campaignId, global::Sekai.ApiData.UserSerialCodeProcessResponse response, long currentTime)
		{
			global::Sekai.MasterSerialCodeCampaignRewardModel[] receivedRewards = GetReceivedRewards(campaignId, response.serialCodeCampaignRewardIds);
			bool hasReceivedArea = receivedRewards?.Any((global::Sekai.MasterSerialCodeCampaignRewardModel reward) => reward.RewardType == global::Sekai.MasterSerialCodeCampaignRewardModel.SerialCodeCampaignRewardType.area) ?? false;
			global::Sekai.ReleasedActionSets[] receivedActionSets = global::Sekai.ReleasedActionSets.CreateReleasedActionSets(CreateReleasedActionSetIds(receivedRewards), currentTime);
			global::Sekai.MasterCostume3D[] array = (from costume3DId in response.newObtainedCostume3dIdsByCard
				select global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3D(costume3DId) into costume3D
				where costume3D != null
				select costume3D).ToArray();
			global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> list = new global::System.Collections.Generic.List<global::Sekai.MasterCostume3D>();
			global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> list2 = new global::System.Collections.Generic.List<global::Sekai.MasterCostume3D>();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.MasterCostume3D masterCostume3D = array[(nint)num];
					if (masterCostume3D.CostumePartType == global::Sekai.CostumePartType.hair)
					{
						list2.Add(masterCostume3D);
					}
					else
					{
						list.Add(masterCostume3D);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			return new Response(receivedCostume3DUserResourcesWithoutHairStyle: CreateCostume3DUserResources(list), receivedHairStyleUserResources: CreateCostume3DUserResources(list2), alreadyProcessedCount: response.alreadyProcessedCount, processedCount: response.processedCount, rewards: receivedRewards, hasReceivedArea: hasReceivedArea, receivedActionSets: receivedActionSets);
		}

		private global::Sekai.MasterSerialCodeCampaignRewardModel[] GetReceivedRewards(int campaignId, global::System.Collections.Generic.IReadOnlyList<int> serialCodeCampaignRewardIds)
		{
			global::Sekai.MasterSerialCodeCampaignModel masterSerialCodeCampaignModel = new global::Sekai.MasterSerialCodeCampaignModel(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetSerialCodeCampaign(campaignId));
			global::System.Collections.Generic.List<global::Sekai.MasterSerialCodeCampaignRewardModel> list = new global::System.Collections.Generic.List<global::Sekai.MasterSerialCodeCampaignRewardModel>();
			foreach (int rewardId in serialCodeCampaignRewardIds)
			{
				global::Sekai.MasterSerialCodeCampaignRewardModel masterSerialCodeCampaignRewardModel = masterSerialCodeCampaignModel.Rewards.FirstOrDefault((global::Sekai.MasterSerialCodeCampaignRewardModel reward) => reward.Id == rewardId);
				if (masterSerialCodeCampaignRewardModel != null)
				{
					if (masterSerialCodeCampaignRewardModel.RewardType == global::Sekai.MasterSerialCodeCampaignRewardModel.SerialCodeCampaignRewardType.area && !global::Sekai.AreaUtility.IsValidPeriod(masterSerialCodeCampaignRewardModel.ExternalId))
					{
						global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, $"エリアが公開期間外なので報酬を表示しません > areaId : {masterSerialCodeCampaignRewardModel.ExternalId}");
					}
					else
					{
						list.Add(masterSerialCodeCampaignRewardModel);
					}
				}
				else
				{
					global::CP.LogUtility.LogError($"受け取った報酬がマスタに定義されていません > received reward id : {rewardId}");
				}
			}
			return list.ToArray();
		}

		private int[] CreateReleasedActionSetIds(global::Sekai.MasterSerialCodeCampaignRewardModel[] rewards)
		{
			if (rewards != null)
			{
				int[] array = (from reward in rewards
					where reward.RewardType == global::Sekai.MasterSerialCodeCampaignRewardModel.SerialCodeCampaignRewardType.action_set
					select reward.ExternalId).ToArray();
				if (array == null)
				{
					return new int[0];
				}
				return array;
			}
			return new int[0];
		}

		private global::Sekai.UserResource[] CreateCostume3DUserResources(global::System.Collections.Generic.IReadOnlyList<global::Sekai.MasterCostume3D> costume3Ds)
		{
			return costume3Ds.Select((global::Sekai.MasterCostume3D costume3D) => new global::Sekai.UserResource(costume3D.id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1)).ToArray();
		}
	}
}
