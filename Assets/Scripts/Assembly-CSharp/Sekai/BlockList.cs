using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BlockList : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh blockCount;

		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller reuseScroller;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject scrollViewport;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject nothingText;

		private global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> viewData;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.BlockListItem> itemCacheTable;

		public global::System.Action<global::Sekai.BlockUserViewData> onOpenProfile;

		private global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> viewList;

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh(global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> viewList, bool resetContentPosition)
		{
			viewData = viewList;
			global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> list = viewData;
			reuseScroller.Refresh(list.Count, resetContentPosition);
			global::System.Collections.Generic.List<global::Sekai.BlockUserViewData> list2 = viewData;
			global::UnityEngine.GameObject gameObject = scrollViewport;
			int count = list2.Count;
			gameObject.gameObject.SetActive(count > 0);
			nothingText.gameObject.SetActive(count < 1);
			int masterConfigToInt = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterConfigToInt("user_block_count_limit");
			global::Sekai.UI.CustomTextMesh customTextMesh = blockCount;
			object[] array = new object[2] { viewList.Count, null };
			object obj = masterConfigToInt;
			if (obj != null)
			{
				array[1] = obj;
				customTextMesh.SetWordingText("WORD_BLOCK_PLAYER_NUM", array);
			}
			else
			{
				array[1] = obj;
				customTextMesh.SetWordingText("WORD_BLOCK_PLAYER_NUM", array);
			}
		}

		public void Initialize(bool resetContentPosition)
		{
			viewList = BlockListUtility.CreateBlockUserDataList();
			itemCacheTable = new global::System.Collections.Generic.Dictionary<int, global::Sekai.BlockListItem>(reuseScroller.PoolCount);
			reuseScroller.onUpdateItem.RemoveAllListeners();
			reuseScroller.onUpdateItem.AddListener(OnUpdateItem);
			Refresh(viewList, resetContentPosition);
		}

		public void OnUpdateItem(int dataIndex, int itemIndex, global::UnityEngine.GameObject instance)
		{
			if (!itemCacheTable.ContainsKey(itemIndex))
			{
				itemCacheTable.Add(itemIndex, instance.GetComponent<BlockListItem>());
				itemCacheTable[itemIndex].onClick = OnOpenProfile;
			}
			itemCacheTable[itemIndex].Refresh(dataIndex, viewData[dataIndex]);
		}

		private void OnOpenProfile(int dataIndex)
		{
			onOpenProfile?.Invoke(viewList[dataIndex]);
		}
	}
}
