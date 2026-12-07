using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class TicketItemCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform iconThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh itemNameText;

		private global::Sekai.UIPartsThumbnail cachedThumbnail;

		

		private void CleanUpThumbnailCache()
		{
			if (cachedThumbnail != null)
			{
				global::UnityEngine.Object.Destroy(cachedThumbnail.gameObject);
				cachedThumbnail = null;
			}
		}
	}
}
