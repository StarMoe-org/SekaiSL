using System;
using CP;
using Sekai.StoryFavorite;
using UnityEngine;

namespace Sekai
{
	public class StoryOutLineDialog : Common2ButtonDialog
	{
		public sealed class ViewData
		{
			

			public string Outline { get; set; }
		}

		private const string DIALOG_TITLE_WORDING_KEY = "WORD_STORY_INTRODUCTION";

		

		public static StoryOutLineDialog Create(global::System.Action onClickOK)
		{
			return ScreenManager.Instance.Show2ButtonDialog<StoryOutLineDialog>(DialogType.StoryOutLineDialog, "WORD_STORY_INTRODUCTION", null, "WORD_GO_STORY", "WORD_CLOSE", onClickOK, null);
		}

		public void Setup(ViewData viewData)
		{
			
			
			messageBodyTextMesh.SetText(viewData.Outline);
			positiveButton.gameObject.SetActive(IsShowPositiveButton());
		}

		private bool IsShowPositiveButton()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene != SceneManager.Scene.SuperVirtualLiveLobby)
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.CurrentScene == SceneManager.Scene.Mysekai)
				{
					return false;
				}
				
				
				return true;
			}
			return false;
		}
	}
}
