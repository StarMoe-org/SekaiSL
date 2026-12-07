using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class EventMissionView : global::UnityEngine.MonoBehaviour, IMissionView
	{
		

		[global::UnityEngine.SerializeField]
		private ListView listView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject colorfulPassTitleObject;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh eventMissionPeriodText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh nothingText;

		

		

		

		public bool HasMission
		{
			get
			{
				
				return true;
			}
		}

		public bool IsWithinCurrentTime
		{
			get
			{
				if (HasMission)
				{
					
					
					
				}
				return false;
			}
		}

		

		private void OnSetupCell(ListViewItem item, int index)
		{
			
			
		}

		private void OnInstantiateCell(ListViewItem item)
		{
			
			
		}

		

		

		public void Refresh()
		{
			
			
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		public void CreateMissionList()
		{
			try
			{
				global::Sekai.MasterEvent masterEventInSession = global::Sekai.EventUtility.GetMasterEventInSession();
				if (masterEventInSession == null)
				{
					return;
				}
				global::Sekai.MasterEventMission[] masterEventMissionsByEventId = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEventMissionsByEventId(masterEventInSession.id);
				
				
				colorfulPassTitleObject.SetActive(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasPurchasedAnyColorfulPass());
				if (masterEventMissionsByEventId == null || masterEventMissionsByEventId.Length == 0)
				{
					
					return;
				}
				global::System.DateTime dateTime = global::Sekai.TimeUtility.TimestampToDateTime(masterEventInSession.closedAt);
				eventMissionPeriodText.text = string.Format(global::Sekai.WordingManager.Get("WORD_AGGREGATION_PERIOD_FORMAT"), dateTime.Month, dateTime.Day, dateTime.Hour, dateTime.Minute);
				
				int num2;
				if (masterEventMissionsByEventId.Length >= 1)
				{
					long num = 0L;
					num2 = 0;
					while (true)
					{
						
						
						{
							
						}
						if (num + 1L >= masterEventMissionsByEventId.Length)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					num2 = 0;
				}
				
				
				
				
				int num3 = 0;
				try
				{
					
				}
				finally
				{
					
				}
				
				
				
				
				
				
				end_IL_0006:;
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			SetNothing();
		}

		private void SetNothing()
		{
			CustomTextMesh customTextMesh;
			bool flag;
			{
				customTextMesh = nothingText;
				flag = false;
			}
			customTextMesh.enabled = flag;
		}

		public global::System.Collections.Generic.List<int> GetReceivableMissionAll(ref global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> list = receiveItemList;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			
			if (list2.Count < 1)
			{
				{
					return list2;
				}
				{
					return list2;
				}
				
				
				
			}
			return list2;
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}
	}
}
