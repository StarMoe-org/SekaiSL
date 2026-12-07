using System;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class AreaTransitioner : global::UnityEngine.MonoBehaviour
	{
		public enum TransitionType
		{
			TextureWipe,
			TextureZoom,
			Sekai,
			NoPlayMarkSekai,
			SekaiSimple,
			Immediately,
			LoadAsset
		}

		public enum Status
		{
			Ready,
			Fading
		}

		[global::UnityEngine.SerializeField]
		private TextureWipeController textureWipeController;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic cover;

		[global::UnityEngine.SerializeField]
		private AreaTransitionTextureZoomFader textureZoomFader;

		[global::UnityEngine.SerializeField]
		private SekaiTransitionController sekaiTransitionController;

		private TransitionType currentTransitionType;

		private global::System.Action onFinished;

		private Status currentStatus;

		public TransitionType CurrentTransitionType => currentTransitionType;

		private void Awake()
		{
			Initialized();
		}

		private void EnableWipe(bool isEnable)
		{
			textureWipeController.gameObject.SetActive(isEnable);
			cover.gameObject.SetActive(isEnable);
		}

		private void EnableZoom(bool isEnable)
		{
			textureZoomFader.gameObject.SetActive(isEnable);
		}

		public void Initialized()
		{
			textureZoomFader.gameObject.SetActive(value: false);
			textureWipeController.gameObject.SetActive(value: false);
			cover.gameObject.SetActive(value: false);
		}

		private void InitComponent()
		{
			TransitionType transitionType = currentTransitionType;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if ((uint)(transitionType + -2) < 3u)
			{
				sekaiTransitionController.gameObject.SetActive(value: true);
				textureWipeController.gameObject.SetActive(value: false);
				textureZoomFader.gameObject.SetActive(value: false);
				gameObject = cover.gameObject;
				active = true;
			}
			else
			{
				global::UnityEngine.GameObject gameObject2;
				bool active2;
				switch (transitionType)
				{
				default:
					return;
				case TransitionType.TextureWipe:
					cover.color = ColorUtility.BLACK_ALPHA_1;
					textureWipeController.gameObject.SetActive(value: true);
					gameObject2 = textureZoomFader.gameObject;
					active2 = false;
					break;
				case TransitionType.TextureZoom:
					textureWipeController.gameObject.SetActive(value: false);
					gameObject2 = textureZoomFader.gameObject;
					active2 = true;
					break;
				}
				gameObject2.SetActive(active2);
				sekaiTransitionController.gameObject.SetActive(value: false);
				gameObject = cover.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		public void FadeIn(TransitionType type, global::UnityEngine.Vector3 position, global::System.Action onFinished)
		{
			transform.SetAsLastSibling();
			currentStatus = Status.Fading;
			this.onFinished = onFinished;
			currentTransitionType = type;
			InitComponent();
			TransitionType transitionType = currentTransitionType;
			if ((uint)transitionType <= 4u)
			{
				switch (transitionType)
				{
				case TransitionType.SekaiSimple:
					sekaiTransitionController.FadeInSimple(1f, onFinished);
					return;
				case TransitionType.Sekai:
				case TransitionType.NoPlayMarkSekai:
					sekaiTransitionController.FadeIn(1f, onFinished);
					return;
				case TransitionType.TextureZoom:
					textureZoomFader.FadeIn(1f, onFinished);
					return;
				}
				textureWipeController.FadeIn(onFinished: OnFinishedFadeIn, duration: 0.5f, position: new global::UnityEngine.Vector2
				{
					x = position.x,
					y = position.y
				});
			}
		}

		public void FadeOut(TransitionType type, global::UnityEngine.Vector3 position, global::System.Action onFinished)
		{
			transform.SetAsLastSibling();
			currentStatus = Status.Fading;
			this.onFinished = onFinished;
			currentTransitionType = type;
			InitComponent();
			TransitionType transitionType = currentTransitionType;
			if ((uint)transitionType <= 5u)
			{
				SekaiTransitionController sekaiTransitionController;
				bool enablePlayMark;
				switch (transitionType)
				{
				case TransitionType.Immediately:
					this.onFinished?.Invoke();
					break;
				case TransitionType.SekaiSimple:
					this.sekaiTransitionController.FadeOutSimple(0.5f, onFinished);
					break;
				case TransitionType.NoPlayMarkSekai:
					sekaiTransitionController = this.sekaiTransitionController;
					enablePlayMark = false;
					goto IL_012a;
				case TransitionType.Sekai:
					sekaiTransitionController = this.sekaiTransitionController;
					enablePlayMark = true;
					goto IL_012a;
				case TransitionType.TextureZoom:
					textureZoomFader.FadeOut(0.5f, new global::UnityEngine.Vector2
					{
						x = position.x,
						y = position.y
					}, onFinished);
					break;
				default:
					{
						textureWipeController.FadeOut(onFinished: OnFinishedFadeOut, duration: 0.5f, position: new global::UnityEngine.Vector2
						{
							x = position.x,
							y = position.y
						});
						break;
					}
					IL_012a:
					sekaiTransitionController.FadeOut(0.3f, enablePlayMark, onFinished);
					break;
				}
			}
		}

		public void SetTexture(global::UnityEngine.Texture texture)
		{
			switch (currentTransitionType)
			{
			case TransitionType.TextureWipe:
				textureWipeController.SetMaskTexture(texture);
				break;
			case TransitionType.TextureZoom:
				textureZoomFader.SetTexture(texture);
				break;
			}
		}

		private void OnFinishedFadeIn()
		{
			cover.gameObject.SetActive(value: false);
			textureWipeController.gameObject.SetActive(value: false);
			global::System.Action action = onFinished;
			currentStatus = Status.Ready;
			global::CP.SystemUtility.SafeCallback(action);
		}

		private void OnFinishedFadeOut()
		{
			cover.gameObject.SetActive(value: true);
			global::System.Action action = onFinished;
			currentStatus = Status.Ready;
			global::CP.SystemUtility.SafeCallback(action);
		}
	}
}
