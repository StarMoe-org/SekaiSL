namespace Sekai.UI
{
	public class UIPartsLeftTabListTextCell : UIPartsLeftTabListCellBase
	{
		public class TextViewData : ViewData
		{
			public string Text { get; set; }

			public TextViewData(string text, ViewData[] subTabData = null, bool isSub = false)
				: base(subTabData, isSub)
			{
				Text = text;
			}

			public TextViewData(int id, string text, ViewData[] subTabData = null, bool isSub = false)
				: base(id, subTabData, isSub)
			{
				Text = text;
			}
		}

		protected override void SetView()
		{
			ViewData viewData = base.viewData;
			if (viewData != null && viewData is TextViewData)
			{
				cellView.SetText((viewData as TextViewData).Text);
				base.SetView();
			}
		}
	}
}
