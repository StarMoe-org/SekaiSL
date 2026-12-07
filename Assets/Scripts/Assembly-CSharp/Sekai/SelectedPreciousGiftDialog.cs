using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SelectedPreciousGiftDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		private UserResource[] _selectedResources;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.UserResource> resources)
		{
			_selectedResources = resources.ToArray();
			_listView.OnCreateCell = OnCreateCell;
		}

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			UserResource[] selectedResources = _selectedResources;
			_listView.CreateViewItem(selectedResources.Length);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int index)
		{
			if (item is null)
			{
				throw new global::System.NullReferenceException();
			}
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"セルのクラスが意図した型ではありません : cell is {item.GetType()}");
			}
		}
	}
}
