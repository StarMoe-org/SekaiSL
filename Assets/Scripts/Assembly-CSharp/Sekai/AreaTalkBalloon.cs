using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;
using UnityEngine.U2D;

namespace Sekai
{
	public class AreaTalkBalloon : global::UnityEngine.MonoBehaviour
	{
		private enum BalloonVerticalSize
		{
			T,
			S
		}

		private enum BalloonHorizontalSize
		{
			L,
			M,
			S
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform backRectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage background;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh viewText;

		[global::UnityEngine.SerializeField]
		private string textBody;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _balloonImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _balloonImageRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _shadowImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _triangle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.U2D.SpriteAtlas _balloonImageAtlas;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.U2D.SpriteAtlas _commonAtlas;

		private global::UnityEngine.Transform targetTrans;

		private global::UnityEngine.Vector2 mouseOffset;

		private global::UnityEngine.Camera mapCamera;

		private global::UnityEngine.Camera uiCamera;

		private global::System.Collections.IEnumerator playCoroutine;

		private global::System.Collections.IEnumerator wordsCoroutine;

		private int characterId;

		private int actionSetId;

		private ActionSetBalloon.EmoteType _balloonType;

		private bool isPlay;

		private global::UnityEngine.MonoBehaviour executor;

		private float widthBase = 440f;

		private global::System.Action<global::Sekai.AreaTalkBalloon> onClick;

		private global::DG.Tweening.Tweener tweener;

		private global::UnityEngine.RectTransform rootRectTransform;

		private global::UnityEngine.RectTransform textRectTransform;

		private int wordCount;

		private global::UnityEngine.CanvasGroup canvasGroup;

		private float _preferredWidth;

		private float _preferredHeight;

		private float _textPositionOffsetX;

		private const float DefaultHorizontalMargin = 32f;

		private const float DefaultVerticalMargin = 21f;

		private float _actionSetCenterPosition;

		private global::UnityEngine.Vector3 _spineParentScale;

		private const int DefaultFontSize = 32;

		private const int BigFontSize = 40;

		private const string DefaultImageName = "bg_base_r30_wh";

		private const string AnnounceBalloonImageName = "balloon_announce";

		private const string ThinkingBalloonImageName = "balloon_thinking";

		private const string CryBalloonImageName = "balloon_cry";

		private float _balloonTypeRevisedOffsetY;

		private const float BalloonPositionOffsetY = 30f;

		private global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> _balloonImageYPositionMap;

		private global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> _balloonWidthValues;

		private global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> _balloonImageHeightMap;

		public string TextBody
		{
			get
			{
				return textBody;
			}
			set
			{
				textBody = value;
				viewText.text = textBody;
				UpdateText();
			}
		}

		public bool IsPlay => isPlay;

		public int CharacterId => characterId;

		public int ActionSetId => actionSetId;

		public float TimeScale { get; set; }

		private void Awake()
		{
			transform.localScale = global::UnityEngine.Vector3.zero;
			isPlay = false;
			playCoroutine = null;
			gameObject.SetActive(value: false);
			rootRectTransform = GetComponent<global::UnityEngine.RectTransform>();
			textRectTransform = viewText.GetComponent<global::UnityEngine.RectTransform>();
			canvasGroup = GetComponent<global::UnityEngine.CanvasGroup>();
			TimeScale = 1f;
		}

		private void OnValidate()
		{
			textRectTransform = viewText.GetComponent<global::UnityEngine.RectTransform>();
			viewText.text = textBody;
			float preferredWidth = viewText.preferredWidth;
			global::Sekai.UI.CustomTextMesh customTextMesh = viewText;
			_preferredWidth = preferredWidth;
			_preferredHeight = customTextMesh.preferredHeight;
			UpdateText();
		}

		private void UpdateText()
		{
			float preferredWidth = viewText.preferredWidth;
			global::Sekai.UI.CustomTextMesh customTextMesh = viewText;
			_preferredWidth = preferredWidth;
			float preferredHeight = customTextMesh.preferredHeight;
			string text = textBody;
			_preferredHeight = preferredHeight;
			string[] array = text.Split('\n');
			int num = array.Length;
			int num2 = array[0].Length;
			if (num == 2)
			{
				int length = array[1].Length;
				num2 = ((num2 <= length) ? length : num2);
			}
			float width = GetWidth(num2);
			global::UnityEngine.RectTransform rectTransform = backRectTransform;
			global::UnityEngine.Vector2 sizeDelta = default;
			float num3 = 256f;
			float num4 = width;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			sizeDelta.x = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 > num3)) ? num3 : num4))))));
			sizeDelta.y = 1000f;
			rectTransform.sizeDelta = sizeDelta;
			global::UnityEngine.RectTransform rectTransform2 = textRectTransform;
			float textPositionOffsetX = _textPositionOffsetX;
			global::UnityEngine.Vector2 offsetMax = rectTransform2.offsetMax;
			rectTransform2.offsetMax = new global::UnityEngine.Vector2
			{
				x = -32f - textPositionOffsetX,
				y = offsetMax.y
			};
			global::UnityEngine.RectTransform rectTransform3 = textRectTransform;
			float textPositionOffsetX2 = _textPositionOffsetX;
			global::UnityEngine.Vector2 offsetMin = rectTransform3.offsetMin;
			rectTransform3.offsetMin = new global::UnityEngine.Vector2
			{
				x = textPositionOffsetX2 + 32f,
				y = offsetMin.y
			};
			float height = GetHeight(num);
			global::UnityEngine.RectTransform rectTransform4 = backRectTransform;
			global::UnityEngine.Vector2 sizeDelta2 = default;
			float num7 = 256f;
			float num8 = width;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			sizeDelta2.x = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))));
			sizeDelta2.y = height;
			rectTransform4.sizeDelta = sizeDelta2;
			AdjustBalloonImagePosition();
		}

		private void AdjustBalloonImagePosition()
		{
			int num = textBody.Split('\n').Length;
			ActionSetBalloon.EmoteType balloonType = _balloonType;
			global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> balloonImageYPositionMap = _balloonImageYPositionMap;
			(ActionSetBalloon.EmoteType, int) tuple = default;
			global::UnityEngine.RectTransform balloonImageRect;
			float y;
			float x2;
			if (balloonImageYPositionMap.TryGetValue((balloonType, num), out var value))
			{
				balloonImageRect = _balloonImageRect;
				float x = balloonImageRect.localPosition.x;
				y = value;
				x2 = x;
			}
			else
			{
				global::CP.LogUtility.LogError($"想定外のtypeまたはセリフ行数: {_balloonType} {num}行");
				balloonImageRect = _balloonImageRect;
				float x3 = balloonImageRect.localPosition.x;
				y = 0f;
				x2 = x3;
			}
			balloonImageRect.localPosition = new global::UnityEngine.Vector3
			{
				x = x2,
				y = y
			};
		}

		private float GetWidth(int textLength)
		{
			float preferredWidth = _preferredWidth;
			ActionSetBalloon.EmoteType balloonType = _balloonType;
			float num;
			if ((uint)balloonType < 3u)
			{
				num = preferredWidth + 64f;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> balloonWidthValues = _balloonWidthValues;
				(ActionSetBalloon.EmoteType, int) tuple = default;
				if (balloonWidthValues.TryGetValue((balloonType, textLength), out var value))
				{
					num = value;
				}
				else
				{
					global::CP.LogUtility.LogError($"想定外のtypeまたは文字数: {_balloonType} {textLength}文字");
					num = preferredWidth + 64f;
				}
			}
			_textPositionOffsetX = global::System.Math.Abs(num - (preferredWidth + 64f)) * 0.5f;
			return num;
		}

		private float GetHeight(int lineNum)
		{
			float preferredWidth = viewText.preferredWidth;
			global::Sekai.UI.CustomTextMesh customTextMesh = viewText;
			_preferredWidth = preferredWidth;
			float preferredHeight = customTextMesh.preferredHeight;
			ActionSetBalloon.EmoteType balloonType = _balloonType;
			_preferredHeight = preferredHeight;
			_balloonTypeRevisedOffsetY = 0f;
			float num;
			if (balloonType == ActionSetBalloon.EmoteType.None)
			{
				num = preferredHeight + 42f;
			}
			else
			{
				global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> balloonImageHeightMap = _balloonImageHeightMap;
				(ActionSetBalloon.EmoteType, int) tuple = default;
				if (balloonImageHeightMap.TryGetValue((balloonType, lineNum), out var value))
				{
					num = value;
				}
				else
				{
					global::CP.LogUtility.LogError($"想定外のtypeまたはセリフ行数: {_balloonType} {lineNum}行");
					num = preferredHeight + 42f;
				}
			}
			_balloonTypeRevisedOffsetY = (preferredHeight + 42f - num) * 0.5f;
			return num;
		}

		public void SetupHUD(global::UnityEngine.Transform target, global::UnityEngine.Vector2 mouseOffset, global::UnityEngine.Camera mapCamera, global::UnityEngine.Camera uiCamera, float center, global::UnityEngine.Vector3 parentScale, ActionSetBalloon.EmoteType balloonType)
		{
			targetTrans = target;
			this.mouseOffset = mouseOffset;
			this.mapCamera = mapCamera;
			this.uiCamera = uiCamera;
			_actionSetCenterPosition = center;
			_spineParentScale = parentScale;
			_balloonType = balloonType;
		}

		public void Play(global::UnityEngine.MonoBehaviour executor, int characterId, string talkText, string voiceId, global::System.Action<global::Sekai.AreaTalkBalloon> onFinish = null)
		{
			background.raycastTarget = false;
			rootRectTransform.SetAsLastSibling();
			this.executor = executor;
			global::CP.SystemUtility.StopCoroutine(executor, playCoroutine);
			gameObject.SetActive(value: true);
			this.characterId = characterId;
			playCoroutine = PlayCore(talkText, voiceId, onFinish);
			executor.StartCoroutine(playCoroutine);
		}

		private global::System.Collections.IEnumerator PlayCore(string talkText, string voiceId, global::System.Action<global::Sekai.AreaTalkBalloon> onFinish)
		{
			isPlay = true;
			onClick = null;
			transform.localScale = global::UnityEngine.Vector3.zero;
			if (!string.IsNullOrEmpty(voiceId))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceId);
			}
			StartShowWords(talkText);
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			this.tweener = transform.DOScale(1f, 0.2f);
			this.tweener.SetEase(global::DG.Tweening.Ease.Linear);
			executor.StartCoroutine(wordsCoroutine);
			int length = talkText.Length;
			float waitTime = (float)length * 0.15f + 2.5f;
			float num = 0f;
			float num2 = (float)length * 0.15f + 2.5f;
			while (num < num2)
			{
				float time = num + global::UnityEngine.Time.deltaTime * TimeScale;
				yield return null;
				num2 = waitTime;
				num = time;
			}
			this.tweener = transform.DOScale(0f, 0.2f);
			this.tweener.SetEase(global::DG.Tweening.Ease.Linear);
			yield return executor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.2f));
			Stop();
			global::CP.SystemUtility.SafeCallback(onFinish, this);
		}

		public void PlayDependMapClock(global::UnityEngine.MonoBehaviour executor, AreaClock areaClock, float durationTick, int characterId, int actionSetId, string talkText, string voiceId, bool cutFadeIn, global::System.Action<global::Sekai.AreaTalkBalloon> onFinish = null)
		{
			background.raycastTarget = false;
			rootRectTransform.SetAsLastSibling();
			this.executor = executor;
			global::CP.SystemUtility.StopCoroutine(executor, playCoroutine);
			gameObject.SetActive(value: true);
			global::Sekai.UI.CustomTextMesh customTextMesh = viewText;
			this.characterId = characterId;
			this.actionSetId = actionSetId;
			customTextMesh.fontSize = 32f;
			viewText.SetDefaultFontDB();
			string[] array = talkText.Split('\n');
			int lineNum = array.Length;
			string text = array[0];
			int length = talkText.Length;
			int num = text.Length;
			if (length == 2)
			{
				int length2 = array[1].Length;
				num = ((num <= length2) ? length2 : num);
			}
			ActionSetBalloon.EmoteType balloonType = _balloonType;
			if ((uint)balloonType <= 5u)
			{
				switch (balloonType)
				{
				case ActionSetBalloon.EmoteType.Cry:
				case ActionSetBalloon.EmoteType.CryBig:
					SetupCryBalloon(lineNum, num);
					break;
				case ActionSetBalloon.EmoteType.Thinking:
					SetupThinkingBalloon(lineNum, num);
					break;
				case ActionSetBalloon.EmoteType.Announce:
				case ActionSetBalloon.EmoteType.AnnounceBig:
					SetupAnnounceBalloon();
					break;
				default:
					SetupCommonBalloon();
					break;
				}
			}
			else
			{
				global::CP.LogUtility.LogError($"想定外のtype: {balloonType}");
			}
			playCoroutine = PlayDependMapClockCore(areaClock, durationTick, talkText, voiceId, cutFadeIn, onFinish);
			global::UnityEngine.Coroutine coroutine = executor.StartCoroutine(playCoroutine);
		}

		private void SetupCommonBalloon()
		{
			_balloonImage.Atlas = _commonAtlas;
			_balloonImage.SpriteName = "bg_base_r30_wh";
			_shadowImage.SetActive(active: true);
			_triangle.SetActive(active: true);
		}

		private void SetupAnnounceBalloon()
		{
			_balloonImage.Atlas = _balloonImageAtlas;
			_balloonImage.SpriteName = "balloon_announce";
			if (_balloonType == ActionSetBalloon.EmoteType.AnnounceBig)
			{
				viewText.SetDefaultFontEB();
			}
			viewText.fontSize = ((_balloonType != ActionSetBalloon.EmoteType.AnnounceBig) ? 32f : 40f);
			_shadowImage.SetActive(active: false);
			_triangle.SetActive(active: false);
		}

		private void SetupThinkingBalloon(int lineNum, int talkTextLength)
		{
			_balloonImage.Atlas = _balloonImageAtlas;
			string spriteName = string.Concat(string.Concat("balloon_thinking_" + (BalloonVerticalSize)(((lineNum != 2) ? 1 : 0) & 1), "_"), ((talkTextLength <= 7) ? BalloonHorizontalSize.S : ((BalloonHorizontalSize)(((talkTextLength < 11) ? 1 : 0) & 1))).ToString());
			_balloonImage.SpriteName = spriteName;
			_triangle.SetActive(active: false);
			_shadowImage.SetActive(active: false);
		}

		private void SetupCryBalloon(int lineNum, int talkTextLength)
		{
			_balloonImage.Atlas = _balloonImageAtlas;
			string spriteName = string.Concat(string.Concat("balloon_cry_" + (BalloonVerticalSize)(((lineNum != 2) ? 1 : 0) & 1), "_"), ((talkTextLength <= 7) ? BalloonHorizontalSize.S : ((BalloonHorizontalSize)(((talkTextLength < 11) ? 1 : 0) & 1))).ToString());
			_balloonImage.SpriteName = spriteName;
			if (_balloonType == ActionSetBalloon.EmoteType.CryBig)
			{
				viewText.SetDefaultFontEB();
			}
			viewText.fontSize = ((_balloonType != ActionSetBalloon.EmoteType.CryBig) ? 32f : 40f);
			_triangle.SetActive(active: false);
			_shadowImage.SetActive(active: false);
		}

		private BalloonHorizontalSize GetBalloonHorizontalSuffix(int talkTextLength)
		{
			if (talkTextLength >= 8)
			{
				return (BalloonHorizontalSize)(((talkTextLength < 11) ? 1 : 0) & 1);
			}
			return BalloonHorizontalSize.S;
		}

		private global::System.Collections.IEnumerator PlayDependMapClockCore(AreaClock areaClock, float durationTick, string talkText, string voiceId, bool cutFadeIn, global::System.Action<global::Sekai.AreaTalkBalloon> onFinish)
		{
			isPlay = true;
			onClick = null;
			transform.localScale = global::UnityEngine.Vector3.zero;
			if (!string.IsNullOrEmpty(voiceId))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayVoice(voiceId);
			}
			StartShowWords(talkText);
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
			this.tweener = transform.DOScale(1f, cutFadeIn ? 0f : 0.2f);
			this.tweener.SetEase(global::DG.Tweening.Ease.Linear);
			executor.StartCoroutine(wordsCoroutine);
			float t = 0f;
			float num = AreaClock.TickToTime(durationTick);
			float targetDuration = num;
			while (true)
			{
				float num2 = t;
				if (!(num2 < num))
				{
					break;
				}
				t = num2 + areaClock.ProgressTime * TimeScale;
				yield return null;
				num = targetDuration;
			}
			this.tweener = transform.DOScale(0f, 0.2f);
			this.tweener.SetEase(global::DG.Tweening.Ease.Linear);
			yield return executor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(0.2f));
			Stop();
			global::CP.SystemUtility.SafeCallback(onFinish, this);
		}

		private void StartShowWords(string talkText)
		{
			textBody = talkText;
			viewText.text = textBody;
			UpdateText();
			viewText.text = string.Empty;
			wordCount = 0;
			global::CP.SystemUtility.StopCoroutine(executor, wordsCoroutine);
			wordsCoroutine = ShowWords();
		}

		private global::System.Collections.IEnumerator ShowWords()
		{
			while (true)
			{
				string text = textBody;
				if (wordCount >= text.Length)
				{
					break;
				}
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num = 0f;
				while (true)
				{
					float wait = num + deltaTime * TimeScale;
					yield return null;
					num = wait;
					if (!(num < 0.075f))
					{
						break;
					}
					deltaTime = global::UnityEngine.Time.deltaTime;
				}
				int num2 = wordCount;
				string text2 = textBody;
				wordCount = num2 + 1;
				viewText.text = text2.Substring(0, num2 + 1);
			}
		}

		private void KillTween()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}

		public void Stop()
		{
			global::CP.SystemUtility.StopCoroutine(executor, playCoroutine);
			isPlay = false;
			gameObject.transform.localScale = global::UnityEngine.Vector3.zero;
			gameObject.SetActive(value: false);
			onClick = null;
		}

		private void LateUpdate()
		{
			if (isPlay)
			{
				ScreenManager instance = ScreenManager.Instance;
				if (targetTrans == null)
				{
					Stop();
					return;
				}
				global::UnityEngine.Transform transform = targetTrans;
				float rootScale = instance.RootScale;
				global::UnityEngine.Vector3 position = transform.position;
				float x = (((uint)(_balloonType + -1) <= 1u) ? _actionSetCenterPosition : position.x);
				global::UnityEngine.Camera camera = mapCamera;
				float y = _spineParentScale.y;
				float y2 = mouseOffset.y;
				global::UnityEngine.Vector3 vector = camera.WorldToScreenPoint(new global::UnityEngine.Vector3
				{
					x = x,
					y = position.y + (rootScale * 30f + rootScale * (y * y2)),
					z = position.z
				});
				global::UnityEngine.Camera camera2 = uiCamera;
				float balloonTypeRevisedOffsetY = _balloonTypeRevisedOffsetY;
				global::UnityEngine.Vector3 position2 = camera2.ScreenToWorldPoint(new global::UnityEngine.Vector3
				{
					x = vector.x,
					y = vector.y + balloonTypeRevisedOffsetY,
					z = vector.z
				});
				base.transform.position = position2;
			}
		}

		public void RegisterClickEvent(global::System.Action<global::Sekai.AreaTalkBalloon> onClickEvent)
		{
			onClick = onClickEvent;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBalloon()
		{
			global::CP.SystemUtility.SafeCallback(onClick, this);
		}

		public void FadeOut(float duration)
		{
			global::UnityEngine.CanvasGroup canvasGroup = this.canvasGroup;
			if (!(duration <= 0f))
			{
				canvasGroup.DOFade(0f, duration);
			}
			else
			{
				canvasGroup.alpha = 0f;
			}
		}

		public void FadeIn(float duration)
		{
			global::UnityEngine.CanvasGroup canvasGroup = this.canvasGroup;
			if (!(duration <= 0f))
			{
				canvasGroup.DOFade(1f, duration);
			}
			else
			{
				canvasGroup.alpha = 1f;
			}
		}

		public AreaTalkBalloon()
		{
			global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> dictionary = new global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float>();
			(ActionSetBalloon.EmoteType, int) tuple = default;
			dictionary.Add((ActionSetBalloon.EmoteType.None, 1), 0f);
			(ActionSetBalloon.EmoteType, int) tuple2 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.None, 2), 0f);
			(ActionSetBalloon.EmoteType, int) tuple3 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Announce, 1), 7f);
			(ActionSetBalloon.EmoteType, int) tuple4 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Announce, 2), 7f);
			(ActionSetBalloon.EmoteType, int) tuple5 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.AnnounceBig, 1), 7f);
			(ActionSetBalloon.EmoteType, int) tuple6 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.AnnounceBig, 2), 7f);
			(ActionSetBalloon.EmoteType, int) tuple7 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Thinking, 1), 14f);
			(ActionSetBalloon.EmoteType, int) tuple8 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Thinking, 2), 10f);
			(ActionSetBalloon.EmoteType, int) tuple9 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Cry, 1), 26f);
			(ActionSetBalloon.EmoteType, int) tuple10 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.Cry, 2), 26f);
			(ActionSetBalloon.EmoteType, int) tuple11 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.CryBig, 1), 34f);
			(ActionSetBalloon.EmoteType, int) tuple12 = default;
			dictionary.Add((ActionSetBalloon.EmoteType.CryBig, 2), 30f);
			_balloonImageYPositionMap = dictionary;
			global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> dictionary2 = new global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float>();
			(ActionSetBalloon.EmoteType, int) tuple13 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 1), 264f);
			(ActionSetBalloon.EmoteType, int) tuple14 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 2), 264f);
			(ActionSetBalloon.EmoteType, int) tuple15 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 3), 264f);
			(ActionSetBalloon.EmoteType, int) tuple16 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 4), 264f);
			(ActionSetBalloon.EmoteType, int) tuple17 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 5), 264f);
			(ActionSetBalloon.EmoteType, int) tuple18 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 6), 264f);
			(ActionSetBalloon.EmoteType, int) tuple19 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 7), 300f);
			(ActionSetBalloon.EmoteType, int) tuple20 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 8), 329f);
			(ActionSetBalloon.EmoteType, int) tuple21 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 9), 366f);
			(ActionSetBalloon.EmoteType, int) tuple22 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 10), 399f);
			(ActionSetBalloon.EmoteType, int) tuple23 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 11), 434f);
			(ActionSetBalloon.EmoteType, int) tuple24 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Thinking, 12), 469f);
			(ActionSetBalloon.EmoteType, int) tuple25 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 1), 280f);
			(ActionSetBalloon.EmoteType, int) tuple26 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 2), 280f);
			(ActionSetBalloon.EmoteType, int) tuple27 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 3), 280f);
			(ActionSetBalloon.EmoteType, int) tuple28 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 4), 280f);
			(ActionSetBalloon.EmoteType, int) tuple29 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 5), 280f);
			(ActionSetBalloon.EmoteType, int) tuple30 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 6), 280f);
			(ActionSetBalloon.EmoteType, int) tuple31 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 7), 318f);
			(ActionSetBalloon.EmoteType, int) tuple32 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 8), 344f);
			(ActionSetBalloon.EmoteType, int) tuple33 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 9), 382f);
			(ActionSetBalloon.EmoteType, int) tuple34 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 10), 410f);
			(ActionSetBalloon.EmoteType, int) tuple35 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 11), 446f);
			(ActionSetBalloon.EmoteType, int) tuple36 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.Cry, 12), 482f);
			(ActionSetBalloon.EmoteType, int) tuple37 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 1), 329f);
			(ActionSetBalloon.EmoteType, int) tuple38 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 2), 329f);
			(ActionSetBalloon.EmoteType, int) tuple39 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 3), 329f);
			(ActionSetBalloon.EmoteType, int) tuple40 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 4), 329f);
			(ActionSetBalloon.EmoteType, int) tuple41 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 5), 329f);
			(ActionSetBalloon.EmoteType, int) tuple42 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 6), 329f);
			(ActionSetBalloon.EmoteType, int) tuple43 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 7), 382f);
			(ActionSetBalloon.EmoteType, int) tuple44 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 8), 412f);
			(ActionSetBalloon.EmoteType, int) tuple45 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 9), 458f);
			(ActionSetBalloon.EmoteType, int) tuple46 = default;
			dictionary2.Add((ActionSetBalloon.EmoteType.CryBig, 10), 504f);
			_balloonWidthValues = dictionary2;
			global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float> dictionary3 = new global::System.Collections.Generic.Dictionary<(global::Sekai.ActionSetBalloon.EmoteType, int), float>();
			(ActionSetBalloon.EmoteType, int) tuple47 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Announce, 1), 92f);
			(ActionSetBalloon.EmoteType, int) tuple48 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Announce, 2), 126f);
			(ActionSetBalloon.EmoteType, int) tuple49 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.AnnounceBig, 1), 102f);
			(ActionSetBalloon.EmoteType, int) tuple50 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.AnnounceBig, 2), 146f);
			(ActionSetBalloon.EmoteType, int) tuple51 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Thinking, 1), 112f);
			(ActionSetBalloon.EmoteType, int) tuple52 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Thinking, 2), 146f);
			(ActionSetBalloon.EmoteType, int) tuple53 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Cry, 1), 142f);
			(ActionSetBalloon.EmoteType, int) tuple54 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.Cry, 2), 176f);
			(ActionSetBalloon.EmoteType, int) tuple55 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.CryBig, 1), 170f);
			(ActionSetBalloon.EmoteType, int) tuple56 = default;
			dictionary3.Add((ActionSetBalloon.EmoteType.CryBig, 2), 211f);
			_balloonImageHeightMap = dictionary3;
		}
	}
}
