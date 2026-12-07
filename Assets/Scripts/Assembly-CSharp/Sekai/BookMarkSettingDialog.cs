using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BookMarkSettingDialog : Common2ButtonDialog
	{
		private const int MaxTextLength = 20;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton bookMarkListButton;

		[global::UnityEngine.SerializeField]
		private EditBookMarkNameView editBookMarkNameView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject limitBookMarkNumTextObj;

		public override bool EnableBlur => false;

		public void Setup(global::System.Action<string, global::Sekai.BookmarkNameEditStatusType> onTapCreateBookMark, global::System.Action onTapBookMarkListButton, string scenarioText, bool enabledCreateBookMark)
		{
			scenarioText = scenarioText.Replace("\n", "");
			string text = scenarioText;
			if (text.Length >= 21)
			{
				scenarioText = text.Remove(19);
				scenarioText += WordingManager.Get("WORD_THREE_POINT_LEADER");
			}
			editBookMarkNameView.Setup(scenarioText);
			limitBookMarkNumTextObj.SetActive(!enabledCreateBookMark);
			positiveButton.enabled = enabledCreateBookMark;
			bookMarkListButton.RemoveAllAndAddListener(() =>
			{
				Close();
				onTapBookMarkListButton?.Invoke();
			});
			positiveButton.RemoveAllAndAddListener(() =>
			{
				BookmarkNameEditStatusType type = BookmarkNameEditStatusType.none;
				EditBookMarkNameView editBookMarkNameView = this.editBookMarkNameView;
				if (!scenarioText.Contains(editBookMarkNameView.Value))
				{
					type = BookmarkNameEditStatusType.edit;
					if (NGWordChecker.CheckNGWords(this.editBookMarkNameView.Value))
					{
						NGWordChecker.ShowNGWordSubWindow();
						return;
					}
				}
				OnClose += () =>
				{
					onTapCreateBookMark?.Invoke(this.editBookMarkNameView.Value, type);
				};
				Close();
			});
		}
	}
}
