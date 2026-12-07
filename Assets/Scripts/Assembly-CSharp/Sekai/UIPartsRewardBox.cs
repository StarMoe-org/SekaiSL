using CP;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsRewardBox : global::UnityEngine.MonoBehaviour
	{
		private const string ANIMATION_NAME = "clip_present_01";

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _rectTransform;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform _rewardRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image _openBoxImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image _closeBoxImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator _animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.U2D.SpriteAtlas _atlas;

		public global::UnityEngine.Transform RewardRoot => _rewardRoot;

		public global::UnityEngine.RectTransform RectTransform => _rectTransform;

		public global::UnityEngine.Animator Animator => _animator;

		private void OnEnable()
		{
			_animator.enabled = true;
			_animator.speed = 0f;
		}

		public void SetupSprite(string spriteName)
		{
			if (_atlas == null)
			{
				global::CP.LogUtility.LogError("SpriteAtlasが設定されていません");
				return;
			}
			_openBoxImage.sprite = UIUtility.GetSharedSprite(_atlas, spriteName + "_open");
			_closeBoxImage.sprite = UIUtility.GetSharedSprite(_atlas, (spriteName != null) ? spriteName : "");
		}

		public void Play(bool skip)
		{
			global::UnityEngine.Animator animator = _animator;
			if (skip)
			{
				animator.Skip("clip_present_01");
				return;
			}
			animator.speed = 1f;
			_animator.Play(0);
		}
	}
}
