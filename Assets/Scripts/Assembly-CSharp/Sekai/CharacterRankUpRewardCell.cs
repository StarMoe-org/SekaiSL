using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class CharacterRankUpRewardCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText nameText;

		public void Setup(CharacterRankAchieveResource[] characterRankAchieveResources)
		{
			if (characterRankAchieveResources.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserResource[] resources = characterRankAchieveResources[(nint)num].resources;
				if (resources.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						UserResource resource = resources[(nint)num3];
						UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot);
						nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
						if (num3 + 1L >= resources.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= characterRankAchieveResources.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(ResourceBoxDetail detail)
		{
			UserResource resource = new UserResource(detail);
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot);
			nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
		}

		public void Setup(MasterResourceBox box)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box, thumbnailRoot, UIPartsThumbnail.Size.S);
			nameText.text = box.name;
		}
	}
}
