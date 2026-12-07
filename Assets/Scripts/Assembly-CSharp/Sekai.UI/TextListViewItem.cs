using UnityEngine;

namespace Sekai.UI
{
	public class TextListViewItem : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private CustomText text;

		public override void SetData(int index)
		{
			CustomText customText = text;
			currentIndex = index;
			customText.text = ((int)index).ToString();
		}
	}
}
