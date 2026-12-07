using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;

using Sekai.UI;
using TMPro;
using UnityEngine;

namespace Sekai
{
	public class TalkWindow : global::UnityEngine.MonoBehaviour
	{
		public enum WindowState
		{
			Open,
			Close
		}

		public enum EmotionType
		{
			Normal,
			Anger,
			Sadness,
			Joy
		}

		public enum DisplayType
		{
			Landscape,
			Portrait
		}

		public delegate bool CheckAutoModeTalkNextHandler();

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform windowRectTransform;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameOutlineLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh wordsLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh wordsOutlineLabel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject autoSpriteObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject endIconObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject clickCollider;

		[global::UnityEngine.SerializeField]
		private bool isAutoTextMode;

		[global::UnityEngine.SerializeField]
		private float wordInterval = 0.06f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup rootCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject autoSignalText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject skipSignalText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage autoSignalIcon1;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage autoSignalIcon2;

		[global::UnityEngine.SerializeField]
		private bool isAutoTextModeEndSign;

		[global::UnityEngine.SerializeField]
		private float autoTextNextPageDelay = 3f;

		private int characterId;

		private string words;

		private EmotionType emotion;

		private bool isSkipMode;

		private global::System.Collections.IEnumerator visibleAnimationCoroutine;

		private global::System.Action onFinishPlay;

		private global::System.Action<int, bool> onVisibleOneLetter;

		private global::System.Action<int, bool> onCallHalfLetter;

		private global::System.Action onFinishOpen;

		private int visibleWordLength;

		private float wordVisibleInterval;

		private WindowState windowState;

		private bool isAutoClose;

		private global::System.Collections.IEnumerator showWordsCoroutine;

		private string useVoiceId = string.Empty;

		private DisplayType displayType;

		private global::DG.Tweening.Tweener activeTween;

		private TalkLogWindowDialog talkLogWindow;

		private int tapCount;

		private const int DefaultVerticesCapacity = 512;

		private global::System.Collections.Generic.List<global::UnityEngine.Vector3[]> wordsMeshInfoCache;

		public bool IsAutoMode
		{
			get
			{
				return isAutoTextMode;
			}
			set
			{
				isAutoTextMode = value;
			}
		}

		public bool IsSkipMode
		{
			get
			{
				return isSkipMode;
			}
			set
			{
				isSkipMode = value;
			}
		}

		public string Words => words;

		public bool IsPause { get; set; }

		public bool IsLocalDebug { get; set; }

		public bool IsFinishVoice { get; set; }

		public DisplayType CurrentDisplayType => displayType;

		public global::System.Action OnStopAuto { get; set; }

		public global::System.Action OnEndShowWords { get; set; }

		public int TapCount => tapCount;

		public bool IsOpen => windowState == WindowState.Open;

		public CheckAutoModeTalkNextHandler CheckAutoModeTalkNext { get; set; }

		public void SetWordsInfo(int characterId, string displayName, string words, string voieceId, int bookmarkSequenceId, EmotionType emotionType, global::System.Action onFinishedEvent, global::System.Action<int, bool> onVisibleOneLetterEvent, global::System.Action<int, bool> onCallHalfLetterEvent, bool enableAutoClose = false)
		{
			this.characterId = characterId;
			this.words = words;
			emotion = emotionType;
			onFinishPlay = onFinishedEvent;
			onVisibleOneLetter = onVisibleOneLetterEvent;
			onCallHalfLetter = onCallHalfLetterEvent;
			isAutoClose = enableAutoClose;
			IsPause = false;
			IsFinishVoice = false;
			useVoiceId = voieceId;
			AddLog(characterId, displayName, words, voieceId, bookmarkSequenceId);
		}

		public void AddLog(int characterId, string displayName, string words, string voieceId, int bookmarkSequenceId)
		{
			if (string.IsNullOrEmpty(displayName))
			{
				MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(this.characterId);
				global::Sekai.UI.CustomTextMesh customTextMesh = nameLabel;
				if (masterGameCharacter != null)
				{
					customTextMesh.text = masterGameCharacter.givenName;
				}
				else
				{
					customTextMesh.text = string.Empty;
				}
			}
			else
			{
				nameLabel.text = displayName;
			}
			UpdateNameOutline();
			if (talkLogWindow != null)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh2 = nameLabel;
				talkLogWindow.AddLog(characterId, customTextMesh2.text, words, voieceId, bookmarkSequenceId);
			}
		}

		public void SetRefTalkLogWindow(TalkLogWindowDialog talkLogWindow)
		{
			this.talkLogWindow = talkLogWindow;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Open()
		{
			PlayActive(1f, 0.2f, OnCompleteOpen);
			IsPause = false;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Close()
		{
			PlayActive(0f, 0.2f, OnCompleteClose);
			endIconObj.SetActive(value: false);
		}

		public void Play()
		{
			if (windowState != WindowState.Open)
			{
				onFinishOpen = Play;
				Open();
			}
			else
			{
				gameObject.SetActive(value: true);
				endIconObj.SetActive(value: false);
				PlayWords();
			}
		}

		private void PlayWords(bool startFirst = true)
		{
			global::CP.SystemUtility.StopCoroutine(this, showWordsCoroutine);
			showWordsCoroutine = ShowWords(startFirst);
			StartCoroutine(showWordsCoroutine);
		}

		public global::DG.Tweening.Tweener ShakeWindow(float duration)
		{
			return windowRectTransform.DOShakeAnchorPos(duration, 10f, 16);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClick()
		{
			string text = words;
			if (text != null && visibleWordLength <= text.Length)
			{
				wordsLabel.text = text;
				UpdateWordsOutline();
				visibleWordLength = words.Length + 1;
				return;
			}
			clickCollider.SetActive(value: false);
			int num = tapCount;
			bool flag = isAutoClose;
			tapCount = num + 1;
			if (flag)
			{
				Close();
			}
			global::CP.SystemUtility.StopCoroutine(this, showWordsCoroutine);
			onFinishPlay?.Invoke();
		}

		public void Init(DisplayType initializeDisplayType = DisplayType.Landscape)
		{
			displayType = initializeDisplayType;
			isAutoTextMode = false;
			isSkipMode = false;
			words = string.Empty;
			wordsLabel.text = string.Empty;
			UpdateWordsOutline();
			float num = wordInterval;
			global::UnityEngine.GameObject gameObject = endIconObj;
			emotion = EmotionType.Normal;
			windowState = WindowState.Close;
			wordVisibleInterval = num;
			tapCount = 0;
			gameObject.SetActive(value: false);
			clickCollider.SetActive(value: false);
			ActiveAutoObject(isActive: false);
			base.gameObject.SetActive(value: false);
			global::DG.Tweening.Tweener tweener = activeTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill();
			}
		}

		public void SetupView(DisplayType targetDisplayType)
		{
			displayType = targetDisplayType;
		}

		public void SetLabel(string label, bool outLine = true)
		{
			nameLabel.text = label;
			if (outLine)
			{
				UpdateNameOutline();
			}
		}

		public void SetText(string text, bool outLine = true)
		{
			wordsLabel.text = text;
			if (outLine)
			{
				UpdateWordsOutline();
			}
		}

		public string GetVisibleWords()
		{
			return wordsLabel.text;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickStopAuto()
		{
			global::CP.SystemUtility.SafeCallback(OnStopAuto);
		}

		private global::System.Collections.IEnumerator ShowWords(bool startFirst = true)
		{
			clickCollider.SetActive(value: true);
			global::System.Action<int, bool> action = onVisibleOneLetter;
			bool flag = startFirst;
			bool isVisibleCallbackEnable = action != null;
			if (flag)
			{
				visibleWordLength = 1;
			}
			if (!string.IsNullOrEmpty(words))
			{
				string text = words;
				if (text != null && !(visibleWordLength > text.Length))
				{
					bool isEnd;
					do
					{
						IL_0356:
						if (IsPause)
						{
							yield return null;
							goto IL_0356;
						}
						if (isSkipMode)
						{
							OnClick();
						}
						string text2 = words;
						bool flag2;
						if (text2 == null)
						{
							flag2 = true;
						}
						else
						{
							int num = visibleWordLength;
							if (num <= text2.Length)
							{
								string text3 = text2.Substring(0, num);
								wordsLabel.text = text3;
								UpdateWordsOutline();
								int num2 = visibleWordLength;
								text2 = words;
								visibleWordLength = num2 + 1;
								if (text2 == null)
								{
									flag2 = true;
									goto IL_04f9;
								}
								num = num2 + 1;
							}
							flag2 = num > text2.Length;
						}
						IL_04f9:
						bool flag3 = isVisibleCallbackEnable;
						isEnd = flag2;
						if (flag3)
						{
							onVisibleOneLetter(characterId, flag2);
						}
						onCallHalfLetter?.Invoke(characterId, isEnd);
						yield return new global::UnityEngine.WaitForSeconds(wordVisibleInterval * 0.5f);
						onCallHalfLetter?.Invoke(characterId, isEnd);
						yield return new global::UnityEngine.WaitForSeconds(wordVisibleInterval * 0.5f);
					}
					while (!isEnd);
				}
			}
			OnEndShowWords?.Invoke();
			bool flag4 = isAutoTextMode;
			bool flag5 = isSkipMode;
			if (flag4)
			{
				if (!flag5)
				{
					if (isAutoTextModeEndSign)
					{
						endIconObj.SetActive(value: true);
					}
					float waitTime = 0f;
					if (!string.IsNullOrEmpty(useVoiceId))
					{
						float targetWaitTime = 0.5f;
						if (IsFinishVoice)
						{
							targetWaitTime = autoTextNextPageDelay;
						}
						while (!IsFinishVoice)
						{
							float num3 = waitTime;
							float deltaTime = global::UnityEngine.Time.deltaTime;
							waitTime = num3 + deltaTime;
							if (num3 + deltaTime >= 30f)
							{
								break;
							}
							yield return null;
						}
						while (true)
						{
							CheckAutoModeTalkNextHandler checkAutoModeTalkNextHandler = CheckAutoModeTalkNext;
							if (checkAutoModeTalkNextHandler == null || checkAutoModeTalkNextHandler())
							{
								break;
							}
							targetWaitTime = 0.5f;
							yield return null;
						}
						float num4 = targetWaitTime;
						if (num4 > 0f)
						{
							yield return new global::UnityEngine.WaitForSeconds(num4);
						}
					}
					else
					{
						while (true)
						{
							float num5 = waitTime;
							if (!(num5 < autoTextNextPageDelay))
							{
								break;
							}
							waitTime = num5 + global::UnityEngine.Time.deltaTime;
							yield return null;
						}
					}
					if (!isAutoTextMode)
					{
						goto IL_09a7;
					}
				}
			}
			else if (!flag5)
			{
				endIconObj.SetActive(value: true);
				goto IL_09a7;
			}
			OnClick();
			IL_09a7:
			showWordsCoroutine = null;
			yield return null;
		}

		private void OnCompleteOpen()
		{
			windowState = WindowState.Open;
			SetupClickRange();
			global::CP.SystemUtility.SafeCallback(onFinishOpen);
		}

		private void OnCompleteClose()
		{
			bool flag = IsPause;
			windowState = WindowState.Close;
			if (!flag)
			{
				wordsLabel.text = string.Empty;
				UpdateWordsOutline();
			}
		}

		private void SetupClickRange()
		{
			if (!(clickCollider.gameObject.GetComponent<global::UnityEngine.RectTransform>() != null))
			{
				global::UnityEngine.Debug.LogError("<<TalkWindow.initClickRange>> click judge widget is null");
			}
		}

		private bool IsEndShowWords()
		{
			string text = words;
			if (text != null)
			{
				return visibleWordLength > text.Length;
			}
			return true;
		}

		public void SetActiveClickCollider(bool isActive)
		{
			clickCollider.gameObject.SetActive(isActive);
		}

		public void SetAutoMode(bool activeAutoMode)
		{
			isAutoTextMode = activeAutoMode;
			ActiveAutoObject(activeAutoMode || isSkipMode);
			if (isAutoTextMode && windowState == WindowState.Open && showWordsCoroutine == null)
			{
				PlayWords(startFirst: false);
			}
		}

		public void ActiveAutoObject(bool isActive)
		{
			autoSpriteObject.SetActive(isActive);
			try
			{
				TweenAlpha component = autoSignalIcon1.GetComponent<TweenAlpha>();
				TweenAlpha component2 = autoSignalIcon2.GetComponent<TweenAlpha>();
				if (isSkipMode)
				{
					autoSignalText.SetActive(value: false);
					skipSignalText.SetActive(value: true);
					component2.gameObject.SetActive(value: true);
					component.Duration = 0.5f;
					component.Delay = 0f;
					component2.Duration = 0.5f;
					component2.Delay = 0.125f;
					component.Play(TweenBase.PlayDirection.Forward);
					component2.Play(TweenBase.PlayDirection.Forward);
				}
				else if (isAutoTextMode)
				{
					autoSignalText.SetActive(value: true);
					skipSignalText.SetActive(value: false);
					component2.gameObject.SetActive(value: false);
					component.Duration = 1f;
					component.Delay = 0f;
					component.Play(TweenBase.PlayDirection.Forward);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void SetSkipMode(bool activeSkipMode)
		{
			bool flag = isAutoTextMode;
			isSkipMode = activeSkipMode;
			ActiveAutoObject(flag || activeSkipMode);
			if (!isSkipMode)
			{
				return;
			}
			string text = words;
			if (text != null)
			{
				if (visibleWordLength > text.Length)
				{
					OnClick();
				}
			}
			else
			{
				OnClick();
			}
		}

		public void SetVisible(bool isVisible)
		{
			float alpha = rootCanvasGroup.alpha;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			if (!(global::System.Math.Abs(alpha - ((!isVisible) ? 0f : 1f)) < ((!(((!(global::System.BitConverter.Int32BitsToSingle(isVisible ? 1065353216 : 0) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.Math.Abs(alpha))))) ? global::System.Math.Abs(alpha) : ((!isVisible) ? 0f : 1f)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.BitConverter.Int32BitsToSingle(isVisible ? 1065353216 : 0) > global::System.BitConverter.Int32BitsToSingle(global::System.BitConverter.SingleToInt32Bits(global::System.Math.Abs(alpha))))) ? global::System.Math.Abs(alpha) : ((!isVisible) ? 0f : 1f)) * 1E-06f))))
			{
				if (gameObject.activeSelf)
				{
					PlayActive((!isVisible) ? 0f : 1f);
				}
				else
				{
					rootCanvasGroup.alpha = ((!isVisible) ? 0f : 1f);
				}
			}
		}

		private void PlayActive(float targetAlpha, float duration = 0.15f, global::System.Action onComplete = null)
		{
			global::DG.Tweening.Tweener tweener = activeTween;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Kill(complete: true);
			}
			gameObject.SetActive(value: true);
			rootCanvasGroup.alpha = 0f;
			activeTween = global::DG.Tweening.DOTween.To(() => rootCanvasGroup.alpha, OnUpdateCanvasA, targetAlpha, duration).SetEase(global::DG.Tweening.Ease.Linear).OnComplete(() =>
			{
				onComplete?.Invoke();
			});
			activeTween.Play();
		}

		private void OnUpdateCanvasA(float value)
		{
			rootCanvasGroup.alpha = value;
		}

		public void SetWindowAlpha(float alpha)
		{
			rootCanvasGroup.alpha = alpha;
		}

		

		private void UpdateMeshInfoCache()
		{
			global::TMPro.TMP_TextInfo textInfo = wordsLabel.textInfo;
			global::System.Collections.Generic.List<global::UnityEngine.Vector3[]> list = wordsMeshInfoCache;
			global::TMPro.TMP_MeshInfo[] meshInfo = textInfo.meshInfo;
			int num = list.Count;
			int num2 = meshInfo.Length;
			if (num < num2)
			{
				while (true)
				{
					wordsMeshInfoCache.Add(new global::UnityEngine.Vector3[512]);
					num2 = meshInfo.Length;
					if (num + 1 >= num2)
					{
						break;
					}
					num++;
				}
			}
			if (num2 < 1)
			{
				return;
			}
			int num3 = 0;
			long num4 = 0L;
			while (true)
			{
				if ((uint)num3 >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.List<global::UnityEngine.Vector3[]> list2 = wordsMeshInfoCache;
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Vector3[] vertices = meshInfo[(nint)num4].vertices;
				global::UnityEngine.Vector3[] array = list2[num3];
				int num5 = array.Length;
				int num6 = vertices.Length;
				if (num5 < num6)
				{
					array = new global::UnityEngine.Vector3[num6];
					wordsMeshInfoCache[num3] = array;
					num6 = vertices.Length;
				}
				global::System.Array.Copy(vertices, 0, array, 0, num6);
				num2 = meshInfo.Length;
				if (num3 + 1 >= num2)
				{
					break;
				}
				num4 = (uint)(num3 + 1);
				num3++;
			}
		}

		private void SetVisibleWords(int length)
		{
			global::TMPro.TMP_TextInfo textInfo = wordsLabel.textInfo;
			int characterCount = textInfo.characterCount;
			if (characterCount == 0)
			{
				return;
			}
			global::TMPro.TMP_MeshInfo[] meshInfo2;
			int num4;
			long num5;
			if (characterCount >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::TMPro.TMP_CharacterInfo[] characterInfo = textInfo.characterInfo;
					if (characterInfo[(nint)num].isVisible)
					{
						global::TMPro.TMP_MeshInfo[] meshInfo = textInfo.meshInfo;
						if (meshInfo == null)
						{
							throw new global::System.NullReferenceException();
						}
						int materialReferenceIndex = characterInfo[(nint)num].materialReferenceIndex;
						if ((uint)materialReferenceIndex >= (uint)meshInfo.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::System.Collections.Generic.List<global::UnityEngine.Vector3[]> list = wordsMeshInfoCache;
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						int vertexIndex = characterInfo[(nint)num].vertexIndex;
						global::UnityEngine.Vector3[] vertices = meshInfo[materialReferenceIndex].vertices;
						global::UnityEngine.Vector3[] array = list[materialReferenceIndex];
						long num2 = 0L;
						int num3 = vertexIndex;
						while (true)
						{
							float z;
							float y;
							float x;
							if (num < length)
							{
								if ((uint)((uint)vertexIndex + num2) >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)((uint)vertexIndex + num2) >= (uint)vertices.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								z = array[num3].z;
								y = array[num3].y;
								x = array[num3].x;
							}
							else
							{
								if ((uint)((uint)vertexIndex + num2) >= (uint)vertices.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								z = global::UnityEngine.Vector3.zero.z;
								y = global::UnityEngine.Vector3.zero.y;
								x = global::UnityEngine.Vector3.zero.x;
							}
							vertices[num3] = new global::UnityEngine.Vector3
							{
								x = x,
								y = y,
								z = z
							};
							if (num2 + 1L == 4L)
							{
								break;
							}
							num2++;
							num3++;
						}
						characterCount = textInfo.characterCount;
					}
					if (num + 1L >= characterCount)
					{
						break;
					}
					num++;
				}
				meshInfo2 = textInfo.meshInfo;
				num4 = 0;
				num5 = 0L;
			}
			else
			{
				meshInfo2 = textInfo.meshInfo;
				num4 = 0;
				num5 = 0L;
			}
			while (true)
			{
				int num6 = meshInfo2.Length;
				if (num4 >= num6)
				{
					return;
				}
				if ((uint)num4 >= (uint)num6)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Mesh mesh = meshInfo2[(nint)num5].mesh;
				if (mesh is null)
				{
					throw new global::System.NullReferenceException();
				}
				mesh.vertices = meshInfo2[(nint)num5].vertices;
				global::TMPro.TMP_MeshInfo[] meshInfo3 = textInfo.meshInfo;
				if ((uint)num4 >= (uint)meshInfo3.Length)
				{
					break;
				}
				wordsLabel.UpdateGeometry(meshInfo3[(nint)num5].mesh, num4);
				meshInfo2 = textInfo.meshInfo;
				num4++;
				num5++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void UpdateNameOutline()
		{
			if (nameOutlineLabel != null)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = nameLabel;
				nameOutlineLabel.text = customTextMesh.text;
			}
		}

		private void UpdateWordsOutline()
		{
			if (wordsOutlineLabel != null)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh = wordsLabel;
				wordsOutlineLabel.text = customTextMesh.text;
			}
		}
	}
}
