using System;
using CP;
using Sekai.Core;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.SUS;
using UnityEngine;

namespace Sekai.Live
{
	public class MusicScoreFactory
	{
		public static MusicScore Create(global::Sekai.LiveBootDataBase bootData)
		{
			global::Sekai.LiveMusicData musicData = bootData.MusicData;
			global::Sekai.MasterMusicVocal vocal = musicData.Vocal;
			if (vocal == null)
			{
				throw new global::System.NullReferenceException();
			}
			MusicScore musicScore = musicData.MusicScore;
			if (musicScore != null)
			{
				musicScore.ResetNote();
				bootData.MusicData.MusicScore.ResetEvent();
				global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.ReapplySetPairNotes(bootData.MusicData.MusicScore.NoteArray);
				return bootData.MusicData.MusicScore;
			}
			return Create(vocal.musicId, musicData.DifficultyString);
		}

		public static MusicScore Create(int musicId, string musicDifficulty, bool isNeedComboNote = true, bool? overrideMirror = null)
		{
			if (global::Sekai.SLPlayer.SLSongs.IsOwn(musicId))
			{
				return null; // SekaiSL: an own song has no official chart
			}
			global::Sekai.SUS.Converter converter = new global::Sekai.SUS.Converter();
			int num;
			string bundleName;
			if (global::Sekai.Core.EntryPoint.PlayMode == Sekai.Core.PlayMode.TutorialLive)
			{
				num = musicId;
				bundleName = "tutorial";
			}
			else
			{
				num = musicId;
				bundleName = num.ToString("0000") + "_01";
			}
			global::UnityEngine.TextAsset textAsset = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(bundleName), musicDifficulty);
			if (textAsset == null)
			{
				global::CP.LogUtility.LogError($"譜面データが見つかりませんでした. musicId:{num} musicDifficulty:{musicDifficulty}");
				return null;
			}
			return converter.Convert(textAsset.text, isNeedComboNote, overrideMirror);
		}

		public static MusicScore CreateDifficultyOnly(int musicId, string loadDifficulty, bool isNeedComboNote = false, bool? overrideMirror = null)
		{
			return Create(musicId, loadDifficulty, isNeedComboNote, overrideMirror);
		}

		public static string GetInfoSusText(string abName, string loadDifficulty)
		{
			return global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(abName, "info")?.text;
		}

		public static void InjectSkillFeverFromInfoScore(int musicId, string feverDifficulty, MusicScore musicScore)
		{
			if (musicScore == null || musicId < 1)
			{
				return;
			}
			bool flag = string.IsNullOrEmpty(feverDifficulty);
			MusicScore musicScore2 = Create(musicId, "master", isNeedComboNote: false);
			if (musicScore2 == null)
			{
				return;
			}
			MusicScore musicScore3 = Create(musicId, (!flag) ? feverDifficulty : "master");
			if (musicScore3 == null)
			{
				musicScore3 = ((((!flag) ? feverDifficulty : "master") != "master") ? Create(musicId, "master") : null);
			}
			int num = musicId;
			string infoSusText = GetInfoSusText(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(num.ToString("0000") + "_01"), null);
			MusicScore musicScore4;
			MusicScoreInfo[] targetMusicScoreInfoArray;
			if (!string.IsNullOrEmpty(infoSusText))
			{
				musicScore4 = new global::Sekai.SUS.Converter().Convert(infoSusText, isNeedCombo: false);
				if (musicScore4 != null)
				{
					musicScore.ResetEvent();
					targetMusicScoreInfoArray = null;
					goto IL_0260;
				}
			}
			global::CP.LogUtility.LogError($"info譜面の取得に失敗しました。master譜面で代替します. musicId:{num}");
			musicScore.ResetEvent();
			targetMusicScoreInfoArray = musicScore.musicScoreInfoArray;
			musicScore4 = musicScore2;
			IL_0260:
			EventBase[] array = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.BuildMergedSkillFeverEvents(musicScore4, musicScore2, musicScore3, targetMusicScoreInfoArray);
			if (array != null && array.Length != 0)
			{
				musicScore.AddEventArray(array);
			}
		}

		public static MusicScore Create(string assetBundleName)
		{
			return new global::Sekai.SUS.Converter().Convert(global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.TextAsset>(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(assetBundleName), "normal").text);
		}
	}
}
