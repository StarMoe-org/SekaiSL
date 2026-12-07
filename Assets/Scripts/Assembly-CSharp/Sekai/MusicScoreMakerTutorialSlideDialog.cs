using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class MusicScoreMakerTutorialSlideDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonEnter;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonLong;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonCopy;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonBpm;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonError;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _buttonFaq;

		private const string FAQ_URL = "faq/index.html#scoremaker";

		private void Start()
		{
			SetupTopicButtons();
		}

		private void SetupTopicButtons()
		{
			if (_buttonEnter != null)
			{
				_buttonEnter.RemoveAllAndAddListener(() =>
				{
					ShowTutorialSlide("enter");
				});
			}
			if (_buttonLong != null)
			{
				_buttonLong.RemoveAllAndAddListener(() =>
				{
					ShowTutorialSlide("long");
				});
			}
			if (_buttonCopy != null)
			{
				_buttonCopy.RemoveAllAndAddListener(() =>
				{
					ShowTutorialSlide("copy");
				});
			}
			if (_buttonBpm != null)
			{
				_buttonBpm.RemoveAllAndAddListener(() =>
				{
					ShowTutorialSlide("bpm");
				});
			}
			if (_buttonError != null)
			{
				_buttonError.RemoveAllAndAddListener(() =>
				{
					ShowTutorialSlide("error");
				});
			}
			if (_buttonFaq != null)
			{
				_buttonFaq.RemoveAllAndAddListener(OnClickFaq);
			}
		}

		private void DisposeTopicButtons()
		{
			if (_buttonEnter != null)
			{
				_buttonEnter.RemoveAllListeners();
			}
			if (_buttonLong != null)
			{
				_buttonLong.RemoveAllListeners();
			}
			if (_buttonCopy != null)
			{
				_buttonCopy.RemoveAllListeners();
			}
			if (_buttonBpm != null)
			{
				_buttonBpm.RemoveAllListeners();
			}
			if (_buttonError != null)
			{
				_buttonError.RemoveAllListeners();
			}
			if (_buttonFaq != null)
			{
				_buttonFaq.RemoveAllListeners();
			}
		}

		private void OnClickFaq()
		{
			global::UnityEngine.Application.OpenURL(EnvironmentConfig.SekaiWebDomain + "faq/index.html#scoremaker");
		}

		private void ShowTutorialSlide(string topicKey)
		{
			string ruleSlideType = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerRuleSlideTutorialUtility.GetRuleSlideType(topicKey);
			if (!string.IsNullOrEmpty(ruleSlideType))
			{
				TutorialUtility.ShowTutorialSlideByType(ruleSlideType, null, ignoreTopic: true);
			}
		}

		public static MusicScoreMakerTutorialSlideDialog Show()
		{
			return ScreenManager.Instance.Show1ButtonDialog<MusicScoreMakerTutorialSlideDialog>(DialogType.MusicScoreMakerTutorialSlideDialog, "WORD_MUSIC_SCORE_MAKER_HOW_TO_USE", string.Empty, "WORD_CLOSE", null);
		}

		public override void Close()
		{
			base.Close();
			DisposeTopicButtons();
		}
	}
}
