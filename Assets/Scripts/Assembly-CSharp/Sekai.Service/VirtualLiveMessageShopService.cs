using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;

namespace Sekai.Service
{
	public class VirtualLiveMessageShopService : ServiceBase
	{
		private global::Sekai.MasterResourceBox[] _masterResourceBoxes;

		public VirtualLiveMessageShopService()
		{
			status = Status.None;
			_masterResourceBoxes = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBoxes("paid_virtual_live_shop_item").Values.ToArray();
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> ExecuteAsyncIfNeeded(int virtualLiveId)
		{
			global::Sekai.MasterPaidVirtualLive[] masterPaidVirtualLivesByVirtualLiveId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPaidVirtualLivesByVirtualLiveId(virtualLiveId);
			bool result;
			if (!masterPaidVirtualLivesByVirtualLiveId.IsNullOrEmpty())
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasUserPaidVirtualLive(masterPaidVirtualLivesByVirtualLiveId[0].id))
				{
					result = true;
					return result;
				}
				global::Sekai.MasterResourceBox masterResourceBox = GetMasterResourceBox(masterPaidVirtualLivesByVirtualLiveId[0].id);
				if (masterResourceBox != null)
				{
					global::Sekai.MasterPaidVirtualLiveShopItem masterPaidVirtualLiveShopItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPaidVirtualLiveShopItem(masterResourceBox.id);
					if (masterPaidVirtualLiveShopItem != null)
					{
						
						
						await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => (uint)status >> 1 << 1 == 2);
						try
						{
							Check();
						}
						catch (global::System.Exception exception)
						{
							global::CP.LogUtility.LogException(exception);
							result = false;
							return result;
						}
						result = true;
						return result;
					}
				}
			}
			result = false;
			return result;
		}

		private global::Sekai.MasterResourceBox GetMasterResourceBox(int paidVirtualLiveId)
		{
			global::Sekai.MasterResourceBox[] masterResourceBoxes = _masterResourceBoxes;
			int num = masterResourceBoxes.Length;
			global::Sekai.MasterResourceBox masterResourceBox;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					if (num2 == num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					masterResourceBox = masterResourceBoxes[(nint)num3];
					global::Sekai.ResourceBoxDetail[] details = masterResourceBox.details;
					int num4 = details.Length;
					if (!(num4 < 1))
					{
						int num5 = 0;
						long num6 = 0L;
						while (true)
						{
							if (num4 == num5)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (details[(nint)num6].resourceId == paidVirtualLiveId)
							{
								break;
							}
							if (num4 == num5 + 1)
							{
								goto IL_015e;
							}
							num6 = (uint)(num5 + 1);
							num5++;
						}
						break;
					}
					IL_015e:
					if (num2 + 1 != num)
					{
						num3 = (uint)(num2 + 1);
						num2++;
						continue;
					}
					masterResourceBox = null;
					break;
				}
			}
			else
			{
				masterResourceBox = null;
			}
			return masterResourceBox;
		}

		private void OnFinishAPI(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.UserPaidVirtualLiveShopItemResponse> apiCore)
		{
			httpStatusCode = apiCore.HttpInfo.ResultInfo.StatusCode;
			if (apiCore.CurrentState == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response.updatedResources);
				status = Status.Success;
			}
		}

		private void OnInterruptionAPI()
		{
			status = Status.Error;
		}
	}
}
