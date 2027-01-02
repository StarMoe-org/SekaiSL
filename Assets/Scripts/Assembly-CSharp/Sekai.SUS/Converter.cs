using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using CP;
using CP.Extensions;
using Sekai.Extensions;
using Sekai.Live;
using UnityEngine;

namespace Sekai.SUS
{
	public class Converter
	{
		private static global::Sekai.Live.LiveBundleBuildData _cachedLiveBundleBuildData;

		private static global::Sekai.LiveSettingData _cachedLiveSettingData;

		private static readonly global::System.Text.RegularExpressions.Regex EventNotesRegex = new global::System.Text.RegularExpressions.Regex("^#(?<bar>\\d{3})(?<event_type>[0-9a-z]{2}):(?<data>.+)");

		private static readonly global::System.Text.RegularExpressions.Regex NotesSpeedRatioRegex = new global::System.Text.RegularExpressions.Regex("(?<data>[0-9a-z]{2}),(?<speedRatio>[-]*[0-9]+.?[0-9]*) ");

		private static readonly global::System.Text.RegularExpressions.Regex EventLongNotesRegex = new global::System.Text.RegularExpressions.Regex("^#(?<bar>\\d{3})(?<noteType>\\d{1})(?<lineNo>[0-9a-z]{1})(?<longNo>[0-9a-z]{1}):(?<data>.+)");

		private static readonly global::System.Text.RegularExpressions.Regex BpmRegex = new global::System.Text.RegularExpressions.Regex("^#BPM(?<bpm_id>[0-9A-Z]{2}):(?<bpm>.+)");

		private static readonly global::System.Text.RegularExpressions.Regex VolumeRegex = new global::System.Text.RegularExpressions.Regex("(?<barIndex>\\d*)'(?<tickOffset>[0-9]*):(?<volume>[-+]?\\d*.\\d*)[\\r]");

		private static readonly global::System.Text.RegularExpressions.Regex TicksPerBeatRegex = new global::System.Text.RegularExpressions.Regex("^#REQUEST ticks_per_beat (?<ticks_per_beat>\\d+)");

		private static readonly global::System.Text.RegularExpressions.Regex HighSpeedRegex = new global::System.Text.RegularExpressions.Regex("(?<barIndex>\\d*)'(?<tickOffset>[0-9]*):(?<speedRatio>[-+]?\\d*.\\d*)[\\r]");

		private global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>> noteInfoDict = new global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>>();

		private global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>> guideInfoDict = new global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>>();

		private global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.List<global::Sekai.SUS.EventInfo>> eventInfoDict = new global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.List<global::Sekai.SUS.EventInfo>>();

		private global::System.Collections.Generic.List<global::Sekai.Live.EventBase> musicScoreEventList = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>();

		private global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> musicScoreNoteList = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Live.LongNote> tmpLong = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Live.LongNote>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.Live.GuideNote> tmpGuide = new global::System.Collections.Generic.Dictionary<int, global::Sekai.Live.GuideNote>();

		private int ticksPerBeat = 480;

		private global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo> timeSignaturesInfos = new global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo>();

		private global::System.Collections.Generic.Dictionary<string, float> bpmMap = new global::System.Collections.Generic.Dictionary<string, float>();

		private global::System.Collections.Generic.List<global::Sekai.SUS.BpmInfo> bpmInfos = new global::System.Collections.Generic.List<global::Sekai.SUS.BpmInfo>();

		private global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo> highSpeedInfos = new global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo>();

		private global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo> volumeInfos = new global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo>();

		private global::Sekai.Live.NoteBase tmpPair;

		private global::Sekai.Live.FeverBeginEvent tmpFeverBeginEvent;

		private global::Sekai.Live.MusicScore musicScore;

		private global::Sekai.Live.LiveBundleBuildData liveBundleBuildData;

		private bool isMirror;

		private bool isShowPair;

		private int longNo;

		/// <summary>
		/// SekaiSL, for imported charts: slides (or guides) that meet at the same position and left lane stay separate notes. The
		/// game keeps one note per place, so the end of the first slide was lost there. Off for the game's own charts.
		/// </summary>
		public bool KeepMeetingSlides;

		/// <summary>The place in a position's table for a slide's note: the lane, or a free number beyond the 12 lanes when another slide's note is there.</summary>
		private int PlaceFor(global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo> places, int lane, int longNo)
		{
			int place = lane;
			if (KeepMeetingSlides && longNo != -1)
			{
				while (places.TryGetValue(place, out NoteInfo there) && there.LongNo != -1 && there.LongNo != longNo) place += 12;
			}
			return place;
		}

		/// <summary>What the lines before the slides said about a place (trace, hidden trace, flick), which counts for every slide there.</summary>
		private static global::Sekai.Live.NoteCategory WithoutSlide(global::Sekai.Live.NoteCategory category)
		{
			switch (category)
			{
			case global::Sekai.Live.NoteCategory.FrictionLong: return global::Sekai.Live.NoteCategory.Friction;
			case global::Sekai.Live.NoteCategory.FrictionHideLong: return global::Sekai.Live.NoteCategory.FrictionHide;
			case global::Sekai.Live.NoteCategory.Long:
			case global::Sekai.Live.NoteCategory.Connection:
			case global::Sekai.Live.NoteCategory.Hidden: return global::Sekai.Live.NoteCategory.Normal;
			default: return category;
			}
		}

		public static void InvalidateLiveSettingCache()
		{
			_cachedLiveSettingData = null;
		}

		public global::Sekai.Live.MusicScore Convert(string musicScoreData, bool isNeedCombo = true, bool? overrideMirror = null)
		{
			if (_cachedLiveBundleBuildData == null)
			{
				_cachedLiveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
			}
			liveBundleBuildData = _cachedLiveBundleBuildData;
			if (_cachedLiveSettingData == null)
			{
				_cachedLiveSettingData = global::Sekai.LiveSettingData.LoadFromStorage();
			}
			global::Sekai.LiveSettingData cachedLiveSettingData = _cachedLiveSettingData;
			if (overrideMirror.HasValue)
			{
				isMirror = ((overrideMirror == true) ? 1uL : 0uL) << 8 != 0L;
			}
			else
			{
				isMirror = cachedLiveSettingData.IsMirror;
			}
			isShowPair = cachedLiveSettingData.UseSimultaneousPushingLine;
			musicScore = new global::Sekai.Live.MusicScore();
			longNo = 0;
			Load(musicScoreData);
			ConvertMusicEventList();
			ConvertMusicScoreNoteList(isNeedCombo);
			ResettingNote();
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = musicScoreNoteList;
			musicScore.AddNoteArray(list.ToArray());
			ConvertEventList();
			global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list2 = musicScoreEventList;
			musicScore.AddEventArray(list2.ToArray());
			return musicScore;
		}

		private void ConvertMusicEventList()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.MusicBaseEventData> list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicBaseEventData>();
			global::System.Collections.Generic.List<global::Sekai.SUS.BpmInfo> list2 = new global::System.Collections.Generic.List<global::Sekai.SUS.BpmInfo>(bpmInfos);
			list2.Sort((BpmInfo a, BpmInfo b) =>
			{
				if (a == null)
				{
					throw new global::System.NullReferenceException();
				}
				int bar = b.bar;
				int num5 = a.bar.CompareTo(bar);
				if (num5 != 0)
				{
					return num5;
				}
				float barProgress = b.barProgress;
				return a.barProgress.CompareTo(barProgress);
			});
			global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo> timeSignatureList = new global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo>(timeSignaturesInfos);
			timeSignatureList.Sort((TimeSignatureInfo a, TimeSignatureInfo b) =>
			{
				if (a == null)
				{
					throw new global::System.NullReferenceException();
				}
				int startBarIndex = b.StartBarIndex;
				return a.StartBarIndex.CompareTo(startBarIndex);
			});
			global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo> list3 = new global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo>(highSpeedInfos);
			list3.Sort((HighSpeedInfo a, HighSpeedInfo b) =>
			{
				int num5 = a.BarIndex.CompareTo(b.BarIndex);
				if (num5 == 0)
				{
					num5 = a.TickOffset.CompareTo(b.TickOffset);
				}
				return num5;
			});
			global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo> list4 = new global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo>(volumeInfos);
			list4.Sort((VolumeInfo a, VolumeInfo b) =>
			{
				int num5 = a.BarIndex.CompareTo(b.BarIndex);
				if (num5 == 0)
				{
					num5 = a.TickOffset.CompareTo(b.TickOffset);
				}
				return num5;
			});
			global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo> list5 = timeSignatureList;
			for (int num = 0; num < list5.Count; num++)
			{
				TimeSignatureInfo timeSignatureInfo = list5[num];
				list.Add(new global::Sekai.Live.TimeSignatureEventData(timeSignatureInfo.StartBarIndex, timeSignatureInfo.TimeSignature));
				list5 = timeSignatureList;
			}
			if (list3.Count >= 1)
			{
				int num2 = 0;
				while (true)
				{
					HighSpeedInfo highSpeedInfo = list3[num2];
					list.Add(new global::Sekai.Live.HighSpeedEventData(highSpeedInfo.BarIndex, highSpeedInfo.TickOffset, highSpeedInfo.SpeedRatio));
					if (num2 + 1 >= list3.Count)
					{
						break;
					}
					num2++;
				}
			}
			if (list4.Count >= 1)
			{
				int num3 = 0;
				while (true)
				{
					VolumeInfo volumeInfo = list4[num3];
					list.Add(new global::Sekai.Live.VolumeEventData(volumeInfo.BarIndex, volumeInfo.TickOffset, volumeInfo.Volume));
					if (num3 + 1 >= list4.Count)
					{
						break;
					}
					num3++;
				}
			}
			if (list2.Count >= 1)
			{
				int num4 = 0;
				while (true)
				{
					BpmInfo bpmInfo = list2[num4];
					list.Add(new global::Sekai.Live.BpmEventData(bpmInfo.bar, bpmInfo.barProgress, bpmInfo.bpm));
					if (num4 + 1 >= list2.Count)
					{
						break;
					}
					num4++;
				}
			}
			list.Sort((global::Sekai.Live.MusicBaseEventData a, global::Sekai.Live.MusicBaseEventData b) =>
			{
				if (a == null)
				{
					throw new global::System.NullReferenceException();
				}
				int barIndex = b.barIndex;
				int num5 = a.barIndex.CompareTo(barIndex);
				if (num5 == 0)
				{
					num5 = GetBarProgress(a, timeSignatureList).CompareTo(GetBarProgress(b, timeSignatureList));
				}
				return num5;
			});
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> list6 = ConvertMusicInfo(list.ToArray(), new global::Sekai.Live.MusicScoreInfo
			{
				bpm = 120f,
				timeSignature = 4f,
				speedRatio = 1f,
				seVolume = 1f
			});
			musicScore.SetMusicScoreInfo(list6.ToArray());
		}

		private global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> ConvertMusicInfo(global::Sekai.Live.MusicBaseEventData[] array, global::Sekai.Live.MusicScoreInfo scoreInfo)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> list = new global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo>(array.Length);
			if (array.Length >= 1)
			{
				float timeSignature = scoreInfo.timeSignature;
				int bar = scoreInfo.bar;
				float barProgress = scoreInfo.barProgress;
				float bpm = scoreInfo.bpm;
				float timeSignature2 = scoreInfo.timeSignature;
				float speedRatio = scoreInfo.speedRatio;
				float seVolume = scoreInfo.seVolume;
				float speedRatio2 = speedRatio;
				float num = timeSignature2;
				float bpm2 = bpm;
				float barProgress2 = barProgress;
				int bar2 = bar;
				float num2 = timeSignature;
				long num3 = 0L;
				while (true)
				{
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.Live.MusicBaseEventData musicBaseEvent = array[(nint)num3];
					global::Sekai.Live.MusicBaseEventData musicBaseEventData = musicBaseEvent;
					if (musicBaseEventData == null)
					{
						goto IL_0300;
					}
					float barProgress3;
					if (musicBaseEventData is global::Sekai.Live.TimeSignatureEventData)
					{
						global::Sekai.Live.TimeSignatureEventData timeSignatureEventData = musicBaseEventData as global::Sekai.Live.TimeSignatureEventData;
						barProgress3 = 0f;
					}
					else
					{
						bool flag = musicBaseEventData is global::Sekai.Live.HighSpeedEventData;
						float num5;
						if (flag && flag)
						{
							int tickOffset = ((global::Sekai.Live.HighSpeedEventData)musicBaseEventData).tickOffset;
							int num4 = ticksPerBeat;
							num5 = (float)tickOffset / num2 / (float)num4;
						}
						else
						{
							bool flag2 = musicBaseEventData is global::Sekai.Live.VolumeEventData;
							if (flag2 && flag2)
							{
								int tickOffset2 = ((global::Sekai.Live.VolumeEventData)musicBaseEventData).tickOffset;
								int num6 = ticksPerBeat;
								num5 = (float)tickOffset2 / num2 / (float)num6;
							}
							else
							{
								if (!(musicBaseEventData is global::Sekai.Live.BpmEventData))
								{
									goto IL_0300;
								}
								num5 = (musicBaseEventData as global::Sekai.Live.BpmEventData).barProgress;
							}
						}
						barProgress3 = num5;
					}
					IL_0338:
					global::Sekai.Live.MusicScoreInfo item = list.Find((global::Sekai.Live.MusicScoreInfo info) =>
					{
						int barIndex2 = musicBaseEvent.barIndex;
						if (info.bar == barIndex2)
						{
							float obj2 = barProgress3;
							return ((float)info.barProgress).Equals(obj2);
						}
						return false;
					});
					if (list.Contains(item))
					{
						int barIndex = musicBaseEvent.barIndex;
						int bar3 = item.bar;
						if (bar3.Equals(barIndex))
						{
							float obj = barProgress3;
							float barProgress4 = item.barProgress;
							if (barProgress4.Equals(obj))
							{
								bool flag3 = list.Remove(new global::Sekai.Live.MusicScoreInfo
								{
									bar = bar3,
									barProgress = barProgress4,
									time = item.time,
									bpm = item.bpm,
									timeSignature = item.timeSignature,
									speedRatio = item.speedRatio,
									seVolume = item.seVolume
								});
							}
						}
					}
					global::Sekai.Live.MusicBaseEventData musicBaseEventData2 = musicBaseEvent;
					if (musicBaseEventData2 != null)
					{
						if (musicBaseEventData2 is global::Sekai.Live.TimeSignatureEventData)
						{
							global::Sekai.Live.TimeSignatureEventData timeSignatureEventData2 = musicBaseEventData2 as global::Sekai.Live.TimeSignatureEventData;
							bar2 = timeSignatureEventData2.barIndex;
							num = timeSignatureEventData2.timeSignature;
							barProgress2 = 0f;
							num2 = num;
						}
						else if (musicBaseEventData2 is global::Sekai.Live.HighSpeedEventData)
						{
							global::Sekai.Live.HighSpeedEventData highSpeedEventData = musicBaseEventData2 as global::Sekai.Live.HighSpeedEventData;
							bar2 = highSpeedEventData.barIndex;
							int tickOffset3 = highSpeedEventData.tickOffset;
							int num7 = ticksPerBeat;
							speedRatio2 = highSpeedEventData.speedRatio;
							barProgress2 = (float)tickOffset3 / num2 / (float)num7;
						}
						else if (musicBaseEventData2 is global::Sekai.Live.VolumeEventData)
						{
							global::Sekai.Live.VolumeEventData volumeEventData = musicBaseEventData2 as global::Sekai.Live.VolumeEventData;
							bar2 = volumeEventData.barIndex;
							int tickOffset4 = volumeEventData.tickOffset;
							int num8 = ticksPerBeat;
							seVolume = volumeEventData.seVolume;
							barProgress2 = (float)tickOffset4 / num2 / (float)num8;
						}
						else if (musicBaseEventData2 is global::Sekai.Live.BpmEventData)
						{
							global::Sekai.Live.BpmEventData bpmEventData = musicBaseEventData2 as global::Sekai.Live.BpmEventData;
							bar2 = bpmEventData.barIndex;
							barProgress2 = bpmEventData.barProgress;
							bpm2 = bpmEventData.bpm;
						}
					}
					global::Sekai.Live.MusicScoreInfo musicScoreInfo = default;
					list.Add(new global::Sekai.Live.MusicScoreInfo(bar2, barProgress2, scoreInfo.time, bpm2, num, speedRatio2, seVolume));
					if (num3 + 1L >= array.Length)
					{
						break;
					}
					num3++;
					continue;
					IL_0300:
					barProgress3 = 0f;
					global::CP.LogUtility.OnError("不明なmusicBaseEvent");
					goto IL_0338;
				}
				CalcTime(list);
				return list;
			}
			CalcTime(list);
			return list;
		}

		private static void CalcTime(global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> scoreInfoList)
		{
			if (scoreInfoList.Count < 1)
			{
				return;
			}
			int num = 0;
			float num2 = 0f;
			while (true)
			{
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = scoreInfoList[num];
				float num4;
				float num5;
				if (num != 0)
				{
					global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = scoreInfoList[num + -1];
					float num3 = musicScoreInfo2.timeSignature * 60f / musicScoreInfo2.bpm * (float)(musicScoreInfo.bar - musicScoreInfo2.bar);
					num4 = (musicScoreInfo.barProgress - musicScoreInfo2.barProgress) * (musicScoreInfo2.timeSignature * 60f / musicScoreInfo2.bpm);
					num5 = num3;
				}
				else
				{
					float num6 = musicScoreInfo.timeSignature * 60f / musicScoreInfo.bpm * (float)musicScoreInfo.bar;
					num4 = musicScoreInfo.barProgress * (musicScoreInfo.timeSignature * 60f / musicScoreInfo.bpm);
					num5 = num6;
				}
				scoreInfoList[num] = new global::Sekai.Live.MusicScoreInfo
				{
					bar = musicScoreInfo.bar,
					barProgress = musicScoreInfo.barProgress,
					time = num2 + (num5 + num4),
					bpm = musicScoreInfo.bpm,
					timeSignature = musicScoreInfo.timeSignature,
					speedRatio = musicScoreInfo.speedRatio,
					seVolume = musicScoreInfo.seVolume
				};
				if (num + 1 >= scoreInfoList.Count)
				{
					break;
				}
				num++;
				num2 += num5 + num4;
			}
		}

		private float GetBarProgress(global::Sekai.Live.MusicBaseEventData musicBaseEventData, global::System.Collections.Generic.List<global::Sekai.SUS.TimeSignatureInfo> timeSignatureList)
		{
			if (musicBaseEventData == null)
			{
				return 0f;
			}
			if (musicBaseEventData is global::Sekai.Live.TimeSignatureEventData)
			{
				global::Sekai.Live.TimeSignatureEventData timeSignatureEventData = musicBaseEventData as global::Sekai.Live.TimeSignatureEventData;
				return -100f;
			}
			if (musicBaseEventData is global::Sekai.Live.HighSpeedEventData)
			{
				global::Sekai.Live.HighSpeedEventData highSpeedEventData = musicBaseEventData as global::Sekai.Live.HighSpeedEventData;
				TimeSignatureInfo timeSignatureInfo = timeSignatureList[0];
				int count = timeSignatureList.Count;
				float timeSignature = timeSignatureInfo.TimeSignature;
				if (count >= 2)
				{
					int num = 1;
					while (timeSignatureList[num].StartBarIndex <= highSpeedEventData.barIndex)
					{
						TimeSignatureInfo timeSignatureInfo2 = timeSignatureList[num];
						int count2 = timeSignatureList.Count;
						timeSignature = timeSignatureInfo2.TimeSignature;
						if (num + 1 < count2)
						{
							num++;
							continue;
						}
						int tickOffset = highSpeedEventData.tickOffset;
						int num2 = ticksPerBeat;
						return (float)tickOffset / timeSignature / (float)num2;
					}
					int tickOffset2 = highSpeedEventData.tickOffset;
					int num3 = ticksPerBeat;
					return (float)tickOffset2 / timeSignature / (float)num3;
				}
				int tickOffset3 = highSpeedEventData.tickOffset;
				int num4 = ticksPerBeat;
				return (float)tickOffset3 / timeSignature / (float)num4;
			}
			if (musicBaseEventData is global::Sekai.Live.VolumeEventData)
			{
				global::Sekai.Live.VolumeEventData volumeEventData = musicBaseEventData as global::Sekai.Live.VolumeEventData;
				TimeSignatureInfo timeSignatureInfo3 = timeSignatureList[0];
				int count3 = timeSignatureList.Count;
				float timeSignature2 = timeSignatureInfo3.TimeSignature;
				if (count3 >= 2)
				{
					int num5 = 1;
					while (timeSignatureList[num5].StartBarIndex <= volumeEventData.barIndex)
					{
						TimeSignatureInfo timeSignatureInfo4 = timeSignatureList[num5];
						int count4 = timeSignatureList.Count;
						timeSignature2 = timeSignatureInfo4.TimeSignature;
						if (num5 + 1 < count4)
						{
							num5++;
							continue;
						}
						int tickOffset4 = volumeEventData.tickOffset;
						int num6 = ticksPerBeat;
						return (float)tickOffset4 / timeSignature2 / (float)num6;
					}
					int tickOffset5 = volumeEventData.tickOffset;
					int num7 = ticksPerBeat;
					return (float)tickOffset5 / timeSignature2 / (float)num7;
				}
				int tickOffset6 = volumeEventData.tickOffset;
				int num8 = ticksPerBeat;
				return (float)tickOffset6 / timeSignature2 / (float)num8;
			}
			if (!(musicBaseEventData is global::Sekai.Live.BpmEventData))
			{
				return 0f;
			}
			return (musicBaseEventData as global::Sekai.Live.BpmEventData).barProgress;
		}

		private void Load(string musicScoreData)
		{
			string[] array = musicScoreData.Split('\n');
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				if (!LeadHeader(array[(nint)num]))
				{
					LoadEvent(array[(nint)num]);
				}
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void ConvertMusicScoreNoteList(bool isNeedCombo)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = musicScoreNoteList;
			int count = list.Count;
			list.Clear();
			ConvertNoteInfoDictionary(ref noteInfoDict, isNeedCombo);
			ConvertNoteInfoDictionary(ref guideInfoDict, isNeedCombo);
			musicScoreNoteList.Sort((global::Sekai.Live.NoteBase a, global::Sekai.Live.NoteBase b) =>
			{
				int bar = a.MusicScoreInfo.bar;
				float barProgress = a.MusicScoreInfo.barProgress;
				float time = a.MusicScoreInfo.time;
				float bpm = a.MusicScoreInfo.bpm;
				return time.CompareTo(b.MusicScoreInfo.time);
			});
		}

		private void ConvertNoteInfoDictionary(ref global::System.Collections.Generic.Dictionary<float, global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>> noteInfoDict, bool isNeedCombo)
		{
			global::System.Collections.Generic.List<float> list = new global::System.Collections.Generic.List<float>(noteInfoDict.Keys);
			list.Sort();
			int id = 0;
			global::System.Collections.Generic.List<float>.Enumerator enumerator = list.GetEnumerator();
			int num = 0;
			try
			{
				while (enumerator.MoveNext())
				{
					float current = enumerator.Current;
					foreach (NoteInfo value in noteInfoDict[current].Values)
					{
						global::Sekai.Live.MusicScore musicScore = this.musicScore;
						global::Sekai.Live.MusicScoreInfo info = global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(value.Bar, musicScoreInfos: musicScore.musicScoreInfoArray, barProgress: value.BarProgress);
						bool flag = isMirror;
						int laneStart = value.Lane;
						int laneEnd;
						if (flag)
						{
							int width = value.Width;
							laneEnd = 11 - laneStart;
							laneStart = 12 - (laneStart + width);
						}
						else
						{
							int width2 = value.Width;
							laneEnd = laneStart + width2 + -1;
						}
						global::Sekai.Live.NoteCategory category = value.Category;
						if ((uint)category <= 13u)
						{
							switch (category)
							{
							case global::Sekai.Live.NoteCategory.Hidden:
							{
								NoteInfo noteInfo13 = value;
								ConvertHiddenNote(ref id, ref noteInfo13, ref info, ref laneStart, ref laneEnd, ref category);
								break;
							}
							case global::Sekai.Live.NoteCategory.GuideHidden:
							{
								NoteInfo noteInfo12 = value;
								ConvertGuideHiddenNote(ref id, ref noteInfo12, ref info, ref laneStart, ref laneEnd, ref category);
								break;
							}
							case global::Sekai.Live.NoteCategory.GuideEnd:
							{
								NoteInfo noteInfo11 = value;
								ConvertGuideEndNote(ref id, ref noteInfo11, ref info, ref laneStart, ref laneEnd, ref category);
								break;
							}
							case global::Sekai.Live.NoteCategory.Guide:
							{
								NoteInfo noteInfo10 = value;
								ConvertGuideNote(ref id, ref noteInfo10, ref info, ref laneStart, ref laneEnd, ref category);
								break;
							}
							case global::Sekai.Live.NoteCategory.FrictionFlick:
							{
								NoteInfo noteInfo9 = value;
								ConvertFrictionFlickNote(ref id, ref noteInfo9, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.FrictionHideLong:
							{
								NoteInfo noteInfo8 = value;
								ConvertFrictionHideLongNote(ref id, ref noteInfo8, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.FrictionLong:
							{
								NoteInfo noteInfo7 = value;
								ConvertFrictionLongNote(ref id, ref noteInfo7, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.FrictionHide:
							{
								NoteInfo noteInfo6 = value;
								ConvertFrictionHideNote(ref id, ref noteInfo6, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.Friction:
							{
								NoteInfo noteInfo5 = value;
								ConvertFrictionNote(ref id, ref noteInfo5, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.Flick:
							{
								NoteInfo noteInfo4 = value;
								ConvertFlickNote(ref id, ref noteInfo4, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.Connection:
							{
								NoteInfo noteInfo3 = value;
								ConvertConnectionNote(ref id, ref noteInfo3, ref info, ref laneStart, ref laneEnd, ref category);
								break;
							}
							case global::Sekai.Live.NoteCategory.Long:
							{
								NoteInfo noteInfo2 = value;
								ConvertLongNote(ref id, ref noteInfo2, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							default:
							{
								NoteInfo noteInfo = value;
								ConvertNormalNote(ref id, ref noteInfo, ref info, ref laneStart, ref laneEnd, ref category, isNeedCombo);
								break;
							}
							case global::Sekai.Live.NoteCategory.Combo:
								break;
							}
						}
						id = num + 1;
						num++;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		private void ConvertNormalNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			int id2 = id;
			int laneStart2 = laneStart;
			int laneEnd2 = laneEnd;
			global::Sekai.Live.NoteCategory category2 = category;
			global::Sekai.Live.NormalNote normalNote = new global::Sekai.Live.NormalNote(info2, id2, laneStart2, laneEnd2, category2, noteInfo2.SpeedRatio, noteInfo2.Type, global::Sekai.LiveUtility.GetLaneOffset(category2, liveBundleBuildData));
			global::Sekai.Live.NoteBase note = normalNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			if ((global::Sekai.Live.LongNote)normalNote.ParentNote == null)
			{
				musicScoreNoteList.Add(normalNote);
			}
		}

		private void ConvertFlickNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.NoteDirection direction = noteInfo2.Direction;
			global::Sekai.Live.MusicScoreInfo info2 = info;
			bool flag = isMirror;
			int id2 = id;
			int laneStart2 = laneStart;
			int laneEnd2 = laneEnd;
			global::Sekai.Live.NoteCategory category2 = category;
			global::Sekai.Live.FlickNote flickNote = new global::Sekai.Live.FlickNote(speedRatio: noteInfo2.SpeedRatio, type: noteInfo2.Type, laneOffset: global::Sekai.LiveUtility.GetLaneOffset(category2, liveBundleBuildData), screenDpiToInch: global::Sekai.LiveUtility.ScreenDpiToInch(liveBundleBuildData.FlickDistance), info: info2, id: id2, laneStart: laneStart2, laneEnd: laneEnd2, category: category2, direction: (!flag) ? direction : ((direction == global::Sekai.Live.NoteDirection.Right) ? global::Sekai.Live.NoteDirection.Left : ((global::Sekai.Live.NoteDirection)((((direction == global::Sekai.Live.NoteDirection.Left) ? 1 : 0) & 1) << 1))));
			global::Sekai.Live.NoteBase note = flickNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			if ((global::Sekai.Live.LongNote)flickNote.ParentNote == null)
			{
				musicScoreNoteList.Add(flickNote);
			}
		}

		private void ConvertLongNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			int id2 = id;
			int laneStart2 = laneStart;
			int laneEnd2 = laneEnd;
			global::Sekai.Live.NoteCategory category2 = category;
			global::Sekai.Live.LongNote longNote = new global::Sekai.Live.LongNote(info2, id2, laneStart2, laneEnd2, category2, noteInfo2.Type, noteInfo2.SpeedRatio, global::Sekai.LiveUtility.GetLaneOffset(category2, liveBundleBuildData), noteInfo.LineType);
			NoteInfo noteInfo3 = noteInfo;
			if (tmpLong.ContainsKey(noteInfo3.LongNo))
			{
				NoteInfo noteInfo4 = noteInfo;
				if (tmpLong[noteInfo4.LongNo] != null)
				{
					global::UnityEngine.Debug.LogError($"tmpLong[noteInfo.LongNo]被ってる LongNo:{noteInfo.LongNo}");
				}
			}
			global::Sekai.Live.NoteBase note = longNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			NoteInfo noteInfo5 = noteInfo;
			tmpLong[noteInfo5.LongNo] = ((longNote == null) ? null : (longNote as global::Sekai.Live.LongNote));
			musicScoreNoteList.Add(longNote);
		}

		private void ConvertGuideNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.GuideNote guideNote = new global::Sekai.Live.GuideNote(category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, bundleBuildData: liveBundleBuildData, speedRatio: noteInfo2.SpeedRatio, lineType: noteInfo2.LineType);
			NoteInfo noteInfo3 = noteInfo;
			if (tmpGuide.ContainsKey(noteInfo3.LongNo))
			{
				NoteInfo noteInfo4 = noteInfo;
				if (tmpGuide[noteInfo4.LongNo] != null)
				{
					global::UnityEngine.Debug.LogError($"tmpGuide[noteInfo.LongNo]被ってる LongNo:{noteInfo.LongNo}");
				}
			}
			global::Sekai.Live.NoteBase note = guideNote;
			GuideJoinCheck(ref noteInfo, ref note);
			NoteInfo noteInfo5 = noteInfo;
			tmpGuide[noteInfo5.LongNo] = ((guideNote == null) ? null : (guideNote as global::Sekai.Live.GuideNote));
			musicScoreNoteList.Add(guideNote);
		}

		private void ConvertGuideEndNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.GuideEndNote guideEndNote = new global::Sekai.Live.GuideEndNote(bundleBuildData: liveBundleBuildData, category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, speedRatio: noteInfo2.SpeedRatio);
			global::Sekai.Live.NoteBase note = guideEndNote;
			GuideJoinCheck(ref noteInfo, ref note);
			if ((global::Sekai.Live.LongNote)guideEndNote.ParentNote == null)
			{
				musicScoreNoteList.Add(guideEndNote);
			}
		}

		private void ConvertGuideHiddenNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category)
		{
			NoteInfo noteInfo2 = noteInfo;
			NoteInfo noteInfo5;
			global::Sekai.Live.MusicScoreInfo info2;
			global::Sekai.Live.NoteType type;
			if (tmpGuide.ContainsKey(noteInfo2.LongNo))
			{
				NoteInfo noteInfo3 = noteInfo;
				if (tmpGuide[noteInfo3.LongNo] != null)
				{
					NoteInfo noteInfo4 = noteInfo;
					global::Sekai.Live.GuideNote guideNote = tmpGuide[noteInfo4.LongNo];
					if (guideNote == null)
					{
						throw new global::System.NullReferenceException();
					}
					noteInfo5 = noteInfo;
					info2 = info;
					type = guideNote.Type;
					goto IL_014f;
				}
			}
			noteInfo5 = noteInfo;
			if (noteInfo5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			info2 = info;
			type = noteInfo5.Type;
			IL_014f:
			global::Sekai.Live.GuideHiddenConnectionNote guideHiddenConnectionNote = new global::Sekai.Live.GuideHiddenConnectionNote(bundleBuildData: liveBundleBuildData, category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: type, speedRatio: noteInfo5.SpeedRatio, lineType: noteInfo5.LineType);
			guideHiddenConnectionNote.SetSkip(noteInfo.IsSkip);
			GuideConnectionCheck(noteInfo, guideHiddenConnectionNote);
		}

		private void ConvertConnectionNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category)
		{
			NoteInfo noteInfo2 = noteInfo;
			NoteInfo noteInfo5;
			global::Sekai.Live.MusicScoreInfo info2;
			global::Sekai.Live.NoteType type;
			if (tmpLong.ContainsKey(noteInfo2.LongNo))
			{
				NoteInfo noteInfo3 = noteInfo;
				if (tmpLong[noteInfo3.LongNo] != null)
				{
					NoteInfo noteInfo4 = noteInfo;
					global::Sekai.Live.LongNote longNote = tmpLong[noteInfo4.LongNo];
					if (longNote == null)
					{
						throw new global::System.NullReferenceException();
					}
					noteInfo5 = noteInfo;
					info2 = info;
					type = longNote.Type;
					goto IL_014f;
				}
			}
			noteInfo5 = noteInfo;
			if (noteInfo5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			info2 = info;
			type = noteInfo5.Type;
			IL_014f:
			int id2 = id;
			int laneStart2 = laneStart;
			int laneEnd2 = laneEnd;
			global::Sekai.Live.NoteCategory category2 = category;
			global::Sekai.Live.ConnectionNote connectionNote = new global::Sekai.Live.ConnectionNote(info2, id2, laneStart2, laneEnd2, category2, type, noteInfo5.SpeedRatio, global::Sekai.LiveUtility.GetLaneOffset(category2, liveBundleBuildData), noteInfo.LineType);
			connectionNote.SetSkip(noteInfo.IsSkip);
			LongConnectionCheck(noteInfo, connectionNote);
		}

		private void ConvertHiddenNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category)
		{
			NoteInfo noteInfo2 = noteInfo;
			NoteInfo noteInfo5;
			global::Sekai.Live.MusicScoreInfo info2;
			global::Sekai.Live.NoteType type;
			if (tmpLong.ContainsKey(noteInfo2.LongNo))
			{
				NoteInfo noteInfo3 = noteInfo;
				if (tmpLong[noteInfo3.LongNo] != null)
				{
					NoteInfo noteInfo4 = noteInfo;
					global::Sekai.Live.LongNote longNote = tmpLong[noteInfo4.LongNo];
					if (longNote == null)
					{
						throw new global::System.NullReferenceException();
					}
					noteInfo5 = noteInfo;
					info2 = info;
					type = longNote.Type;
					goto IL_014f;
				}
			}
			noteInfo5 = noteInfo;
			if (noteInfo5 == null)
			{
				throw new global::System.NullReferenceException();
			}
			info2 = info;
			type = noteInfo5.Type;
			IL_014f:
			int id2 = id;
			int laneStart2 = laneStart;
			int laneEnd2 = laneEnd;
			global::Sekai.Live.NoteCategory category2 = category;
			global::Sekai.Live.HiddenConnectionNote hiddenConnectionNote = new global::Sekai.Live.HiddenConnectionNote(info2, id2, laneStart2, laneEnd2, category2, type, noteInfo5.SpeedRatio, global::Sekai.LiveUtility.GetLaneOffset(category2, liveBundleBuildData), noteInfo.LineType);
			hiddenConnectionNote.SetSkip(noteInfo.IsSkip);
			LongConnectionCheck(noteInfo, hiddenConnectionNote);
		}

		private void ConvertFrictionNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.FrictionNote frictionNote = new global::Sekai.Live.FrictionNote(bundleBuildData: liveBundleBuildData, category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, speedRatio: noteInfo2.SpeedRatio);
			global::Sekai.Live.NoteBase note = frictionNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			if ((global::Sekai.Live.LongNote)frictionNote.ParentNote == null)
			{
				musicScoreNoteList.Add(frictionNote);
			}
		}

		private void ConvertFrictionHideNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.FrictionHideNote frictionHideNote = new global::Sekai.Live.FrictionHideNote(bundleBuildData: liveBundleBuildData, category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, speedRatio: noteInfo2.SpeedRatio);
			global::Sekai.Live.NoteBase note = frictionHideNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			if ((global::Sekai.Live.LongNote)frictionHideNote.ParentNote == null)
			{
				musicScoreNoteList.Add(frictionHideNote);
			}
		}

		private void ConvertFrictionLongNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.FrictionLongNote frictionLongNote = new global::Sekai.Live.FrictionLongNote(category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, bundleBuildData: liveBundleBuildData, speedRatio: noteInfo2.SpeedRatio, lineType: noteInfo2.LineType);
			NoteInfo noteInfo3 = noteInfo;
			if (tmpLong.ContainsKey(noteInfo3.LongNo))
			{
				NoteInfo noteInfo4 = noteInfo;
				if (tmpLong[noteInfo4.LongNo] != null)
				{
					global::UnityEngine.Debug.LogError($"tmpLong[noteInfo.LongNo]被ってる LongNo:{noteInfo.LongNo}");
				}
			}
			global::Sekai.Live.NoteBase note = frictionLongNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			NoteInfo noteInfo5 = noteInfo;
			tmpLong[noteInfo5.LongNo] = ((frictionLongNote == null) ? null : (frictionLongNote as global::Sekai.Live.FrictionLongNote));
			musicScoreNoteList.Add(frictionLongNote);
		}

		private void ConvertFrictionHideLongNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			global::Sekai.Live.MusicScoreInfo info2 = info;
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = new global::Sekai.Live.FrictionHideLongNote(category: category, laneEnd: laneEnd, laneStart: laneStart, info: info2, id: id, type: noteInfo2.Type, bundleBuildData: liveBundleBuildData, speedRatio: noteInfo2.SpeedRatio, lineType: noteInfo2.LineType);
			NoteInfo noteInfo3 = noteInfo;
			if (tmpLong.ContainsKey(noteInfo3.LongNo))
			{
				NoteInfo noteInfo4 = noteInfo;
				if (tmpLong[noteInfo4.LongNo] != null)
				{
					global::UnityEngine.Debug.LogError($"tmpLong[noteInfo.LongNo]被ってる LongNo:{noteInfo.LongNo}");
				}
			}
			global::Sekai.Live.NoteBase note = frictionHideLongNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			NoteInfo noteInfo5 = noteInfo;
			tmpLong[noteInfo5.LongNo] = ((frictionHideLongNote == null) ? null : (frictionHideLongNote as global::Sekai.Live.FrictionHideLongNote));
			musicScoreNoteList.Add(frictionHideLongNote);
		}

		private void ConvertFrictionFlickNote(ref int id, ref NoteInfo noteInfo, ref global::Sekai.Live.MusicScoreInfo info, ref int laneStart, ref int laneEnd, ref global::Sekai.Live.NoteCategory category, bool isNeedCombo)
		{
			NoteInfo noteInfo2 = noteInfo;
			global::Sekai.Live.NoteDirection direction = noteInfo2.Direction;
			global::Sekai.Live.MusicScoreInfo info2 = info;
			bool flag = isMirror;
			global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = this.liveBundleBuildData;
			global::Sekai.Live.FrictionFlickNote frictionFlickNote = new global::Sekai.Live.FrictionFlickNote(id: id, laneStart: laneStart, laneEnd: laneEnd, category: category, speedRatio: noteInfo2.SpeedRatio, type: noteInfo2.Type, screenDpiToInch: global::Sekai.LiveUtility.ScreenDpiToInch(liveBundleBuildData.FlickDistance), laneOffset: global::Sekai.LiveUtility.GetLaneOffset(category, this.liveBundleBuildData), info: info2, direction: (!flag) ? direction : ((direction == global::Sekai.Live.NoteDirection.Right) ? global::Sekai.Live.NoteDirection.Left : ((global::Sekai.Live.NoteDirection)((((direction == global::Sekai.Live.NoteDirection.Left) ? 1 : 0) & 1) << 1))));
			global::Sekai.Live.NoteBase note = frictionFlickNote;
			LongJoinCheck(ref noteInfo, ref note, isNeedCombo);
			if ((global::Sekai.Live.LongNote)frictionFlickNote.ParentNote == null)
			{
				musicScoreNoteList.Add(frictionFlickNote);
			}
		}

		private void ConvertEventList()
		{
			global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = musicScoreEventList;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<float> list2 = new global::System.Collections.Generic.List<float>(eventInfoDict.Keys);
			list2.Sort();
			foreach (float item2 in list2)
			{
				foreach (EventInfo item3 in eventInfoDict[item2])
				{
					global::Sekai.Live.MusicScore musicScore = this.musicScore;
					global::Sekai.Live.MusicScoreInfo info = global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(item3.Bar, musicScoreInfos: musicScore.musicScoreInfoArray, barProgress: item3.BarProgress);
					global::Sekai.Live.FeverStartEvent feverStartEvent;
					global::Sekai.Live.MusicScoreInfo musicScoreInfo;
					global::Sekai.Live.FeverEndEvent item;
					switch (item3.EventType)
					{
					case EventType.FeverStart:
					{
						if (tmpFeverBeginEvent == null)
						{
							break;
						}
						feverStartEvent = new global::Sekai.Live.FeverStartEvent(info);
						float time = tmpFeverBeginEvent.MusicScoreInfo.time;
						float time2 = feverStartEvent.MusicScoreInfo.time;
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list3 = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>();
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list4 = musicScoreNoteList;
						for (int num = 0; num < list4.Count; num++)
						{
							global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = list4[num].NoteList;
							if (noteList.Count >= 1)
							{
								int num2 = 0;
								while (true)
								{
									if (noteList[num2].HasJudgment)
									{
										list3.Add(noteList[num2]);
									}
									if (num2 + 1 >= noteList.Count)
									{
										break;
									}
									num2++;
								}
							}
							list4 = musicScoreNoteList;
						}
						list3.Sort((global::Sekai.Live.NoteBase a, global::Sekai.Live.NoteBase b) =>
						{
							int bar = a.MusicScoreInfo.bar;
							float barProgress = a.MusicScoreInfo.barProgress;
							float time6 = a.MusicScoreInfo.time;
							float bpm = a.MusicScoreInfo.bpm;
							return time6.CompareTo(b.MusicScoreInfo.time);
						});
						global::Sekai.Live.FeverBeginEvent feverBeginEvent = tmpFeverBeginEvent;
						int count2 = list3.Count;
						int num4;
						if (count2 >= 1)
						{
							float time3 = feverBeginEvent.MusicScoreInfo.time;
							int num3 = 0;
							num4 = 0;
							while (true)
							{
								global::Sekai.Live.NoteBase noteBase = list3[num3];
								float time4 = noteBase.MusicScoreInfo.time;
								if (time4 >= time3 && time4 < (time2 - time) * 0.9f + time3)
								{
									noteBase.SetFever(fever: true);
									num4++;
								}
								if (count2 == num3 + 1)
								{
									break;
								}
								num3++;
							}
							feverBeginEvent = tmpFeverBeginEvent;
						}
						else
						{
							num4 = 0;
						}
						feverBeginEvent.Setup(num4);
						float time5 = feverStartEvent.MusicScoreInfo.time;
						int num5 = global::System.Math.Max(1, (int)(((long)((ulong)(count2 * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(count2 * 1717986919L) >> 63));
						if (count2 >= 1)
						{
							int num6 = 0;
							while (!(list3[num6].MusicScoreInfo.time >= time5))
							{
								if (count2 == num6 + 1)
								{
									goto IL_0723;
								}
								num6++;
							}
							global::Sekai.Live.NoteBase noteBase2 = ((num5 + num6 + -1 >= count2) ? list3[count2 + -1] : list3[num5 + num6 + -1]);
							if (noteBase2 != null)
							{
								musicScoreInfo = noteBase2.MusicScoreInfo;
								goto IL_0736;
							}
						}
						goto IL_0723;
					}
					case EventType.FeverBegin:
						tmpFeverBeginEvent = new global::Sekai.Live.FeverBeginEvent(info);
						break;
					case EventType.Skill:
						{
							musicScoreEventList.Add(new global::Sekai.Live.SkillEvent(info));
							break;
						}
						IL_0736:
						item = new global::Sekai.Live.FeverEndEvent(musicScoreInfo);
						musicScoreEventList.Add(tmpFeverBeginEvent);
						musicScoreEventList.Add(feverStartEvent);
						musicScoreEventList.Add(item);
						tmpFeverBeginEvent = null;
						break;
						IL_0723:
						musicScoreInfo = feverStartEvent.MusicScoreInfo;
						goto IL_0736;
					}
				}
			}
			musicScoreEventList.Sort((global::Sekai.Live.EventBase a, global::Sekai.Live.EventBase b) =>
			{
				int bar = a.MusicScoreInfo.bar;
				float barProgress = a.MusicScoreInfo.barProgress;
				float time6 = a.MusicScoreInfo.time;
				float bpm = a.MusicScoreInfo.bpm;
				return time6.CompareTo(b.MusicScoreInfo.time);
			});
		}

		private void LongJoinCheck(ref NoteInfo noteInfo, ref global::Sekai.Live.NoteBase note, bool isNeedCombo)
		{
			global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = this.liveBundleBuildData;
			NoteInfo noteInfo2 = noteInfo;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.Live.LongNote> dictionary = tmpLong;
			int key = noteInfo2.LongNo;
			int longNoteComboBeat = liveBundleBuildData.LongNoteComboBeat;
			if (dictionary.ContainsKey(key))
			{
				NoteInfo noteInfo3 = noteInfo;
				if (tmpLong[noteInfo3.LongNo] != null)
				{
					NoteInfo noteInfo4 = noteInfo;
					global::Sekai.Live.LongNote longNote = tmpLong[noteInfo4.LongNo];
					AddComboNote(noteInfo, note, isNeedCombo, longNote, longNoteComboBeat, this.liveBundleBuildData, musicScore.musicScoreInfoArray);
					longNote.AddNoteListAndSetupChildNote(note);
					note.SetParentNote(longNote);
					NoteInfo noteInfo5 = noteInfo;
					tmpLong[noteInfo5.LongNo] = null;
				}
			}
			global::Sekai.Live.NoteBase noteBase = note;
			if (noteBase != null)
			{
				bool flag = noteBase is global::Sekai.Live.FrictionHideNote;
				if (!flag || !flag)
				{
					bool flag2 = noteBase is global::Sekai.Live.FrictionHideLongNote;
					if (!flag2)
					{
						SameTimingCheck(ref note);
					}
					else if (!flag2)
					{
						SameTimingCheck(ref note);
					}
				}
			}
			else
			{
				SameTimingCheck(ref note);
			}
		}

		private static void AddComboNote(NoteInfo noteInfo, global::Sekai.Live.NoteBase note, bool isNeedCombo, global::Sekai.Live.LongNote longNote, int longNoteComboBeat, global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			if (!isNeedCombo)
			{
				return;
			}
			float barProgress = longNote.MusicScoreInfo.barProgress;
			int bar = longNote.MusicScoreInfo.bar;
			float barProgress2 = note.MusicScoreInfo.barProgress;
			int bar2 = note.MusicScoreInfo.bar;
			int num;
			if ((float)global::System.Math.Floor(barProgress * (float)longNoteComboBeat) == float.PositiveInfinity)
			{
				num = -2147483647;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(barProgress * (float)longNoteComboBeat);
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0) + 1;
			}
			int num3 = num + bar * longNoteComboBeat;
			int num4;
			if ((float)global::System.Math.Ceiling(barProgress2 * (float)longNoteComboBeat) == float.PositiveInfinity)
			{
				num4 = int.MaxValue;
			}
			else
			{
				float num5 = (float)global::System.Math.Ceiling(barProgress2 * (float)longNoteComboBeat);
				num4 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0) + -1;
			}
			if (num3 > num4 + bar2 * longNoteComboBeat)
			{
				return;
			}
			int num6;
			if ((float)global::System.Math.Floor(barProgress * (float)longNoteComboBeat) == float.PositiveInfinity)
			{
				num6 = -2147483647;
			}
			else
			{
				float num7 = (float)global::System.Math.Floor(barProgress * (float)longNoteComboBeat);
				num6 = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0) + 1;
			}
			int num8 = num6 + bar * longNoteComboBeat;
			while (true)
			{
				int num9 = num8;
				int num10 = longNoteComboBeat;
				int num11 = num9;
				int bar3 = num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				};
				int num12 = num8;
				int num13 = longNoteComboBeat;
				int num14 = num8;
				int num15 = longNoteComboBeat;
				int num16 = num14;
				longNote.AddHoldCombo(new global::Sekai.Live.LongHoldCombo(global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(bar3, (float)(num12 - num13 * num15 switch
				{
					0 => 0, 
					-1 => -num16, 
					_ => num16 / num15, 
				}) / (float)longNoteComboBeat, musicScoreInfoArray), longNote.Type, noteInfo.SpeedRatio, global::Sekai.LiveUtility.GetLaneOffset(global::Sekai.Live.NoteCategory.Combo, liveBundleBuildData)));
				int num17 = num8 + 1;
				int num18;
				if ((float)global::System.Math.Ceiling(barProgress2 * (float)longNoteComboBeat) == float.PositiveInfinity)
				{
					num18 = int.MaxValue;
				}
				else
				{
					float num19 = (float)global::System.Math.Ceiling(barProgress2 * (float)longNoteComboBeat);
					num18 = ((num19 == num19) ? ((!(num19 < 2.1474836E+09f)) ? int.MaxValue : ((num19 > -2.1474836E+09f) ? ((int)num19) : int.MinValue)) : 0) + -1;
				}
				if (num17 > num18 + bar2 * longNoteComboBeat)
				{
					break;
				}
				num8++;
			}
		}

		private void GuideJoinCheck(ref NoteInfo noteInfo, ref global::Sekai.Live.NoteBase note)
		{
			NoteInfo noteInfo2 = noteInfo;
			if (tmpGuide.ContainsKey(noteInfo2.LongNo))
			{
				NoteInfo noteInfo3 = noteInfo;
				if (tmpGuide[noteInfo3.LongNo] != null)
				{
					NoteInfo noteInfo4 = noteInfo;
					global::Sekai.Live.GuideNote guideNote = tmpGuide[noteInfo4.LongNo];
					guideNote.AddNoteListAndSetupChildNote(note);
					note.SetParentNote(guideNote);
					NoteInfo noteInfo5 = noteInfo;
					tmpGuide[noteInfo5.LongNo] = null;
				}
			}
		}

		private void LongConnectionCheck(NoteInfo noteInfo, global::Sekai.Live.NoteBase note)
		{
			if (tmpLong.ContainsKey(noteInfo.LongNo))
			{
				if (tmpLong[noteInfo.LongNo] == null)
				{
					global::UnityEngine.Debug.LogError("親ロングノーツがないんじゃない？");
				}
				else
				{
					tmpLong[noteInfo.LongNo].AddConnectionNote(note);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("親ロングノーツがないんじゃない？");
			}
		}

		private void GuideConnectionCheck(NoteInfo noteInfo, global::Sekai.Live.NoteBase note)
		{
			if (tmpGuide.ContainsKey(noteInfo.LongNo))
			{
				if (tmpGuide[noteInfo.LongNo] == null)
				{
					global::UnityEngine.Debug.LogError("親ロングノーツがないんじゃない？");
				}
				else
				{
					tmpGuide[noteInfo.LongNo].AddConnectionNote(note);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("親ロングノーツがないんじゃない？");
			}
		}

		private void SameTimingCheck(ref global::Sekai.Live.NoteBase note)
		{
			global::Sekai.Live.NoteBase noteBase = tmpPair;
			global::Sekai.Live.NoteBase noteBase2 = note;
			if (noteBase != null)
			{
				int bar = noteBase2.MusicScoreInfo.bar;
				float barProgress = noteBase2.MusicScoreInfo.barProgress;
				float time = noteBase2.MusicScoreInfo.time;
				float bpm = noteBase2.MusicScoreInfo.bpm;
				bool flag = time.Equals(noteBase.MusicScoreInfo.time);
				noteBase2 = note;
				if (!flag)
				{
					tmpPair = noteBase2;
					return;
				}
				global::Sekai.Live.INote pairNote = noteBase2.PairNote;
				global::Sekai.Live.NoteBase usedNote;
				if (pairNote != null)
				{
					if (pairNote is global::Sekai.Live.NoteBase)
					{
						usedNote = pairNote as global::Sekai.Live.NoteBase;
						SameTimingCheck(ref note, ref usedNote);
						return;
					}
				}
				else
				{
					global::Sekai.Live.NoteBase noteBase3 = tmpPair;
					global::Sekai.Live.INote pairNote2 = noteBase3.PairNote;
					if (pairNote2 == null)
					{
						if (!isShowPair)
						{
							tmpPair = noteBase2;
							return;
						}
						noteBase2.SetPairNote(noteBase3);
						tmpPair.SetPairNote(note);
						tmpPair = note;
						return;
					}
					if (pairNote2 is global::Sekai.Live.NoteBase)
					{
						usedNote = pairNote2 as global::Sekai.Live.NoteBase;
						SameTimingCheck(ref note, ref usedNote);
						return;
					}
				}
				usedNote = null;
				SameTimingCheck(ref note, ref usedNote);
			}
			else
			{
				tmpPair = noteBase2;
			}
		}

		private void SameTimingCheck(ref global::Sekai.Live.NoteBase note, ref global::Sekai.Live.NoteBase usedNote)
		{
			global::Sekai.Live.NoteBase[] array = new global::Sekai.Live.NoteBase[3] { note, usedNote, tmpPair }.OrderBy((global::Sekai.Live.NoteBase v) => v.LaneStart).ToArray();
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::Sekai.Live.NoteBase noteBase = array[(nint)num];
					global::Sekai.Live.INote pairNote = noteBase.PairNote;
					if (pairNote != null)
					{
						if (!(pairNote is global::Sekai.Live.NoteBase))
						{
							throw new global::System.InvalidCastException();
						}
						global::Sekai.Live.NoteBase noteBase2 = pairNote as global::Sekai.Live.NoteBase;
						if (isShowPair)
						{
							noteBase.SetPairNote(null);
							noteBase2.SetPairNote(null);
						}
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::Sekai.Live.NoteBase noteBase3 = array.Last();
			if (isShowPair)
			{
				array[0].SetPairNote(noteBase3);
				noteBase3.SetPairNote(array[0]);
			}
			tmpPair = noteBase3;
		}

		private bool LeadHeader(string line)
		{
			if (line.Contains("#REQUEST \"ticks_per_beat"))
			{
				ticksPerBeat = int.Parse(TicksPerBeatRegex.Match(line.Replace("\"", "")).Groups["ticks_per_beat"].Value);
				return false;
			}
			if (line.Contains("#TIL00"))
			{
				LoadHighSpeedInfo(line);
				return true;
			}
			if (line.Contains("#VOLUME"))
			{
				LoadVolumeInfo(line);
				return true;
			}
			if (line.Contains("#BPM"))
			{
				LoadBpmInfo(line);
			}
			return false;
		}

		private void LoadBpmInfo(string lineStr)
		{
			global::System.Text.RegularExpressions.Match match = BpmRegex.Match(lineStr);
			if (match.Success)
			{
				string key = match.Groups["bpm_id"].ToString();
				float value = float.Parse(match.Groups["bpm"].ToString());
				bpmMap[key] = value;
			}
		}

		private void LoadHighSpeedInfo(string lineStr)
		{
			string input = lineStr.Replace("\"", "").Replace("#TIL00: ", "").Replace(", ", "\r");
			global::System.Text.RegularExpressions.MatchCollection matchCollection = HighSpeedRegex.Matches(input);
			global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo> list = new global::System.Collections.Generic.List<global::Sekai.SUS.HighSpeedInfo>(matchCollection.Count);
			if (matchCollection.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (matchCollection[num].Success)
					{
						list.Add(new HighSpeedInfo(int.Parse(matchCollection[num].Groups["barIndex"].ToString()), int.Parse(matchCollection[num].Groups["tickOffset"].ToString()), float.Parse(matchCollection[num].Groups["speedRatio"].ToString())));
					}
					if (num + 1 >= matchCollection.Count)
					{
						break;
					}
					num++;
				}
				highSpeedInfos = list;
			}
			else
			{
				highSpeedInfos = list;
			}
		}

		private void LoadVolumeInfo(string lineStr)
		{
			string input = lineStr.Replace("\"", "").Replace("#VOLUME: ", "").Replace(", ", "\r");
			global::System.Text.RegularExpressions.MatchCollection matchCollection = VolumeRegex.Matches(input);
			global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo> list = new global::System.Collections.Generic.List<global::Sekai.SUS.VolumeInfo>(matchCollection.Count);
			if (matchCollection.Count >= 1)
			{
				int num = 0;
				while (true)
				{
					if (matchCollection[num].Success)
					{
						list.Add(new VolumeInfo(int.Parse(matchCollection[num].Groups["barIndex"].ToString()), int.Parse(matchCollection[num].Groups["tickOffset"].ToString()), float.Parse(matchCollection[num].Groups["volume"].ToString())));
					}
					if (num + 1 >= matchCollection.Count)
					{
						break;
					}
					num++;
				}
				volumeInfos = list;
			}
			else
			{
				volumeInfos = list;
			}
		}

		private void LoadEvent(string lineStr)
		{
			global::System.Text.RegularExpressions.Match match = EventNotesRegex.Match(lineStr);
			if (match.Success)
			{
				int bar = int.Parse(match.Groups["bar"].ToString());
				string text = match.Groups["event_type"].ToString();
				string text2 = match.Groups["data"].ToString().Replace("\r", string.Empty);
				if (text2.Contains(","))
				{
					global::System.Text.RegularExpressions.MatchCollection matchCollection = NotesSpeedRatioRegex.Matches(text2);
					if (!(text == "02") && !(text == "08"))
					{
						string[] array = global::CP.TextUtility.SubstringAtCount(text, 1);
						int num = int.Parse(array[0]);
						int noteLine = GetNoteLine(array[1]);
						global::System.Collections.Generic.List<(string, float)> list = new global::System.Collections.Generic.List<(string, float)>();
						if (matchCollection.Count >= 1)
						{
							int num2 = 0;
							while (true)
							{
								global::System.Text.RegularExpressions.Match match2 = matchCollection[num2];
								if (match2.Success)
								{
									string item = match2.Groups["data"].ToString();
									float item2 = float.Parse(match2.Groups["speedRatio"].ToString());
									(string, float) tuple = default;
									list.Add((item, item2));
								}
								if (num2 + 1 >= matchCollection.Count)
								{
									break;
								}
								num2++;
							}
						}
						string[] values = list.Select(((string, float) v) => v.Item1).ToArray();
						float[] speedRatios = list.Select(((string, float) v) => v.Item2).ToArray();
						if (this == null)
						{
							throw new global::System.NullReferenceException();
						}
						if ((uint)num <= 9u && (((((uint)(1 << num) >> 1) & 7) << 1) | ((((uint)(1 << num) >> 5) & 1) << 5) | ((((uint)(1 << num) >> 9) & 1) << 9)) != 0)
						{
							CreateNoteBarData(bar, num, noteLine, values, speedRatios);
						}
					}
				}
				else
				{
					string text3 = text2.Replace(" ", string.Empty);
					string[] values = global::CP.TextUtility.SubstringAtCount(text3, 2);
					if (text == "02")
					{
						CreateTimeSignaturesEventBarData(bar, text3);
					}
					else if (text == "08")
					{
						CreateBpmEventBarData(bar, values);
					}
					else
					{
						string[] array2 = global::CP.TextUtility.SubstringAtCount(text, 1);
						int num = int.Parse(array2[0]);
						int noteLine = GetNoteLine(array2[1]);
						if ((uint)num <= 9u && (((((uint)(1 << num) >> 1) & 7) << 1) | ((((uint)(1 << num) >> 5) & 1) << 5) | ((((uint)(1 << num) >> 9) & 1) << 9)) != 0)
						{
							CreateNoteBarData(bar, num, noteLine, values, null);
						}
					}
				}
			}
			global::System.Text.RegularExpressions.Match match3 = EventLongNotesRegex.Match(lineStr);
			if (!match3.Success)
			{
				return;
			}
			int bar2 = int.Parse(match3.Groups["bar"].ToString());
			int num3 = int.Parse(match3.Groups["noteType"].ToString());
			int noteLine2 = GetNoteLine(match3.Groups["lineNo"].ToString());
			int num4 = int.Parse(match3.Groups["longNo"].ToString(), global::System.Globalization.NumberStyles.HexNumber);
			string text4 = match3.Groups["data"].ToString().Replace("\r", string.Empty);
			if (text4.Contains(","))
			{
				global::System.Text.RegularExpressions.MatchCollection matchCollection2 = NotesSpeedRatioRegex.Matches(text4);
				global::System.Collections.Generic.List<(string, float)> list2 = new global::System.Collections.Generic.List<(string, float)>();
				if (matchCollection2.Count >= 1)
				{
					int num5 = 0;
					while (true)
					{
						global::System.Text.RegularExpressions.Match match4 = matchCollection2[num5];
						if (match4.Success)
						{
							string item3 = match4.Groups["data"].ToString();
							float item4 = float.Parse(match4.Groups["speedRatio"].ToString());
							(string, float) tuple2 = default;
							list2.Add((item3, item4));
						}
						if (num5 + 1 >= matchCollection2.Count)
						{
							break;
						}
						num5++;
					}
				}
				string[] values2 = list2.Select(((string, float) v) => v.Item1).ToArray();
				float[] speedRatios2 = list2.Select(((string, float) v) => v.Item2).ToArray();
				if (this == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ((uint)num3 <= 9u && (((((uint)(1 << num3) >> 1) & 7) << 1) | ((((uint)(1 << num3) >> 5) & 1) << 5) | ((((uint)(1 << num3) >> 9) & 1) << 9)) != 0)
				{
					CreateNoteBarData(bar2, num3, noteLine2, values2, speedRatios2, num4);
				}
			}
			else
			{
				string[] values2 = global::CP.TextUtility.SubstringAtCount(text4, 2);
				if ((uint)num3 <= 9u && (((((uint)(1 << num3) >> 1) & 7) << 1) | ((((uint)(1 << num3) >> 5) & 1) << 5) | ((((uint)(1 << num3) >> 9) & 1) << 9)) != 0)
				{
					CreateNoteBarData(bar2, num3, noteLine2, values2, null, num4);
				}
			}
		}

		private void CreateTimeSignaturesEventBarData(int bar, string data)
		{
			if (data.IsNullOrEmpty())
			{
				object[] array = new object[2] { data, null };
				object obj = bar;
				if (obj != null)
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("TimeSignatures設定が不正{0}. 小節:{1}", array);
				}
				else
				{
					array[1] = obj;
					global::CP.LogUtility.LogError("TimeSignatures設定が不正{0}. 小節:{1}", array);
				}
			}
			else
			{
				float timeSignature = float.Parse(data);
				timeSignaturesInfos.Add(new TimeSignatureInfo(timeSignature, bar));
			}
		}

		private void CreateBpmEventBarData(int bar, string[] values)
		{
			int num = values.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				string text = values[(nint)num2];
				if (!(text == "00"))
				{
					if (bpmMap.ContainsKey(text))
					{
						float bpm = bpmMap[text];
						int num4 = values.Length;
						bpmInfos.Add(new BpmInfo(bpm, bar, (float)num3 / (float)num));
					}
					else
					{
						global::CP.LogUtility.LogError("BPM設定が不正{0}. 小節:{1}", text, bar);
					}
				}
				if (num2 + 1L >= values.Length)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		private void CreateBarData(int bar, int laneType, int lane, string[] values, float[] speedRatios, int longNo = -1)
		{
			if ((uint)laneType <= 9u && (((((uint)(1 << laneType) >> 1) & 7) << 1) | ((((uint)(1 << laneType) >> 5) & 1) << 5) | ((((uint)(1 << laneType) >> 9) & 1) << 9)) != 0)
			{
				CreateNoteBarData(bar, laneType, lane, values, speedRatios, longNo);
			}
		}

		private void CreateNoteBarData(int bar, int laneType, int lane, string[] values, float[] speedRatios, int longNo = -1)
		{
			if (values.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				string text = values[(nint)num];
				float speedRatio;
				int num3;
				int noteWidth;
				EventType eventType;
				global::Sekai.Live.NoteCategory category;
				int num5;
				global::Sekai.Live.NoteType type;
				global::Sekai.Live.NoteDirection direction;
				global::Sekai.Live.NoteLineType lineType;
				if (!(text == "00"))
				{
					speedRatio = ((speedRatios == null) ? 1f : speedRatios[(nint)num]);
					num3 = values.Length;
					string[] array = global::CP.TextUtility.SubstringAtCount(text, 1);
					int num4 = int.Parse(array[0]);
					noteWidth = GetNoteWidth(array[1]);
					if (lane == 13)
					{
						if (laneType == 1)
						{
							if (num4 != 2)
							{
								if (num4 != 1)
								{
									goto IL_0683;
								}
								eventType = EventType.FeverBegin;
							}
							else
							{
								eventType = EventType.FeverStart;
							}
							goto IL_047c;
						}
					}
					else if (longNo != -1)
					{
						if (laneType != 9)
						{
							if (laneType == 3 && (uint)(num4 + -1) <= 4u)
							{
								switch (num4 + -1)
								{
								case 4:
									break;
								case 2:
									category = global::Sekai.Live.NoteCategory.Connection;
									num5 = longNo;
									goto IL_0618;
								case 1:
									num5 = longNo;
									category = global::Sekai.Live.NoteCategory.Normal;
									goto IL_0618;
								default:
									category = global::Sekai.Live.NoteCategory.Long;
									num5 = longNo;
									goto IL_0618;
								case 3:
									goto IL_0683;
								}
								category = global::Sekai.Live.NoteCategory.Hidden;
								num5 = longNo;
								goto IL_0618;
							}
						}
						else if ((uint)(num4 + -1) <= 4u)
						{
							switch (num4 + -1)
							{
							case 2:
							case 4:
								break;
							case 1:
								category = global::Sekai.Live.NoteCategory.GuideEnd;
								num5 = longNo;
								goto IL_0618;
							default:
								category = global::Sekai.Live.NoteCategory.Guide;
								num5 = longNo;
								goto IL_0618;
							case 3:
								goto IL_0683;
							}
							category = global::Sekai.Live.NoteCategory.GuideHidden;
							num5 = longNo;
							goto IL_0618;
						}
					}
					else if (laneType != 5)
					{
						if (laneType == 1 && (uint)(num4 + -1) <= 7u)
						{
							switch (num4 + -1)
							{
							case 7:
								category = global::Sekai.Live.NoteCategory.FrictionHide;
								goto IL_04bc;
							case 6:
								break;
							case 5:
								category = global::Sekai.Live.NoteCategory.Friction;
								goto IL_04bc;
							case 4:
								category = global::Sekai.Live.NoteCategory.Friction;
								num5 = -1;
								goto IL_0618;
							case 3:
								eventType = EventType.Skill;
								goto IL_047c;
							case 2:
								category = global::Sekai.Live.NoteCategory.Skip;
								num5 = -1;
								goto IL_0618;
							case 1:
								category = global::Sekai.Live.NoteCategory.Normal;
								goto IL_04bc;
							default:
								num5 = -1;
								category = global::Sekai.Live.NoteCategory.Normal;
								goto IL_0618;
								IL_04bc:
								type = global::Sekai.Live.NoteType.Critical;
								num5 = -1;
								direction = global::Sekai.Live.NoteDirection.Default;
								lineType = global::Sekai.Live.NoteLineType.Linear;
								goto IL_0645;
							}
							category = global::Sekai.Live.NoteCategory.FrictionHide;
							num5 = -1;
							goto IL_0618;
						}
					}
					else if ((uint)(num4 + -1) <= 5u)
					{
						switch (num4 + -1)
						{
						case 4:
						case 5:
							lineType = global::Sekai.Live.NoteLineType.EaseOut;
							goto IL_05ca;
						case 3:
							direction = global::Sekai.Live.NoteDirection.Right;
							goto IL_059a;
						case 2:
							direction = global::Sekai.Live.NoteDirection.Left;
							goto IL_059a;
						case 1:
							{
								lineType = global::Sekai.Live.NoteLineType.EaseIn;
								goto IL_05ca;
							}
							IL_059a:
							category = global::Sekai.Live.NoteCategory.Flick;
							type = global::Sekai.Live.NoteType.Default;
							num5 = -1;
							lineType = global::Sekai.Live.NoteLineType.Linear;
							goto IL_0645;
							IL_05ca:
							category = global::Sekai.Live.NoteCategory.Normal;
							type = global::Sekai.Live.NoteType.Default;
							direction = global::Sekai.Live.NoteDirection.Default;
							num5 = -1;
							goto IL_0645;
						}
						category = global::Sekai.Live.NoteCategory.Flick;
						num5 = -1;
						goto IL_0618;
					}
				}
				goto IL_0683;
				IL_0645:
				AddNoteInfo(bar, (float)num2 / (float)num3, lane, noteWidth, category, speedRatio, type, direction, lineType, num5);
				IL_0683:
				if (num + 1L >= values.Length)
				{
					break;
				}
				num++;
				num2++;
				continue;
				IL_0618:
				type = global::Sekai.Live.NoteType.Default;
				direction = global::Sekai.Live.NoteDirection.Default;
				lineType = global::Sekai.Live.NoteLineType.Linear;
				goto IL_0645;
				IL_047c:
				AddEventInfo(bar, (float)num2 / (float)num3, eventType);
				goto IL_0683;
			}
		}

		private void AddEventInfo(int bar, float barProgress, EventType eventType)
		{
			if (!eventInfoDict.ContainsKey((float)bar + barProgress))
			{
				eventInfoDict.Add((float)bar + barProgress, new global::System.Collections.Generic.List<global::Sekai.SUS.EventInfo>());
			}
			eventInfoDict[(float)bar + barProgress].Add(new EventInfo(bar, barProgress, eventType));
		}

		private void AddNoteInfo(int bar, float barProgress, int lane, int width, global::Sekai.Live.NoteCategory category, float speedRatio, global::Sekai.Live.NoteType type = global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection direction = global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType lineType = global::Sekai.Live.NoteLineType.Linear, int longNo = -1)
		{
			object[] array;
			string formatMessage;
			if (width != -1)
			{
				if ((uint)lane >> 31 << 31 == 0)
				{
					if (width + lane < 13)
					{
						if ((uint)(category + -9) >= 3u)
						{
							AddNormalNoteInfo(bar, barProgress, lane, width, category, speedRatio, type, direction, lineType, longNo);
						}
						AddGuideInfo(bar, barProgress, lane, width, category, speedRatio, type, direction, lineType, longNo);
						return;
					}
					array = new object[1];
					object obj = bar;
					if (obj != null)
					{
						if (!(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = obj;
						formatMessage = "レーン右端が無効なエリア. 小節:{0}";
					}
					else
					{
						array[0] = obj;
						formatMessage = "レーン右端が無効なエリア. 小節:{0}";
					}
				}
				else
				{
					array = new object[1];
					object obj3 = bar;
					if (obj3 != null)
					{
						if (!(obj3 is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = obj3;
						formatMessage = "レーン左端が無効なエリア. 小節:{0}";
					}
					else
					{
						array[0] = obj3;
						formatMessage = "レーン左端が無効なエリア. 小節:{0}";
					}
				}
			}
			else
			{
				array = new object[1];
				object obj5 = bar;
				if (obj5 != null)
				{
					if (!(obj5 is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					array[0] = obj5;
					formatMessage = "ノーツの長さが不正. 小節:{0}";
				}
				else
				{
					array[0] = obj5;
					formatMessage = "ノーツの長さが不正. 小節:{0}";
				}
			}
			global::CP.LogUtility.LogError(formatMessage, array);
			return;
		}

		private void AddNormalNoteInfo(int bar, float barProgress, int lane, int width, global::Sekai.Live.NoteCategory category, float speedRatio, global::Sekai.Live.NoteType type = global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection direction = global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType lineType = global::Sekai.Live.NoteLineType.Linear, int longNo = -1)
		{
			if (!noteInfoDict.ContainsKey((float)bar + barProgress))
			{
				noteInfoDict.Add((float)bar + barProgress, new global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>());
			}
			bool flag = noteInfoDict[(float)bar + barProgress].ContainsKey(lane);
			global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo> dictionary = noteInfoDict[(float)bar + barProgress];
			int place = PlaceFor(dictionary, lane, longNo);
			if (place != lane)
			{
				if (!dictionary.ContainsKey(place))
				{
					NoteInfo first = dictionary[lane];
					dictionary.Add(place, new NoteInfo(bar, barProgress, lane, width, WithoutSlide(first.Category), first.Type, first.Direction, first.LineType, speedRatio, longNo));
				}
				dictionary[place].Update(category, type, direction, lineType, speedRatio, longNo);
			}
			else if (flag)
			{
				dictionary[lane].Update(category, type, direction, lineType, speedRatio, longNo);
			}
			else
			{
				dictionary.Add(lane, new NoteInfo(bar, barProgress, lane, width, category, type, direction, lineType, speedRatio, longNo));
			}
		}

		private void AddGuideInfo(int bar, float barProgress, int lane, int width, global::Sekai.Live.NoteCategory category, float speedRatio, global::Sekai.Live.NoteType type = global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection direction = global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType lineType = global::Sekai.Live.NoteLineType.Linear, int longNo = -1)
		{
			global::Sekai.Live.NoteType type2;
			global::Sekai.Live.NoteLineType lineType2;
			global::Sekai.Live.NoteDirection direction2;
			if (!noteInfoDict.ContainsKey((float)bar + barProgress))
			{
				type2 = type;
				lineType2 = lineType;
				direction2 = direction;
			}
			else if (!noteInfoDict[(float)bar + barProgress].ContainsKey(lane))
			{
				type2 = type;
				lineType2 = lineType;
				direction2 = direction;
			}
			else
			{
				global::Sekai.Live.NoteType type3 = noteInfoDict[(float)bar + barProgress][lane].Type;
				type2 = ((noteInfoDict[(float)bar + barProgress][lane].Type != global::Sekai.Live.NoteType.Default) ? noteInfoDict[(float)bar + barProgress][lane].Type : ((type3 == global::Sekai.Live.NoteType.Critical) ? global::Sekai.Live.NoteType.Critical : type));
				direction2 = ((noteInfoDict[(float)bar + barProgress][lane].Direction != global::Sekai.Live.NoteDirection.Default) ? noteInfoDict[(float)bar + barProgress][lane].Direction : direction);
				lineType2 = ((noteInfoDict[(float)bar + barProgress][lane].LineType != global::Sekai.Live.NoteLineType.Linear) ? noteInfoDict[(float)bar + barProgress][lane].LineType : lineType);
			}
			if ((uint)(category + -9) <= 2u)
			{
				if (!guideInfoDict.ContainsKey((float)bar + barProgress))
				{
					guideInfoDict.Add((float)bar + barProgress, new global::System.Collections.Generic.Dictionary<int, global::Sekai.SUS.NoteInfo>());
				}
				int place = PlaceFor(guideInfoDict[(float)bar + barProgress], lane, longNo);
				if (place != lane)
				{
					guideInfoDict[(float)bar + barProgress][place] = new NoteInfo(bar, barProgress, lane, width, category, type2, direction2, lineType2, speedRatio, longNo);
					return;
				}
				if (!guideInfoDict[(float)bar + barProgress].ContainsKey(lane))
				{
					guideInfoDict[(float)bar + barProgress].Add(lane, new NoteInfo(bar, barProgress, lane, width, category, type2, direction2, lineType2, speedRatio, longNo));
				}
			}
			if (guideInfoDict.ContainsKey((float)bar + barProgress) && guideInfoDict[(float)bar + barProgress].ContainsKey(lane))
			{
				guideInfoDict[(float)bar + barProgress][lane].Update(category, type2, direction2, lineType2, speedRatio, longNo);
			}
		}

		private int GetNoteLine(string lineNo)
		{
			uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(lineNo);
			if (num <= 923577301)
			{
				if (num <= 856466825)
				{
					if (num <= 822911587)
					{
						switch (num)
						{
						case 822911587u:
							if (!(lineNo == "4"))
							{
								break;
							}
							return 2;
						case 806133968u:
							if (!(lineNo == "5"))
							{
								break;
							}
							return 3;
						}
					}
					else
					{
						switch (num)
						{
						case 856466825u:
							if (!(lineNo == "6"))
							{
								break;
							}
							return 4;
						case 839689206u:
							if (!(lineNo == "7"))
							{
								break;
							}
							return 5;
						}
					}
				}
				else if (num <= 890022063)
				{
					switch (num)
					{
					case 890022063u:
					{
						bool flag = lineNo == "0";
						break;
					}
					case 873244444u:
					{
						bool flag = lineNo == "1";
						break;
					}
					}
				}
				else
				{
					switch (num)
					{
					case 923577301u:
						if (!(lineNo == "2"))
						{
							break;
						}
						return 0;
					case 906799682u:
						if (!(lineNo == "3"))
						{
							break;
						}
						return 1;
					}
				}
			}
			else if (num <= 3775669363u)
			{
				if (num <= 1024243015)
				{
					switch (num)
					{
					case 1024243015u:
						if (!(lineNo == "8"))
						{
							break;
						}
						return 6;
					case 1007465396u:
						if (!(lineNo == "9"))
						{
							break;
						}
						return 7;
					}
				}
				else
				{
					switch (num)
					{
					case 3775669363u:
						if (!(lineNo == "d"))
						{
							break;
						}
						return 11;
					case 3758891744u:
						if (!(lineNo == "e"))
						{
							break;
						}
						return -2;
					}
				}
			}
			else if (num <= 3826002220u)
			{
				switch (num)
				{
				case 3826002220u:
					if (!(lineNo == "a"))
					{
						break;
					}
					return 8;
				case 3809224601u:
					if (!(lineNo == "f"))
					{
						break;
					}
					return 13;
				}
			}
			else
			{
				switch (num)
				{
				case 3876335077u:
					if (!(lineNo == "b"))
					{
						break;
					}
					return 9;
				case 3859557458u:
					if (!(lineNo == "c"))
					{
						break;
					}
					return 10;
				}
			}
			return -1;
		}

		private int GetNoteWidth(string noteWidth)
		{
			uint num = _003CPrivateImplementationDetails_003E.ComputeStringHash(noteWidth);
			if (num <= 923577301)
			{
				if (num <= 839689206)
				{
					switch (num)
					{
					case 839689206u:
						if (!(noteWidth == "7"))
						{
							break;
						}
						return 7;
					case 822911587u:
						if (!(noteWidth == "4"))
						{
							break;
						}
						return 4;
					case 806133968u:
						if (!(noteWidth == "5"))
						{
							break;
						}
						return 5;
					}
				}
				else if (num <= 873244444)
				{
					switch (num)
					{
					case 873244444u:
						if (!(noteWidth == "1"))
						{
							break;
						}
						return 1;
					case 856466825u:
						if (!(noteWidth == "6"))
						{
							break;
						}
						return 6;
					}
				}
				else
				{
					switch (num)
					{
					case 923577301u:
						if (!(noteWidth == "2"))
						{
							break;
						}
						return 2;
					case 906799682u:
						if (!(noteWidth == "3"))
						{
							break;
						}
						return 3;
					}
				}
			}
			else if (num <= 3758891744u)
			{
				switch (num)
				{
				case 1024243015u:
					if (!(noteWidth == "8"))
					{
						break;
					}
					return 8;
				case 1007465396u:
					if (!(noteWidth == "9"))
					{
						break;
					}
					return 9;
				case 3758891744u:
					if (!(noteWidth == "e"))
					{
						break;
					}
					return 14;
				}
			}
			else if (num <= 3826002220u)
			{
				switch (num)
				{
				case 3826002220u:
					if (!(noteWidth == "a"))
					{
						break;
					}
					return 10;
				case 3775669363u:
					if (!(noteWidth == "d"))
					{
						break;
					}
					return 13;
				}
			}
			else
			{
				switch (num)
				{
				case 3876335077u:
					if (!(noteWidth == "b"))
					{
						break;
					}
					return 11;
				case 3859557458u:
					if (!(noteWidth == "c"))
					{
						break;
					}
					return 12;
				}
			}
			return -1;
		}

		private void ResettingNote()
		{
			musicScoreNoteList.ToList().ForEach((global::Sekai.Live.NoteBase data, int index) =>
			{
				if (data.Category == global::Sekai.Live.NoteCategory.Long || data.Category == global::Sekai.Live.NoteCategory.FrictionLong || data.Category == global::Sekai.Live.NoteCategory.FrictionHideLong)
				{
					global::Sekai.Live.NoteBase data2 = data;
					Resetting(ref data2);
					musicScoreNoteList[index] = data;
				}
			});
		}

		private void Resetting(ref global::Sekai.Live.NoteBase data)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.INote> list = data.ViewNoteList.Where((global::Sekai.Live.INote x) => !x.IsSkip).ToList();
			if (list.Count + -1 < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				GetSkipData(list[num], list[num + 1], ref data);
				if (num + 1 >= list.Count + -1)
				{
					break;
				}
				num++;
			}
		}

		private void GetSkipData(global::Sekai.Live.INote startNote, global::Sekai.Live.INote endNote, ref global::Sekai.Live.NoteBase data)
		{
			int id = startNote.Id;
			int id2 = endNote.Id;
			global::Sekai.Live.NoteBase noteBase = data;
			int num = 0;
			bool flag = false;
			while (true)
			{
				global::System.Collections.Generic.List<global::Sekai.Live.INote> viewNoteList = noteBase.ViewNoteList;
				if (num >= viewNoteList.Count)
				{
					break;
				}
				if (viewNoteList[num].Id != id)
				{
					if (data.ViewNoteList[num].Id == id2)
					{
						break;
					}
					if (!flag)
					{
						flag = false;
						goto IL_7556;
					}
					if (data.ViewNoteList[num].IsSkip)
					{
						global::Sekai.Live.MusicScoreInfo musicScoreInfo = endNote.MusicScoreInfo;
						global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = data.ViewNoteList[num].MusicScoreInfo;
						global::Sekai.Live.MusicScoreInfo musicScoreInfo3 = endNote.MusicScoreInfo;
						global::Sekai.Live.MusicScoreInfo musicScoreInfo4 = startNote.MusicScoreInfo;
						float noteLineParentProgress = global::Sekai.Live.LiveConfig.GetNoteLineParentProgress(data.ViewNoteList[num].MusicScoreInfo.time, startNote, endNote);
						float laneStartF = startNote.LaneStartF;
						float laneEndF = startNote.LaneEndF;
						float laneStartF2 = endNote.LaneStartF;
						float laneEndF2 = endNote.LaneEndF;
						float laneEndF3 = startNote.LaneEndF;
						float laneStartF3 = startNote.LaneStartF;
						float laneEndF4 = endNote.LaneEndF;
						float laneStartF4 = endNote.LaneStartF;
						global::Sekai.Live.INote note = data.ViewNoteList[num];
						float num2 = (laneStartF + laneEndF) * 0.5f;
						float num7;
						if (!(noteLineParentProgress < 0f))
						{
							float num3 = 1f;
							float num4 = noteLineParentProgress;
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
							uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
						}
						else
						{
							num7 = 0f;
						}
						float num8 = num2 + num7 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num9 = laneEndF3 - laneStartF3;
						float num15;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num10 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num11 = 1f;
							float num12 = num10;
							uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
							uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
							num15 = 1f - ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 < num11)) ? num11 : num12))))));
						}
						else
						{
							num15 = 1f;
						}
						float num26;
						if (!(num15 < 0f))
						{
							float num21;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num16 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num17 = 1f;
								float num18 = num16;
								uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
								uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
								num21 = 1f - ((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 < num17)) ? num17 : num18))))));
							}
							else
							{
								num21 = 1f;
							}
							float num22 = 1f;
							float num23 = num21;
							uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
							uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
							num26 = ((num23 == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | num25)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : ((!(num23 < num22)) ? num22 : num23))))));
						}
						else
						{
							num26 = 0f;
						}
						float num57;
						if (!(num8 - (num9 + num26 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num27 = (laneStartF + laneEndF) * 0.5f;
							float num32;
							if (!(noteLineParentProgress < 0f))
							{
								float num28 = 1f;
								float num29 = noteLineParentProgress;
								uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
								uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
								num32 = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
							}
							else
							{
								num32 = 0f;
							}
							float num33 = num27 + num32 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num34 = laneEndF3 - laneStartF3;
							float num40;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num35 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num36 = 1f;
								float num37 = num35;
								uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
								uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
								num40 = 1f - ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(num37 < num36)) ? num36 : num37))))));
							}
							else
							{
								num40 = 1f;
							}
							float num51;
							if (!(num40 < 0f))
							{
								float num46;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num41 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num42 = 1f;
									float num43 = num41;
									uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
									uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
									num46 = 1f - ((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : ((!(num43 < num42)) ? num42 : num43))))));
								}
								else
								{
									num46 = 1f;
								}
								float num47 = 1f;
								float num48 = num46;
								uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
								uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
								num51 = ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : ((!(num48 < num47)) ? num47 : num48))))));
							}
							else
							{
								num51 = 0f;
							}
							float num52 = num33 - (num34 + num51 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num53 = 11f;
							float num54 = num52;
							uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
							uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
							num57 = ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 < num53)) ? num53 : num54))))));
						}
						else
						{
							num57 = 0f;
						}
						int laneStart;
						if ((float)global::System.Math.Floor(num57) == float.PositiveInfinity)
						{
							laneStart = int.MinValue;
						}
						else
						{
							float num58 = (laneStartF + laneEndF) * 0.5f;
							float num63;
							if (!(noteLineParentProgress < 0f))
							{
								float num59 = 1f;
								float num60 = noteLineParentProgress;
								uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
								uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
								num63 = ((num60 == num59) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | num62)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : ((!(num60 < num59)) ? num59 : num60))))));
							}
							else
							{
								num63 = 0f;
							}
							float num64 = num58 + num63 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num65 = laneEndF3 - laneStartF3;
							float num71;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num66 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num67 = 1f;
								float num68 = num66;
								uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
								uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
								num71 = 1f - ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 < num67)) ? num67 : num68))))));
							}
							else
							{
								num71 = 1f;
							}
							float num82;
							if (!(num71 < 0f))
							{
								float num77;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num72 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num73 = 1f;
									float num74 = num72;
									uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
									uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
									num77 = 1f - ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 < num73)) ? num73 : num74))))));
								}
								else
								{
									num77 = 1f;
								}
								float num78 = 1f;
								float num79 = num77;
								uint num80 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
								uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num78);
								num82 = ((num79 == num78) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | num81)) : (((num80 & 0x7FFFFFFF) > 2139095040 && (num80 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num80 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num80 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : ((!(num79 < num78)) ? num78 : num79))))));
							}
							else
							{
								num82 = 0f;
							}
							float num113;
							if (!(num64 - (num65 + num82 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
							{
								float num83 = (laneStartF + laneEndF) * 0.5f;
								float num88;
								if (!(noteLineParentProgress < 0f))
								{
									float num84 = 1f;
									float num85 = noteLineParentProgress;
									uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
									uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
									num88 = ((num85 == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(num85 < num84)) ? num84 : num85))))));
								}
								else
								{
									num88 = 0f;
								}
								float num89 = num83 + num88 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
								float num90 = laneEndF3 - laneStartF3;
								float num96;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num91 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num92 = 1f;
									float num93 = num91;
									uint num94 = (uint)global::System.BitConverter.SingleToInt32Bits(num93);
									uint num95 = (uint)global::System.BitConverter.SingleToInt32Bits(num92);
									num96 = 1f - ((num93 == num92) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | num95)) : (((num94 & 0x7FFFFFFF) > 2139095040 && (num94 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040 && (num95 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : (((num94 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num94 | 0x400000)) : (((num95 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num95 | 0x400000)) : ((!(num93 < num92)) ? num92 : num93))))));
								}
								else
								{
									num96 = 1f;
								}
								float num107;
								if (!(num96 < 0f))
								{
									float num102;
									if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
									{
										float num97 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
										float num98 = 1f;
										float num99 = num97;
										uint num100 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
										uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num98);
										num102 = 1f - ((num99 == num98) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | num101)) : (((num100 & 0x7FFFFFFF) > 2139095040 && (num100 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num100 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num100 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : ((!(num99 < num98)) ? num98 : num99))))));
									}
									else
									{
										num102 = 1f;
									}
									float num103 = 1f;
									float num104 = num102;
									uint num105 = (uint)global::System.BitConverter.SingleToInt32Bits(num104);
									uint num106 = (uint)global::System.BitConverter.SingleToInt32Bits(num103);
									num107 = ((num104 == num103) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | num106)) : (((num105 & 0x7FFFFFFF) > 2139095040 && (num105 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040 && (num106 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : (((num105 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num105 | 0x400000)) : (((num106 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num106 | 0x400000)) : ((!(num104 < num103)) ? num103 : num104))))));
								}
								else
								{
									num107 = 0f;
								}
								float num108 = num89 - (num90 + num107 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
								float num109 = 11f;
								float num110 = num108;
								uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num110);
								uint num112 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
								num113 = ((num110 == num109) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | num112)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040 && (num112 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num112 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num112 | 0x400000)) : ((!(num110 < num109)) ? num109 : num110))))));
							}
							else
							{
								num113 = 0f;
							}
							float num114 = (float)global::System.Math.Floor(num113);
							laneStart = ((num114 == num114) ? ((!(num114 < 2.1474836E+09f)) ? int.MaxValue : ((num114 > -2.1474836E+09f) ? ((int)num114) : int.MinValue)) : 0);
						}
						note.LaneStart = laneStart;
						global::Sekai.Live.INote note2 = data.ViewNoteList[num];
						float num115 = (laneStartF + laneEndF) * 0.5f;
						float num120;
						if (!(noteLineParentProgress < 0f))
						{
							float num116 = 1f;
							float num117 = noteLineParentProgress;
							uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
							uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
							num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
						}
						else
						{
							num120 = 0f;
						}
						float num121 = num115 + num120 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num122 = laneEndF3 - laneStartF3;
						float num128;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num123 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num124 = 1f;
							float num125 = num123;
							uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
							uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
							num128 = 1f - ((num125 == num124) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | num127)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : ((!(num125 < num124)) ? num124 : num125))))));
						}
						else
						{
							num128 = 1f;
						}
						float num139;
						if (!(num128 < 0f))
						{
							float num134;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num129 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num130 = 1f;
								float num131 = num129;
								uint num132 = (uint)global::System.BitConverter.SingleToInt32Bits(num131);
								uint num133 = (uint)global::System.BitConverter.SingleToInt32Bits(num130);
								num134 = 1f - ((num131 == num130) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | num133)) : (((num132 & 0x7FFFFFFF) > 2139095040 && (num132 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040 && (num133 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : (((num132 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num132 | 0x400000)) : (((num133 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num133 | 0x400000)) : ((!(num131 < num130)) ? num130 : num131))))));
							}
							else
							{
								num134 = 1f;
							}
							float num135 = 1f;
							float num136 = num134;
							uint num137 = (uint)global::System.BitConverter.SingleToInt32Bits(num136);
							uint num138 = (uint)global::System.BitConverter.SingleToInt32Bits(num135);
							num139 = ((num136 == num135) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | num138)) : (((num137 & 0x7FFFFFFF) > 2139095040 && (num137 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040 && (num138 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : (((num137 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num137 | 0x400000)) : (((num138 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num138 | 0x400000)) : ((!(num136 < num135)) ? num135 : num136))))));
						}
						else
						{
							num139 = 0f;
						}
						float num170;
						if (!(num121 + (num122 + num139 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num140 = (laneStartF + laneEndF) * 0.5f;
							float num145;
							if (!(noteLineParentProgress < 0f))
							{
								float num141 = 1f;
								float num142 = noteLineParentProgress;
								uint num143 = (uint)global::System.BitConverter.SingleToInt32Bits(num142);
								uint num144 = (uint)global::System.BitConverter.SingleToInt32Bits(num141);
								num145 = ((num142 == num141) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | num144)) : (((num143 & 0x7FFFFFFF) > 2139095040 && (num143 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040 && (num144 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : (((num143 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num143 | 0x400000)) : (((num144 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num144 | 0x400000)) : ((!(num142 < num141)) ? num141 : num142))))));
							}
							else
							{
								num145 = 0f;
							}
							float num146 = num140 + num145 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num147 = laneEndF3 - laneStartF3;
							float num153;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num148 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num149 = 1f;
								float num150 = num148;
								uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
								uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
								num153 = 1f - ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 < num149)) ? num149 : num150))))));
							}
							else
							{
								num153 = 1f;
							}
							float num164;
							if (!(num153 < 0f))
							{
								float num159;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num154 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num155 = 1f;
									float num156 = num154;
									uint num157 = (uint)global::System.BitConverter.SingleToInt32Bits(num156);
									uint num158 = (uint)global::System.BitConverter.SingleToInt32Bits(num155);
									num159 = 1f - ((num156 == num155) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | num158)) : (((num157 & 0x7FFFFFFF) > 2139095040 && (num157 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040 && (num158 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : (((num157 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num157 | 0x400000)) : (((num158 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num158 | 0x400000)) : ((!(num156 < num155)) ? num155 : num156))))));
								}
								else
								{
									num159 = 1f;
								}
								float num160 = 1f;
								float num161 = num159;
								uint num162 = (uint)global::System.BitConverter.SingleToInt32Bits(num161);
								uint num163 = (uint)global::System.BitConverter.SingleToInt32Bits(num160);
								num164 = ((num161 == num160) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | num163)) : (((num162 & 0x7FFFFFFF) > 2139095040 && (num162 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040 && (num163 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : (((num162 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num162 | 0x400000)) : (((num163 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num163 | 0x400000)) : ((!(num161 < num160)) ? num160 : num161))))));
							}
							else
							{
								num164 = 0f;
							}
							float num165 = num146 + (num147 + num164 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num166 = 11f;
							float num167 = num165;
							uint num168 = (uint)global::System.BitConverter.SingleToInt32Bits(num167);
							uint num169 = (uint)global::System.BitConverter.SingleToInt32Bits(num166);
							num170 = ((num167 == num166) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | num169)) : (((num168 & 0x7FFFFFFF) > 2139095040 && (num168 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040 && (num169 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : (((num168 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num168 | 0x400000)) : (((num169 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num169 | 0x400000)) : ((!(num167 < num166)) ? num166 : num167))))));
						}
						else
						{
							num170 = 0f;
						}
						int laneEnd;
						if ((float)global::System.Math.Floor(num170) == float.PositiveInfinity)
						{
							laneEnd = int.MinValue;
						}
						else
						{
							float num171 = (laneStartF + laneEndF) * 0.5f;
							float num176;
							if (!(noteLineParentProgress < 0f))
							{
								float num172 = 1f;
								float num173 = noteLineParentProgress;
								uint num174 = (uint)global::System.BitConverter.SingleToInt32Bits(num173);
								uint num175 = (uint)global::System.BitConverter.SingleToInt32Bits(num172);
								num176 = ((num173 == num172) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | num175)) : (((num174 & 0x7FFFFFFF) > 2139095040 && (num174 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040 && (num175 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : (((num174 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num174 | 0x400000)) : (((num175 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num175 | 0x400000)) : ((!(num173 < num172)) ? num172 : num173))))));
							}
							else
							{
								num176 = 0f;
							}
							float num177 = num171 + num176 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num178 = laneEndF3 - laneStartF3;
							float num184;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num179 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num180 = 1f;
								float num181 = num179;
								uint num182 = (uint)global::System.BitConverter.SingleToInt32Bits(num181);
								uint num183 = (uint)global::System.BitConverter.SingleToInt32Bits(num180);
								num184 = 1f - ((num181 == num180) ? global::System.BitConverter.Int32BitsToSingle((int)(num182 | num183)) : (((num182 & 0x7FFFFFFF) > 2139095040 && (num182 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num182 | 0x400000)) : (((num183 & 0x7FFFFFFF) > 2139095040 && (num183 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : (((num182 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num182 | 0x400000)) : (((num183 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : ((!(num181 < num180)) ? num180 : num181))))));
							}
							else
							{
								num184 = 1f;
							}
							float num195;
							if (!(num184 < 0f))
							{
								float num190;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num185 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num186 = 1f;
									float num187 = num185;
									uint num188 = (uint)global::System.BitConverter.SingleToInt32Bits(num187);
									uint num189 = (uint)global::System.BitConverter.SingleToInt32Bits(num186);
									num190 = 1f - ((num187 == num186) ? global::System.BitConverter.Int32BitsToSingle((int)(num188 | num189)) : (((num188 & 0x7FFFFFFF) > 2139095040 && (num188 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num188 | 0x400000)) : (((num189 & 0x7FFFFFFF) > 2139095040 && (num189 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num189 | 0x400000)) : (((num188 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num188 | 0x400000)) : (((num189 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num189 | 0x400000)) : ((!(num187 < num186)) ? num186 : num187))))));
								}
								else
								{
									num190 = 1f;
								}
								float num191 = 1f;
								float num192 = num190;
								uint num193 = (uint)global::System.BitConverter.SingleToInt32Bits(num192);
								uint num194 = (uint)global::System.BitConverter.SingleToInt32Bits(num191);
								num195 = ((num192 == num191) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | num194)) : (((num193 & 0x7FFFFFFF) > 2139095040 && (num193 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : (((num194 & 0x7FFFFFFF) > 2139095040 && (num194 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num194 | 0x400000)) : (((num193 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num193 | 0x400000)) : (((num194 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num194 | 0x400000)) : ((!(num192 < num191)) ? num191 : num192))))));
							}
							else
							{
								num195 = 0f;
							}
							float num226;
							if (!(num177 + (num178 + num195 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
							{
								float num196 = (laneStartF + laneEndF) * 0.5f;
								float num201;
								if (!(noteLineParentProgress < 0f))
								{
									float num197 = 1f;
									float num198 = noteLineParentProgress;
									uint num199 = (uint)global::System.BitConverter.SingleToInt32Bits(num198);
									uint num200 = (uint)global::System.BitConverter.SingleToInt32Bits(num197);
									num201 = ((num198 == num197) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | num200)) : (((num199 & 0x7FFFFFFF) > 2139095040 && (num199 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : (((num200 & 0x7FFFFFFF) > 2139095040 && (num200 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num200 | 0x400000)) : (((num199 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num199 | 0x400000)) : (((num200 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num200 | 0x400000)) : ((!(num198 < num197)) ? num197 : num198))))));
								}
								else
								{
									num201 = 0f;
								}
								float num202 = num196 + num201 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
								float num203 = laneEndF3 - laneStartF3;
								float num209;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num204 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num205 = 1f;
									float num206 = num204;
									uint num207 = (uint)global::System.BitConverter.SingleToInt32Bits(num206);
									uint num208 = (uint)global::System.BitConverter.SingleToInt32Bits(num205);
									num209 = 1f - ((num206 == num205) ? global::System.BitConverter.Int32BitsToSingle((int)(num207 | num208)) : (((num207 & 0x7FFFFFFF) > 2139095040 && (num207 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num207 | 0x400000)) : (((num208 & 0x7FFFFFFF) > 2139095040 && (num208 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num208 | 0x400000)) : (((num207 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num207 | 0x400000)) : (((num208 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num208 | 0x400000)) : ((!(num206 < num205)) ? num205 : num206))))));
								}
								else
								{
									num209 = 1f;
								}
								float num220;
								if (!(num209 < 0f))
								{
									float num215;
									if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
									{
										float num210 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
										float num211 = 1f;
										float num212 = num210;
										uint num213 = (uint)global::System.BitConverter.SingleToInt32Bits(num212);
										uint num214 = (uint)global::System.BitConverter.SingleToInt32Bits(num211);
										num215 = 1f - ((num212 == num211) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | num214)) : (((num213 & 0x7FFFFFFF) > 2139095040 && (num213 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : (((num214 & 0x7FFFFFFF) > 2139095040 && (num214 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : (((num213 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num213 | 0x400000)) : (((num214 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num214 | 0x400000)) : ((!(num212 < num211)) ? num211 : num212))))));
									}
									else
									{
										num215 = 1f;
									}
									float num216 = 1f;
									float num217 = num215;
									uint num218 = (uint)global::System.BitConverter.SingleToInt32Bits(num217);
									uint num219 = (uint)global::System.BitConverter.SingleToInt32Bits(num216);
									num220 = ((num217 == num216) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | num219)) : (((num218 & 0x7FFFFFFF) > 2139095040 && (num218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num219 & 0x7FFFFFFF) > 2139095040 && (num219 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num219 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num219 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num219 | 0x400000)) : ((!(num217 < num216)) ? num216 : num217))))));
								}
								else
								{
									num220 = 0f;
								}
								float num221 = num202 + (num203 + num220 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
								float num222 = 11f;
								float num223 = num221;
								uint num224 = (uint)global::System.BitConverter.SingleToInt32Bits(num223);
								uint num225 = (uint)global::System.BitConverter.SingleToInt32Bits(num222);
								num226 = ((num223 == num222) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | num225)) : (((num224 & 0x7FFFFFFF) > 2139095040 && (num224 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : (((num225 & 0x7FFFFFFF) > 2139095040 && (num225 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : (((num224 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num224 | 0x400000)) : (((num225 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num225 | 0x400000)) : ((!(num223 < num222)) ? num222 : num223))))));
							}
							else
							{
								num226 = 0f;
							}
							float num227 = (float)global::System.Math.Floor(num226);
							laneEnd = ((num227 == num227) ? ((!(num227 < 2.1474836E+09f)) ? int.MaxValue : ((num227 > -2.1474836E+09f) ? ((int)num227) : int.MinValue)) : 0);
						}
						note2.LaneEnd = laneEnd;
						global::Sekai.Live.INote note3 = data.ViewNoteList[num];
						float num228 = (laneStartF + laneEndF) * 0.5f;
						float num233;
						if (!(noteLineParentProgress < 0f))
						{
							float num229 = 1f;
							float num230 = noteLineParentProgress;
							uint num231 = (uint)global::System.BitConverter.SingleToInt32Bits(num230);
							uint num232 = (uint)global::System.BitConverter.SingleToInt32Bits(num229);
							num233 = ((num230 == num229) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | num232)) : (((num231 & 0x7FFFFFFF) > 2139095040 && (num231 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : (((num232 & 0x7FFFFFFF) > 2139095040 && (num232 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num232 | 0x400000)) : (((num231 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : (((num232 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num232 | 0x400000)) : ((!(num230 < num229)) ? num229 : num230))))));
						}
						else
						{
							num233 = 0f;
						}
						float num234 = num228 + num233 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num235 = laneEndF3 - laneStartF3;
						float num241;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num236 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num237 = 1f;
							float num238 = num236;
							uint num239 = (uint)global::System.BitConverter.SingleToInt32Bits(num238);
							uint num240 = (uint)global::System.BitConverter.SingleToInt32Bits(num237);
							num241 = 1f - ((num238 == num237) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | num240)) : (((num239 & 0x7FFFFFFF) > 2139095040 && (num239 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040 && (num240 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : (((num239 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num239 | 0x400000)) : (((num240 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num240 | 0x400000)) : ((!(num238 < num237)) ? num237 : num238))))));
						}
						else
						{
							num241 = 1f;
						}
						float num252;
						if (!(num241 < 0f))
						{
							float num247;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num242 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num243 = 1f;
								float num244 = num242;
								uint num245 = (uint)global::System.BitConverter.SingleToInt32Bits(num244);
								uint num246 = (uint)global::System.BitConverter.SingleToInt32Bits(num243);
								num247 = 1f - ((num244 == num243) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | num246)) : (((num245 & 0x7FFFFFFF) > 2139095040 && (num245 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040 && (num246 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : (((num245 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num245 | 0x400000)) : (((num246 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num246 | 0x400000)) : ((!(num244 < num243)) ? num243 : num244))))));
							}
							else
							{
								num247 = 1f;
							}
							float num248 = 1f;
							float num249 = num247;
							uint num250 = (uint)global::System.BitConverter.SingleToInt32Bits(num249);
							uint num251 = (uint)global::System.BitConverter.SingleToInt32Bits(num248);
							num252 = ((num249 == num248) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 | num251)) : (((num250 & 0x7FFFFFFF) > 2139095040 && (num250 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040 && (num251 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : (((num250 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num250 | 0x400000)) : (((num251 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num251 | 0x400000)) : ((!(num249 < num248)) ? num248 : num249))))));
						}
						else
						{
							num252 = 0f;
						}
						float laneStartF5;
						if (!(num234 - (num235 + num252 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num253 = (laneStartF + laneEndF) * 0.5f;
							float num258;
							if (!(noteLineParentProgress < 0f))
							{
								float num254 = 1f;
								float num255 = noteLineParentProgress;
								uint num256 = (uint)global::System.BitConverter.SingleToInt32Bits(num255);
								uint num257 = (uint)global::System.BitConverter.SingleToInt32Bits(num254);
								num258 = ((num255 == num254) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | num257)) : (((num256 & 0x7FFFFFFF) > 2139095040 && (num256 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040 && (num257 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : (((num256 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num256 | 0x400000)) : (((num257 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num257 | 0x400000)) : ((!(num255 < num254)) ? num254 : num255))))));
							}
							else
							{
								num258 = 0f;
							}
							float num259 = num253 + num258 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num260 = laneEndF3 - laneStartF3;
							float num266;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num261 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num262 = 1f;
								float num263 = num261;
								uint num264 = (uint)global::System.BitConverter.SingleToInt32Bits(num263);
								uint num265 = (uint)global::System.BitConverter.SingleToInt32Bits(num262);
								num266 = 1f - ((num263 == num262) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | num265)) : (((num264 & 0x7FFFFFFF) > 2139095040 && (num264 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040 && (num265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : (((num264 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num264 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : ((!(num263 < num262)) ? num262 : num263))))));
							}
							else
							{
								num266 = 1f;
							}
							float num277;
							if (!(num266 < 0f))
							{
								float num272;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num267 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num268 = 1f;
									float num269 = num267;
									uint num270 = (uint)global::System.BitConverter.SingleToInt32Bits(num269);
									uint num271 = (uint)global::System.BitConverter.SingleToInt32Bits(num268);
									num272 = 1f - ((num269 == num268) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | num271)) : (((num270 & 0x7FFFFFFF) > 2139095040 && (num270 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040 && (num271 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : (((num270 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num270 | 0x400000)) : (((num271 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num271 | 0x400000)) : ((!(num269 < num268)) ? num268 : num269))))));
								}
								else
								{
									num272 = 1f;
								}
								float num273 = 1f;
								float num274 = num272;
								uint num275 = (uint)global::System.BitConverter.SingleToInt32Bits(num274);
								uint num276 = (uint)global::System.BitConverter.SingleToInt32Bits(num273);
								num277 = ((num274 == num273) ? global::System.BitConverter.Int32BitsToSingle((int)(num275 | num276)) : (((num275 & 0x7FFFFFFF) > 2139095040 && (num275 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num275 | 0x400000)) : (((num276 & 0x7FFFFFFF) > 2139095040 && (num276 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num276 | 0x400000)) : (((num275 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num275 | 0x400000)) : (((num276 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num276 | 0x400000)) : ((!(num274 < num273)) ? num273 : num274))))));
							}
							else
							{
								num277 = 0f;
							}
							float num278 = num259 - (num260 + num277 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num279 = 11f;
							float num280 = num278;
							uint num281 = (uint)global::System.BitConverter.SingleToInt32Bits(num280);
							uint num282 = (uint)global::System.BitConverter.SingleToInt32Bits(num279);
							laneStartF5 = ((num280 == num279) ? global::System.BitConverter.Int32BitsToSingle((int)(num281 | num282)) : (((num281 & 0x7FFFFFFF) > 2139095040 && (num281 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num281 | 0x400000)) : (((num282 & 0x7FFFFFFF) > 2139095040 && (num282 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num282 | 0x400000)) : (((num281 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num281 | 0x400000)) : (((num282 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num282 | 0x400000)) : ((!(num280 < num279)) ? num279 : num280))))));
						}
						else
						{
							laneStartF5 = 0f;
						}
						note3.LaneStartF = laneStartF5;
						global::Sekai.Live.INote note4 = data.ViewNoteList[num];
						float num283 = (laneStartF + laneEndF) * 0.5f;
						float num288;
						if (!(noteLineParentProgress < 0f))
						{
							float num284 = 1f;
							float num285 = noteLineParentProgress;
							uint num286 = (uint)global::System.BitConverter.SingleToInt32Bits(num285);
							uint num287 = (uint)global::System.BitConverter.SingleToInt32Bits(num284);
							num288 = ((num285 == num284) ? global::System.BitConverter.Int32BitsToSingle((int)(num286 | num287)) : (((num286 & 0x7FFFFFFF) > 2139095040 && (num286 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num286 | 0x400000)) : (((num287 & 0x7FFFFFFF) > 2139095040 && (num287 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num287 | 0x400000)) : (((num286 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num286 | 0x400000)) : (((num287 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num287 | 0x400000)) : ((!(num285 < num284)) ? num284 : num285))))));
						}
						else
						{
							num288 = 0f;
						}
						float num289 = num283 + num288 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num290 = laneEndF3 - laneStartF3;
						float num296;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num291 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num292 = 1f;
							float num293 = num291;
							uint num294 = (uint)global::System.BitConverter.SingleToInt32Bits(num293);
							uint num295 = (uint)global::System.BitConverter.SingleToInt32Bits(num292);
							num296 = 1f - ((num293 == num292) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | num295)) : (((num294 & 0x7FFFFFFF) > 2139095040 && (num294 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040 && (num295 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : (((num294 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num294 | 0x400000)) : (((num295 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num295 | 0x400000)) : ((!(num293 < num292)) ? num292 : num293))))));
						}
						else
						{
							num296 = 1f;
						}
						float num307;
						if (!(num296 < 0f))
						{
							float num302;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num297 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num298 = 1f;
								float num299 = num297;
								uint num300 = (uint)global::System.BitConverter.SingleToInt32Bits(num299);
								uint num301 = (uint)global::System.BitConverter.SingleToInt32Bits(num298);
								num302 = 1f - ((num299 == num298) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | num301)) : (((num300 & 0x7FFFFFFF) > 2139095040 && (num300 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num301 & 0x7FFFFFFF) > 2139095040 && (num301 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : (((num300 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num300 | 0x400000)) : (((num301 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num301 | 0x400000)) : ((!(num299 < num298)) ? num298 : num299))))));
							}
							else
							{
								num302 = 1f;
							}
							float num303 = 1f;
							float num304 = num302;
							uint num305 = (uint)global::System.BitConverter.SingleToInt32Bits(num304);
							uint num306 = (uint)global::System.BitConverter.SingleToInt32Bits(num303);
							num307 = ((num304 == num303) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | num306)) : (((num305 & 0x7FFFFFFF) > 2139095040 && (num305 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040 && (num306 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : (((num305 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num305 | 0x400000)) : (((num306 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num306 | 0x400000)) : ((!(num304 < num303)) ? num303 : num304))))));
						}
						else
						{
							num307 = 0f;
						}
						float laneEndF5;
						if (!(num289 + (num290 + num307 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num308 = (laneStartF + laneEndF) * 0.5f;
							float num313;
							if (!(noteLineParentProgress < 0f))
							{
								float num309 = 1f;
								float num310 = noteLineParentProgress;
								uint num311 = (uint)global::System.BitConverter.SingleToInt32Bits(num310);
								uint num312 = (uint)global::System.BitConverter.SingleToInt32Bits(num309);
								num313 = ((num310 == num309) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | num312)) : (((num311 & 0x7FFFFFFF) > 2139095040 && (num311 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : (((num312 & 0x7FFFFFFF) > 2139095040 && (num312 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num312 | 0x400000)) : (((num311 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num311 | 0x400000)) : (((num312 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num312 | 0x400000)) : ((!(num310 < num309)) ? num309 : num310))))));
							}
							else
							{
								num313 = 0f;
							}
							float num314 = num308 + num313 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num315 = laneEndF3 - laneStartF3;
							float num321;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num316 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num317 = 1f;
								float num318 = num316;
								uint num319 = (uint)global::System.BitConverter.SingleToInt32Bits(num318);
								uint num320 = (uint)global::System.BitConverter.SingleToInt32Bits(num317);
								num321 = 1f - ((num318 == num317) ? global::System.BitConverter.Int32BitsToSingle((int)(num319 | num320)) : (((num319 & 0x7FFFFFFF) > 2139095040 && (num319 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num319 | 0x400000)) : (((num320 & 0x7FFFFFFF) > 2139095040 && (num320 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : (((num319 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num319 | 0x400000)) : (((num320 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num320 | 0x400000)) : ((!(num318 < num317)) ? num317 : num318))))));
							}
							else
							{
								num321 = 1f;
							}
							float num332;
							if (!(num321 < 0f))
							{
								float num327;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num322 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num323 = 1f;
									float num324 = num322;
									uint num325 = (uint)global::System.BitConverter.SingleToInt32Bits(num324);
									uint num326 = (uint)global::System.BitConverter.SingleToInt32Bits(num323);
									num327 = 1f - ((num324 == num323) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 | num326)) : (((num325 & 0x7FFFFFFF) > 2139095040 && (num325 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 | 0x400000)) : (((num326 & 0x7FFFFFFF) > 2139095040 && (num326 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num326 | 0x400000)) : (((num325 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num325 | 0x400000)) : (((num326 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num326 | 0x400000)) : ((!(num324 < num323)) ? num323 : num324))))));
								}
								else
								{
									num327 = 1f;
								}
								float num328 = 1f;
								float num329 = num327;
								uint num330 = (uint)global::System.BitConverter.SingleToInt32Bits(num329);
								uint num331 = (uint)global::System.BitConverter.SingleToInt32Bits(num328);
								num332 = ((num329 == num328) ? global::System.BitConverter.Int32BitsToSingle((int)(num330 | num331)) : (((num330 & 0x7FFFFFFF) > 2139095040 && (num330 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num330 | 0x400000)) : (((num331 & 0x7FFFFFFF) > 2139095040 && (num331 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num331 | 0x400000)) : (((num330 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num330 | 0x400000)) : (((num331 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num331 | 0x400000)) : ((!(num329 < num328)) ? num328 : num329))))));
							}
							else
							{
								num332 = 0f;
							}
							float num333 = num314 + (num315 + num332 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num334 = 11f;
							float num335 = num333;
							uint num336 = (uint)global::System.BitConverter.SingleToInt32Bits(num335);
							uint num337 = (uint)global::System.BitConverter.SingleToInt32Bits(num334);
							laneEndF5 = ((num335 == num334) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | num337)) : (((num336 & 0x7FFFFFFF) > 2139095040 && (num336 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : (((num337 & 0x7FFFFFFF) > 2139095040 && (num337 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num337 | 0x400000)) : (((num336 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num336 | 0x400000)) : (((num337 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num337 | 0x400000)) : ((!(num335 < num334)) ? num334 : num335))))));
						}
						else
						{
							laneEndF5 = 0f;
						}
						note4.LaneEndF = laneEndF5;
						float laneOffset = global::Sekai.LiveUtility.GetLaneOffset(data.Category, liveBundleBuildData);
						global::Sekai.Live.INote note5 = data.ViewNoteList[num];
						float num338 = (laneStartF + laneEndF) * 0.5f;
						float num343;
						if (!(noteLineParentProgress < 0f))
						{
							float num339 = 1f;
							float num340 = noteLineParentProgress;
							uint num341 = (uint)global::System.BitConverter.SingleToInt32Bits(num340);
							uint num342 = (uint)global::System.BitConverter.SingleToInt32Bits(num339);
							num343 = ((num340 == num339) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | num342)) : (((num341 & 0x7FFFFFFF) > 2139095040 && (num341 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040 && (num342 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : (((num341 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num341 | 0x400000)) : (((num342 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num342 | 0x400000)) : ((!(num340 < num339)) ? num339 : num340))))));
						}
						else
						{
							num343 = 0f;
						}
						float num344 = num338 + num343 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num345 = laneEndF3 - laneStartF3;
						float num351;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num346 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num347 = 1f;
							float num348 = num346;
							uint num349 = (uint)global::System.BitConverter.SingleToInt32Bits(num348);
							uint num350 = (uint)global::System.BitConverter.SingleToInt32Bits(num347);
							num351 = 1f - ((num348 == num347) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | num350)) : (((num349 & 0x7FFFFFFF) > 2139095040 && (num349 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : (((num350 & 0x7FFFFFFF) > 2139095040 && (num350 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : (((num349 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num349 | 0x400000)) : (((num350 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num350 | 0x400000)) : ((!(num348 < num347)) ? num347 : num348))))));
						}
						else
						{
							num351 = 1f;
						}
						float num362;
						if (!(num351 < 0f))
						{
							float num357;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num352 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num353 = 1f;
								float num354 = num352;
								uint num355 = (uint)global::System.BitConverter.SingleToInt32Bits(num354);
								uint num356 = (uint)global::System.BitConverter.SingleToInt32Bits(num353);
								num357 = 1f - ((num354 == num353) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | num356)) : (((num355 & 0x7FFFFFFF) > 2139095040 && (num355 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : (((num356 & 0x7FFFFFFF) > 2139095040 && (num356 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num356 | 0x400000)) : (((num355 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num355 | 0x400000)) : (((num356 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num356 | 0x400000)) : ((!(num354 < num353)) ? num353 : num354))))));
							}
							else
							{
								num357 = 1f;
							}
							float num358 = 1f;
							float num359 = num357;
							uint num360 = (uint)global::System.BitConverter.SingleToInt32Bits(num359);
							uint num361 = (uint)global::System.BitConverter.SingleToInt32Bits(num358);
							num362 = ((num359 == num358) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | num361)) : (((num360 & 0x7FFFFFFF) > 2139095040 && (num360 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num361 & 0x7FFFFFFF) > 2139095040 && (num361 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : (((num360 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num360 | 0x400000)) : (((num361 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num361 | 0x400000)) : ((!(num359 < num358)) ? num358 : num359))))));
						}
						else
						{
							num362 = 0f;
						}
						float num393;
						if (!(num344 - (num345 + num362 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num363 = (laneStartF + laneEndF) * 0.5f;
							float num368;
							if (!(noteLineParentProgress < 0f))
							{
								float num364 = 1f;
								float num365 = noteLineParentProgress;
								uint num366 = (uint)global::System.BitConverter.SingleToInt32Bits(num365);
								uint num367 = (uint)global::System.BitConverter.SingleToInt32Bits(num364);
								num368 = ((num365 == num364) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | num367)) : (((num366 & 0x7FFFFFFF) > 2139095040 && (num366 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : (((num367 & 0x7FFFFFFF) > 2139095040 && (num367 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num367 | 0x400000)) : (((num366 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num366 | 0x400000)) : (((num367 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num367 | 0x400000)) : ((!(num365 < num364)) ? num364 : num365))))));
							}
							else
							{
								num368 = 0f;
							}
							float num369 = num363 + num368 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num370 = laneEndF3 - laneStartF3;
							float num376;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num371 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num372 = 1f;
								float num373 = num371;
								uint num374 = (uint)global::System.BitConverter.SingleToInt32Bits(num373);
								uint num375 = (uint)global::System.BitConverter.SingleToInt32Bits(num372);
								num376 = 1f - ((num373 == num372) ? global::System.BitConverter.Int32BitsToSingle((int)(num374 | num375)) : (((num374 & 0x7FFFFFFF) > 2139095040 && (num374 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num374 | 0x400000)) : (((num375 & 0x7FFFFFFF) > 2139095040 && (num375 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num375 | 0x400000)) : (((num374 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num374 | 0x400000)) : (((num375 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num375 | 0x400000)) : ((!(num373 < num372)) ? num372 : num373))))));
							}
							else
							{
								num376 = 1f;
							}
							float num387;
							if (!(num376 < 0f))
							{
								float num382;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num377 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num378 = 1f;
									float num379 = num377;
									uint num380 = (uint)global::System.BitConverter.SingleToInt32Bits(num379);
									uint num381 = (uint)global::System.BitConverter.SingleToInt32Bits(num378);
									num382 = 1f - ((num379 == num378) ? global::System.BitConverter.Int32BitsToSingle((int)(num380 | num381)) : (((num380 & 0x7FFFFFFF) > 2139095040 && (num380 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num380 | 0x400000)) : (((num381 & 0x7FFFFFFF) > 2139095040 && (num381 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num381 | 0x400000)) : (((num380 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num380 | 0x400000)) : (((num381 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num381 | 0x400000)) : ((!(num379 < num378)) ? num378 : num379))))));
								}
								else
								{
									num382 = 1f;
								}
								float num383 = 1f;
								float num384 = num382;
								uint num385 = (uint)global::System.BitConverter.SingleToInt32Bits(num384);
								uint num386 = (uint)global::System.BitConverter.SingleToInt32Bits(num383);
								num387 = ((num384 == num383) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | num386)) : (((num385 & 0x7FFFFFFF) > 2139095040 && (num385 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : (((num386 & 0x7FFFFFFF) > 2139095040 && (num386 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num386 | 0x400000)) : (((num385 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num385 | 0x400000)) : (((num386 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num386 | 0x400000)) : ((!(num384 < num383)) ? num383 : num384))))));
							}
							else
							{
								num387 = 0f;
							}
							float num388 = num369 - (num370 + num387 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num389 = 11f;
							float num390 = num388;
							uint num391 = (uint)global::System.BitConverter.SingleToInt32Bits(num390);
							uint num392 = (uint)global::System.BitConverter.SingleToInt32Bits(num389);
							num393 = ((num390 == num389) ? global::System.BitConverter.Int32BitsToSingle((int)(num391 | num392)) : (((num391 & 0x7FFFFFFF) > 2139095040 && (num391 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num391 | 0x400000)) : (((num392 & 0x7FFFFFFF) > 2139095040 && (num392 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num392 | 0x400000)) : (((num391 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num391 | 0x400000)) : (((num392 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num392 | 0x400000)) : ((!(num390 < num389)) ? num389 : num390))))));
						}
						else
						{
							num393 = 0f;
						}
						note5.JudgeLaneStart = num393 - laneOffset;
						global::Sekai.Live.INote note6 = data.ViewNoteList[num];
						float num394 = (laneStartF + laneEndF) * 0.5f;
						float num399;
						if (!(noteLineParentProgress < 0f))
						{
							float num395 = 1f;
							float num396 = noteLineParentProgress;
							uint num397 = (uint)global::System.BitConverter.SingleToInt32Bits(num396);
							uint num398 = (uint)global::System.BitConverter.SingleToInt32Bits(num395);
							num399 = ((num396 == num395) ? global::System.BitConverter.Int32BitsToSingle((int)(num397 | num398)) : (((num397 & 0x7FFFFFFF) > 2139095040 && (num397 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num397 | 0x400000)) : (((num398 & 0x7FFFFFFF) > 2139095040 && (num398 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num398 | 0x400000)) : (((num397 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num397 | 0x400000)) : (((num398 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num398 | 0x400000)) : ((!(num396 < num395)) ? num395 : num396))))));
						}
						else
						{
							num399 = 0f;
						}
						float num400 = num394 + num399 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
						float num401 = laneEndF3 - laneStartF3;
						float num407;
						if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
						{
							float num402 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
							float num403 = 1f;
							float num404 = num402;
							uint num405 = (uint)global::System.BitConverter.SingleToInt32Bits(num404);
							uint num406 = (uint)global::System.BitConverter.SingleToInt32Bits(num403);
							num407 = 1f - ((num404 == num403) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | num406)) : (((num405 & 0x7FFFFFFF) > 2139095040 && (num405 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | 0x400000)) : (((num406 & 0x7FFFFFFF) > 2139095040 && (num406 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num406 | 0x400000)) : (((num405 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num405 | 0x400000)) : (((num406 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num406 | 0x400000)) : ((!(num404 < num403)) ? num403 : num404))))));
						}
						else
						{
							num407 = 1f;
						}
						float num418;
						if (!(num407 < 0f))
						{
							float num413;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num408 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num409 = 1f;
								float num410 = num408;
								uint num411 = (uint)global::System.BitConverter.SingleToInt32Bits(num410);
								uint num412 = (uint)global::System.BitConverter.SingleToInt32Bits(num409);
								num413 = 1f - ((num410 == num409) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | num412)) : (((num411 & 0x7FFFFFFF) > 2139095040 && (num411 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | 0x400000)) : (((num412 & 0x7FFFFFFF) > 2139095040 && (num412 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num412 | 0x400000)) : (((num411 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num411 | 0x400000)) : (((num412 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num412 | 0x400000)) : ((!(num410 < num409)) ? num409 : num410))))));
							}
							else
							{
								num413 = 1f;
							}
							float num414 = 1f;
							float num415 = num413;
							uint num416 = (uint)global::System.BitConverter.SingleToInt32Bits(num415);
							uint num417 = (uint)global::System.BitConverter.SingleToInt32Bits(num414);
							num418 = ((num415 == num414) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | num417)) : (((num416 & 0x7FFFFFFF) > 2139095040 && (num416 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | 0x400000)) : (((num417 & 0x7FFFFFFF) > 2139095040 && (num417 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num417 | 0x400000)) : (((num416 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num416 | 0x400000)) : (((num417 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num417 | 0x400000)) : ((!(num415 < num414)) ? num414 : num415))))));
						}
						else
						{
							num418 = 0f;
						}
						float num449;
						if (!(num400 + (num401 + num418 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f < 0f))
						{
							float num419 = (laneStartF + laneEndF) * 0.5f;
							float num424;
							if (!(noteLineParentProgress < 0f))
							{
								float num420 = 1f;
								float num421 = noteLineParentProgress;
								uint num422 = (uint)global::System.BitConverter.SingleToInt32Bits(num421);
								uint num423 = (uint)global::System.BitConverter.SingleToInt32Bits(num420);
								num424 = ((num421 == num420) ? global::System.BitConverter.Int32BitsToSingle((int)(num422 | num423)) : (((num422 & 0x7FFFFFFF) > 2139095040 && (num422 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num422 | 0x400000)) : (((num423 & 0x7FFFFFFF) > 2139095040 && (num423 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num423 | 0x400000)) : (((num422 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num422 | 0x400000)) : (((num423 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num423 | 0x400000)) : ((!(num421 < num420)) ? num420 : num421))))));
							}
							else
							{
								num424 = 0f;
							}
							float num425 = num419 + num424 * ((laneStartF2 + laneEndF2) * 0.5f - (laneStartF + laneEndF) * 0.5f);
							float num426 = laneEndF3 - laneStartF3;
							float num432;
							if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
							{
								float num427 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
								float num428 = 1f;
								float num429 = num427;
								uint num430 = (uint)global::System.BitConverter.SingleToInt32Bits(num429);
								uint num431 = (uint)global::System.BitConverter.SingleToInt32Bits(num428);
								num432 = 1f - ((num429 == num428) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 | num431)) : (((num430 & 0x7FFFFFFF) > 2139095040 && (num430 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 | 0x400000)) : (((num431 & 0x7FFFFFFF) > 2139095040 && (num431 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num431 | 0x400000)) : (((num430 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num430 | 0x400000)) : (((num431 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num431 | 0x400000)) : ((!(num429 < num428)) ? num428 : num429))))));
							}
							else
							{
								num432 = 1f;
							}
							float num443;
							if (!(num432 < 0f))
							{
								float num438;
								if (!((musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time) < 0f))
								{
									float num433 = (musicScoreInfo.time - musicScoreInfo2.time) / (musicScoreInfo3.time - musicScoreInfo4.time);
									float num434 = 1f;
									float num435 = num433;
									uint num436 = (uint)global::System.BitConverter.SingleToInt32Bits(num435);
									uint num437 = (uint)global::System.BitConverter.SingleToInt32Bits(num434);
									num438 = 1f - ((num435 == num434) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | num437)) : (((num436 & 0x7FFFFFFF) > 2139095040 && (num436 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | 0x400000)) : (((num437 & 0x7FFFFFFF) > 2139095040 && (num437 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num437 | 0x400000)) : (((num436 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num436 | 0x400000)) : (((num437 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num437 | 0x400000)) : ((!(num435 < num434)) ? num434 : num435))))));
								}
								else
								{
									num438 = 1f;
								}
								float num439 = 1f;
								float num440 = num438;
								uint num441 = (uint)global::System.BitConverter.SingleToInt32Bits(num440);
								uint num442 = (uint)global::System.BitConverter.SingleToInt32Bits(num439);
								num443 = ((num440 == num439) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 | num442)) : (((num441 & 0x7FFFFFFF) > 2139095040 && (num441 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 | 0x400000)) : (((num442 & 0x7FFFFFFF) > 2139095040 && (num442 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num442 | 0x400000)) : (((num441 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num441 | 0x400000)) : (((num442 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num442 | 0x400000)) : ((!(num440 < num439)) ? num439 : num440))))));
							}
							else
							{
								num443 = 0f;
							}
							float num444 = num425 + (num426 + num443 * (laneEndF4 - laneStartF4 - (laneEndF3 - laneStartF3))) * 0.5f;
							float num445 = 11f;
							float num446 = num444;
							uint num447 = (uint)global::System.BitConverter.SingleToInt32Bits(num446);
							uint num448 = (uint)global::System.BitConverter.SingleToInt32Bits(num445);
							num449 = ((num446 == num445) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | num448)) : (((num447 & 0x7FFFFFFF) > 2139095040 && (num447 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | 0x400000)) : (((num448 & 0x7FFFFFFF) > 2139095040 && (num448 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num448 | 0x400000)) : (((num447 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num447 | 0x400000)) : (((num448 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num448 | 0x400000)) : ((!(num446 < num445)) ? num445 : num446))))));
						}
						else
						{
							num449 = 0f;
						}
						note6.JudgeLaneEnd = num449 + laneOffset;
					}
				}
				flag = true;
				IL_7556:
				noteBase = data;
				num++;
			}
		}
	}
}
