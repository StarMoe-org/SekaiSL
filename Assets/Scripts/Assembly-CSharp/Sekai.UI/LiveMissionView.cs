using System;
using System.Collections.Generic;
using System.Linq;
using CP;

using Sekai.Extensions;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.UI
{
	public class LiveMissionView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ListView listView;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon premiumReleaseConditionsBalloon;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon mysekaiMissionReleaseConditionsBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsGauge livePointGauge;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh livePointText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh periodText;

		[global::UnityEngine.SerializeField]
		private CustomButton colorfulPassBanner;

		[global::UnityEngine.SerializeField]
		private UITextureLoader colorfulPassBannerLoader;

		[global::UnityEngine.SerializeField]
		private CustomButton adRewardBanner;

		[global::UnityEngine.SerializeField]
		private CustomButton livePointInfoButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveMissionNotHeldObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject liveMissioListRoot;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh mysekaiMissionComingSoonText;

		private bool hasReleasedMysekaiMission;

		

		

		

		

		

		private void OnSetupCell(ListViewItem item, int index)
		{
			
		}

		

		public void SetContentFirstIndex()
		{
			
			
			
			
			
			
			
			
			
			int[] array = new int[3];
			int num4 = array.Length;
			
			
			
			if (num4 >= 2)
			{
				if ((long)(uint)num4 == 2L)
				{
					
					return;
				}
				long num5 = (uint)num4 + -2L;
				
				long num7 = num5;
				long num8 = 0L;
				int num9;
				while (true)
				{
					num9 = array[(nint)(num8 + 2L)];
					if (num7 == 1L)
					{
						break;
					}
					long num10 = num8 + 1L;
					long num11 = num7 + -1L;
					
					num7 = num11;
					num8 = num10;
				}
				
			}
			else
			{
				
			}
		}

		public void Refresh()
		{
			
			
		}

		public void SetupMissionScreen()
		{
			global::Sekai.MasterLiveMissionPeriod masterLiveMissionPeriodNow = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionPeriodNow();
			if (masterLiveMissionPeriodNow == null)
			{
				return;
			}
			global::Sekai.UserLiveMission liveMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetLiveMission(masterLiveMissionPeriodNow.id);
			global::Sekai.MasterLiveMission[] masterLiveMissionsFromPeriodId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionsFromPeriodId(masterLiveMissionPeriodNow.id);
			int num;
			if (liveMission == null)
			{
				num = 0;
			}
			else
			{
				int progress = liveMission.progress;
				num = liveMission.paidProgress + progress;
			}
			global::System.Collections.Generic.List<int> list = new global::System.Collections.Generic.List<int>();
			if (masterLiveMissionsFromPeriodId.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.MasterLiveMission masterLiveMission = masterLiveMissionsFromPeriodId[(nint)num2];
					if (!list.Contains(masterLiveMission.requirement))
					{
						list.Add(masterLiveMission.requirement);
					}
					if (num3 + 1 >= masterLiveMissionsFromPeriodId.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			int num4 = list.Max((int x) => x);
			global::System.Collections.Generic.IEnumerator<int> enumerator = list.OrderBy((int x) => x).GetEnumerator();
			int num5;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					num5 = enumerator.Current;
					if (num < num5)
					{
						goto IL_0329;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				if (enumerator == null)
				{
					goto IL_036a;
				}
				goto IL_035b;
			}
			num5 = num4;
			IL_0329:
			if (enumerator != null)
			{
				ex2 = null;
				num4 = num5;
				goto IL_035b;
			}
			ex2 = null;
			num4 = num5;
			IL_036a:
			if (ex2 == null)
			{
				global::System.DateTime dateTime = global::Sekai.TimeUtility.TimestampToDateTime(masterLiveMissionPeriodNow.endAt);
				periodText.text = string.Format(global::Sekai.WordingManager.Get("WORD_AGGREGATION_PERIOD_FORMAT"), dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute);
				livePointGauge.Setup(num, num4);
				livePointText.text = ((num >= 0) ? ((num <= num4) ? num : num4) : 0) + "/" + num4;
				return;
			}
			throw ex2;
			IL_035b:
			enumerator.Dispose();
			goto IL_036a;
		}

		public global::System.Collections.Generic.List<int> GetReceivableMissionAll(ref global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> list = receiveItemList;
			int count = list.Count;
			list.Clear();
			
			
			
			
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			
			return list2;
		}

		public void ShowOutOfPeriod()
		{
			colorfulPassBanner.gameObject.SetActive(value: false);
			adRewardBanner.gameObject.SetActive(value: false);
			premiumReleaseConditionsBalloon.Hide();
			mysekaiMissionReleaseConditionsBalloon.Hide();
			livePointText.text = "--";
			periodText.text = "--";
			liveMissionNotHeldObject.SetActive(value: true);
			liveMissioListRoot.SetActive(value: false);
		}

		public void CreateMissionList()
		{
			global::Sekai.MasterLiveMissionPeriod masterLiveMissionPeriodNow = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionPeriodNow();
			liveMissionNotHeldObject.SetActive(value: false);
			liveMissioListRoot.SetActive(value: true);
			string crystalShopThumbnailAssetBundleName = global::Sekai.AssetBundleNames.GetCrystalShopThumbnailAssetBundleName("colorful_pass_banner");
			colorfulPassBannerLoader.Load(crystalShopThumbnailAssetBundleName, "shop");
			global::Sekai.MasterLiveMission[] masterLiveMissionsFromPeriodId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterLiveMissionsFromPeriodId(masterLiveMissionPeriodNow.id);
			global::Sekai.UserLiveMissionModel userLiveMissionModel = new global::Sekai.UserLiveMissionModel(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetLiveMission(masterLiveMissionPeriodNow.id));
			
			foreach (global::System.Linq.IGrouping<int, global::Sekai.MasterLiveMission> item in (from x in masterLiveMissionsFromPeriodId
				group x by x.requirement).ToList())
			{
				
				foreach (global::Sekai.MasterLiveMission item2 in item)
				{
					
				}
				
			}
			
			
			
			bool flag;
			{
				flag = false;
			}
			CustomTextMesh customTextMesh = mysekaiMissionComingSoonText;
			
			customTextMesh.gameObject.SetActive(!hasReleasedMysekaiMission);
			SetupReleaseConditionsBalloon(userLiveMissionModel);
		}

		

		private void SetupReleaseConditionsBalloon(global::Sekai.UserLiveMissionModel userMission)
		{
			if (userMission.IsPurchasedPremiumPass)
			{
				premiumReleaseConditionsBalloon.Hide();
			}
			else
			{
				
				
			}
			if (hasReleasedMysekaiMission)
			{
				{
					mysekaiMissionReleaseConditionsBalloon.Hide();
					return;
				}
				if (userMission.IsPurchasedMysekaiPass)
				{
					mysekaiMissionReleaseConditionsBalloon.Hide();
					return;
				}
				UIPartsReleaseConditionsBalloon.ViewData viewData2 = new UIPartsReleaseConditionsBalloon.ViewData(global::Sekai.WordingManager.Get("MSG_UNLOCK_FROM_BUY_MYSEKAI_MISSION_PASS"), () =>
				{
					
					global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
				});
				mysekaiMissionReleaseConditionsBalloon.Setup(viewData2);
			}
			else
			{
				mysekaiMissionReleaseConditionsBalloon.Hide();
			}
		}

		private void ShowConfirmLivePointDialog()
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.ConfirmLivePointDialog, string.Empty, "WORD_CLOSE", null);
		}

		public void AdRewardButtonSetup()
		{
			
			
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}

		public void DisableComingSoonText()
		{
			mysekaiMissionComingSoonText.gameObject.SetActive(value: false);
		}
	}
}
