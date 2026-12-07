using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class StampCardData
	{
		private enum AchievementType
		{
			AM = 1,
			PM
		}

		private UserPanelMissionSheet sheetData;

		public MasterPanelMissionSheet SheetMaster { get; private set; }

		

		public int CardId { get; private set; }

		public int SheetId { get; private set; } = -1;

		public int GroupId { get; private set; } = -1;

		public int CampaignId { get; private set; } = -1;

		public bool IsDummy
		{
			get
			{
				UserPanelMissionSheet userPanelMissionSheet = sheetData;
				if (userPanelMissionSheet != null)
				{
					return userPanelMissionSheet.IsDummy;
				}
				return false;
			}
		}

		public string CardAssetBundleName => SheetMaster?.assetbundleName;

		public void Setup(int campaignId, int cardId)
		{
			CampaignId = campaignId;
			CardId = cardId;
			
		}

		public void Setup(int campaignId, int cardId, UserPanelMissionSheet selectedSheet)
		{
			sheetData = selectedSheet;
			CampaignId = campaignId;
			CardId = cardId;
			if (sheetData != null)
			{
				SheetMaster = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMissionSheetInSession(sheetData.panelMissionSheetId);
				MasterPanelMissionSheet masterPanelMissionSheet = SheetMaster;
				if (masterPanelMissionSheet != null)
				{
					SheetId = sheetData.panelMissionSheetId;
					GroupId = masterPanelMissionSheet.panelMissionSheetGroupId;
					CreateMissionData();
				}
				else
				{
					sheetData = null;
					
				}
			}
		}

		public void Setup(int campaignId, int cardId, MasterPanelMissionSheet sheet)
		{
			SheetMaster = sheet;
			CampaignId = campaignId;
			CardId = cardId;
			MasterPanelMissionSheet masterPanelMissionSheet = SheetMaster;
			if (masterPanelMissionSheet != null)
			{
				int id = masterPanelMissionSheet.id;
				int panelMissionSheetGroupId = masterPanelMissionSheet.panelMissionSheetGroupId;
				SheetId = id;
				GroupId = panelMissionSheetGroupId;
				CreateMasterData();
			}
		}

		private void CreateMissionData()
		{
			
			MasterPanelMission[] panelMissions = SheetMaster.panelMissions;
			if (panelMissions.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterPanelMission masterPanelMission = panelMissions[(nint)num];
					foreach (UserPanelMission item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPanelMissionSheetInSession(masterPanelMission.panelMissionSheetId).panelMissions
						select global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserPanelMission(x.id) into x
						where x != null
						select x)
					{
						if (item.panelMissionId == masterPanelMission.id)
						{
							if (masterPanelMission.IsAmPmMission)
							{
								
							}
							else
							{
								
							}
						}
					}
					
					if (masterPanelMission.IsAmPmMission)
					{
						
					}
					else
					{
						
					}
					
					if (num2 + 1 >= panelMissions.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			
			
			MasterPanelMissionSheet masterPanelMissionSheet = SheetMaster;
			MasterPanelMission[] panelMissions2 = masterPanelMissionSheet.panelMissions;
			
			
		}

		

		private void CreateMasterData()
		{
			
			MasterPanelMission[] panelMissions = SheetMaster.panelMissions;
			if (panelMissions.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					MasterPanelMission masterPanelMission = panelMissions[(nint)num];
					
					if (masterPanelMission.requirement2 >= 1 && masterPanelMission.requirement1 == 2)
					{
						
					}
					else
					{
						
					}
					
					if (num2 + 1 >= panelMissions.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			
			MasterPanelMissionSheet masterPanelMissionSheet = SheetMaster;
			MasterPanelMission[] panelMissions2 = masterPanelMissionSheet.panelMissions;
			
			
		}
	}
}
