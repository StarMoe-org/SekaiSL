using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class ResourceBoxReceiveCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private CustomText nameText;

		public void Setup(global::Sekai.MasterResourceBox resourceBox)
		{
			switch (resourceBox.resourceBoxType)
			{
			case "expand":
			{
				global::Sekai.ResourceBoxDetail[] details = resourceBox.details;
				if (details.Length < 1)
				{
					break;
				}
				long num = 0L;
				while (true)
				{
					global::Sekai.UserResource resource = new global::Sekai.UserResource(details[(nint)num]);
					global::Sekai.UIPartsThumbnail uIPartsThumbnail2 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot.transform);
					nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
					if (num + 1L >= details.Length)
					{
						break;
					}
					num++;
				}
				break;
			}
			case "costume_3d":
			case "list":
			{
				global::Sekai.UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resourceBox, thumbnailRoot.transform, global::Sekai.UIPartsThumbnail.Size.S);
				nameText.text = resourceBox.name;
				break;
			}
			}
		}
	}
}
