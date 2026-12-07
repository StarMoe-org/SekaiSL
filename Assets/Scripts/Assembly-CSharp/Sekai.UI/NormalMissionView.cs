using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class NormalMissionView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller scroller;

		

		

		

		

		private void onCreateCell(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			
			
			
		}

		

		public void Refresh()
		{
			
			
		}

		public void CreateMissionList()
		{
			try
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterNormalMission> masterNormalMissions = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterNormalMissions();
				if (masterNormalMissions != null && masterNormalMissions.Count >= 1)
				{
					
					foreach (global::Sekai.MasterNormalMission value in masterNormalMissions.Values)
					{
						
						
						
						
						
					}
				}
				
				
				
				
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public global::System.Collections.Generic.List<int> GetReceivableMissionAll(ref global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> receiveItemList)
		{
			global::System.Collections.Generic.List<global::Sekai.MasterResourceBox> list = receiveItemList;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<int> list2 = new global::System.Collections.Generic.List<int>();
			
			return list2;
		}

		public void SetActive(bool value)
		{
			gameObject.SetActive(value);
		}
	}
}
