using CP;
using DG.Tweening;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSwitchFadeController : global::UnityEngine.MonoBehaviour
	{
		private const int DEFAULT_CURRENT_INDEX = 0;

		private const int DEFAULT_NEXT_INDEX = 1;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup[] _canvasGroups;

		[global::UnityEngine.SerializeField]
		private float _visibleTime = 2f;

		private float _countTime;

		private global::UnityEngine.CanvasGroup _currentCanvasGroup;

		private global::UnityEngine.CanvasGroup _nextCanvasGroup;

		private bool _isActive;

		public void SetupFade(int currentIndex = 0, int nextIndex = 1, bool isCheckActive = false)
		{
			if (isCheckActive && _isActive)
			{
				return;
			}
			global::UnityEngine.CanvasGroup[] canvasGroups = _canvasGroups;
			int? num2;
			if (canvasGroups != null)
			{
				int num = canvasGroups.Length;
				if (num > nextIndex)
				{
					_currentCanvasGroup = canvasGroups[currentIndex];
					_nextCanvasGroup = _canvasGroups[nextIndex];
					_currentCanvasGroup.alpha = 1f;
					_nextCanvasGroup.alpha = 0f;
					_isActive = true;
					return;
				}
				num2 = null;
				num2 = num;
			}
			else
			{
				num2 = null;
			}
			global::CP.LogUtility.LogError($"CanvasGroupを設定してください > {canvasGroups}, Length : {num2}");
		}

		public void Reset()
		{
			global::UnityEngine.CanvasGroup currentCanvasGroup = _currentCanvasGroup;
			_isActive = false;
			if (currentCanvasGroup != null)
			{
				_currentCanvasGroup.alpha = 1f;
				_currentCanvasGroup = null;
			}
			if (_nextCanvasGroup != null)
			{
				_nextCanvasGroup.alpha = 1f;
				_nextCanvasGroup = null;
			}
		}

		public void Update()
		{
			if (!_isActive)
			{
				return;
			}
			float countTime = _countTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float visibleTime = _visibleTime;
			_countTime = countTime + deltaTime;
			if (countTime + deltaTime >= visibleTime)
			{
				global::DG.Tweening.Tweener tweener = ((global::DG.Tweening.Tweener)global::DG.Tweening.DOTween.To(() => _currentCanvasGroup.alpha, (float a) =>
				{
					_currentCanvasGroup.alpha = a;
				}, 0f, 0.2f)).OnComplete((global::DG.Tweening.TweenCallback)OnFinishFadeOut);
				_countTime = 0f;
			}
		}

		private void OnFinishFadeOut()
		{
			global::UnityEngine.CanvasGroup nextCanvasGroup = _nextCanvasGroup;
			global::UnityEngine.CanvasGroup currentCanvasGroup = _currentCanvasGroup;
			_currentCanvasGroup = nextCanvasGroup;
			_nextCanvasGroup = currentCanvasGroup;
			global::DG.Tweening.DOTween.To(() => _currentCanvasGroup.alpha, (float a) =>
			{
				_currentCanvasGroup.alpha = a;
			}, 1f, 0.2f);
		}
	}
}
