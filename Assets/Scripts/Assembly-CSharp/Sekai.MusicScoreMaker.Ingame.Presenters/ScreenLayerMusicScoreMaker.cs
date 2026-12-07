using System;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.MusicScoreMaker.Ingame.Views;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Presenters
{
	public class ScreenLayerMusicScoreMaker : global::Sekai.ScreenLayer
	{
		public class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public int musicId;

			public string difficulty;

			public int vocalId;

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public string baseMusicScoreId;

			public int baseMusicDifficultyId = -1;

			public global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData MusicScoreMakerData;

			public long FocusTicks { get; set; }

			public int QuantizeDivision { get; set; }

			public global::Sekai.MenuScreenType FromScreenType { get; set; }

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public string LastSavedDataHash { get; set; }

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public string LastAutoSavedDataHash { get; set; }

			public bool IsReturnFromTestPlay { get; set; }

			public int LastSavedDraftSlotNo { get; set; } = -1;

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public global::Sekai.ApiData.UserCustomMusicScoreDraft LastSavedDraft { get; set; }

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public string FullComboDataHash { get; set; }

			[global::JetBrains.Annotations.CanBeNullAttribute]
			public string MusicScoreDataHashAtTestPlay { get; set; }

			public bool IsFromFullComboCheck { get; set; }

			public bool IsAllNotesIncludedInTestPlay { get; set; }

			public bool ShouldProceedToPublish { get; set; }

			public float CurrentMusicScoreScale { get; set; } = 1f;

			public global::System.Action<global::System.Action, global::System.Action> FinishTransitionCallback { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView _MusicScoreMakerView;

		private MusicScoreMakerPresenter _presenter;

		private global::System.Threading.CancellationTokenSource _setupCts;

		private bool _isSetupComplete;

		private bool _hasBootError;

		private BootArg _bootArg;

		public bool IsSetupComplete => _isSetupComplete;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Back)
			{
				ScreenBootDone();
				return;
			}
			if (bootArg != null)
			{
				_bootArg = bootArg as BootArg;
				if (bootArg is BootArg)
				{
					BootArg bootArg2 = bootArg as BootArg;
				}
			}
			OnBootAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnBootAsync()
		{
			try
			{
				await Setup();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				global::Sekai.MusicScoreMaker.Ingame.Views.MusicScoreMakerView musicScoreMakerView = _MusicScoreMakerView;
				_hasBootError = true;
				musicScoreMakerView.gameObject.SetActive(value: false);
				global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_ERROR", "MSG_DOWNLOAD_ERROR", "WORD_OK", () =>
				{
					global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame();
				}, global::Sekai.DisplayLayerType.Layer_Overlay);
			}
			finally
			{
				ScreenBootDone();
			}
		}

		protected override void OnInitComponent()
		{
			if (_hasBootError)
			{
				return;
			}
			if (ScreenInsertDirection == global::Sekai.ScreenLayer.InsertDirection.Back)
			{
				_MusicScoreMakerView.ReactivatePreviewAfterTransition();
				if (global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent, bool>(new global::Sekai.MusicScoreMaker.Ingame.Events.IsMusicPlayingEvent()))
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.PauseMusicEvent());
				}
				return;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Publish(new global::Sekai.MusicScoreMaker.Ingame.Events.RefreshMusicScoreEvent());
			BootArg bootArg = _bootArg;
			if (bootArg != null)
			{
				if (bootArg.FromScreenType != global::Sekai.MenuScreenType.MusicScoreMakerLoad)
				{
					base.OnInitComponent();
					return;
				}
				global::Sekai.DialogUtility.ShowCommonSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MUSIC_SCORE_MAKER_LOAD_COMPLETED"));
			}
			base.OnInitComponent();
		}

		protected override void OnExitScene()
		{
			base.OnExitScene();
			_presenter?.ExecuteAutoSaveMusicScore();
			Dispose();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Setup()
		{
			bool shouldShowPreviewStartDialog = default;
			global::Sekai.MenuScreenType fromScreenType = default;
			_isSetupComplete = false;
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _setupCts);
			BootArg bootArg = _bootArg;
			string baseMusicScoreId;
			int baseMusicDifficultyId;
			if (bootArg != null)
			{
				baseMusicScoreId = bootArg.baseMusicScoreId;
				baseMusicDifficultyId = bootArg.baseMusicDifficultyId;
			}
			else
			{
				baseMusicScoreId = null;
				baseMusicDifficultyId = -1;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = new global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel(baseMusicScoreId, baseMusicDifficultyId);
			_presenter = await MusicScoreMakerPresenter.Create(model, _MusicScoreMakerView, _setupCts.Token, _bootArg?.FinishTransitionCallback);
			BootArg bootArg2 = _bootArg;
			if (bootArg2 != null)
			{
				int quantizeDivision = bootArg2.QuantizeDivision;
				if (quantizeDivision >= 1)
				{
					_presenter.RestoreQuantizeDivision(quantizeDivision);
					bootArg2 = _bootArg;
					if (bootArg2 == null)
					{
						goto IL_0364;
					}
				}
				int lastSavedDraftSlotNo = bootArg2.LastSavedDraftSlotNo;
				if (lastSavedDraftSlotNo >= 1)
				{
					global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel musicScoreMakerModel = model;
					musicScoreMakerModel.LastSavedDraftSlotNo = lastSavedDraftSlotNo;
					musicScoreMakerModel.LastSavedDraft = bootArg2.LastSavedDraft;
				}
			}
			goto IL_0364;
			IL_04e6:
			global::System.Threading.CancellationTokenSource setupCts = _setupCts;
			await _presenter.Setup(fromScreenType, setupCts.Token);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _setupCts);
			_isSetupComplete = true;
			return;
			IL_0364:
			await CreateMusicScore(_setupCts.Token);
			BootArg bootArg3 = _bootArg;
			if (bootArg3 != null)
			{
				bool flag = bootArg3.IsReturnFromTestPlay;
				if (flag)
				{
					flag = bootArg3.ShouldProceedToPublish;
				}
				shouldShowPreviewStartDialog = flag;
				if (shouldShowPreviewStartDialog)
				{
					bootArg3.ShouldProceedToPublish = false;
				}
				else if (bootArg3 == null)
				{
					fromScreenType = global::Sekai.MenuScreenType.Home;
					goto IL_04e6;
				}
				fromScreenType = bootArg3.FromScreenType;
				goto IL_04e6;
			}
			shouldShowPreviewStartDialog = false;
			fromScreenType = global::Sekai.MenuScreenType.Home;
			goto IL_04e6;
		}

		private async global::Cysharp.Threading.Tasks.UniTask CreateMusicScore(global::System.Threading.CancellationToken token)
		{
			BootArg bootArg = _bootArg;
			if (bootArg != null)
			{
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = bootArg.MusicScoreMakerData;
				MusicScoreMakerPresenter presenter = _presenter;
				int musicId = bootArg.musicId;
				string difficulty = bootArg.difficulty;
				int vocalId = bootArg.vocalId;
				if (musicScoreMakerData != null)
				{
					await presenter.CreateMusicScore(musicId, difficulty, vocalId, musicScoreMakerData, bootArg.FocusTicks, token);
					BootArg bootArg2 = _bootArg;
					if (bootArg2.IsReturnFromTestPlay)
					{
						_presenter.Model.SetSavedDataHash(bootArg2.LastSavedDataHash);
						MusicScoreMakerPresenter presenter2 = _presenter;
						BootArg bootArg3 = _bootArg;
						presenter2.Model.SetAutoSavedDataHash(bootArg3.LastAutoSavedDataHash);
						BootArg bootArg4 = _bootArg;
						int num = ((bootArg4.IsFromFullComboCheck || bootArg4.IsAllNotesIncludedInTestPlay) ? 1 : 0);
						_presenter.Model.SetFullComboDataHash(bootArg4.FullComboDataHash, num != 0);
						MusicScoreMakerPresenter presenter3 = _presenter;
						BootArg bootArg5 = _bootArg;
						if (bootArg5 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerModel model = presenter3.Model;
						if (model == null)
						{
							throw new global::System.NullReferenceException();
						}
						model.CurrentMusicScoreScale = bootArg5.CurrentMusicScoreScale;
					}
				}
				else
				{
					await presenter.CreateMusicScore(musicId, difficulty, vocalId, token);
				}
			}
			else
			{
				global::CP.LogUtility.LogError("_bootArgがnullです. 仮でmusicId:1のmasterをセットします.");
				await _presenter.CreateMusicScore(1, "master", 1, token);
			}
		}

		private void Dispose()
		{
			_MusicScoreMakerView.Dispose();
			_presenter?.Dispose();
		}
	}
}
