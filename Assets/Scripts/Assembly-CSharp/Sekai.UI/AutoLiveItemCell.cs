using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class AutoLiveItemCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform iconThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh itemText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCheckBox checkBox;

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		private global::Sekai.UIPartsThumbnail cachedThumbnail;

		public global::System.Action<global::Sekai.UI.AutoLiveItemCell> OnSelected;

		private bool isCrystal;

		private readonly global::UnityEngine.Vector2 THUMBNAIL_SIZE = new global::UnityEngine.Vector2
		{
			x = 112f,
			y = 112f
		};

		private global::Sekai.MasterBoostItem master;

		public global::Sekai.MasterBoostItem Master => master;

		public bool IsCheck
		{
			get
			{
				return checkBox.Check;
			}
			set
			{
				checkBox.Check = value;
			}
		}

		public bool IsCrystal => isCrystal;

		public void SetupCrystal()
		{
			master = null;
			CleanUpThumbnailCache();
			cachedThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new global::Sekai.UserResource(1, "jewel", 0, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel), iconThumbnailRoot);
			itemText.text = global::Sekai.WordingManager.Get("WORD_RECOVER_BY_CRYSTAL");
			global::Sekai.MasterJewelBehavior masterJewelBehavior = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterJewelBehavior("boost_recovery");
			int currentTotalJewel = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.CurrentTotalJewel;
			CustomToggle toggle = checkBox.Toggle;
			int amount = masterJewelBehavior.amount;
			toggle.enabled = currentTotalJewel >= amount;
			button.enabled = currentTotalJewel >= amount;
			if (currentTotalJewel < amount)
			{
				checkBox.Check = false;
			}
			isCrystal = true;
		}

		

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			OnSelected(this);
		}

		private void CleanUpThumbnailCache()
		{
			if (cachedThumbnail != null)
			{
				UnityEngine.Object.Destroy(cachedThumbnail.gameObject);
				cachedThumbnail = null;
			}
		}
	}
}
