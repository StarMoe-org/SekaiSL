using System;
using System.Collections;
using System.Text;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UITextTypingPlayer : global::UnityEngine.MonoBehaviour
	{
		public enum State
		{
			Ready,
			Play
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh target;

		[global::UnityEngine.SerializeField]
		private float startDelay;

		[global::UnityEngine.SerializeField]
		private float interval = 0.1f;

		[global::UnityEngine.SerializeField]
		private int wordStepCount = 1;

		private string bodyText;

		private global::System.Action onFinished;

		private global::System.Collections.IEnumerator playCoroutine;

		private global::UnityEngine.MonoBehaviour executor;

		public State CurrentState { get; private set; }

		public float Interval
		{
			get
			{
				return interval;
			}
			set
			{
				interval = value;
			}
		}

		public int WordStepCount
		{
			get
			{
				return wordStepCount;
			}
			set
			{
				wordStepCount = value;
			}
		}

		public float StartDelay
		{
			get
			{
				return startDelay;
			}
			set
			{
				startDelay = value;
			}
		}

		public global::Sekai.UI.CustomTextMesh CustomText => target;

		private void AttachTarget()
		{
			if (!(target != null))
			{
				target = GetComponent<global::Sekai.UI.CustomTextMesh>();
			}
		}

		private void Awake()
		{
			AttachTarget();
			CurrentState = State.Ready;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			target.text = string.Empty;
		}

		public void Play(string text, global::System.Action onFinished = null)
		{
			executor = ScreenManager.Instance;
			global::CP.SystemUtility.StopCoroutine(executor, playCoroutine);
			playCoroutine = PlayCore(text, onFinished);
			executor.StartCoroutine(playCoroutine);
		}

		public void Play(global::UnityEngine.MonoBehaviour executor, string text, global::System.Action onFinished = null)
		{
			this.executor = executor;
			global::CP.SystemUtility.StopCoroutine(executor, playCoroutine);
			playCoroutine = PlayCore(text, onFinished);
			executor.StartCoroutine(playCoroutine);
		}

		public global::System.Collections.IEnumerator PlayCore(string text, global::System.Action onFinished = null)
		{
			AttachTarget();
			CurrentState = State.Play;
			bodyText = text;
			int showCount = 0;
			float duration = startDelay;
			yield return executor.StartCoroutine(global::CP.SystemUtility.WaitForSeconds(duration));
			global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder();
			while (true)
			{
				string text2 = target.text;
				string text3 = bodyText;
				if (text2.Length == text3.Length)
				{
					break;
				}
				float num = 0f;
				while (num < interval)
				{
					float waitTime = num + global::UnityEngine.Time.deltaTime;
					yield return null;
					num = waitTime;
				}
				int num2 = showCount;
				int num3 = wordStepCount;
				string text4 = bodyText;
				int length = text4.Length;
				int num4;
				int num5;
				if (num3 + num2 < length)
				{
					sb.Append(text4, num2, num3);
					num4 = showCount;
					num5 = wordStepCount;
				}
				else
				{
					sb.Append(text4, num2, length - num2);
					num5 = showCount;
					num4 = length - num2;
				}
				global::System.Text.StringBuilder stringBuilder = sb;
				showCount = num5 + num4;
				target.text = stringBuilder.ToString();
				yield return null;
			}
			CurrentState = State.Ready;
			onFinished?.Invoke();
			playCoroutine = null;
		}
	}
}
