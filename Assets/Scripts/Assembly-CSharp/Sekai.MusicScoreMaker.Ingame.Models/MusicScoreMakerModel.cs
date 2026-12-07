using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Live;
using Sekai.MusicScoreMaker.Common;
using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public class MusicScoreMakerModel
	{
		private const long SCORE_TICK_MARGIN = 480L;

		private const int DEFAULT_QUANTIZE_DIVISION = 16;

		private const float NOTE_CHANGE_RATE_THRESHOLD_FALLBACK = 0.05f;

		private const int NOTE_TICKS_TOLERANCE_FALLBACK = 60;

		public static readonly int LaneCount = 12;

		public static readonly int LaneCountMinus1 = 11;

		public global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ToolType SelectedToolType;

		public global::Sekai.Live.NoteCategory SelectedNoteCategory;

		public global::Sekai.Live.NoteType SelectedNoteType;

		public global::Sekai.Live.NoteDirection SelectedNoteDirection;

		public global::Sekai.Live.NoteLineType SelectedNoteLineType;

		public bool SelectedIsSkip;

		public bool IsNoteDataSelected;

		public float SelectedMusicScoreBarIndex;

		private MusicScoreEventType? _CurrentEventSettingType;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private string _fullComboDataHash;

		private bool _hasConfirmedEditAfterFullCombo;

		public MusicScoreMakerData MusicScoreMakerData;

		private string _lastSavedDataHash;

		private string _lastAutoSavedDataHash;

		public global::Sekai.Live.LiveBundleBuildData LiveBundleBuildData;

		public long QuantizeTicks { get; set; } = 120L;

		public int QuantizeDivision { get; private set; } = 16;

		public QuantizeSettings.QuantizeType QuantizeType { get; set; }

		public float QuantizeStrength { get; set; } = 1f;

		public int LastNoteWidth = 2;

		public const int DEFAULT_LAST_NOTE_WIDTH = 2;

		public float CurrentMusicScoreScale = 1f;

		public float PreviousMusicScoreScale = 1f;

		public const long InputStartTicksDefault = long.MinValue;

		public long FocusTicks { get; set; }

		public bool IsEventSettingMode { get; set; }

		public MusicScoreEventType? CurrentEventSettingType
		{
			get
			{
				return _CurrentEventSettingType;
			}
			set
			{
				_CurrentEventSettingType = value;
			}
		}

		public MusicScoreEventType? SelectedEventSettingModeType { get; set; }

		public bool IsFullComboCleared
		{
			get
			{
				if (!string.IsNullOrEmpty(_fullComboDataHash))
				{
					string text = SerializeNotesAndEventsForFullComboHash();
					if (string.IsNullOrEmpty(text))
					{
						return false;
					}
					return ComputeHash(text) == _fullComboDataHash;
				}
				return false;
			}
		}

		public bool HasConfirmedEditAfterFullCombo => _hasConfirmedEditAfterFullCombo;

		public long InputStartTicks { get; set; } = long.MinValue;

		public string LastSelectFile { get; set; }

		public int MusicId
		{
			get
			{
				return MusicScoreMakerData?.MusicId ?? 0;
			}
			set
			{
				MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
				if (musicScoreMakerData != null)
				{
					musicScoreMakerData.MusicId = value;
				}
			}
		}

		public string Difficulty { get; set; }

		public int VocalId { get; set; }

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string BaseMusicScoreId { get; set; }

		public int BaseMusicDifficultyId { get; set; }

		public int LastSavedDraftSlotNo { get; set; } = -1;

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public global::Sekai.ApiData.UserCustomMusicScoreDraft LastSavedDraft { get; set; }

		public float CurrentMusicTime { get; set; }

		public long MusicLength { get; set; }

		public int MasterMusicSec { get; set; }

		public int ComboCountMinimum { get; private set; }

		public float TimingAdjust { get; set; }

		public float FillerSec { get; set; }

		public string AssetbundleName { get; set; }

		public long MusicScoreTicksMax
		{
			get
			{
				long val = ComputeMaxTicksBasedOnAudioDuration();
				MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
				long num = global::System.Math.Max(val, (musicScoreMakerData == null) ? 480L : (musicScoreMakerData.GetMaxTicks() + 480L));
				return num & ~((long)((ulong)num >> 63 << 63) >> 63);
			}
		}

		public global::Sekai.LiveSettingData LiveSettings { get; set; }

		public bool IsMusicPlaying { get; set; }

		public bool AreaSelectMode { get; set; }

		public bool RemoveMode { get; set; }

		public bool CriticalFilterEnabled { get; set; }

		public bool IsEditRestricted { get; set; }

		public bool IsBasedOnOfficialScore => !string.IsNullOrEmpty(ResolveDifficultyForOfficialComparison());

		public bool IsBasedOnCustomScore => !string.IsNullOrEmpty(BaseMusicScoreId);

		public bool HasBaseScore
		{
			get
			{
				if (string.IsNullOrEmpty(BaseMusicScoreId))
				{
					return !string.IsNullOrEmpty(ResolveDifficultyForOfficialComparison());
				}
				return true;
			}
		}

		public void ConfirmEditAfterFullCombo()
		{
			_hasConfirmedEditAfterFullCombo = true;
		}

		public void UpdateFullComboDataHash(bool enableEditConfirmation = true)
		{
			string text = SerializeNotesAndEventsForFullComboHash();
			if (!string.IsNullOrEmpty(text))
			{
				_fullComboDataHash = ComputeHash(text);
				MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
				if (musicScoreMakerData != null)
				{
					musicScoreMakerData.FullComboDataHash = _fullComboDataHash;
				}
				_hasConfirmedEditAfterFullCombo = !enableEditConfirmation;
			}
		}

		public string GetFullComboDataHash()
		{
			return _fullComboDataHash;
		}

		public void SetFullComboDataHash(string hash, bool enableEditConfirmation)
		{
			_fullComboDataHash = hash;
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				musicScoreMakerData.FullComboDataHash = _fullComboDataHash;
			}
			_hasConfirmedEditAfterFullCombo = !enableEditConfirmation;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string ComputeCurrentDataHash()
		{
			string text = SerializeDataExcludingMetadata();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return ComputeHash(text);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string ComputeFullComboHash()
		{
			string text = SerializeNotesAndEventsForFullComboHash();
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return ComputeHash(text);
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private string SerializeDataExcludingMetadata()
		{
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				string fullComboDataHash = musicScoreMakerData.FullComboDataHash;
				musicScoreMakerData.FullComboDataHash = null;
				try
				{
					return global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString(MusicScoreMakerData);
				}
				finally
				{
					MusicScoreMakerData.FullComboDataHash = fullComboDataHash;
				}
			}
			return null;
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private string SerializeNotesAndEventsForFullComboHash()
		{
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = musicScoreMakerData.NoteList;
				if (noteList == null)
				{
					return null;
				}
				if (musicScoreMakerData.MusicScoreEventDataList == null)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(noteList.Count);
				if (noteList.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsGuideCategory(noteList[num].category))
						{
							list.Add(noteList[num]);
						}
						if (num + 1 >= noteList.Count)
						{
							break;
						}
						num++;
					}
				}
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString(new
				{
					Notes = list,
					Events = MusicScoreMakerData.MusicScoreEventDataList
				});
			}
			return null;
		}

		private void SyncFullComboDataHashToData()
		{
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				musicScoreMakerData.FullComboDataHash = _fullComboDataHash;
			}
		}

		public void EnableEventSettingMode(MusicScoreEventType eventType)
		{
			IsEventSettingMode = true;
			MusicScoreEventType? musicScoreEventType = null;
			_CurrentEventSettingType = eventType;
		}

		public void DisableEventSettingMode()
		{
			IsEventSettingMode = false;
			_CurrentEventSettingType = null;
		}

		public MusicScoreMakerModel([global::JetBrains.Annotations.CanBeNullAttribute] string baseMusicScoreId, int baseMusicDifficultyId = -1)
		{
			BaseMusicScoreId = baseMusicScoreId;
			BaseMusicDifficultyId = baseMusicDifficultyId;
		}

		private long ComputeMaxTicksBasedOnAudioDuration()
		{
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				if (musicScoreEventDataList == null)
				{
					return 0L;
				}
				int num = MasterMusicSec;
				if (num < 1)
				{
					return 0L;
				}
				return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(num, musicScoreEventDataList);
			}
			return 0L;
		}

		public void SetQuantizeDivision(int division)
		{
			QuantizeDivision = ((division <= 0) ? 16 : division);
			QuantizeTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateQuantizeTicks((division <= 0) ? 16 : division);
		}

		public void UpdateComboCountMinimum(int durationSec)
		{
			int num = global::Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.CalculateComboCountMinimum(durationSec);
			int officialEasyTotalNoteCount = GetOfficialEasyTotalNoteCount();
			ComboCountMinimum = ((officialEasyTotalNoteCount >= num || officialEasyTotalNoteCount <= 0) ? num : officialEasyTotalNoteCount);
		}

		private int GetOfficialEasyTotalNoteCount()
		{
			MusicScoreMakerData musicScoreMakerData = MusicScoreMakerData;
			if (musicScoreMakerData != null)
			{
				if (musicScoreMakerData.MusicId < 1)
				{
					return 0;
				}
				global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(MusicScoreMakerData?.MusicId ?? 0);
				if (masterMusicAll == null)
				{
					return 0;
				}
				return masterMusicAll.GetMasterMusicDifficulty(global::Sekai.MusicDifficulty.easy)?.totalNoteCount ?? 0;
			}
			return 0;
		}

		public void Dispose()
		{
		}

		public global::Sekai.Live.MusicScore ToMusicScore(long? filterBeforeTicks = null)
		{
			global::Sekai.LiveSettingData liveSettingData = global::Sekai.LiveSettingData.LoadFromStorage();
			return MusicScoreMakerData.ToMusicScore(LiveBundleBuildData, filterBeforeTicks, liveSettingData.IsMirror);
		}

		public void SetMusicScoreMakerDataAndUpdateHash(MusicScoreMakerData data)
		{
			MusicScoreMakerData = data;
			UpdateSavedDataHash();
		}

		public string GetSavedDataHash()
		{
			return _lastSavedDataHash;
		}

		public void SetSavedDataHash(string hash)
		{
			_lastSavedDataHash = hash;
		}

		public string GetAutoSavedDataHash()
		{
			return _lastAutoSavedDataHash;
		}

		public void SetAutoSavedDataHash(string hash)
		{
			_lastAutoSavedDataHash = hash;
		}

		public void UpdateSavedDataHash()
		{
			string text = SerializeDataExcludingMetadata();
			if (!string.IsNullOrEmpty(text))
			{
				_lastSavedDataHash = ComputeHash(text);
			}
		}

		public bool HasChangesFromLastAutoSave()
		{
			string text = SerializeDataExcludingMetadata();
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return ComputeHash(text) != _lastAutoSavedDataHash;
		}

		public void UpdateAutoSavedDataHash()
		{
			string text = SerializeDataExcludingMetadata();
			if (!string.IsNullOrEmpty(text))
			{
				_lastAutoSavedDataHash = ComputeHash(text);
			}
		}

		public bool HasUnsavedChanges()
		{
			string text = SerializeDataExcludingMetadata();
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			return ComputeHash(text) != _lastSavedDataHash;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> IsNotesInsufficientlyChangedAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> currentNoteList = MusicScoreMakerData?.NoteList;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = currentNoteList;
			bool result;
			if (list != null && list.Count != 0)
			{
				string text = ResolveDifficultyForOfficialComparison();
				if (!string.IsNullOrEmpty(text))
				{
					ct.ThrowIfCancellationRequested();
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> officialNoteList = CreateOfficialNoteListForComparison(text);
					if (officialNoteList != null)
					{
						float noteChangeRateThreshold = global::Sekai.ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
						float threshold = ((!(noteChangeRateThreshold > 0f)) ? 0.05f : noteChangeRateThreshold);
						int noteTicksTolerance = global::Sekai.ClientConfig.MusicScoreMaker.NoteTicksTolerance;
						int ticksTolerance = ((noteTicksTolerance <= 0) ? 60 : noteTicksTolerance);
						global::System.Func<bool> work1 = () =>
						{
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = CreateNoteShapeMap(currentNoteList);
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap = CreateMirroredNoteShapeMap(dictionary);
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary2 = CreateNoteShapeMap(officialNoteList);
							return IsAnyNormalizedChangeRateBelowThreshold(dictionary, currentMirroredShapeMap, CountNotesInShapeMap(dictionary), dictionary2, CountNotesInShapeMap(dictionary2), ticksTolerance, threshold);
						};
						// ReSekai web: a page has no thread pool (the task would never finish).
						result = global::ReSekai.ReSekaiWeb.Active ? work1() : await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(work1, configureAwait: true, ct);
						return result;
					}
				}
			}
			result = false;
			return result;
		}

		private string ResolveDifficultyForOfficialComparison()
		{
			if (Difficulty != "none")
			{
				return Difficulty;
			}
			if (BaseMusicDifficultyId >= 1)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicDifficulty(BaseMusicDifficultyId)?.musicDifficulty;
			}
			return null;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> CreateOfficialNoteListForComparison(string difficultyForComparison)
		{
			int musicId = MusicScoreMakerData?.MusicId ?? 0;
			bool? flag = null;
			global::Sekai.Live.MusicScore musicScore = global::Sekai.Live.MusicScoreFactory.Create(musicId, difficultyForComparison, isNeedComboNote: false, false);
			if (musicScore != null)
			{
				MusicScoreMakerData musicScoreMakerData = new MusicScoreMakerData(musicScore);
				musicScoreMakerData.RemoveOverlappingTraceGuideSingleNotes();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = musicScoreMakerData.NoteList;
				if (noteList == null)
				{
					return null;
				}
				return (noteList.Count != 0) ? noteList : null;
			}
			return null;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> IsNotesInsufficientlyChangedFromBaseAsync(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> baseNoteList, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> currentNoteList = MusicScoreMakerData?.NoteList;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = currentNoteList;
			bool result;
			if (list != null && list.Count != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = baseNoteList;
				if (list2 != null && list2.Count != 0)
				{
					float noteChangeRateThreshold = global::Sekai.ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
					float threshold = ((!(noteChangeRateThreshold > 0f)) ? 0.05f : noteChangeRateThreshold);
					int noteTicksTolerance = global::Sekai.ClientConfig.MusicScoreMaker.NoteTicksTolerance;
					int ticksTolerance = ((noteTicksTolerance <= 0) ? 60 : noteTicksTolerance);
					global::System.Func<bool> work2 = () =>
					{
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = CreateNoteShapeMap(currentNoteList);
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap = CreateMirroredNoteShapeMap(dictionary);
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary2 = CreateNoteShapeMap(baseNoteList);
						return IsAnyNormalizedChangeRateBelowThreshold(dictionary, currentMirroredShapeMap, CountNotesInShapeMap(dictionary), dictionary2, CountNotesInShapeMap(dictionary2), ticksTolerance, threshold);
					};
					// ReSekai web: a page has no thread pool (the task would never finish).
					result = global::ReSekai.ReSekaiWeb.Active ? work2() : await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(work2, configureAwait: true, ct);
					return result;
				}
			}
			result = false;
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<float?> CalculateMinNoteChangeRateAsync(global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> currentNoteList = MusicScoreMakerData?.NoteList;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = currentNoteList;
			float? result;
			if (list != null && list.Count != 0)
			{
				string text = ResolveDifficultyForOfficialComparison();
				if (!string.IsNullOrEmpty(text))
				{
					ct.ThrowIfCancellationRequested();
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> officialNoteList = CreateOfficialNoteListForComparison(text);
					if (officialNoteList != null)
					{
						int noteTicksTolerance = global::Sekai.ClientConfig.MusicScoreMaker.NoteTicksTolerance;
						int ticksTolerance = ((noteTicksTolerance <= 0) ? 60 : noteTicksTolerance);
						global::System.Func<float> work3 = () =>
						{
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = CreateNoteShapeMap(currentNoteList);
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap = CreateMirroredNoteShapeMap(dictionary);
							global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary2 = CreateNoteShapeMap(officialNoteList);
							return CalculateMinNormalizedChangeRate(dictionary, currentMirroredShapeMap, CountNotesInShapeMap(dictionary), dictionary2, CountNotesInShapeMap(dictionary2), ticksTolerance);
						};
						// ReSekai web: a page has no thread pool (the task would never finish).
						result = global::ReSekai.ReSekaiWeb.Active ? work3() : await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(work3, configureAwait: true, ct);
						return result;
					}
				}
			}
			result = null;
			return result;
		}

		public async global::Cysharp.Threading.Tasks.UniTask<float?> CalculateMinNoteChangeRateFromBaseAsync(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> baseNoteList, global::System.Threading.CancellationToken ct = default(global::System.Threading.CancellationToken))
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> currentNoteList = MusicScoreMakerData?.NoteList;
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = currentNoteList;
			float? result;
			if (list != null && list.Count != 0)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = baseNoteList;
				if (list2 != null && list2.Count != 0)
				{
					int noteTicksTolerance = global::Sekai.ClientConfig.MusicScoreMaker.NoteTicksTolerance;
					int ticksTolerance = ((noteTicksTolerance <= 0) ? 60 : noteTicksTolerance);
					global::System.Func<float> work4 = () =>
					{
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = CreateNoteShapeMap(currentNoteList);
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap = CreateMirroredNoteShapeMap(dictionary);
						global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary2 = CreateNoteShapeMap(baseNoteList);
						return CalculateMinNormalizedChangeRate(dictionary, currentMirroredShapeMap, CountNotesInShapeMap(dictionary), dictionary2, CountNotesInShapeMap(dictionary2), ticksTolerance);
					};
					// ReSekai web: a page has no thread pool (the task would never finish).
					result = global::ReSekai.ReSekaiWeb.Active ? work4() : await global::Cysharp.Threading.Tasks.UniTask.RunOnThreadPool(work4, configureAwait: true, ct);
					return result;
				}
			}
			result = null;
			return result;
		}

		public static float GetNoteChangeRateThresholdValue()
		{
			float noteChangeRateThreshold = global::Sekai.ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
			return (!(noteChangeRateThreshold > 0f)) ? 0.05f : noteChangeRateThreshold;
		}

		private static bool IsAnyNormalizedChangeRateBelowThreshold(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentShapeMap, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap, int currentNoteCount, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance, float threshold)
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(CalculateNoteChangeRateFromShapeMaps(currentShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, 0L), threshold))
			{
				long num = EstimateTicksOffset(currentShapeMap, baseShapeMap);
				if (num != 0L && global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(CalculateNoteChangeRateFromShapeMaps(currentShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, num), threshold))
				{
					return true;
				}
				if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(CalculateNoteChangeRateFromShapeMaps(currentMirroredShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, 0L), threshold))
				{
					return true;
				}
				long num2 = EstimateTicksOffset(currentMirroredShapeMap, baseShapeMap);
				if (num2 != 0L)
				{
					if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsChangeRateBelowThresholdByDisplay(CalculateNoteChangeRateFromShapeMaps(currentMirroredShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, num2), threshold))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		private static float CalculateMinNormalizedChangeRate(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentShapeMap, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentMirroredShapeMap, int currentNoteCount, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance)
		{
			float num = CalculateNoteChangeRateFromShapeMaps(currentShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, 0L);
			long num2 = EstimateTicksOffset(currentShapeMap, baseShapeMap);
			if (num2 != 0L)
			{
				float num3 = CalculateNoteChangeRateFromShapeMaps(currentShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, num2);
				if (num3 < num)
				{
					num = num3;
				}
			}
			float num4 = CalculateNoteChangeRateFromShapeMaps(currentMirroredShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, 0L);
			long num5 = EstimateTicksOffset(currentMirroredShapeMap, baseShapeMap);
			if (num5 != 0L)
			{
				float num6 = CalculateNoteChangeRateFromShapeMaps(currentMirroredShapeMap, currentNoteCount, baseShapeMap, baseNoteCount, ticksTolerance, num5);
				return (num6 < ((!(num4 < num)) ? num : num4)) ? num6 : ((!(num4 < num)) ? num : num4);
			}
			return (!(num4 < num)) ? num : num4;
		}

		private static float CalculateNoteChangeRateFromShapeMaps(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentShapeMap, int currentNoteCount, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> baseShapeMap, int baseNoteCount, int ticksTolerance, long ticksOffset)
		{
			if (baseNoteCount != 0)
			{
				int num = MatchShapeMaps(currentShapeMap, baseShapeMap, ticksTolerance, ticksOffset);
				int num2 = MatchShapeMaps(ConvertToPositionOnlyShapeMap(currentShapeMap), ConvertToPositionOnlyShapeMap(baseShapeMap), ticksTolerance, ticksOffset);
				int num3 = global::System.Math.Max(0, num2 - num);
				return (float)(global::System.Math.Max(baseNoteCount - num2, currentNoteCount - num2) + num3) / (float)baseNoteCount;
			}
			return 0f;
		}

		private static int MatchShapeMaps(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentShapeMap, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> baseShapeMap, int ticksTolerance, long ticksOffset)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>.Enumerator enumerator = currentShapeMap.GetEnumerator();
			int num = 0;
			try
			{
				while (true)
				{
					int num2 = num;
					if (!enumerator.MoveNext())
					{
						return num;
					}
					global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> current = enumerator.Current;
					num2 = 0;
					if (baseShapeMap == null)
					{
						break;
					}
					num2 = num;
					if (!baseShapeMap.TryGetValue(current.Key, out var value))
					{
						continue;
					}
					num2 = num;
					if (current.Value.Count < 1)
					{
						continue;
					}
					int num3 = 0;
					int num4 = 0;
					while (true)
					{
						num2 = num;
						if (num3 >= value.Count)
						{
							break;
						}
						num2 = num;
						long num5 = current.Value[num4];
						num2 = num;
						num2 = num;
						long num6 = value[num3];
						int count;
						if (((num5 - ticksOffset - num6 < 0L) ? (-(num5 - ticksOffset - num6)) : (num5 - ticksOffset - num6)) > ticksTolerance)
						{
							num2 = num;
							num2 = num;
							if (num5 - ticksOffset < value[num3])
							{
								if (num4 + 1 >= current.Value.Count)
								{
									break;
								}
								num4++;
								continue;
							}
							count = current.Value.Count;
						}
						else
						{
							count = current.Value.Count;
							num4++;
							num++;
						}
						if (num4 >= count)
						{
							break;
						}
						num3++;
					}
				}
				throw new global::System.NullReferenceException();
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> ConvertToPositionOnlyShapeMap(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> shapeMap)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>(shapeMap.Count);
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>.Enumerator enumerator = shapeMap.GetEnumerator();
			global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint> hashSet = null;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> current = enumerator.Current;
					if (!dictionary.TryGetValue(new NoteShapeFingerprint
					{
						LaneStart = current.Key.LaneStart,
						LaneEnd = current.Key.LaneEnd,
						SpeedRatio = 1f
					}, out var value))
					{
						global::System.Collections.Generic.List<long> value2 = new global::System.Collections.Generic.List<long>(current.Value);
						dictionary[new NoteShapeFingerprint
						{
							LaneStart = current.Key.LaneStart,
							LaneEnd = current.Key.LaneEnd,
							SpeedRatio = 1f
						}] = value2;
						continue;
					}
					value.AddRange(current.Value);
					if (hashSet == null)
					{
						hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint>();
					}
					bool flag = hashSet.Add(new NoteShapeFingerprint
					{
						LaneStart = current.Key.LaneStart,
						LaneEnd = current.Key.LaneEnd,
						SpeedRatio = 1f
					});
				}
				return dictionary;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static long EstimateTicksOffset(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> currentShapeMap, global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> baseShapeMap)
		{
			global::System.Collections.Generic.List<long> list = new global::System.Collections.Generic.List<long>();
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> item in currentShapeMap)
			{
				if (!baseShapeMap.TryGetValue(item.Key, out var value))
				{
					continue;
				}
				int num = global::System.Math.Min(item.Value.Count, value.Count);
				if (num < 1)
				{
					continue;
				}
				int num2 = 0;
				while (true)
				{
					list.Add(item.Value[num2] - value[num2]);
					if (num == num2 + 1)
					{
						break;
					}
					num2++;
				}
			}
			if (list.Count != 0)
			{
				list.Sort();
				int count = list.Count;
				return list[(int)((uint)((count < 0) ? (count + 1) : count) >> 1 << 1) >> 1];
			}
			return 0L;
		}

		private static global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> CreateNoteShapeMap(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>();
			if (noteList != null)
			{
				global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>.Enumerator enumerator;
				if (noteList.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						MusicScoreNoteBase musicScoreNoteBase = noteList[num];
						if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsExcludedFromChangeRateCheck(musicScoreNoteBase.category))
						{
							int laneStart = musicScoreNoteBase.laneStart;
							int laneEnd = musicScoreNoteBase.laneEnd;
							global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
							global::Sekai.Live.NoteType type = musicScoreNoteBase.type;
							global::Sekai.Live.NoteDirection direction = musicScoreNoteBase.direction;
							float speedRatio = musicScoreNoteBase.speedRatio;
							global::Sekai.Live.NoteLineType noteLineType = musicScoreNoteBase.noteLineType;
							MusicScoreNoteBase.NoteBaseType noteBaseType = musicScoreNoteBase.noteBaseType;
							bool isSkip = musicScoreNoteBase.isSkip;
							global::System.Collections.Generic.List<long> list;
							if (dictionary.TryGetValue(new NoteShapeFingerprint
							{
								LaneStart = laneStart,
								LaneEnd = laneEnd,
								Category = category,
								Type = type,
								NoteBaseType = noteBaseType,
								Direction = direction,
								SpeedRatio = speedRatio,
								NoteLineType = noteLineType,
								IsSkip = isSkip
							}, out var value))
							{
								list = value;
							}
							else
							{
								list = new global::System.Collections.Generic.List<long>();
								dictionary[new NoteShapeFingerprint
								{
									LaneStart = laneStart,
									LaneEnd = laneEnd,
									Category = category,
									Type = type,
									NoteBaseType = noteBaseType,
									Direction = direction,
									SpeedRatio = speedRatio,
									NoteLineType = noteLineType,
									IsSkip = isSkip
								}] = list;
							}
							list.Add(musicScoreNoteBase.ticks);
						}
						if (num + 1 >= noteList.Count)
						{
							break;
						}
						num++;
					}
					enumerator = dictionary.GetEnumerator();
				}
				else
				{
					enumerator = dictionary.GetEnumerator();
				}
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.Value.Sort();
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return dictionary;
		}

		private static int CountNotesInShapeMap(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> shapeMap)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>.Enumerator enumerator = shapeMap.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> current = enumerator.Current;
					if (current.Value == null)
					{
						throw new global::System.NullReferenceException();
					}
					num = current.Value.Count + num;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private static global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> CreateMirroredNoteShapeMap(global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> shapeMap)
		{
			global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> dictionary = new global::System.Collections.Generic.Dictionary<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>>(shapeMap.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> item in shapeMap)
			{
				int laneCount = LaneCount;
				if (dictionary.TryGetValue(new NoteShapeFingerprint
				{
					LaneStart = laneCount + -1 - item.Key.LaneEnd,
					LaneEnd = laneCount + -1 - item.Key.LaneStart,
					Category = item.Key.Category,
					Type = item.Key.Type,
					NoteBaseType = item.Key.NoteBaseType,
					Direction = ((item.Key.Direction == global::Sekai.Live.NoteDirection.Left) ? global::Sekai.Live.NoteDirection.Right : ((item.Key.Direction == global::Sekai.Live.NoteDirection.Right) ? global::Sekai.Live.NoteDirection.Left : item.Key.Direction)),
					SpeedRatio = item.Key.SpeedRatio,
					NoteLineType = item.Key.NoteLineType,
					IsSkip = item.Key.IsSkip
				}, out var value))
				{
					value.AddRange(item.Value);
					continue;
				}
				global::System.Collections.Generic.List<long> value2 = new global::System.Collections.Generic.List<long>(item.Value);
				dictionary[new NoteShapeFingerprint
				{
					LaneStart = laneCount + -1 - item.Key.LaneEnd,
					LaneEnd = laneCount + -1 - item.Key.LaneStart,
					Category = item.Key.Category,
					Type = item.Key.Type,
					NoteBaseType = item.Key.NoteBaseType,
					Direction = ((item.Key.Direction == global::Sekai.Live.NoteDirection.Left) ? global::Sekai.Live.NoteDirection.Right : ((item.Key.Direction == global::Sekai.Live.NoteDirection.Right) ? global::Sekai.Live.NoteDirection.Left : item.Key.Direction)),
					SpeedRatio = item.Key.SpeedRatio,
					NoteLineType = item.Key.NoteLineType,
					IsSkip = item.Key.IsSkip
				}] = value2;
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.MusicScoreMaker.Ingame.Models.NoteShapeFingerprint, global::System.Collections.Generic.List<long>> item2 in dictionary)
			{
				item2.Value.Sort();
			}
			return dictionary;
		}

		private static float GetNoteChangeRateThreshold()
		{
			float noteChangeRateThreshold = global::Sekai.ClientConfig.MusicScoreMaker.NoteChangeRateThreshold;
			return (!(noteChangeRateThreshold > 0f)) ? 0.05f : noteChangeRateThreshold;
		}

		private static int GetNoteTicksTolerance()
		{
			int noteTicksTolerance = global::Sekai.ClientConfig.MusicScoreMaker.NoteTicksTolerance;
			return (noteTicksTolerance <= 0) ? 60 : noteTicksTolerance;
		}

		private string ComputeHash(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			using System.Security.Cryptography.MD5 mD = System.Security.Cryptography.MD5.Create();
			byte[] array = mD.ComputeHash(global::System.Text.Encoding.UTF8.GetBytes(text));
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(32);
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				uint num3 = (uint)num;
				int num4 = -32;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(array[(nint)(num4 + 32L)].ToString("x2"));
					int num5 = array.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
			}
			return stringBuilder.ToString();
		}
	}
}
