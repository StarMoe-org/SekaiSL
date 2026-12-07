using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsUniqueHonorLevel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage[] _images;

		public bool Active
		{
			get
			{
				return gameObject.activeSelf;
			}
			set
			{
				gameObject.SetActive(value);
			}
		}

		public void SetTexture(global::UnityEngine.Texture texture)
		{
			global::Sekai.UI.CustomRawImage[] images = _images;
			if (images.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				images[(nint)num].texture = texture;
				if (num2 + 1 >= images.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public void SetValue(int level)
		{
			global::Sekai.UI.CustomRawImage[] images = _images;
			int num = 0;
			long num2 = 0L;
			while (num < images.Length)
			{
				images[(nint)num2].gameObject.SetActive(num < level);
				images = _images;
				num++;
				num2++;
			}
		}

		public void OnDestroy()
		{
			global::Sekai.UI.CustomRawImage[] images = _images;
			if (images.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				images[(nint)num].texture = null;
				if (num2 + 1 >= images.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}
