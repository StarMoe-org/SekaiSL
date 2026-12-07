using System;
using CP;
using DG.Tweening;
using Sekai.Live;
using Sekai.Scripts.Live.CutIn;
using Sekai.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai.Core.Live
{
	public class FrontMusicVideoView : LiveViewBase
	{
		private enum State
		{
			Wait,
			Pause,
			Dialog
		}

		private const int UI_DESTROY_DIALOG_COUNT = 1;

		private const float FADE_DURATION = 0.1f;

		private const float SCREEN_SHOT_ICON_VISIBLE_TIME = 3f;

		private static readonly global::UnityEngine.Color WHITE_ALPHA = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f
		};

		private State state;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Live.MusicInfoView musicInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Renderer backgroundRenderer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.EventSystems.EventTrigger eventTrigger;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.CameraSizeUpdater cameraSizeUpdater;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Camera frontViewCamera;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _screenShotImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _screenShotDisableImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScreenShotUxGenerator _screenShotUx;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScreenShotCameraController _screenShotCameraController;

		private global::UnityEngine.Material backgroundMaterial;

		private BaseLiveController baseController;

		private global::DG.Tweening.Sequence screenShotImageDisableTween;

		public override void Setup(BaseLiveController baseController)
		{
			this.baseController = baseController;
			global::Sekai.LiveBootDataBase bootData = baseController.BootData;
			if (bootData != null)
			{
				if (!(bootData is global::Sekai.MusicVideoLiveBootData))
				{
					musicInfo.Setup(bootData);
				}
				else if ((bootData as global::Sekai.MusicVideoLiveBootData).FromEnter != global::Sekai.MusicVideoFromEnter.Scenario)
				{
					musicInfo.Setup(bootData);
				}
				else
				{
					musicInfo.gameObject.SetActive(value: false);
				}
			}
			else
			{
				musicInfo.Setup(bootData);
			}
			float orthographicSize = cameraSizeUpdater.OrthographicSize;
			global::UnityEngine.Transform transform = backgroundRenderer.transform;
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = (orthographicSize + orthographicSize) * ((float)width / (float)height),
				y = orthographicSize + orthographicSize,
				z = 1f
			};
			backgroundMaterial = new global::UnityEngine.Material(backgroundRenderer.material);
			backgroundRenderer.material = backgroundMaterial;
			backgroundMaterial.mainTexture = baseController.BackgroundTexture;
			backgroundMaterial.color = new global::UnityEngine.Color
			{
				a = 1f
			};
			baseController.BaseCamera = frontViewCamera;
			BindClickCallback(OnClick);
			global::UnityEngine.Camera baseCamera = baseController.BaseCamera;
			global::Sekai.ScreenShotUxGenerator screenShotUx = _screenShotUx;
			_screenShotCameraController.SetupForMusicVideo(baseCamera, screenShotUx, OnAskPermission, OnDeniedPermission, OnCloseDialog);
			SetEnableScreenShot(isEnable: false);
			SetVisibleScreenShotButton(isVisible: false);
		}

		private void OnAskPermission()
		{
			baseController.Pause();
			SetEnableScreenShot(isEnable: false);
			baseController.liveOutUIController.InstantiateIfNeeded();
		}

		private void OnDeniedPermission()
		{
			baseController.Pause();
			SetEnableScreenShot(isEnable: false);
			baseController.liveOutUIController.InstantiateIfNeeded();
		}

		public override void MusicStart(float time)
		{
			float duration;
			if (baseController.BootData.canSkipDisplayMusicInfo)
			{
				duration = 0f;
			}
			else
			{
				musicInfo.Play(1f, disableOnlyJacketOnFinish: false, 0f, () =>
				{
					SetEnableScreenShot(isEnable: true);
				});
				duration = time;
			}
			backgroundMaterial.DOColor(new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f,
				a = 1f
			}, duration);
		}

		private void OnClick()
		{
			switch (state)
			{
			case State.Wait:
				baseController.Pause();
				break;
			case State.Pause:
				state = State.Dialog;
				SetEnableScreenShot(isEnable: false);
				baseController.liveOutUIController.ShowMusicVideoPauseDialog(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.FromEnter, baseController.Resume, baseController.Retire, OnCloseDialog);
				break;
			}
		}

		public override void Pause(float time)
		{
			SetVisibleScreenShotButton(isVisible: true);
			switch (state)
			{
			case State.Wait:
				state = State.Pause;
				break;
			case State.Pause:
				state = State.Dialog;
				SetEnableScreenShot(isEnable: false);
				SetVisibleScreenShotButton(isVisible: true);
				baseController.liveOutUIController.ShowMusicVideoPauseDialog(global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MusicVideoLiveBootData.FromEnter, baseController.Resume, baseController.Retire, OnCloseDialog);
				break;
			}
		}

		private void OnCloseDialog()
		{
			state = State.Pause;
			if (global::Sekai.ScreenManager.Instance.GetActiveDialogs().Length <= 1)
			{
				baseController.liveOutUIController.Destroy();
				SetEnableScreenShot(isEnable: true);
				SetVisibleScreenShotButton(isVisible: true);
			}
		}

		public override void Resume(float time)
		{
			SetEnableScreenShot(isEnable: true);
			SetVisibleScreenShotButton(isVisible: false);
			BaseLiveController baseLiveController = baseController;
			state = State.Wait;
			baseLiveController.liveOutUIController.Destroy();
		}

		public override void Finish()
		{
			backgroundMaterial.DOColor(new global::UnityEngine.Color
			{
				a = 1f
			}, 2f);
		}

		public override void Finish(float duration)
		{
			backgroundMaterial.DOColor(new global::UnityEngine.Color
			{
				a = 1f
			}, duration);
		}

		private void BindClickCallback(global::System.Action callback)
		{
			global::UnityEngine.EventSystems.EventTrigger.Entry entry = new global::UnityEngine.EventSystems.EventTrigger.Entry();
			entry.eventID = global::UnityEngine.EventSystems.EventTriggerType.PointerClick;
			entry.callback.AddListener((global::UnityEngine.EventSystems.BaseEventData eventData) =>
			{
				global::CP.SystemUtility.SafeCallback(callback);
			});
			eventTrigger.triggers.Add(entry);
		}

		private void SetEnableScreenShot(bool isEnable)
		{
			_screenShotCameraController.EnableScreenShot = isEnable;
			_screenShotDisableImage.gameObject.SetActive(!isEnable);
		}

		private void ShowScreenShotButton()
		{
			SetVisibleScreenShotButton(isVisible: true);
		}

		private void HideScreenShotButton()
		{
			SetVisibleScreenShotButton(isVisible: false);
		}

		private void SetVisibleScreenShotButton(bool isVisible)
		{
			global::Sekai.UI.CustomImage screenShotImage = _screenShotImage;
			float r;
			float g;
			float b;
			float a;
			if (isVisible)
			{
				r = 1f;
				g = 1f;
				b = 1f;
				a = 1f;
			}
			else
			{
				r = WHITE_ALPHA.r;
				g = WHITE_ALPHA.g;
				b = WHITE_ALPHA.b;
				a = WHITE_ALPHA.a;
			}
			screenShotImage.color = new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			global::UnityEngine.Color disableAlphaZero = global::Sekai.ColorUtility.COLOR_BASE_DBL_ALPHA_30;
			disableAlphaZero.a = 0f;
			global::Sekai.UI.CustomImage screenShotDisableImage = _screenShotDisableImage;
			global::DG.Tweening.Sequence sequence;
			if (isVisible)
			{
				screenShotDisableImage.color = global::Sekai.ColorUtility.COLOR_BASE_DBL_ALPHA_30;
				sequence = screenShotImageDisableTween;
				if (sequence != null)
				{
					sequence.Kill();
				}
			}
			else
			{
				screenShotDisableImage.color = disableAlphaZero;
				sequence = screenShotImageDisableTween;
				if (sequence != null)
				{
					sequence.Kill();
				}
			}
			if (!isVisible)
			{
				return;
			}
			screenShotImageDisableTween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = screenShotImageDisableTween.SetDelay(3f);
			screenShotImageDisableTween.Append(global::DG.Tweening.DOVirtual.Float(1f, 0f, 0.1f, (float alpha) =>
			{
				global::Sekai.UI.CustomImage screenShotImage2 = _screenShotImage;
				global::UnityEngine.Color wHITE_ALPHA = WHITE_ALPHA;
				global::UnityEngine.Color color = default;
				float r2 = wHITE_ALPHA.r;
				float num = 1f - wHITE_ALPHA.r;
				float num5;
				if (!(alpha < 0f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((alpha == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(alpha < num2)) ? num2 : alpha))))));
				}
				else
				{
					num5 = 0f;
				}
				color.r = r2 + num * num5;
				float g2 = wHITE_ALPHA.g;
				float num6 = 1f - wHITE_ALPHA.g;
				float num10;
				if (!(alpha < 0f))
				{
					float num7 = 1f;
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
					num10 = ((alpha == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(alpha < num7)) ? num7 : alpha))))));
				}
				else
				{
					num10 = 0f;
				}
				color.g = g2 + num6 * num10;
				float b2 = wHITE_ALPHA.b;
				float num11 = 1f - wHITE_ALPHA.b;
				float num15;
				if (!(alpha < 0f))
				{
					float num12 = 1f;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					num15 = ((alpha == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(alpha < num12)) ? num12 : alpha))))));
				}
				else
				{
					num15 = 0f;
				}
				color.b = b2 + num11 * num15;
				float a2 = wHITE_ALPHA.a;
				float num16 = 1f - wHITE_ALPHA.a;
				float num20;
				if (!(alpha < 0f))
				{
					float num17 = 1f;
					uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num20 = ((alpha == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(alpha < num17)) ? num17 : alpha))))));
				}
				else
				{
					num20 = 0f;
				}
				color.a = a2 + num16 * num20;
				screenShotImage2.color = color;
				global::Sekai.UI.CustomImage screenShotDisableImage2 = _screenShotDisableImage;
				global::UnityEngine.Color color2 = disableAlphaZero;
				global::UnityEngine.Color cOLOR_BASE_DBL_ALPHA_ = global::Sekai.ColorUtility.COLOR_BASE_DBL_ALPHA_30;
				global::UnityEngine.Color color3 = default;
				float r3 = color2.r;
				float num24;
				if (!(alpha < 0f))
				{
					float num21 = 1f;
					uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num24 = ((alpha == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | num23)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : ((!(alpha < num21)) ? num21 : alpha))))));
				}
				else
				{
					num24 = 0f;
				}
				color3.r = r3 + num24 * (cOLOR_BASE_DBL_ALPHA_.r - color2.r);
				float g3 = color2.g;
				float num28;
				if (!(alpha < 0f))
				{
					float num25 = 1f;
					uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num28 = ((alpha == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(alpha < num25)) ? num25 : alpha))))));
				}
				else
				{
					num28 = 0f;
				}
				color3.g = g3 + num28 * (cOLOR_BASE_DBL_ALPHA_.g - color2.g);
				float b3 = color2.b;
				float num32;
				if (!(alpha < 0f))
				{
					float num29 = 1f;
					uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
					num32 = ((alpha == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(alpha < num29)) ? num29 : alpha))))));
				}
				else
				{
					num32 = 0f;
				}
				color3.b = b3 + num32 * (cOLOR_BASE_DBL_ALPHA_.b - color2.b);
				float a3 = color2.a;
				float num36;
				if (!(alpha < 0f))
				{
					float num33 = 1f;
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(alpha);
					uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
					num36 = ((alpha == num33) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(alpha < num33)) ? num33 : alpha))))));
				}
				else
				{
					num36 = 0f;
				}
				color3.a = a3 + num36 * (cOLOR_BASE_DBL_ALPHA_.a - color2.a);
				screenShotDisableImage2.color = color3;
			}));
		}

		private void LateUpdate()
		{
			global::Sekai.Scripts.Live.CutIn.CutInTransition.Instance.ApplyMaterialProperty(backgroundMaterial);
		}

		private void OnDestroy()
		{
			screenShotImageDisableTween?.Kill();
		}
	}
}
