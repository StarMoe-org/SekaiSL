using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerOperationMessage : ScreenLayer
	{
		public enum ViewType
		{
			lobby,
			live
		}

		public class MessageProgress
		{
			public int LoopCount { get; set; }

			public int OriginalLoopCount { get; set; }

			public string Message { get; set; }

			public bool Equals(string message, int loopCount)
			{
				if (Message == message)
				{
					if (OriginalLoopCount != loopCount)
					{
						return false;
					}
					return true;
				}
				return false;
			}

			public void Setup(string message, int loopCount)
			{
				Message = message;
				OriginalLoopCount = loopCount;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3[] positions;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsMarquee marquee;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject messageContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh messageText;

		private global::System.Collections.IEnumerator timerCotoutine;

		private MessageProgress messageProgress = new MessageProgress();

		public bool IsActive => messageContent.activeSelf;

		public string Message => messageProgress.Message;

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
			Finish();
		}

		protected override void OnInitComponent()
		{
		}

		private void Setup(string message, ViewType viewType)
		{
			global::UnityEngine.Transform transform = messageContent.transform;
			global::UnityEngine.Vector3[] array = positions;
			if ((uint)viewType >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (transform is null)
			{
				throw new global::System.NullReferenceException();
			}
			if (!(transform is global::UnityEngine.RectTransform))
			{
				throw new global::System.InvalidCastException();
			}
			global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
			float x = array[(int)viewType].x;
			float y = array[(int)viewType].y;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = y
			};
			global::CP.SystemUtility.StopCoroutine(this, timerCotoutine);
			messageContent.SetActive(value: true);
			messageText.text = message;
			global::UnityEngine.Transform transform2 = messageText.transform;
			global::UnityEngine.RectTransform rectTransform2 = ((transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform));
			float preferredWidth = messageText.preferredWidth;
			global::UnityEngine.Vector2 sizeDelta = rectTransform2.sizeDelta;
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth,
				y = sizeDelta.y
			};
			marquee.Init();
			marquee.OnCompleted = null;
		}

		public void Setup(string message, int loopCount, ViewType viewType)
		{
			LoadCache();
			Setup(message, viewType);
			MessageProgress messageProgress = this.messageProgress;
			int num;
			if (messageProgress.Message == message)
			{
				if (messageProgress.OriginalLoopCount != loopCount)
				{
					MessageProgress messageProgress2 = this.messageProgress;
					messageProgress2.Message = message;
					messageProgress2.OriginalLoopCount = loopCount;
					num = loopCount;
				}
				else
				{
					MessageProgress messageProgress3 = this.messageProgress;
					num = messageProgress3.LoopCount;
					messageProgress3.Message = message;
					messageProgress3.OriginalLoopCount = loopCount;
				}
			}
			else
			{
				MessageProgress messageProgress2 = this.messageProgress;
				messageProgress2.Message = message;
				messageProgress2.OriginalLoopCount = loopCount;
				num = loopCount;
			}
			SetLoop(num);
			SaveCache();
			MessageProgress messageProgress4 = this.messageProgress;
			if (messageProgress4 == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (num <= 0 && messageProgress4.OriginalLoopCount >= 1)
			{
				Finish();
			}
		}

		private void SetLoop(int loopCount)
		{
			messageProgress.LoopCount = loopCount;
			global::Sekai.UI.UIPartsMarquee uIPartsMarquee = marquee;
			if (loopCount > 0)
			{
				uIPartsMarquee.OnCompleted = () =>
				{
					MessageProgress messageProgress = this.messageProgress;
					messageProgress.LoopCount += -1;
					SaveCache();
					if (this.messageProgress.LoopCount <= 0)
					{
						Finish();
					}
				};
			}
			else
			{
				uIPartsMarquee.OnCompleted = null;
			}
		}

		public void Finish()
		{
			marquee.OnCompleted = null;
			messageContent.SetActive(value: false);
		}

		private global::System.Collections.IEnumerator ShowTimer(float time)
		{
			yield return global::CP.SystemUtility.WaitForSeconds(time);
			Finish();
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

		private void LoadCache()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.TryGetTemporaryCache<MessageProgress>(TemporaryCacheKey.STREAMING_LIVE_OPERATION_TEXT_DATA, out this.messageProgress))
			{
				this.messageProgress = new MessageProgress();
				MessageProgress messageProgress = this.messageProgress;
				messageProgress.Message = string.Empty;
				messageProgress.OriginalLoopCount = 0;
			}
		}

		private void SaveCache()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddTemporaryCache(TemporaryCacheKey.STREAMING_LIVE_OPERATION_TEXT_DATA, messageProgress);
		}
	}
}
