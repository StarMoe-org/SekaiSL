using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class PresentCellView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject icon;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh explanationText;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh receiveDateText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject adIcon;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.GameObject countRoot;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh countText;

		private global::Sekai.UIPartsThumbnail chachedThumbnail;

		public void SetThumbnail(global::Sekai.UserResource userResource)
		{
			if (chachedThumbnail != null)
			{
				global::UnityEngine.Object.Destroy(chachedThumbnail.gameObject);
				chachedThumbnail = null;
			}
			chachedThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, icon.transform);
			chachedThumbnail.Stretch();
		}

		public void SetThumbnail(string assetBundleName, string fileName)
		{
			if (chachedThumbnail != null)
			{
				global::UnityEngine.Object.Destroy(chachedThumbnail.gameObject);
				chachedThumbnail = null;
			}
			chachedThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail("thumbnail/ad_reward_present", fileName, icon.transform, global::Sekai.UIPartsThumbnail.Size.S);
			chachedThumbnail.Stretch();
		}

		public void SetName(global::Sekai.UserResource userResource, string number)
		{
			nameText.SetText(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource) + " " + number);
		}

		public void SetName(string name)
		{
			nameText.SetText(name);
		}

		public void SetExplanation(string explanation)
		{
			explanationText.SetText(explanation);
		}

		public void SetReceiveDate(string receiveDate)
		{
			receiveDateText.SetText(receiveDate);
		}

		public void SetEnableAdIcon(bool enabled)
		{
			adIcon.SetActive(enabled);
		}

		public void SetEnableCount(bool enabled)
		{
			countRoot.SetActive(enabled);
		}

		public void SetCountText(string count)
		{
			countText.SetText(count);
		}
	}
}
