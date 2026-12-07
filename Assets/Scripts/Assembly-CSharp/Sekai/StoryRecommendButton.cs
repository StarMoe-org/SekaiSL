using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class StoryRecommendButton : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartStoryBanner storyBanner;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh recommendText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] bgParts;

		public void Setup(StoryType storyType, int storyId, UserStoryRecommendResponse.ReasonType reason, UserStoryRecommendResponse.CategoryType category, global::System.Action<global::Sekai.UIPartStoryBanner> onClick)
		{
			SetRecommendText(reason);
			storyBanner.Setup(storyType, storyId);
			switch (category)
			{
			case UserStoryRecommendResponse.CategoryType.continuously:
			{
				float r = ColorUtility.COLOR_BASE_GN.r;
				float g = ColorUtility.COLOR_BASE_GN.g;
				float b = ColorUtility.COLOR_BASE_GN.b;
				float a = ColorUtility.COLOR_BASE_GN.a;
				SetBgPartsColor(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
				break;
			}
			case UserStoryRecommendResponse.CategoryType.random:
			{
				float r = ColorUtility.COLOR_BASE_LGR.r;
				float g = ColorUtility.COLOR_BASE_LGR.g;
				float b = ColorUtility.COLOR_BASE_LGR.b;
				float a = ColorUtility.COLOR_BASE_LGR.a;
				SetBgPartsColor(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				});
				break;
			}
			}
			storyBanner.SetOnClickAction(onClick);
		}

		private void SetRecommendText(UserStoryRecommendResponse.ReasonType reason)
		{
			if ((uint)reason <= 7u)
			{
				switch (reason)
				{
				case UserStoryRecommendResponse.ReasonType.next_story:
					recommendText.text = WordingManager.Get("WORD_NEXT_STORY");
					break;
				case UserStoryRecommendResponse.ReasonType.once_again:
					recommendText.text = WordingManager.Get("WORD_ONCE_AGAIN");
					break;
				case UserStoryRecommendResponse.ReasonType.bookmark:
					recommendText.text = WordingManager.Get("WORD_BOOKMARK");
					break;
				case UserStoryRecommendResponse.ReasonType.latest_story:
					recommendText.text = WordingManager.Get("WORD_LATEST_STORY");
					break;
				case UserStoryRecommendResponse.ReasonType.main_story:
					recommendText.text = WordingManager.Get("WORD_MAIN_STORY");
					break;
				case UserStoryRecommendResponse.ReasonType.friend_favorite:
					recommendText.text = WordingManager.Get("WORD_FRIEND_FAVORITE");
					break;
				case UserStoryRecommendResponse.ReasonType.recommend:
					recommendText.text = WordingManager.Get("WORD_RECOMMEND_TO_YOU");
					break;
				default:
					recommendText.text = WordingManager.Get("WORD_CONTINUOUSLY");
					break;
				}
			}
		}

		private void SetBgPartsColor(global::UnityEngine.Color color)
		{
			global::Sekai.UI.CustomImage[] array = bgParts;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].color = color;
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
