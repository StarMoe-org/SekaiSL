using CP.Extensions;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class DeleteBookMarkDialog : Common2ButtonDialog
	{
		private const int BOOK_MARK_LIMIT_COUNT = 20;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh bookMarkName;

		public override bool EnableBlur => false;

		public void Setup(UserStoryEpisodeBookmark userStoryEpisodeBookmark)
		{
			string text = ((!userStoryEpisodeBookmark.name.IsNullOrEmpty()) ? userStoryEpisodeBookmark.name : "");
			if (text.Length >= 21)
			{
				string text2 = text.EllipsisUnder(20);
			}
			bookMarkName.SetWordingText("WORD_BRACKETS", text);
			StartCoroutine(BookMarkUtility.GetCacheOrDownloadThumbnailTexture(userStoryEpisodeBookmark.thumbnailPath, (global::UnityEngine.Texture2D tex) =>
			{
				int width = tex.width;
				int height = tex.height;
				thumbnail.rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = width,
					y = height
				};
				thumbnail.texture = tex;
			}));
		}
	}
}
