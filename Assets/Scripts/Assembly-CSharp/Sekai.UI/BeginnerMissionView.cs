using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class BeginnerMissionView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ListView listView;

		

		

		

		

		

		private void OnSetupCell(ListViewItem item, int index)
		{
			
		}

		private void OnInstantiateCell(ListViewItem item)
		{
			
		}

		

		

		public void Refresh()
		{
			
			
		}

		public void CreateMissionList()
		{
			try
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission> masterBeginnerMissions = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBeginnerMissions();
				
				int num;
				if (masterBeginnerMissions == null)
				{
					num = 0;
				}
				else if (masterBeginnerMissions.Count >= 1)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MasterBeginnerMission>.ValueCollection.Enumerator enumerator = masterBeginnerMissions.Values.GetEnumerator();
					int num2 = 0;
					try
					{
						while (true)
						{
							num = num2;
							if (!enumerator.MoveNext())
							{
								break;
							}
							global::Sekai.MasterBeginnerMission current = enumerator.Current;
							num = num2;
							num = num2;
							
							num = num2;
							
						}
						num = num2;
					}
					finally
					{
						enumerator.Dispose();
					}
				}
				else
				{
					num = 0;
				}
				
				
				
				
				int num3 = 0;
				try
				{
					
				}
				finally
				{
					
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
			
			if (list2.Count == 0)
			{
				
				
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
