using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsHonorSettingFrame : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage background;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		

		private global::System.Collections.IEnumerator loadHandle;

		public MasterBondsHonor bondsHonor;

		public bool IsLock
		{
			get
			{
				return lockObject.activeSelf;
			}
			private set
			{
				lockObject.SetActive(value);
				global::Sekai.UI.CustomImage customImage = background;
				if (value)
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.disable_a50);
					frameImage.color = ColorUtility.FONT_COLOR_DISABLE;
				}
				else
				{
					customImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_empty1);
					frameImage.color = PaletteUtility.GetColor(global::uPalette.Generated.ColorEntry.base_wh);
				}
			}
		}

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.UIPartsHonorSettingFrame> OnClick { get; set; }

		

		private void OnLongPress()
		{
			bool activeSelf = lockObject.activeSelf;
			
			MasterBondsHonor master;
			int level;
			if (activeSelf)
			{
				master = bondsHonor;
				level = 1;
			}
			else
			{
				UserBondsHonor bondHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetBondHonor(bondsHonor.id);
				master = bondsHonor;
				level = bondHonor.level;
			}
			
		}

		private void OnClickCell()
		{
			if (lockObject.activeSelf)
			{
				
			}
			else
			{
				OnClick?.Invoke(this);
			}
		}

		

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.RectTransform rectTransform = contentRect;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}
	}
}
