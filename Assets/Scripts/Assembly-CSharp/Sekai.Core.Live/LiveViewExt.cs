using Sekai.Live;


namespace Sekai.Core.Live
{
	public static class LiveViewExt
	{
		public static void Setup(this LiveViewBase[] liveViews, BaseLiveController baseController)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Setup(baseController);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void SetupScore(this LiveViewBase[] liveViews, LiveScore score)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].SetupScore(score);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void ChangeScoreCalculator(this LiveViewBase[] liveViews, LiveScore score)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].SetupScore(score);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void OnLoad(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].OnLoad();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void OnUnload(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].OnUnload();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void MusicStart(this LiveViewBase[] liveViews, float time)
		{
			if (liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].MusicStart(time);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void RhythmGameStart(this LiveViewBase[] liveViews)
		{
			if (liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].RhythmGameStart();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		public static void OnUpdate(this LiveViewBase[] liveViews, float time)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				try
				{
					liveViews[(nint)num].OnUpdate(time);
				}
				catch (global::System.Exception ex)
				{
					global::Sekai.SLPlayer.SLFaults.Report("画面 " + liveViews[(nint)num].GetType().Name, ex, time); // SekaiSL
				}
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void OnFailure(this LiveViewBase[] liveViews, float time)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].OnFailure(time);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void InputLane(this LiveViewBase[] liveViews, int lane)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].InputLane(lane);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Pause(this LiveViewBase[] liveViews, float time)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Pause(time);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Resume(this LiveViewBase[] liveViews, float time)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Resume(time);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Retry(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Retry();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Countdown(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Countdown();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Result(this LiveViewBase[] liveViews, LiveResultAnimationType animationType)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Result(animationType);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Finish(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Finish();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Finish(this LiveViewBase[] liveViews, float duration)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Finish(duration);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Finish3D(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Finish3D();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void SpawnNote(this LiveViewBase[] liveViews, global::Sekai.Live.INote note)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].SpawnNote(note);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UnspawnNote(this LiveViewBase[] liveViews, global::Sekai.Live.INote note)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UnspawnNote(note);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void JudgmentNote(this LiveViewBase[] liveViews, global::Sekai.Live.INote note)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].JudgmentNote(note);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateSkill(this LiveViewBase[] liveViews, global::Sekai.SkillData skillData, float time, LiveScore score, bool isEncore = false)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateSkill(skillData, time, score, isEncore);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void Unpicked(this LiveViewBase[] liveViews, int line, ref global::Sekai.Live.LiveTouch touch)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].Unpicked(line, ref touch);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateScore(this LiveViewBase[] liveViews, ref LiveScore score, int addScore)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateScore(ref score, addScore);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateLife(this LiveViewBase[] liveViews, int life)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateLife(life);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateCombo(this LiveViewBase[] liveViews, LiveScore score)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateCombo(score);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateMultiLiveScore(this LiveViewBase[] liveViews, LiveScore[] multiScores, global::Sekai.ScoreRank rank, int addScore)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiLiveScore(multiScores, rank, addScore);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		

		public static void UpdateMultiTeamLiveScore(this LiveViewBase[] liveViews, LiveScore[] ownPartyScores, LiveScore[] opponentScores, global::Sekai.ScoreRank rank, int addScore)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiTeamLiveScore(ownPartyScores, opponentScores, rank, addScore);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void StartMultiLiveFeverCharge(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].StartMultiLiveFeverCharge();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateMultiLiveFeverCharge(this LiveViewBase[] liveViews, float progress, FeverMode mode)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiLiveFeverCharge(progress, mode);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void StartMultiLiveFeverMode(this LiveViewBase[] liveViews, FeverMode mode)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].StartMultiLiveFeverMode(mode);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void EndMultiLiveFeverMode(this LiveViewBase[] liveViews)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].EndMultiLiveFeverMode();
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateMultiLivePraise(this LiveViewBase[] liveViews, int index, int score)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiLivePraise(index, score);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateMultiTeamLivePraise(this LiveViewBase[] liveViews, int index, int score, bool isOwnParty)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiTeamLivePraise(index, score, isOwnParty);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}

		public static void UpdateMultiLiveSkill(this LiveViewBase[] liveViews, int index, global::Sekai.SkillData skillData, float time, bool isEncore)
		{
			if (liveViews == null || liveViews.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				liveViews[(nint)num].UpdateMultiLiveSkill(index, skillData, time, isEncore);
				if (num2 + 1 >= liveViews.Length)
				{
					break;
				}
				num++;
				num2++;
			}
		}
	}
}
