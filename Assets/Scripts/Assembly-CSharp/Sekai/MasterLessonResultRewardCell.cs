using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class MasterLessonResultRewardCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText nameText;

		private const bool THUMBNAIL_INTERACTABLE = false;

		public void Setup(MasterMasterLessonAchieveResource[] masterLessonAchieveResources)
		{
			if (masterLessonAchieveResources.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				UserResource[] resources = masterLessonAchieveResources[(nint)num].resources;
				if (resources.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						UserResource resource = resources[(nint)num3];
						UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot);
						UIPartsItemThumbnail uIPartsItemThumbnail = ((uIPartsThumbnail is null || !(uIPartsThumbnail is UIPartsItemThumbnail)) ? null : (uIPartsThumbnail as UIPartsItemThumbnail));
						nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
						if (uIPartsItemThumbnail != null)
						{
							uIPartsItemThumbnail.Interactable = false;
						}
						if (num3 + 1L >= resources.Length)
						{
							break;
						}
						num3++;
					}
				}
				if (num2 + 1 >= masterLessonAchieveResources.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void Setup(ResourceBoxDetail detail)
		{
			UserResource resource = new UserResource(type: detail.resourceType, id: detail.resourceId, level: detail.resourceLevel, amount: detail.resourceQuantity);
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot);
			UIPartsItemThumbnail uIPartsItemThumbnail = ((uIPartsThumbnail is null) ? null : (uIPartsThumbnail as UIPartsItemThumbnail));
			nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
			if (uIPartsItemThumbnail != null)
			{
				uIPartsItemThumbnail.Interactable = false;
			}
		}

		public void Setup(MasterResourceBox box)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box, thumbnailRoot, UIPartsThumbnail.Size.S);
			UIPartsItemThumbnail uIPartsItemThumbnail = ((uIPartsThumbnail is null) ? null : (uIPartsThumbnail as UIPartsItemThumbnail));
			nameText.text = box.name;
			if (uIPartsItemThumbnail != null)
			{
				uIPartsItemThumbnail.Interactable = false;
			}
		}
	}
}
