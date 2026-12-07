using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ResourceShortageDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _shortageContentText;

		private ResourceShortageDialogCell.CellData[] _currentResources;

		public override void OpenFromChain()
		{
			base.Open();
			SetupListView();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public void Setup(ResourceShortageDialogCell.CellData[] userMysekaiFixtureLayouts)
		{
			_currentResources = userMysekaiFixtureLayouts;
			if (!IsChain)
			{
				base.Open();
			}
		}

		public void SetCollectionShortageText()
		{
			messageBodyTextMesh.SetWordingText("MSG_CUSTOM_PROFILE_COLLECTION_SHORTAGE");
			_shortageContentText.SetWordingText("WORD_COLLECTION_SHORTAGE");
			positiveButtonLabelText.SetWordingText("WORD_CLOSE");
		}

		protected override void OnFinishOpenAnimationCallback()
		{
			base.OnFinishOpenAnimationCallback();
			SetupListView();
		}

		private void SetupListView()
		{
			global::CP.SystemUtility.DelayCall(this, () =>
			{
				_listView.OnInstantiate = null;
				_listView.OnCreateCell = OnCreateCell;
				ResourceShortageDialogCell.CellData[] currentResources = _currentResources;
				_listView.CreateViewItem(currentResources.Length);
				_listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			}, 0.01f);
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			ResourceShortageDialogCell resourceShortageDialogCell = ((item is not null) ? (item as ResourceShortageDialogCell) : null);
			if (!(resourceShortageDialogCell == null))
			{
				ResourceShortageDialogCell.CellData[] currentResources = _currentResources;
				int num = currentResources.Length;
				resourceShortageDialogCell.Setup(currentResources[listIndex]);
			}
		}
	}
}
