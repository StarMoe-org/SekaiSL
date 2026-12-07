using CP;
using Cysharp.Threading.Tasks;
using Sekai.MusicScoreMaker.Ingame.Events;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class SubWindowSlideAnimationController : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_eventClassName")]
		private string _openEventClassName;

		[global::UnityEngine.SerializeField]
		private string _closeEventClassName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.SubWindowSlideAnimation _subWindowSlideAnimation;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.SubWindowComponent _subWindowComponent;

		[global::UnityEngine.SerializeField]
		private bool _muteSeOnEventOpen;

		[global::UnityEngine.SerializeField]
		private bool _muteSeOnEventClose;

		private bool _isPlaying;

		private void Awake()
		{
			Setup();
		}

		private void OnDestroy()
		{
			Dispose();
		}

		private void Setup()
		{
			_subWindowSlideAnimation.InitializeAnimation();
			_subWindowSlideAnimation.CloseImmediately();
			_subWindowComponent.Setup(CloseProcess);
			if (!string.IsNullOrEmpty(_openEventClassName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.RegisterWithEventData(_openEventClassName, OpenAnimation);
			}
			if (!string.IsNullOrEmpty(_closeEventClassName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.RegisterWithEventData(_closeEventClassName, CloseAnimation);
			}
			gameObject.SetActive(value: false);
		}

		private void CloseProcess()
		{
			if (!_isPlaying)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
				global::Sekai.SubWindowSlideAnimation subWindowSlideAnimation = _subWindowSlideAnimation;
				_isPlaying = true;
				subWindowSlideAnimation.CloseAnimation().ContinueWith(() =>
				{
					_isPlaying = false;
					gameObject.SetActive(value: false);
				}).Forget();
			}
		}

		private void Dispose()
		{
			if (!string.IsNullOrEmpty(_openEventClassName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.RemoveWithEventData(_openEventClassName, OpenAnimation);
			}
			if (!string.IsNullOrEmpty(_closeEventClassName))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.RemoveWithEventData(_closeEventClassName, CloseAnimation);
			}
		}

		private void OpenAnimation()
		{
			if (!_isPlaying)
			{
				_isPlaying = true;
				gameObject.SetActive(value: true);
				if (!_muteSeOnEventOpen)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_DIALOG_OPEN");
				}
				_subWindowSlideAnimation.OpenAnimation().ContinueWith(() =>
				{
					_isPlaying = false;
				}).Forget();
			}
		}

		private void CloseAnimation()
		{
			if (gameObject.activeSelf && !_isPlaying)
			{
				if (!_muteSeOnEventClose)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_CANCEL");
				}
				global::Sekai.SubWindowSlideAnimation subWindowSlideAnimation = _subWindowSlideAnimation;
				_isPlaying = true;
				subWindowSlideAnimation.CloseAnimation().ContinueWith(() =>
				{
					_isPlaying = false;
					gameObject.SetActive(value: false);
				}).Forget();
			}
		}

		public void CloseAnimationSilently()
		{
			if (gameObject.activeSelf && !_isPlaying)
			{
				global::Sekai.SubWindowSlideAnimation subWindowSlideAnimation = _subWindowSlideAnimation;
				_isPlaying = true;
				subWindowSlideAnimation.CloseAnimation().ContinueWith(() =>
				{
					_isPlaying = false;
					gameObject.SetActive(value: false);
				}).Forget();
			}
		}

		protected virtual void OnHardwareBackKeyProcess()
		{
			if (gameObject.activeSelf)
			{
				CloseAnimation();
			}
		}

		public void ExecuteBackKeyProcess()
		{
			OnHardwareBackKeyProcess();
		}
	}
}
