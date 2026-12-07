using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class CostumeSelectCellIcon : global::UnityEngine.MonoBehaviour
	{
		public enum IconType
		{
			Clothes,
			Accessory,
			Hair,
			Max
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage[] _image;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup _horizontalLayoutGroup;

		[global::UnityEngine.SerializeField]
		private float _oneIconSpacing = 4f;

		[global::UnityEngine.SerializeField]
		private float _twoIconSpacing = 2f;

		public bool IsVisible => gameObject.activeSelf;

		public void SetUp(IconType[] iconType)
		{
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (iconType != null)
			{
				if (iconType.Length == 0)
				{
					gameObject = base.gameObject;
					active = false;
				}
				else
				{
					SetIconActive(iconType);
					global::UnityEngine.UI.HorizontalLayoutGroup horizontalLayoutGroup = _horizontalLayoutGroup;
					int num = iconType.Length;
					float oneIconSpacing = _oneIconSpacing;
					float twoIconSpacing = _twoIconSpacing;
					horizontalLayoutGroup.spacing = ((num != 1) ? twoIconSpacing : oneIconSpacing);
					gameObject = base.gameObject;
					active = true;
				}
			}
			else
			{
				gameObject = base.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		private void SetIconActive(IconType[] iconType)
		{
			int i = 0;
			int num;
			do
			{
				bool active = iconType.Any((IconType x) => i == (int)x);
				_image[i].gameObject.SetActive(active);
				num = i;
				i = num + 1;
			}
			while (num + 1 < 3);
		}
	}
}
