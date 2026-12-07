using System;
using System.Collections;
using CP;
using ReSekai.Decompiler;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class InvalidPlacementMessageView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _messageText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _messageContainer;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		private const float SLIDE_IN_DURATION = 0.3f;

		private const float SLIDE_OUT_DURATION = 0.25f;

		private const float DISPLAY_DURATION = 2.5f;

		private const float OFF_SCREEN_OFFSET = 500f;

		private global::UnityEngine.Coroutine _animationCoroutine;

		private global::UnityEngine.Vector2 _originalAnchoredPosition;

		private bool _isInitialized;

		public void Setup()
		{
			if (_messageContainer != null)
			{
				if (_isInitialized)
				{
					HideMessageImmediate();
					return;
				}
				_originalAnchoredPosition = _messageContainer.anchoredPosition;
				_isInitialized = true;
			}
			HideMessageImmediate();
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent>(OnShowMessage);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent>(OnShowMessage);
			global::UnityEngine.Coroutine animationCoroutine = _animationCoroutine;
			if (animationCoroutine != null)
			{
				StopCoroutine(animationCoroutine);
				_animationCoroutine = null;
			}
		}

		private void OnShowMessage(global::Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent evt)
		{
			if (evt.Info != null)
			{
				bool flag = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.TryShowTutorialSlideIfFirstTime("error");
				ShowMessage(evt.Info);
			}
		}

		public void ShowMessage(global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo info)
		{
			if (!(_messageContainer == null) && !(_messageText == null))
			{
				global::UnityEngine.Coroutine animationCoroutine = _animationCoroutine;
				if (animationCoroutine != null)
				{
					StopCoroutine(animationCoroutine);
				}
				string text = GenerateMessage(info);
				_messageText.text = text;
				_animationCoroutine = StartCoroutine(ShowMessageCoroutine());
			}
		}

		private global::System.Collections.IEnumerator ShowMessageCoroutine()
		{
			_messageContainer.gameObject.SetActive(value: true);
			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 1f;
			}
			global::UnityEngine.Vector2 originalAnchoredPosition = _originalAnchoredPosition;
			global::UnityEngine.Vector2 startPos = new global::UnityEngine.Vector2
			{
				x = originalAnchoredPosition.x + 500f,
				y = originalAnchoredPosition.y + 0f
			};
			_messageContainer.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = originalAnchoredPosition.x + 500f,
				y = originalAnchoredPosition.y + 0f
			};
			float num = 0f;
			do
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float elapsedTime = num + deltaTime;
				float value;
				if (!((num + deltaTime) / 0.3f < 0f))
				{
					float num2 = (num + deltaTime) / 0.3f;
					float num3 = 1f;
					float num4 = num2;
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					value = 1f - ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
				}
				else
				{
					value = 1f;
				}
				float num7 = global::ReSekai.Decompiler.NativeImports.powf(value, 3f);
				global::UnityEngine.RectTransform messageContainer = _messageContainer;
				global::UnityEngine.Vector2 vector = startPos;
				global::UnityEngine.Vector2 originalAnchoredPosition2 = _originalAnchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition = default;
				float x = vector.x;
				float num8 = originalAnchoredPosition2.x - vector.x;
				float num14;
				if (!(1f - num7 < 0f))
				{
					float num9 = 1f - num7;
					float num10 = 1f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num14 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
				else
				{
					num14 = 0f;
				}
				anchoredPosition.x = x + num8 * num14;
				float y = vector.y;
				float num15 = originalAnchoredPosition2.y - vector.y;
				float num21;
				if (!(1f - num7 < 0f))
				{
					float num16 = 1f - num7;
					float num17 = 1f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num21 = ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
				}
				else
				{
					num21 = 0f;
				}
				anchoredPosition.y = y + num15 * num21;
				messageContainer.anchoredPosition = anchoredPosition;
				yield return null;
				num = elapsedTime;
			}
			while (num < 0.3f);
			_messageContainer.anchoredPosition = _originalAnchoredPosition;
			yield return new global::UnityEngine.WaitForSeconds(2.5f);
			global::UnityEngine.Vector2 originalAnchoredPosition3 = _originalAnchoredPosition;
			global::UnityEngine.Vector2 endPos = new global::UnityEngine.Vector2
			{
				x = originalAnchoredPosition3.x + 500f,
				y = originalAnchoredPosition3.y + 0f
			};
			float num22 = 0f;
			do
			{
				float deltaTime2 = global::UnityEngine.Time.deltaTime;
				float elapsedTime = num22 + deltaTime2;
				global::UnityEngine.RectTransform messageContainer2 = _messageContainer;
				global::UnityEngine.Vector2 originalAnchoredPosition4 = _originalAnchoredPosition;
				global::UnityEngine.Vector2 vector2 = endPos;
				global::UnityEngine.Vector2 anchoredPosition2 = default;
				float x2 = originalAnchoredPosition4.x;
				float num23 = vector2.x - originalAnchoredPosition4.x;
				float num29;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num24 = (num22 + deltaTime2) * 4f;
					float num25 = 1f;
					float num26 = num24;
					uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
					uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
					num29 = ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 < num25)) ? num25 : num26))))));
				}
				else
				{
					num29 = 0f;
				}
				float num35;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num30 = (num22 + deltaTime2) * 4f;
					float num31 = 1f;
					float num32 = num30;
					uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
					uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
					num35 = ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 < num31)) ? num31 : num32))))));
				}
				else
				{
					num35 = 0f;
				}
				float num41;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num36 = (num22 + deltaTime2) * 4f;
					float num37 = 1f;
					float num38 = num36;
					uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
					uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
					num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 < num37)) ? num37 : num38))))));
				}
				else
				{
					num41 = 0f;
				}
				float num65;
				if (!(num29 * (num35 * num41) < 0f))
				{
					float num47;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num42 = (num22 + deltaTime2) * 4f;
						float num43 = 1f;
						float num44 = num42;
						uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
						uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
						num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 < num43)) ? num43 : num44))))));
					}
					else
					{
						num47 = 0f;
					}
					float num53;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num48 = (num22 + deltaTime2) * 4f;
						float num49 = 1f;
						float num50 = num48;
						uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
						uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
						num53 = ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 < num49)) ? num49 : num50))))));
					}
					else
					{
						num53 = 0f;
					}
					float num59;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num54 = (num22 + deltaTime2) * 4f;
						float num55 = 1f;
						float num56 = num54;
						uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
						uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
						num59 = ((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : ((!(num56 < num55)) ? num55 : num56))))));
					}
					else
					{
						num59 = 0f;
					}
					float num60 = num47 * (num53 * num59);
					float num61 = 1f;
					float num62 = num60;
					uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
					uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
					num65 = ((num62 == num61) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(num62 < num61)) ? num61 : num62))))));
				}
				else
				{
					num65 = 0f;
				}
				anchoredPosition2.x = x2 + num23 * num65;
				float y2 = originalAnchoredPosition4.y;
				float num66 = vector2.y - originalAnchoredPosition4.y;
				float num72;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num67 = (num22 + deltaTime2) * 4f;
					float num68 = 1f;
					float num69 = num67;
					uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
					uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
					num72 = ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : ((!(num69 < num68)) ? num68 : num69))))));
				}
				else
				{
					num72 = 0f;
				}
				float num78;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num73 = (num22 + deltaTime2) * 4f;
					float num74 = 1f;
					float num75 = num73;
					uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
					uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
					num78 = ((num75 == num74) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(num75 < num74)) ? num74 : num75))))));
				}
				else
				{
					num78 = 0f;
				}
				float num84;
				if (!((num22 + deltaTime2) * 4f < 0f))
				{
					float num79 = (num22 + deltaTime2) * 4f;
					float num80 = 1f;
					float num81 = num79;
					uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
					uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
					num84 = ((num81 == num80) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | num83)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : ((!(num81 < num80)) ? num80 : num81))))));
				}
				else
				{
					num84 = 0f;
				}
				float num108;
				if (!(num72 * (num78 * num84) < 0f))
				{
					float num90;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num85 = (num22 + deltaTime2) * 4f;
						float num86 = 1f;
						float num87 = num85;
						uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
						uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
						num90 = ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : ((!(num87 < num86)) ? num86 : num87))))));
					}
					else
					{
						num90 = 0f;
					}
					float num96;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num91 = (num22 + deltaTime2) * 4f;
						float num92 = 1f;
						float num93 = num91;
						uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
						uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
						num96 = ((num93 == num92) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | num95)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : ((!(num93 < num92)) ? num92 : num93))))));
					}
					else
					{
						num96 = 0f;
					}
					float num102;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num97 = (num22 + deltaTime2) * 4f;
						float num98 = 1f;
						float num99 = num97;
						uint num100 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
						uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num98);
						num102 = ((num99 == num98) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | num101)) : (((num100 & 0x7FFFFFFF) > 2139095040 && (num100 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : ((!(num99 < num98)) ? num98 : num99))))));
					}
					else
					{
						num102 = 0f;
					}
					float num103 = num90 * (num96 * num102);
					float num104 = 1f;
					float num105 = num103;
					uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num105);
					uint num107 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
					num108 = ((num105 == num104) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | num107)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040 && (num107 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num107 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num107 | 0x400000)) : ((!(num105 < num104)) ? num104 : num105))))));
				}
				else
				{
					num108 = 0f;
				}
				anchoredPosition2.y = y2 + num66 * num108;
				messageContainer2.anchoredPosition = anchoredPosition2;
				if (_canvasGroup != null)
				{
					global::UnityEngine.CanvasGroup canvasGroup = _canvasGroup;
					float num114;
					if (!((num22 + deltaTime2) * 4f < 0f))
					{
						float num109 = (num22 + deltaTime2) * 4f;
						float num110 = 1f;
						float num111 = num109;
						uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
						uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
						num114 = ((num111 == num110) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | num113)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : ((!(num111 < num110)) ? num110 : num111))))));
					}
					else
					{
						num114 = 0f;
					}
					canvasGroup.alpha = 1f - num114;
				}
				yield return null;
				num22 = elapsedTime;
			}
			while (num22 < 0.25f);
			_messageContainer.gameObject.SetActive(value: false);
			_animationCoroutine = null;
		}

		public void HideMessageImmediate()
		{
			global::UnityEngine.Coroutine animationCoroutine = _animationCoroutine;
			if (animationCoroutine != null)
			{
				StopCoroutine(animationCoroutine);
				_animationCoroutine = null;
			}
			if (_messageContainer != null)
			{
				_messageContainer.gameObject.SetActive(value: false);
				if (_isInitialized)
				{
					_messageContainer.anchoredPosition = _originalAnchoredPosition;
				}
			}
			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 1f;
			}
		}

		private string GenerateMessage(global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo info)
		{
			global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType type = info.Type;
			if ((uint)type <= 8u)
			{
				object[] array;
				string key2;
				string key;
				switch (type)
				{
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.TapNotesUnderflow:
				{
					array = new object[2];
					object obj10 = info.TapNotesMinimum;
					if (obj10 != null && !(obj10 is object))
					{
						goto IL_04e0;
					}
					array[0] = obj10;
					object obj11 = info.ActualTapNotesCount;
					if (obj11 != null)
					{
						if (!(obj11 is object))
						{
							goto IL_04e0;
						}
						array[1] = obj11;
						key2 = "MSG_MSM_INVALID_PLACEMENT_TAP_NOTES_UNDERFLOW";
					}
					else
					{
						array[1] = obj11;
						key2 = "MSG_MSM_INVALID_PLACEMENT_TAP_NOTES_UNDERFLOW";
					}
					goto IL_0510;
				}
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.GuideMeshOverflow:
					key = "WORD_MSM_INVALID_PLACEMENT_GUIDE_MESH_OVERFLOW";
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.LongNoteMeshOverflow:
					key = "WORD_MSM_INVALID_PLACEMENT_LONG_NOTE_MESH_OVERFLOW";
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.TimeSignatureOffset:
					key = "WORD_MSM_INVALID_PLACEMENT_TIME_SIGNATURE_OFFSET";
					break;
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.ComboCountOverflow:
				{
					array = new object[2];
					object obj4 = info.ComboCountMaximum;
					if (obj4 != null && !(obj4 is object))
					{
						goto IL_04e0;
					}
					array[0] = obj4;
					object obj5 = info.ActualComboCount;
					if (obj5 != null)
					{
						if (!(obj5 is object))
						{
							goto IL_04e0;
						}
						array[1] = obj5;
						key2 = "MSG_MSM_INVALID_PLACEMENT_COMBO_COUNT_OVERFLOW";
					}
					else
					{
						array[1] = obj5;
						key2 = "MSG_MSM_INVALID_PLACEMENT_COMBO_COUNT_OVERFLOW";
					}
					goto IL_0510;
				}
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.ComboCountUnderflow:
				{
					array = new object[2];
					object obj7 = info.ComboCountMinimum;
					if (obj7 != null && !(obj7 is object))
					{
						goto IL_04e0;
					}
					array[0] = obj7;
					object obj8 = info.ActualComboCount;
					if (obj8 != null)
					{
						if (!(obj8 is object))
						{
							goto IL_04e0;
						}
						array[1] = obj8;
						key2 = "MSG_MSM_INVALID_PLACEMENT_COMBO_COUNT_UNDERFLOW";
					}
					else
					{
						array[1] = obj8;
						key2 = "MSG_MSM_INVALID_PLACEMENT_COMBO_COUNT_UNDERFLOW";
					}
					goto IL_0510;
				}
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.NoteDensityOverflow:
				{
					array = new object[2];
					object obj = info.NoteDensityWindowSec;
					if (obj != null && !(obj is object))
					{
						goto IL_04e0;
					}
					array[0] = obj;
					object obj2 = info.NoteDensityThreshold;
					if (obj2 != null)
					{
						if (!(obj2 is object))
						{
							goto IL_04e0;
						}
						array[1] = obj2;
						key2 = "WORD_MSM_INVALID_PLACEMENT_NOTE_DENSITY_OVERFLOW";
					}
					else
					{
						array[1] = obj2;
						key2 = "WORD_MSM_INVALID_PLACEMENT_NOTE_DENSITY_OVERFLOW";
					}
					goto IL_0510;
				}
				case global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementType.JudgmentNoteGap:
					key = "WORD_MSM_INVALID_PLACEMENT_JUDGMENT_NOTE_GAP";
					break;
				default:
					{
						key = "WORD_MSM_INVALID_PLACEMENT_LANE_OVERLAP";
						break;
					}
					IL_04e0:
					throw new global::System.ArrayTypeMismatchException();
					IL_0510:
					return global::Sekai.WordingManager.GetFormat(key2, array);
				}
				return global::Sekai.WordingManager.Get(key);
			}
			global::CP.LogUtility.LogError("[InvalidPlacementMessageView] 不正配置情報からのメッセージが未実装です。: " + type);
			return null;
		}
	}
}
