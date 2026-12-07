using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.ExecuteInEditMode]
	public class UIPartsImageOutline : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _targetImage;

		[global::UnityEngine.SerializeField]
		private float _outline;

		private global::UnityEngine.RectTransform _targetTransform;

		private global::UnityEngine.RectTransform _myTransform;

		private void Awake()
		{
			SetupTransforms();
		}

		private void SetupTransforms()
		{
			global::UnityEngine.Transform transform = _targetImage.transform;
			if (transform is not null)
			{
				_targetTransform = transform as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			}
			else
			{
				_targetTransform = null;
			}
			global::UnityEngine.Transform transform2 = base.transform;
			if (transform2 is not null)
			{
				_myTransform = transform2 as global::UnityEngine.RectTransform;
				global::UnityEngine.RectTransform rectTransform2 = transform2 as global::UnityEngine.RectTransform;
			}
			else
			{
				_myTransform = null;
			}
		}

		private void Update()
		{
			global::UnityEngine.RectTransform targetTransform = _targetTransform;
			_myTransform.anchoredPosition = targetTransform.anchoredPosition;
			global::UnityEngine.RectTransform targetTransform2 = _targetTransform;
			global::UnityEngine.RectTransform myTransform = _myTransform;
			global::UnityEngine.Vector2 sizeDelta = targetTransform2.sizeDelta;
			global::UnityEngine.Vector3 localScale = _targetTransform.localScale;
			global::UnityEngine.RectTransform targetTransform3 = _targetTransform;
			float outline = _outline;
			global::UnityEngine.Vector2 sizeDelta2 = targetTransform3.sizeDelta;
			global::UnityEngine.Vector3 localScale2 = _targetTransform.localScale;
			float outline2 = _outline;
			myTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = outline + sizeDelta.x * localScale.x,
				y = sizeDelta2.y * localScale2.y + outline2
			};
		}
	}
}
