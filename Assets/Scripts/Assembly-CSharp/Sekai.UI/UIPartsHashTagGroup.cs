using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	public sealed class UIPartsHashTagGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup _layoutGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsHashTag _hashTagPrefab;

		public void Setup(UIPartsHashTagViewModel[] viewModels)
		{
			transform.DestroyAllChildren();
			if (viewModels.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				UIPartsHashTagViewModel viewModel = viewModels[(nint)num];
				global::UnityEngine.Object.Instantiate(_hashTagPrefab, transform).Setup(viewModel);
				if (num + 1L >= viewModels.Length)
				{
					break;
				}
				num++;
			}
		}

		public float GetLayoutSpacing()
		{
			if (_layoutGroup == null)
			{
				return 0f;
			}
			return _layoutGroup.spacing;
		}

		public float GetWidth()
		{
			global::UnityEngine.Transform transform = base.transform;
			if (transform is null)
			{
				return 0f;
			}
			if (!(transform is global::UnityEngine.RectTransform))
			{
				return 0f;
			}
			return (transform as global::UnityEngine.RectTransform).rect.width;
		}
	}
}
