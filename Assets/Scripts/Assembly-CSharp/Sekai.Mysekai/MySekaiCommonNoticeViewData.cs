using UnityEngine;
using uPalette.Generated;

namespace Sekai.Mysekai
{
	public class MySekaiCommonNoticeViewData : NoticeViewDataBase
	{
		

		public string ImageAssetBundleName { get; set; }

		public string ImageResourceName { get; set; }

		public global::uPalette.Generated.ColorEntry ImageColor { get; set; }

		public global::UnityEngine.Vector2 ImageSize { get; set; }

		public global::uPalette.Generated.ColorEntry TextColor { get; set; }

		public string SeName { get; set; }

		public string AtlasName { get; set; }
	}
}
