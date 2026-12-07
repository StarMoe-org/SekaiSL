using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StorySelectSekaiCell : StorySelectCell
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage contentImage;

		public override void Setup(ViewData viewData, TweenRotation newIconMaster)
		{
			data = viewData;
			ViewData.StoryExtension extension = data.Extension;
			titleText.text = extension.StoryTitle;
			ViewData.StoryExtension extension2 = data.Extension;
			contentImage.SpriteName = extension2.StoryBannerName;
			IsLock = false;
			ViewData.StoryExtension extension3 = data.Extension;
			newObject.SetActive(extension3.ContainsUnreadStory);
		}
	}
}
