using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class TutorialSlideCell : global::Sekai.UI.PageChangerCell
	{
		public class SlideData
		{
			public global::UnityEngine.Texture2D Texture { get; set; }

			public SlideData(global::UnityEngine.Texture2D tex)
			{
				Texture = tex;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage slideImage;

		public void Setup(SlideData data)
		{
			slideImage.texture = data.Texture;
			gameObject.SetActive(value: true);
		}
	}
}
