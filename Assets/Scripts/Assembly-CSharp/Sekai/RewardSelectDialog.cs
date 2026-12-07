using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class RewardSelectDialog : Common1ButtonDialog
	{
		private const int LARGE_SIZE_THRESHOLD = 8;

		private const float SELECT_MODE_CELL_SIZE = 198f;

		private const float NORMAL_MODE_CELL_SIZE = 152f;

		private const float SELECT_MODE_SPACING = 15f;

		private const float NORMAL_MODE_SPACING = 32f;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject _rewardCellPrefab;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform _contentRoot;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.ScrollRect _scrollRect;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomScrollbar _scrollBar;

		[global::UnityEngine.SerializeField]
		protected DialogSetting _dialogSetting;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.UI.GridLayoutGroup _gridLayoutGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemSelectTitle;

		protected bool _isItemSelectMode;

		protected internal void SetupSetting(bool isItemSelectMode, int cellCount, DialogSize dialogSize = DialogSize.Medium)
		{
			DialogSetting dialogSetting = _dialogSetting;
			_isItemSelectMode = isItemSelectMode;
			dialogSetting.SetSize(dialogSize);
			_gridLayoutGroup.cellSize = new global::UnityEngine.Vector2
			{
				x = ((!isItemSelectMode) ? 152f : 198f),
				y = ((!isItemSelectMode) ? 152f : 198f)
			};
			_gridLayoutGroup.spacing = new global::UnityEngine.Vector2
			{
				x = ((!isItemSelectMode) ? 32f : 15f),
				y = ((!isItemSelectMode) ? 32f : 15f)
			};
			_itemSelectTitle.SetActive(isItemSelectMode);
			positiveButton.SetActive(!isItemSelectMode);
			_scrollRect.enabled = cellCount > 8;
			_scrollBar.gameObject.SetActive(cellCount > 8);
		}

		protected override void OnHardwareBackKeyProcess()
		{
			if (!_isItemSelectMode)
			{
				base.OnHardwareBackKeyProcess();
			}
		}
	}
}
