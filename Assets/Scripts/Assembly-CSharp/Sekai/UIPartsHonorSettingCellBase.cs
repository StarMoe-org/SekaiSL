using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public abstract class UIPartsHonorSettingCellBase<T> : global::UnityEngine.MonoBehaviour where T : UIPartsHonorSettingCellBase<T>
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage background;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage frameImage;

		private global::System.Collections.IEnumerator loadHandle;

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
				ApplyLockColorToContent(value);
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

		public global::System.Action<T> OnClick { get; set; }

		

		private void OnClickCell()
		{
			if (lockObject.activeSelf)
			{
				ShowReleaseInfoDialog();
				return;
			}
			global::System.Action<T> action = OnClick;
			if (action != null)
			{
				if (!(this is T obj))
				{
					throw new global::System.InvalidCastException();
				}
				action(obj);
			}
		}

		protected virtual void ApplyLockColorToContent(bool isLock)
		{
		}

		protected abstract void ShowReleaseInfoDialog();

		protected void StartLoad(global::System.Collections.IEnumerator load)
		{
			KillIfLoading();
			loadHandle = load;
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StartCoroutine(loadHandle);
		}

		protected void FinishLoad()
		{
			loadHandle = null;
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		

		public virtual void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.Transform transform = this.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
