using System;
using System.Runtime.CompilerServices;
using CP;
using Sekai.MusicScoreMaker.Common;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class MusicScoreMakerNoteAndComboCountDialog : global::Sekai.Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _jacketLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _tapCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _longCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _flickCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _traceCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _middleNoteCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _totalComboCountText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _estimatedDifficultyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsMusicDifficultyLabel[] _difficultyLabels;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh[] _difficultyThresholdTexts;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _changeRateRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _changeRateText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _changeRateThresholdText;

		public void Setup(global::Sekai.MusicScoreMaker.Ingame.Models.NoteAndComboCountInfo countInfo, int musicId, string estimatedDifficultyDisplayText, int durationSec)
		{
			if (_tapCountText != null)
			{
				_tapCountText.text = ((int)countInfo.TapCount).ToString();
			}
			if (_longCountText != null)
			{
				_longCountText.text = ((int)countInfo.LongCount).ToString();
			}
			if (_flickCountText != null)
			{
				_flickCountText.text = ((int)countInfo.FlickCount).ToString();
			}
			if (_traceCountText != null)
			{
				_traceCountText.text = ((int)countInfo.TraceCount).ToString();
			}
			if (_middleNoteCountText != null)
			{
				_middleNoteCountText.text = ((int)countInfo.MiddleNoteCount).ToString();
			}
			if (_totalComboCountText != null)
			{
				_totalComboCountText.text = ((int)countInfo.TotalComboCount).ToString();
			}
			if (_estimatedDifficultyText != null)
			{
				_estimatedDifficultyText.text = estimatedDifficultyDisplayText;
			}
			SetupDifficultyThresholdDisplay(durationSec);
			LoadJacket(musicId);
		}

		public void SetChangeRateSectionVisible(bool visible)
		{
			if (_changeRateRoot != null)
			{
				_changeRateRoot.SetActive(visible);
			}
		}

		public void SetupChangeRate(float? changeRate, float threshold)
		{
			if (_changeRateText != null)
			{
				global::Sekai.UI.CustomTextMesh changeRateText = _changeRateText;
				float? num;
				string text;
				if (changeRate.HasValue)
				{
					num = changeRate;
					text = $"{num.Value * 100f:F1}%";
				}
				else
				{
					num = changeRate;
					text = "-";
				}
				changeRateText.text = text;
				if (num.HasValue)
				{
					float num2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RoundToDisplayedPercent(num.Value);
					float num3 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RoundToDisplayedPercent(threshold);
					global::Sekai.UI.CustomTextMesh changeRateText2 = _changeRateText;
					global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
					global::UnityEngine.Color fONT_COLOR_BLACK = global::Sekai.ColorUtility.FONT_COLOR_BLACK;
					changeRateText2.color = ((num2 >= num3) ? fONT_COLOR_BLACK : fONT_COLOR_PINK);
				}
			}
			if (_changeRateThresholdText != null)
			{
				global::Sekai.UI.CustomTextMesh changeRateThresholdText = _changeRateThresholdText;
				object[] array = new object[1];
				string text2 = $"{threshold * 100f:F1}";
				if (text2 != null)
				{
					array[0] = text2;
					changeRateThresholdText.text = global::Sekai.WordingManager.GetFormat("MSG_CHANGE_RATE_CERTAIN_OR_MORE_BY_POSTS_POSSIBLE", array);
				}
				else
				{
					array[0] = text2;
					changeRateThresholdText.text = global::Sekai.WordingManager.GetFormat("MSG_CHANGE_RATE_CERTAIN_OR_MORE_BY_POSTS_POSSIBLE", array);
				}
			}
		}

		private void SetupDifficultyThresholdDisplay(int durationSec)
		{
			if (_difficultyLabels == null || _difficultyThresholdTexts == null)
			{
				return;
			}
			int[] levelDesignMaxValuesFromDuration = global::Sekai.MusicScoreMaker.Common.MusicScoreDifficultyEstimator.GetLevelDesignMaxValuesFromDuration(durationSec);
			global::Sekai.UIPartsMusicDifficultyLabel[] difficultyLabels = _difficultyLabels;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				if (num >= difficultyLabels.Length)
				{
					return;
				}
				object arg;
				string format;
				if (num != 0L)
				{
					if ((uint)(num2 + -1) >= (uint)levelDesignMaxValuesFromDuration.Length)
					{
						break;
					}
					arg = levelDesignMaxValuesFromDuration[(nint)(num + -1L)] + 1;
					format = "{0}〜";
				}
				else
				{
					arg = levelDesignMaxValuesFromDuration[0];
					format = "〜{0}";
				}
				string text = string.Format(format, arg);
				if (_difficultyLabels[(nint)num] != null)
				{
					_difficultyLabels[(nint)num].Setup((global::Sekai.MusicDifficulty)(num2 + 1));
					_difficultyLabels[(nint)num].Show();
				}
				if (_difficultyThresholdTexts[(nint)num] != null)
				{
					_difficultyThresholdTexts[(nint)num].text = text;
				}
				difficultyLabels = _difficultyLabels;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void LoadJacket(int musicId)
		{
			if (_jacketLoader == null)
			{
				return;
			}
			_jacketLoader.Unload();
			if (musicId < 1)
			{
				return;
			}
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(musicId);
			if (masterMusicAll != null)
			{
				(string, string) jacketResourceInfo = global::Sekai.MusicUtility.GetJacketResourceInfo(new global::Sekai.MasterMusicAllModel(masterMusicAll));
				global::Sekai.UI.UITextureLoader jacketLoader = _jacketLoader;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Sekai.LruAssetCache).TypeHandle);
				if (jacketLoader is null)
				{
					throw new global::System.NullReferenceException();
				}
				jacketLoader.Load(lruCache: global::Sekai.LruAssetCache.MusicJacket, assetBundleName: jacketResourceInfo.Item1, fileName: jacketResourceInfo.Item2);
			}
		}

		private void OnDestroy()
		{
			if (_jacketLoader != null)
			{
				_jacketLoader.Unload();
			}
		}
	}
}
