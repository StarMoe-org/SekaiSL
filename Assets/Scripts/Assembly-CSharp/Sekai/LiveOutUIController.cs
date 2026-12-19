using System;
using System.Collections.Generic;
using CP;

using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LiveOutUIController
	{
		private const string PREFAB_PATH = "Live/UI/LiveOutUI";

		private const string BUTTON_KEY_CANCEL = "Cancel";

		private const string BUTTON_KEY_RETRY = "Retry";

		private const string BUTTON_KEY_RESUME = "Resume";

		private global::UnityEngine.GameObject uiPrefab;

		private global::UnityEngine.GameObject uiRootObject;

		private ScreenManager screenManager;

		private LivePlayMode livePlayMode;

		private global::UnityEngine.Camera baseCamera;

		

		private bool ExistsInstance => uiRootObject != null;

		public void Initialize(LivePlayMode playMode, global::UnityEngine.Camera baseCamera)
		{
			uiPrefab = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Live/UI/LiveOutUI");
			uiRootObject = null;
			screenManager = null;
			
			this.baseCamera = baseCamera;
			livePlayMode = playMode;
		}

		private void Instantiate()
		{
			uiRootObject = global::CP.GameObjectUtility.Instantiate(uiPrefab, null, "LiveOutUI");
			screenManager = uiRootObject.GetComponent<ScreenManager>();
			ScreenManager.SetupInstance(screenManager);
			ScreenManager.Instance.SetBaseCamera(baseCamera);
		}

		public void InstantiateIfNeeded()
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
		}

		public void ShowTutorialDialog(global::System.Action onFinished)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			
		}

		public void ShowSkipDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_LIVE_SKIP_TITLE", "MSG_LIVE_SKIP_BODY", "WORD_DECIDE", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public void ShowPauseDialog(global::System.Action onClickResume, global::System.Action onClickCancel, global::System.Action onClickRetry)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("Cancel", onClickCancel);
			dictionary.Add("Retry", onClickRetry);
			dictionary.Add("Resume", onClickResume);
			ScreenManager.Instance.ShowMultiButtonDialog<LivePauseDialog>(DialogType.LivePauseDialog, dictionary, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public void ShowMusicScoreMakerTestPlayPauseDialog(global::System.Action onClickResume, global::System.Action onClickReturnToEditor, global::System.Action onClickRetry)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("Cancel", onClickReturnToEditor);
			dictionary.Add("Retry", onClickRetry);
			dictionary.Add("Resume", onClickResume);
			ScreenManager.Instance.ShowMultiButtonDialog<global::Sekai.MusicScoreMaker.Ingame.UI.MusicScoreMakerTestPlayPauseDialog>(DialogType.MusicScoreMakerTestPlayPauseDialog, dictionary, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public void ShowMusicScoreMakerFullComboCheckPauseDialog(global::System.Action onClickResume, global::System.Action onClickReturnToEditor, global::System.Action onClickRetry)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Retry", "WORD_RETRY");
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary2.Add("Cancel", onClickReturnToEditor);
			dictionary2.Add("Retry", onClickRetry);
			dictionary2.Add("Resume", onClickResume);
			
		}

		public void ShowMusicScoreMakerTestPlayFinishDialog(global::System.Action onClickRetry, global::System.Action onClickFinish)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, null, "MSG_MUSIC_SCORE_MAKER_TEST_PLAY_FINISH", "WORD_MUSIC_SCORE_MAKER_FINISH", "WORD_MUSIC_SCORE_MAKER_RETRY", onClickFinish, onClickRetry, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false);
		}

		public void ShowMusicScoreMakerFullComboSuccessDialog(global::System.Action onClickReturnToEditor, global::System.Action onClickRetry, global::System.Action onClickProceedToPublish)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Cancel", "WORD_MUSIC_SCORE_MAKER_RETURN_TO_EDITOR");
			dictionary.Add("Retry", "WORD_MUSIC_SCORE_MAKER_PLAY_AGAIN");
			dictionary.Add("Resume", "WORD_MUSIC_SCORE_MAKER_SET_POST_INFO");
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary2.Add("Cancel", onClickReturnToEditor);
			dictionary2.Add("Retry", onClickRetry);
			dictionary2.Add("Resume", onClickProceedToPublish);
			
		}

		public void ShowMusicScoreMakerFullComboFailedDialog(global::System.Action onClickReturnToEditor, global::System.Action onClickRetry)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Cancel", "WORD_MUSIC_SCORE_MAKER_RETURN_TO_EDITOR");
			dictionary.Add("Retry", "WORD_RETRY");
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary2.Add("Cancel", onClickReturnToEditor);
			dictionary2.Add("Retry", onClickRetry);
			
			
		}

		public void ShowConsecutiveAutoLivePauseDialog(global::System.Action onClickResume, global::System.Action onClickCancel)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			
		}

		public void ShowConfirmRetryDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_RETRY", "MSG_PAUSE_LIVE_RETRY", "WORD_RETRY", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public void ShowConfirmRetireDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ABORT", "MSG_PAUSE_LIVE_ABORT", "WORD_ABORT", "WORD_CANCEL", onClickOK, onClickCancel);
		}

		public void ShowConsecutiveAutoLiveConfirmRetireDialog(global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_ABORT", "MSG_PAUSE_LIVE_ABORT", "WORD_HOME_BACK", "WORD_RETURN_LIVE", onClickOK, onClickCancel);
		}

		public void ShowFailedDialog(global::System.Action onClickOK, global::System.Action onClickCancel, global::System.Action onClickRetry, LiveTournamentMode tournamentMode = LiveTournamentMode.None)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary.Add("Abort", onClickCancel);
			dictionary.Add("Retry", onClickRetry);
			dictionary.Add("Continue", onClickOK);
			ScreenManager.Instance.ShowMultiButtonDialog<LiveFailedDialog>(DialogType.LiveFailedDialog, dictionary, DisplayLayerType.Layer_Dialog, DialogSize.Manual, allowCloseExternal: false).Setup(tournamentMode);
		}

		public void ShowMusicVideoPauseDialog(MusicVideoFromEnter musicVideoFromEnter, global::System.Action onClickOK, global::System.Action onClickCancel, global::System.Action onClickClose)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			string value;
			switch (musicVideoFromEnter)
			{
			case MusicVideoFromEnter.MusicVideoSelect:
				value = "WORD_BREAK";
				break;
			default:
				value = string.Empty;
				global::CP.LogUtility.LogError($"MusicVideoFromEnter : {musicVideoFromEnter}");
				break;
			case MusicVideoFromEnter.Scenario:
				value = "WORD_SKIP";
				break;
			}
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Decide", "WORD_RETURN_MV");
			dictionary.Add("Cancel", value);
			global::System.Collections.Generic.Dictionary<string, global::System.Action> dictionary2 = new global::System.Collections.Generic.Dictionary<string, global::System.Action>();
			dictionary2.Add("Decide", () =>
			{
				onClickOK?.Invoke();
			});
			dictionary2.Add("Cancel", () =>
			{
				onClickCancel?.Invoke();
			});
			dictionary2.Add("Close", () =>
			{
				onClickClose?.Invoke();
			});
			ScreenManager.Instance.ShowMultiButtonDialog<MusicVideoPoseDialog>(DialogType.MusicVideoPoseDialog, "MSG_PAUSE_MV", dictionary, dictionary2).SetOnCloseExternal(onClickClose);
		}

		public void ShowMultiLiveWaitingDialog()
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			
		}

		public void CloseMultiLiveWaitingDialog()
		{
			
		}

		public void ShowDisconnectDialog(global::System.Action onClickOK)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_DISCONNECT", "MSG_MULTIPLAY_ERROR_DISCONNECT_HOME", "WORD_OK", onClickOK);
		}

		public void ShowLoseByDisconnectDialog(global::System.Action onClickOk)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			
		}

		public void PlayLiveTransition(global::System.Action onFinished)
		{
			if (!ExistsInstance)
			{
				Instantiate();
			}
			UIUtility.PlayLiveTransition(LiveTransitioner.TransitionType.VirtualArea, onFinished);
		}

		public void Destroy()
		{
			UnityEngine.Object.Destroy(uiRootObject);
			uiRootObject = null;
			screenManager = null;
		}
	}
}
