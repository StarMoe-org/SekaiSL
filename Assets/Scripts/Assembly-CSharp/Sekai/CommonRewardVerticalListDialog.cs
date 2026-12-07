using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CommonRewardVerticalListDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> currentResources;

		public override void OpenFromChain()
		{
			((DialogBase)this).Open();
			SetupListView();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.UserResource> resources)
		{
			currentResources = resources;
			if (!IsChain)
			{
				((DialogBase)this).Open();
				SetupListView();
			}
		}

		private void SetupListView()
		{
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				listView.OnInstantiate = OnInstantiate;
				listView.OnCreateCell = OnCreateCell;
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = currentResources;
				listView.CreateViewItem(list.Count);
				listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			}, 0.01f);
		}

		public void Setup(global::System.Collections.Generic.List<global::Sekai.UserResource> resources, OpenSE se)
		{
			openSE = se;
			Setup(resources);
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		protected virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UserResource resource = currentResources[listIndex];
			((UIPartsThumbnailRewardListCell)item).Setup(resource);
		}
	}
}
