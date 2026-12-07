using System;
using System.Collections.Generic;
using CP;
using Sekai.Live;

using UnityEngine;

namespace Sekai.Core.Live
{
	public abstract class LiveViewBase : global::UnityEngine.MonoBehaviour
	{
		public virtual void Setup(BaseLiveController baseController)
		{
		}

		public virtual void CreateNotePool(global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int> notePoolCount)
		{
		}

		public virtual void ChangeLiveDetailMode(global::Sekai.LivePlayDetailMode playDetailMode, LiveScore liveScore)
		{
		}

		public virtual void SetupScore(LiveScore score)
		{
		}

		public virtual void OnLoad()
		{
		}

		public virtual void OnUnload()
		{
		}

		public virtual void OnUpdate(float time)
		{
		}

		public virtual void OnFailure(float time)
		{
		}

		public virtual void InputLane(int lane)
		{
		}

		public virtual void MusicStart(float time)
		{
		}

		public virtual void RhythmGameStart()
		{
		}

		public virtual void Pause(float time)
		{
		}

		public virtual void Resume(float time)
		{
		}

		public virtual void Retry()
		{
		}

		public virtual void Countdown()
		{
		}

		public virtual void Result(LiveResultAnimationType animationType)
		{
		}

		public virtual void Finish()
		{
		}

		public virtual void Finish(float duration)
		{
			Finish();
		}

		public virtual void Finish3D()
		{
		}

		public virtual void SpawnNote(global::Sekai.Live.INote note)
		{
		}

		public virtual void UnspawnNote(global::Sekai.Live.INote note)
		{
		}

		public virtual void JudgmentNote(global::Sekai.Live.INote note)
		{
		}

		public virtual void UpdateSkill(global::Sekai.SkillData skillData, float time, LiveScore score, bool isEncore)
		{
		}

		public virtual void Unpicked(int lane, ref global::Sekai.Live.LiveTouch touch)
		{
		}

		public virtual void UpdateScore(ref LiveScore score, int addScore)
		{
		}

		public virtual void UpdateLife(int life)
		{
		}

		public virtual void UpdateCombo(LiveScore score)
		{
		}

		public virtual void UpdateMultiLiveScore(LiveScore[] multiScores, global::Sekai.ScoreRank rank, int addScore)
		{
		}

		public virtual void UpdateMultiTeamLiveScore(LiveScore[] ownScores, LiveScore[] opponentScores, global::Sekai.ScoreRank rank, int addScore)
		{
		}

		

		public virtual void StartMultiLiveFeverCharge()
		{
		}

		public virtual void UpdateMultiLiveFeverCharge(float progress, FeverMode mode)
		{
		}

		public virtual void StartMultiLiveFeverMode(FeverMode mode)
		{
		}

		public virtual void EndMultiLiveFeverMode()
		{
		}

		public virtual void UpdateMultiLivePraise(int index, int score)
		{
		}

		public virtual void UpdateMultiTeamLivePraise(int index, int score, bool isOwnParty)
		{
		}

		public virtual void UpdateMultiLiveSkill(int index, global::Sekai.SkillData skillData, float time, bool isEncore)
		{
		}

		protected global::UnityEngine.GameObject SetupModel(string path)
		{
			return SetupModel(path, global::UnityEngine.Vector3.zero);
		}

		protected global::UnityEngine.GameObject SetupModel(string path, global::UnityEngine.Vector3 position)
		{
			global::UnityEngine.GameObject gameObject = global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>(path);
			gameObject.SetActive(value: false);
			global::UnityEngine.GameObject gameObject2 = global::CP.GameObjectUtility.Instantiate(gameObject, transform);
			gameObject2.transform.localPosition = position;
			gameObject2.SetActive(value: true);
			return gameObject2;
		}

		protected void DownLoadAssetBundle(global::System.Collections.Generic.List<string> bundleNameList, global::System.Action callback)
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitBundleListDownloadInfo(bundleNameList) >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.StartBundleListDownload(bundleNameList, OnDownloadProgress, (global::Sekai.AssetBundleManager.DownloadInfo x) =>
				{
					global::CP.SystemUtility.SafeCallback(callback);
				}, OnDownloadError);
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(callback);
			}
		}

		private void OnDownloadProgress(global::Sekai.AssetBundleManager.DownloadInfo info)
		{
			global::UnityEngine.Debug.Log(info.AllProgress);
		}

		private void OnDownloadError(global::Sekai.AssetBundleManager.DownloadInfo info)
		{
			global::UnityEngine.Debug.Log("OnDownloadError");
		}
	}
}
