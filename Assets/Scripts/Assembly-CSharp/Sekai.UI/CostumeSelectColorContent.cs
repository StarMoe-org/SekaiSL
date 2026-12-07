using System;
using System.Collections.Generic;
using SRF;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeSelectColorContent : global::UnityEngine.MonoBehaviour, ICostumeSelectInfoViewContent
	{
		public class ViewData : ICostumeSelectInfoViewContentData
		{
			public CostumeSelectColorCell.ViewData[] ViewDatas;

			public global::Sekai.UnitType SelectUnitType;

			

			public global::System.Action OnClose;
		}

		[global::UnityEngine.SerializeField]
		private CustomTextMesh costumeNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform colorCellRoot;

		[global::UnityEngine.SerializeField]
		private CostumeSelectColorCell colorCellPrefab;

		private global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell> colorCells = new global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell>();

		private ViewData data;

		public void Setup(ViewData data)
		{
			this.data = data;
			SetContent();
			data.ViewDatas.ForEach((CostumeSelectColorCell.ViewData x, int i) =>
			{
				global::System.Delegate obj = global::System.Delegate.Combine(x.OnClick, new global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData>(OnClickCell));
				global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData> action;
				if (obj is not null)
				{
					action = obj as global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData>;
					if (action == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					action = null;
				}
				x.OnClick = action;
			});
		}

		public void Close()
		{
			data.ViewDatas.ForEach((CostumeSelectColorCell.ViewData x, int i) =>
			{
				global::System.Delegate obj = global::System.Delegate.Remove(x.OnClick, new global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData>(OnClickCell));
				global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData> action;
				if (obj is not null)
				{
					action = obj as global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData>;
					if (action == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					action = null;
				}
				x.OnClick = action;
			});
			data.OnClose?.Invoke();
		}

		private void OnClickCell(CostumeSelectColorCell.ViewData viewData)
		{
			data.ViewDatas.ForEach((CostumeSelectColorCell.ViewData x, int i) =>
			{
				x.IsSelected = false;
			});
			viewData.IsSelected = true;
			colorCells.ForEach((CostumeSelectColorCell x, int i) =>
			{
				x.Refresh();
			});
		}

		private void SetContent()
		{
			string value = data.ViewDatas.FirstOrDefault()?.MasterData.Name;
			costumeNameText.SetText(value);
			colorCellRoot.DestroyChildren();
			global::System.Collections.Generic.List<global::Sekai.UI.CostumeSelectColorCell> list = colorCells;
			int count = list.Count;
			list.Clear();
			CostumeSelectColorCell.ViewData[] viewDatas = data.ViewDatas;
			if (viewDatas.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				CostumeSelectColorCell.ViewData viewData = viewDatas[(nint)num];
				CostumeSelectColorCell costumeSelectColorCell = UnityEngine.Object.Instantiate(colorCellPrefab, colorCellRoot);
				ViewData viewData2 = data;
				
				colorCells.Add(costumeSelectColorCell);
				if (num + 1L >= viewDatas.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
