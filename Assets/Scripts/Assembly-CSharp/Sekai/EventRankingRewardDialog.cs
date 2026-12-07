using System;
using System.Collections.Generic;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;



using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class EventRankingRewardDialog : Common1ButtonDialog
	{
		

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private int nearYourRankIndex;

		private bool isFinished;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		

		public void SetContentIndex(EventRankingCellType type)
		{
			int firstIndex = ((type == EventRankingCellType.NearYourRank) ? nearYourRankIndex : 0);
			global::Sekai.UI.ListView listView = this.listView;
			global::UnityEngine.Vector2 contentPosition = listView.GetContentPosition(firstIndex, 0 - listView.Padding.top);
			this.listView.SetContentPosition(contentPosition);
			base.Open();
		}

		private void SetupWorldBloomChapterRewardHeadLine(int eventId, int? gameCharacterId = null)
		{
			MasterEvent masterEvent = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterEvent(eventId);
			
			if (gameCharacterId.HasValue)
			{
				{
					
					return;
				}
				
				
				
				
			}
			else
			{
				
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCellData()
		{
			this.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = this.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			
			
			ResetListViewContentPosition();
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
			
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			
			int currentIndex;
			
			{
				
				
				
				
			}
			
		}

		
	}
}
