using UnityEngine;

namespace Sekai
{
	public sealed class CommonVerticalTextListDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _listRoot;

		[global::UnityEngine.SerializeField]
		private CommonVerticalTextListCell _cellPrefab;

		public void Setup(CommonTextListCellViewData[] viewDataList)
		{
			if (viewDataList.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				CommonTextListCellViewData viewData = viewDataList[(nint)num];
				global::UnityEngine.Object.Instantiate(_cellPrefab, _listRoot).Initialize(viewData);
				if (num + 1L >= viewDataList.Length)
				{
					break;
				}
				num++;
			}
		}
	}
}
