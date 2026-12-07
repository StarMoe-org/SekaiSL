using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class BookMarkRenameDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private EditBookMarkNameView editBookMarkNameView;

		public override bool EnableBlur => false;

		public void Setup(string scenarioText, global::System.Action<string, global::Sekai.BookmarkNameEditStatusType> onClickOk)
		{
			editBookMarkNameView.Setup(scenarioText);
			positiveButton.RemoveAllAndAddListener(() =>
			{
				EditBookMarkNameView editBookMarkNameView = this.editBookMarkNameView;
				BookmarkNameEditStatusType arg;
				if (scenarioText.Contains(editBookMarkNameView.Value))
				{
					arg = BookmarkNameEditStatusType.none;
				}
				else
				{
					if (NGWordChecker.CheckNGWords(this.editBookMarkNameView.Value))
					{
						NGWordChecker.ShowNGWordSubWindow();
						return;
					}
					arg = BookmarkNameEditStatusType.edit;
				}
				onClickOk?.Invoke(this.editBookMarkNameView.Value, arg);
				Close();
			});
		}
	}
}
