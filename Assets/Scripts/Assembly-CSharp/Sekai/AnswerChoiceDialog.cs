using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AnswerChoiceDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> answerTexts;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomButton> answerButtons;

		private int choiceCount;

		public global::System.Action<int> OnAnswer { get; set; }

		public int SelectableAnswerCount => answerButtons.Count;

		public override bool EnableBlur => false;

		public void Setup(string[] answers, global::System.Action<int> onAnswer)
		{
			OnAnswer = onAnswer;
			if ((choiceCount = answers.Length) < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> list = answerTexts;
				if (num >= list.Count || num >= answerButtons.Count)
				{
					break;
				}
				int answerIndex = num2;
				global::Sekai.UI.CustomTextMesh customTextMesh = list[num2];
				if ((uint)num >= (uint)answers.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				customTextMesh.text = answers[(nint)num];
				answerButtons[num2].onClick.RemoveAllListeners();
				answerButtons[num2].onClick.AddListener(() =>
				{
					AnswerAt(answerIndex);
				});
				if (num + 1L >= choiceCount)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		private void OnClick(int answerIndex)
		{
			AnswerAt(answerIndex);
		}

		public void AnswerAt(int answerIndex)
		{
			Close();
			OnAnswer?.Invoke(answerIndex);
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_CHOICES_DECIDE");
		}

		protected override void OnHardwareBackKeyProcess()
		{
		}
	}
}
