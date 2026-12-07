using System;
using UnityEngine;

namespace Sekai
{
	public class ConsecutiveAutoLiveView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer pauseButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer pauseButtonDisable;

		[global::UnityEngine.SerializeField]
		private LiveSpriteButton pauseButtonController;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer autoLivePauseButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer autoLivePauseButtonDisable;

		[global::UnityEngine.SerializeField]
		private LiveSpriteButton autoLivePauseButtonController;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer autoLabel;

		private LiveOutUIController liveOutUIController = new LiveOutUIController();

		public void Setup(global::System.Action onClickButton, global::System.Action onClickDialogResume, global::System.Action onClickDialogCancel, global::UnityEngine.Camera baseCamera)
		{
			{
				Hide();
			}
		}

		private void SetupButton(global::System.Action callback)
		{
			autoLivePauseButton.gameObject.SetActive(value: true);
			autoLivePauseButtonDisable.gameObject.SetActive(value: false);
			autoLivePauseButtonController.Setup(() =>
			{
				callback?.Invoke();
			});
		}

		public void Pause()
		{
			autoLivePauseButtonController.OnClick();
		}

		public void CalculateButtonBounds(global::UnityEngine.Camera camera)
		{
			autoLivePauseButtonController?.CalculateBounds(camera);
		}

		public void Show()
		{
			pauseButton.gameObject.SetActive(value: false);
			pauseButtonDisable.gameObject.SetActive(value: false);
			autoLivePauseButton.gameObject.SetActive(value: true);
			autoLivePauseButtonDisable.gameObject.SetActive(value: false);
			autoLabel.gameObject.SetActive(value: false);
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			pauseButton.gameObject.SetActive(value: true);
			pauseButtonDisable.gameObject.SetActive(value: false);
			autoLivePauseButton.gameObject.SetActive(value: true);
			autoLivePauseButtonDisable.gameObject.SetActive(value: true);
			autoLabel.gameObject.SetActive(value: true);
			gameObject.SetActive(value: false);
		}
	}
}
