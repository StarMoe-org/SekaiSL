using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerTouchEffect : ScreenLayer
	{
		private static readonly string DefaultLayerName = "UI";

		private static readonly string EffectOverlayLayerName = "EffectOverlay";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.TouchEffect[] touchEffects;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.UI.TouchEffect> touchEffectMap;

		private int playTapEffectIndex;

		private global::UnityEngine.Camera uiCamera;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			uiCamera = ScreenManager.Instance.GetUICamera();
			touchEffectMap = new global::System.Collections.Generic.Dictionary<int, global::Sekai.UI.TouchEffect>();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
		}

		protected override void OnExitScene()
		{
		}

		private void Update()
		{
			if (uiCamera == null)
			{
				return;
			}
			global::UnityEngine.Touch[] currentTouches = global::Sekai.NativeInput.Touches;
			int touchCount = currentTouches.Length;
			int num = touchEffects.Length;
			if (((touchCount <= num) ? touchCount : num) < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Touch touch = currentTouches[num2];
				switch (touch.phase)
				{
				case global::UnityEngine.TouchPhase.Began:
				{
					int fingerId2 = touch.fingerId;
					global::UnityEngine.Vector2 position2 = touch.position;
					PlayTapEffect(fingerId2, new global::UnityEngine.Vector3
					{
						x = position2.x,
						y = position2.y
					});
					break;
				}
				default:
					EndFollowEffect(touch.fingerId);
					break;
				case global::UnityEngine.TouchPhase.Moved:
				{
					int fingerId = touch.fingerId;
					global::UnityEngine.Vector2 position = touch.position;
					StartFollowEffect(fingerId, new global::UnityEngine.Vector3
					{
						x = position.x,
						y = position.y
					});
					break;
				}
				}
				global::UnityEngine.TouchPhase phase = touch.phase;
				int fingerId3 = touch.fingerId;
				if (phase == global::UnityEngine.TouchPhase.Stationary)
				{
					bool flag = CountLongTap(fingerId3);
					fingerId3 = touch.fingerId;
					if (flag)
					{
						global::UnityEngine.Vector2 position3 = touch.position;
						StartLongTapEffect(fingerId3, new global::UnityEngine.Vector3
						{
							x = position3.x,
							y = position3.y
						});
						goto IL_0286;
					}
				}
				EndLongTapEffect(fingerId3);
				IL_0286:
				if (((touchCount <= num) ? touchCount : num) == num2 + 1)
				{
					break;
				}
				num2++;
			}
		}

		public void EndAllEffect()
		{
			EndAllTapEffect();
			EndAllFlollowEffect();
			EndAllLongTapEffect();
		}

		public void SetEffectLayer()
		{
			gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(EffectOverlayLayerName));
		}

		public void SetDefaultLayer()
		{
			gameObject.SetLayer(global::UnityEngine.LayerMask.NameToLayer(DefaultLayerName));
		}

		private void PlayTapEffect(int fingerId, global::UnityEngine.Vector3 screenPos)
		{
			global::Sekai.UI.TouchEffect[] array = touchEffects;
			int num = playTapEffectIndex;
			int num2 = array.Length;
			global::UnityEngine.Camera camera = uiCamera;
			global::Sekai.UI.TouchEffect touchEffect = array[num];
			touchEffect.PlayTapEffect(camera.ScreenToWorldPoint(screenPos));
			bool flag = touchEffectMap.ContainsKey(fingerId);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.UI.TouchEffect> dictionary = touchEffectMap;
			if (flag)
			{
				dictionary[fingerId] = touchEffect;
			}
			else
			{
				dictionary.Add(fingerId, touchEffect);
			}
			playTapEffectIndex = global::CP.MathUtility.Wrap(playTapEffectIndex + 1, 0, touchEffects.Length);
		}

		private void EndTapEffect(int fingerId)
		{
			if (touchEffectMap.Count > fingerId)
			{
				touchEffectMap[fingerId].StopTapEffect();
			}
		}

		private void EndAllTapEffect()
		{
			if (touchEffects.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UI.TouchEffect[] array = touchEffects;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].StopTapEffect();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void StartFollowEffect(int fingerId, global::UnityEngine.Vector3 screenPos)
		{
			if (touchEffectMap.ContainsKey(fingerId))
			{
				touchEffectMap[fingerId].StartFollowEffect(uiCamera.ScreenToWorldPoint(screenPos));
			}
		}

		private void EndFollowEffect(int fingerId)
		{
			if (touchEffectMap.ContainsKey(fingerId))
			{
				touchEffectMap[fingerId].EndFollowEffect();
			}
		}

		private void EndAllFlollowEffect()
		{
			if (touchEffects.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UI.TouchEffect[] array = touchEffects;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].EndFollowEffect();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private bool CountLongTap(int fingerId)
		{
			if (touchEffectMap.ContainsKey(fingerId))
			{
				return touchEffectMap[fingerId].CountLongTap();
			}
			return false;
		}

		private void StartLongTapEffect(int fingerId, global::UnityEngine.Vector3 screenPos)
		{
			if (touchEffectMap.ContainsKey(fingerId))
			{
				touchEffectMap[fingerId].StartLongTapEffect(uiCamera.ScreenToWorldPoint(screenPos));
			}
		}

		private void EndLongTapEffect(int fingerId)
		{
			if (touchEffectMap.ContainsKey(fingerId))
			{
				touchEffectMap[fingerId].EndLongTapEffect();
			}
		}

		private void EndAllLongTapEffect()
		{
			if (touchEffects.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.UI.TouchEffect[] array = touchEffects;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].EndLongTapEffect();
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			EndAllEffect();
		}
	}
}
