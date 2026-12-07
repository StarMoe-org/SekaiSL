using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRewardListInfoCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform[] _thumbnailRoots;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		private UIPartsItemThumbnail _thumbnail;

		public void Setup(UserResource resource, int quantity)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, _thumbnailRoots[0], UIPartsThumbnail.Size.Manual);
			if (uIPartsThumbnail is not null)
			{
				_thumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				if (uIPartsThumbnail is UIPartsItemThumbnail)
				{
					UIPartsItemThumbnail uIPartsItemThumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				}
			}
			else
			{
				_thumbnail = null;
			}
			string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
			object[] array = new object[2] { resourceName, null };
			object obj = quantity;
			if (obj != null)
			{
				array[1] = obj;
				InitializeThumbnail(WordingManager.GetFormat("WORD_MULTIPLE_ITEM_FORMAT", array));
			}
			else
			{
				array[1] = obj;
				InitializeThumbnail(WordingManager.GetFormat("WORD_MULTIPLE_ITEM_FORMAT", array));
			}
		}

		public void Setup(UserResource resource)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, _thumbnailRoots[0], UIPartsThumbnail.Size.Manual);
			if (uIPartsThumbnail is not null)
			{
				_thumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				if (uIPartsThumbnail is UIPartsItemThumbnail)
				{
					UIPartsItemThumbnail uIPartsItemThumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				}
			}
			else
			{
				_thumbnail = null;
			}
			InitializeThumbnail(global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource));
		}

		public virtual void Setup(UserResource resource, string itemName)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, _thumbnailRoots[0], UIPartsThumbnail.Size.Manual);
			if (uIPartsThumbnail is not null)
			{
				_thumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				if (uIPartsThumbnail is UIPartsItemThumbnail)
				{
					UIPartsItemThumbnail uIPartsItemThumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				}
			}
			else
			{
				_thumbnail = null;
			}
			InitializeThumbnail(itemName);
		}

		public void Setup(MasterResourceBox box)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(box, _thumbnailRoots[0], UIPartsThumbnail.Size.S);
			if (uIPartsThumbnail is not null)
			{
				_thumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				if (uIPartsThumbnail is UIPartsItemThumbnail)
				{
					UIPartsItemThumbnail uIPartsItemThumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				}
			}
			else
			{
				_thumbnail = null;
			}
			InitializeThumbnail(box.name);
		}

		public void Setup(string assetBundleName, string fileName, string itemName)
		{
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(assetBundleName, fileName, _thumbnailRoots[0], UIPartsThumbnail.Size.S);
			if (uIPartsThumbnail is not null)
			{
				_thumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				if (uIPartsThumbnail is UIPartsItemThumbnail)
				{
					UIPartsItemThumbnail uIPartsItemThumbnail = uIPartsThumbnail as UIPartsItemThumbnail;
				}
			}
			else
			{
				_thumbnail = null;
			}
			InitializeThumbnail(itemName);
		}

		private void InitializeThumbnail(string itemName)
		{
			if (_thumbnail != null)
			{
				_thumbnail.Stretch();
				_thumbnail.Interactable = false;
			}
			_nameText.SetText(itemName);
		}
	}
}
