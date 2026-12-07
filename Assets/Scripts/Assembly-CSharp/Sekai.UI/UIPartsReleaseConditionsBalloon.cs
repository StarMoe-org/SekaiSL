using System;
using CP;
using Sekai.Extensions;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public sealed class UIPartsReleaseConditionsBalloon : UIPartsCommonBalloon
	{
		public class ViewData
		{
			public string Description { get; }

			public global::Sekai.MasterReleaseCondition MasterReleaseCondition { get; }

			public global::System.Action OnTransition { get; }

			public bool IsTransitionable => OnTransition != null;

			public bool NeedsCanvas { get; } = true;

			public ViewData(int releaseConditionId, bool needsCanvas = true, int extraId = 0)
			{
				MasterReleaseCondition = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterReleaseCondition(releaseConditionId);
				Description = MasterReleaseCondition.sentence;
				global::Sekai.MasterReleaseCondition masterReleaseCondition = MasterReleaseCondition;
				NeedsCanvas = needsCanvas;
				global::System.Action action;
				switch (masterReleaseCondition.ReleaseConditionType)
				{
				default:
					return;
				case global::Sekai.ReleaseConditionType.music_shop:
					action = () =>
					{
						global::Sekai.Utility.ScreenUtility.ToMusicShop(extraId);
					};
					break;
				case global::Sekai.ReleaseConditionType.present_receive:
					action = () =>
					{
						global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.Present);
					};
					break;
				}
				OnTransition = action;
			}

			public ViewData(string description, global::System.Action onTransition = null, bool needsCanvas = true)
			{
				NeedsCanvas = needsCanvas;
				Description = description;
				OnTransition = onTransition;
			}
		}

		[global::UnityEngine.HeaderAttribute("判定用の遷移ボタン")]
		[global::UnityEngine.SerializeField]
		private CustomButton transitionButton;

		[global::UnityEngine.HeaderAttribute("遷移ボタン自体のRectTransform")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _transitionButtonRt;

		[global::UnityEngine.HeaderAttribute("遷移ボタン用Offset")]
		[global::UnityEngine.SerializeField]
		private int _transitionButtonOffset;

		private ViewData _viewData;

		public void Setup(ViewData viewData)
		{
			_viewData = viewData;
			SetupTransitionButton();
			Setup(viewData.Description, _viewData.NeedsCanvas);
		}

		protected override void AdjustSize(global::UnityEngine.RectOffset padding)
		{
			global::UnityEngine.RectOffset rectOffset;
			global::UnityEngine.RectTransform mainTextRt;
			float y;
			float x;
			if (_viewData.OnTransition != null)
			{
				global::UnityEngine.Rect rect = _transitionButtonRt.rect;
				int left = padding.left;
				int right = padding.right;
				int top = padding.top;
				int bottom = padding.bottom;
				int num = right;
				int num2;
				if (rect.width == float.PositiveInfinity)
				{
					num2 = int.MinValue;
				}
				else
				{
					float width = rect.width;
					num2 = ((width == width) ? ((!(width < 2.1474836E+09f)) ? int.MaxValue : ((width > -2.1474836E+09f) ? ((int)width) : int.MinValue)) : 0);
				}
				rectOffset = new global::UnityEngine.RectOffset(left, num + num2, top, bottom);
				MainTextRt.SetAnchor(global::Sekai.Extensions.AnchorPresets.MiddleCenter);
				mainTextRt = MainTextRt;
				int num3 = _transitionButtonOffset;
				int num4;
				if (rect.width == float.PositiveInfinity)
				{
					num4 = int.MinValue;
				}
				else
				{
					float width2 = rect.width;
					num4 = ((width2 == width2) ? ((!(width2 < 2.1474836E+09f)) ? int.MaxValue : ((width2 > -2.1474836E+09f) ? ((int)width2) : int.MinValue)) : 0);
				}
				int num5;
				if (num4 >= 0)
				{
					if (rect.width == float.PositiveInfinity)
					{
						num5 = int.MinValue;
					}
					else
					{
						float width3 = rect.width;
						num5 = ((width3 == width3) ? ((!(width3 < 2.1474836E+09f)) ? int.MaxValue : ((width3 > -2.1474836E+09f) ? ((int)width3) : int.MinValue)) : 0);
					}
				}
				else
				{
					int num6;
					if (rect.width == float.PositiveInfinity)
					{
						num6 = int.MinValue;
					}
					else
					{
						float width4 = rect.width;
						num6 = ((width4 == width4) ? ((!(width4 < 2.1474836E+09f)) ? int.MaxValue : ((width4 > -2.1474836E+09f) ? ((int)width4) : int.MinValue)) : 0);
					}
					num5 = num6 + 1;
				}
				float num7 = num3 - ((int)((uint)num5 >> 1 << 1) >> 1);
				y = 0f;
				x = num7;
			}
			else
			{
				MainTextRt.SetAnchor(global::Sekai.Extensions.AnchorPresets.MiddleCenter);
				mainTextRt = MainTextRt;
				x = global::UnityEngine.Vector2.zero.x;
				y = global::UnityEngine.Vector2.zero.y;
				rectOffset = padding;
			}
			mainTextRt.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			base.AdjustSize(rectOffset);
		}

		private void SetupTransitionButton()
		{
			ViewData viewData = _viewData;
			transitionButton.SetActive(viewData.OnTransition != null);
			if (_viewData.OnTransition != null)
			{
				transitionButton.RemoveAllAndAddListener(OnTransition);
			}
		}

		private void OnTransition()
		{
			_viewData.OnTransition?.Invoke();
		}
	}
}
