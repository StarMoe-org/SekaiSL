using System;
using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.SUS;
using UnityEngine;

namespace Sekai.Live
{
	public class MusicScore
	{
		public static MusicScoreInfo CurrentFrameInfo;

		public MusicScoreInfo[] musicScoreInfoArray { get; private set; }

		public EventBase[] EventArray { get; private set; }

		public float? FilterBeforeTimeSec { get; set; }

		public NoteBase[] NoteArray { get; private set; }

		public MusicScore()
		{
			CurrentFrameInfo.speedRatio = 1f;
		}

		public MusicScore(MusicScoreInfo[] musicScoreInfoArray, EventBase[] eventArray, NoteBase[] noteArray)
			: this()
		{
			this.musicScoreInfoArray = musicScoreInfoArray;
			EventArray = eventArray;
			NoteArray = noteArray;
		}

		public void SetMusicScoreInfo(MusicScoreInfo[] musicScoreInfo)
		{
			musicScoreInfoArray = musicScoreInfo;
		}

		public void AddEventArray(EventBase[] eventArray)
		{
			EventArray = eventArray;
		}

		public void AddNoteArray(NoteBase[] noteArray)
		{
			NoteArray = noteArray;
		}

		public float GetTimeSignature(int barIndex)
		{
			MusicScoreInfo[] array = musicScoreInfoArray;
			float result;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				result = 4f;
				while (true)
				{
					int value = array.Length;
					int? num3 = null;
					num3 = value;
					if (!num3.HasValue)
					{
						break;
					}
					if (num >= num3.GetValueOrDefault())
					{
						return result;
					}
					array = musicScoreInfoArray;
					if ((uint)num >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[(nint)num2].bar > barIndex)
					{
						return result;
					}
					result = array[(nint)num2].timeSignature;
					num++;
					num2++;
				}
			}
			else
			{
				result = 4f;
			}
			return result;
		}

		public void Update(float time)
		{
			GetMusicScoreInfoFromTime(time, out CurrentFrameInfo);
		}

		public float GetTimeFromBar(int bar, float barProgress)
		{
			if (musicScoreInfoArray.Length == 0)
			{
				global::UnityEngine.Debug.LogWarning("BPMイベントが１件も登録されていません.");
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				MusicScoreInfo[] array = musicScoreInfoArray;
				int num3 = array.Length;
				if (num >= num3)
				{
					break;
				}
				if (num + 1L != (uint)num3)
				{
					if ((uint)(num + 1L) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!global::Sekai.LiveUtility.GreaterEqual(bar, barProgress, ref array[num2 + 1]))
					{
						num++;
						num2++;
						continue;
					}
					array = musicScoreInfoArray;
				}
				float bpm = array[(nint)num].bpm;
				float timeSignature = array[(nint)num].timeSignature;
				int bar2 = array[(nint)num].bar;
				float barProgress2 = array[(nint)num].barProgress;
				float time = array[(nint)num].time;
				return (barProgress - barProgress2) * (timeSignature * 60f / bpm) + (time + timeSignature * 60f / bpm * (float)(bar - bar2));
			}
			return 0f;
		}

		public int GetCurrentBar(float currentTimeMs)
		{
			MusicScoreInfo[] array = musicScoreInfoArray;
			int num = array.Length;
			int bar;
			float num4;
			float num5;
			if (num != 0)
			{
				if (num < 1)
				{
					goto IL_0162;
				}
				long num2 = 0L;
				long num3 = (uint)num;
				float time;
				while (true)
				{
					time = array[(nint)num2].time;
					if (time <= currentTimeMs)
					{
						break;
					}
					if (num3 == 1L)
					{
						goto IL_0162;
					}
					num2++;
					num3 += -1L;
				}
				float bpm = array[(nint)num2].bpm;
				float timeSignature = array[(nint)num2].timeSignature;
				bar = array[(nint)num2].bar;
				num4 = (currentTimeMs - time) / 1000f;
				num5 = timeSignature * 60f / bpm;
				goto IL_01ee;
			}
			global::UnityEngine.Debug.LogWarning("BPMイベントが１件も登録されていません.");
			return 0;
			IL_0162:
			float time2 = array[0].time;
			float bpm2 = array[0].bpm;
			float timeSignature2 = array[0].timeSignature;
			bar = array[0].bar;
			num4 = (currentTimeMs - time2) / 1000f;
			num5 = timeSignature2 * 60f / bpm2;
			IL_01ee:
			int num6;
			if ((float)global::System.Math.Floor(num4 / num5) == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float num7 = (float)global::System.Math.Floor(num4 / num5);
				num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			return num6 + bar;
		}

		public static MusicScoreInfo GenerateNoteMusicScoreInfo(int bar, float barProgress, MusicScoreInfo[] musicScoreInfos)
		{
			long num = 0L;
			while (true)
			{
				int num2 = musicScoreInfos.Length;
				if (num >= num2)
				{
					break;
				}
				if (num + 1L != (uint)num2)
				{
					if ((uint)(num + 1L) >= (uint)musicScoreInfos.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (!global::Sekai.LiveUtility.GreaterEqual(bar, barProgress, ref musicScoreInfos[(nint)(num + 1L)]))
					{
						num++;
						continue;
					}
				}
				int bar2 = musicScoreInfos[(nint)num].bar;
				float bpm = musicScoreInfos[(nint)num].bpm;
				float timeSignature = musicScoreInfos[(nint)num].timeSignature;
				float speedRatio = musicScoreInfos[(nint)num].speedRatio;
				float seVolume = musicScoreInfos[(nint)num].seVolume;
				float barProgress2 = musicScoreInfos[(nint)num].barProgress;
				float time = musicScoreInfos[(nint)num].time;
				return new MusicScoreInfo
				{
					bar = bar,
					barProgress = barProgress,
					time = (barProgress - barProgress2) * (60f * timeSignature / bpm) + (time + 60f * timeSignature / bpm * (float)(bar - bar2)),
					bpm = bpm,
					timeSignature = timeSignature,
					speedRatio = speedRatio,
					seVolume = seVolume
				};
			}
			global::CP.LogUtility.OnError("musicScoreInfoArrayが見つからない");
			return musicScoreInfos[0];
		}

		public void GetMusicScoreInfoFromTime(float time, out MusicScoreInfo scoreInfo)
		{
			MusicScoreInfo[] array = musicScoreInfoArray;
			if (array.Length == 0)
			{
				global::UnityEngine.Debug.LogWarning("BPMイベントが１件も登録されていません.");
				array = musicScoreInfoArray;
			}
			int num = array.Length;
			while (num + -1 >= 0)
			{
				if (array[num + -1].time > time)
				{
					num += -1;
					continue;
				}
				int index = num + -1;
				float time2 = time;
				GenerateScoreInfo(out scoreInfo, ref index, ref time2);
				return;
			}
			int index2 = 0;
			float time3 = time;
			GenerateScoreInfo(out scoreInfo, ref index2, ref time3);
		}

		private void GenerateScoreInfo(out MusicScoreInfo scoreInfo, ref int index, ref float time)
		{
			scoreInfo = default;
			MusicScoreInfo[] array = musicScoreInfoArray;
			int num = index;
			float bpm = array[num].bpm;
			float timeSignature = array[num].timeSignature;
			float num2 = time;
			float barProgress = array[num].barProgress;
			float time2 = array[num].time;
			int bar = array[num].bar;
			int num3;
			if ((float)global::System.Math.Floor(barProgress + (num2 - time2) / (timeSignature * 60f / bpm)) == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = (float)global::System.Math.Floor(barProgress + (num2 - time2) / (timeSignature * 60f / bpm));
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			scoreInfo.bar = num3 + bar;
			float num5 = barProgress + (num2 - time2) / (timeSignature * 60f / bpm);
			int num6;
			if ((float)global::System.Math.Floor(barProgress + (num2 - time2) / (timeSignature * 60f / bpm)) == float.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				float num7 = (float)global::System.Math.Floor(barProgress + (num2 - time2) / (timeSignature * 60f / bpm));
				num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			scoreInfo.barProgress = num5 - (float)num6;
			scoreInfo.time = time;
			MusicScoreInfo[] array2 = musicScoreInfoArray;
			int num8 = index;
			if ((uint)num8 >= (uint)array2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float bpm2 = array2[num8].bpm;
			float timeSignature2 = array2[num8].timeSignature;
			float speedRatio = array2[num8].speedRatio;
			float seVolume = array2[num8].seVolume;
			scoreInfo.bpm = bpm2;
			scoreInfo.timeSignature = timeSignature2;
			scoreInfo.speedRatio = speedRatio;
			scoreInfo.seVolume = seVolume;
		}

		public void ResetNote()
		{
			NoteBase[] array = NoteArray;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				NoteBase noteBase = array[(nint)num2];
				noteBase.ResetNote();
				foreach (NoteBase note in noteBase.NoteList)
				{
					note.ResetNote();
				}
				array = NoteArray;
				num2 = (uint)(num + 1);
				num++;
			}
		}

		public void InjectSkillFeverForCreatorScore(int musicId)
		{
			if (musicId < 1)
			{
				return;
			}
			if (global::Sekai.SLPlayer.SLSongs.IsOwn(musicId))
			{
				// SekaiSL: an own song has no chart with the skills in it.
				EventBase[] skills = global::Sekai.SLPlayer.SLSongs.SkillEvents(this);
				ResetEvent();
				EventArray = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.BuildCreatorScoreSkillFeverEvents(new MusicScore(null, skills, null), this);
				return;
			}
			int num = musicId;
			string infoSusText = MusicScoreFactory.GetInfoSusText(global::Sekai.AssetBundleNames.GetLiveMusicScoreName(num.ToString("0000") + "_01"), "master");
			MusicScore musicScore;
			MusicScoreInfo[] targetMusicScoreInfoArray;
			if (!string.IsNullOrEmpty(infoSusText))
			{
				musicScore = new global::Sekai.SUS.Converter().Convert(infoSusText, isNeedCombo: false);
				if (musicScore != null)
				{
					ResetEvent();
					targetMusicScoreInfoArray = null;
					goto IL_0169;
				}
			}
			global::CP.LogUtility.LogError($"info譜面の取得に失敗しました。master譜面で代替します. musicId:{num}");
			musicScore = MusicScoreFactory.CreateDifficultyOnly(num, "master");
			if (musicScore == null)
			{
				return;
			}
			ResetEvent();
			targetMusicScoreInfoArray = musicScoreInfoArray;
			IL_0169:
			EventBase[] array = global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.BuildCreatorScoreSkillFeverEvents(musicScore, this, targetMusicScoreInfoArray);
			if (array != null && array.Length != 0)
			{
				EventArray = array;
			}
		}

		public void ResetEvent()
		{
			EventBase[] array = EventArray;
			if (array != null)
			{
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].ResetEvent();
					array = EventArray;
					num++;
					num2++;
				}
			}
		}

		public global::System.Collections.Generic.List<string> CompareWith(MusicScore other, float tolerance = 0.001f)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			MusicScoreInfo[] array = musicScoreInfoArray;
			MusicScoreInfo[] array2 = other.musicScoreInfoArray;
			int num = array.Length;
			if (num == array2.Length)
			{
				if (num >= 1)
				{
					long num2 = 0L;
					uint num3 = (uint)num;
					int num4 = 0;
					while (true)
					{
						if ((uint)num2 >= num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						MusicScoreInfo thisInfo = array[(nint)num2];
						MusicScoreInfo[] array3 = other.musicScoreInfoArray;
						if ((uint)num2 >= (uint)array3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						list.AddRange(CompareMusicScoreInfo(thisInfo, array3[(nint)num2], tolerance, $"MusicScoreInfo[{num4}]"));
						array = musicScoreInfoArray;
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
			}
			else
			{
				list.Add($"MusicScoreInfoの数が異なります: {num} vs {other.musicScoreInfoArray.Length}");
			}
			EventBase[] array4 = EventArray;
			EventBase[] array5 = other.EventArray;
			int num6 = array4.Length;
			if (num6 == array5.Length)
			{
				if (num6 >= 1)
				{
					int num7 = 0;
					uint num8 = (uint)num6;
					long num9 = 0L;
					while (true)
					{
						if ((uint)num7 >= num8)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						EventBase[] array6 = other.EventArray;
						if ((uint)num7 >= (uint)array6.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						EventBase eventBase = array4[(nint)num9];
						if (eventBase == null)
						{
							throw new global::System.NullReferenceException();
						}
						EventBase eventBase2 = array6[(nint)num9];
						if (eventBase.GetType() != eventBase2.GetType())
						{
							list.Add($"EventArray[{num7}]の型が異なります: {eventBase.GetType()} vs {eventBase2.GetType()}");
						}
						else
						{
							if (eventBase.State != eventBase2.State)
							{
								list.Add($"EventArray[{num7}].Stateが異なります: {eventBase.State} vs {eventBase2.State}");
							}
							if (global::System.Math.Abs(eventBase.OffsetJudgeTime - eventBase2.OffsetJudgeTime) > tolerance)
							{
								list.Add($"EventArray[{num7}].OffsetJudgeTimeが異なります: {eventBase.OffsetJudgeTime} vs {eventBase2.OffsetJudgeTime}");
							}
							list.AddRange(CompareMusicScoreInfo(eventBase.MusicScoreInfo, eventBase2.MusicScoreInfo, tolerance, $"EventArray[{num7}]"));
						}
						array4 = EventArray;
						int num10 = array4.Length;
						if (num7 + 1 >= num10)
						{
							break;
						}
						num8 = (uint)num10;
						num9 = (uint)(num7 + 1);
						num7++;
					}
				}
			}
			else
			{
				list.Add($"EventArrayの数が異なります: {num6} vs {other.EventArray.Length}");
			}
			NoteBase[] array7 = NoteArray;
			NoteBase[] array8 = other.NoteArray;
			int num11 = array7.Length;
			if (num11 == array8.Length)
			{
				if (num11 >= 1)
				{
					int num12 = 0;
					uint num13 = (uint)num11;
					long num14 = 0L;
					while (true)
					{
						if ((uint)num12 >= num13)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						NoteBase[] array9 = other.NoteArray;
						if ((uint)num12 >= (uint)array9.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						NoteBase noteBase = array7[(nint)num14];
						if (noteBase == null)
						{
							throw new global::System.NullReferenceException();
						}
						NoteBase noteBase2 = array9[(nint)num14];
						if (noteBase.GetType() != noteBase2.GetType())
						{
							list.Add($"NoteArray[{num12}]の型が異なります: {noteBase.GetType()} vs {noteBase2.GetType()}");
						}
						else
						{
							if (noteBase.State != noteBase2.State)
							{
								list.Add($"NoteArray[{num12}].Stateが異なります: {noteBase.State} vs {noteBase2.State}");
							}
							if (global::System.Math.Abs(noteBase.OffsetJudgeTime - noteBase2.OffsetJudgeTime) > tolerance)
							{
								list.Add($"NoteArray[{num12}].OffsetJudgeTimeが異なります: {noteBase.OffsetJudgeTime} vs {noteBase2.OffsetJudgeTime}");
							}
							list.AddRange(CompareMusicScoreInfo(noteBase.MusicScoreInfo, noteBase2.MusicScoreInfo, tolerance, $"NoteArray[{num12}]"));
						}
						array7 = NoteArray;
						int num15 = array7.Length;
						if (num12 + 1 >= num15)
						{
							break;
						}
						num13 = (uint)num15;
						num14 = (uint)(num12 + 1);
						num12++;
					}
				}
			}
			else
			{
				list.Add($"NoteArrayの数が異なります: {num11} vs {other.NoteArray.Length}");
			}
			global::CP.LogUtility.LogError(string.Format("MusicScoreの比較結果: {0}件の差分が見つかりました。\n{1}", list.Count, string.Join("\n", list)));
			return list;
		}

		private global::System.Collections.Generic.List<string> CompareMusicScoreInfo(MusicScoreInfo thisInfo, MusicScoreInfo otherInfo, float tolerance, string prefix)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			if (global::System.Math.Abs(thisInfo.barProgress + (float)thisInfo.bar - (otherInfo.barProgress + (float)otherInfo.bar)) > tolerance)
			{
				list.Add($"{prefix}.bar + barProgressが異なります: {thisInfo.barProgress + (float)thisInfo.bar} vs {otherInfo.barProgress + (float)otherInfo.bar}");
			}
			if (global::System.Math.Abs(thisInfo.time - otherInfo.time) > tolerance)
			{
				list.Add($"{prefix}.timeが異なります: {thisInfo.time} vs {otherInfo.time}");
			}
			if (global::System.Math.Abs(thisInfo.bpm - otherInfo.bpm) > tolerance)
			{
				list.Add($"{prefix}.bpmが異なります: {thisInfo.bpm} vs {otherInfo.bpm}");
			}
			if (global::System.Math.Abs(thisInfo.timeSignature - otherInfo.timeSignature) > tolerance)
			{
				list.Add($"{prefix}.timeSignatureが異なります: {thisInfo.timeSignature} vs {otherInfo.timeSignature}");
			}
			if (global::System.Math.Abs(thisInfo.speedRatio - otherInfo.speedRatio) > tolerance)
			{
				list.Add($"{prefix}.speedRatioが異なります: {thisInfo.speedRatio} vs {otherInfo.speedRatio}");
			}
			if (global::System.Math.Abs(thisInfo.seVolume - otherInfo.seVolume) > tolerance)
			{
				list.Add($"{prefix}.seVolumeが異なります: {thisInfo.seVolume} vs {otherInfo.seVolume}");
			}
			return list;
		}
	}
}
