using System;
using System.Collections.Generic;
using CP;
using Sekai.MusicScoreMaker.Ingame.Events;
using Sekai.MusicScoreMaker.Ingame.Models;
using Sekai.MusicScoreMaker.Ingame.Utilities;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.MusicScoreMaker.Ingame.Views
{
	public class BarLinePreview : global::UnityEngine.MonoBehaviour
	{
		private class TimeSignatureInfo
		{
			public int Numerator { get; private set; }

			public int Denominator { get; private set; }

			public TimeSignatureInfo(int numerator, int denominator)
			{
				Numerator = ((numerator <= 1) ? 1 : numerator);
				Denominator = ((denominator <= 1) ? 1 : denominator);
			}

			public bool IsCompoundTimeSignature()
			{
				int num = Numerator;
				if (num < 6)
				{
					return false;
				}
				if (num - ((int)((ulong)(num * 1431655766L) >> 32) + (int)((ulong)(num * 1431655766L) >> 63)) * 3 != 0)
				{
					return false;
				}
				return Denominator > 7;
			}

			public int GetBaseUnit()
			{
				int num = Numerator;
				if (num >= 6 && num - ((int)((ulong)(num * 1431655766L) >> 32) + (int)((ulong)(num * 1431655766L) >> 63)) * 3 == 0)
				{
					return (Denominator <= 7) ? 1 : 3;
				}
				return 1;
			}

			public int GetGroupCount()
			{
				int num = Numerator;
				if (num >= 6 && num - ((int)((ulong)(num * 1431655766L) >> 32) + (int)((ulong)(num * 1431655766L) >> 63)) * 3 == 0)
				{
					return (Denominator <= 7) ? num : ((int)((ulong)((long)(uint)num * 2863311531L) >> 33));
				}
				return num;
			}
		}

		private const int MAX_QUANTIZE_LINES_PER_VIEW = 48;

		private const int MAX_BAR_LINES_PER_VIEW = 30;

		private const int MAX_BEAT_LINES_PER_VIEW = 48;

		private const int INVALID_BAR_NUMBER = -1;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _barLinePrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _beatLinePrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _quantizeLinePrefab;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _barNumberPrefab;

		private global::System.Collections.Generic.List<global::UnityEngine.RectTransform> _barLinePool = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>();

		private global::System.Collections.Generic.List<global::UnityEngine.RectTransform> _beatLinePool = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>();

		private global::System.Collections.Generic.List<global::UnityEngine.RectTransform> _quantizeLinePool = new global::System.Collections.Generic.List<global::UnityEngine.RectTransform>();

		private global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> _barNumberPool = new global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh>();

		private global::UnityEngine.RectTransform _rectTransform;

		private global::System.Collections.Generic.Dictionary<(int, int), global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> _timeSignatureCache = new global::System.Collections.Generic.Dictionary<(int, int), global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo>();

		private global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> _timeSignatureByTicksCache = new global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo>();

		private global::System.Collections.Generic.List<long> _sortedTimeSignatureTicksCache = new global::System.Collections.Generic.List<long>();

		public void Setup()
		{
			if (_rectTransform is null)
			{
				_rectTransform = GetComponent<global::UnityEngine.RectTransform>();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Register<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent>(OnUpdateBarLinePreview);
		}

		private void OnDestroy()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.Remove<global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent>(OnUpdateBarLinePreview);
		}

		private void OnUpdateBarLinePreview(global::Sekai.MusicScoreMaker.Ingame.Events.UpdateBarLinePreviewEvent arg)
		{
			float num = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent, float>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent());
			long num2 = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent, long>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreStartTicksEvent());
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData = global::CP.SingletonMonoBehaviour<global::Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher>.Instance.PublishFirst<global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData>(new global::Sekai.MusicScoreMaker.Ingame.Events.GetMusicScoreMakerDataEvent());
			if (musicScoreMakerData != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataList = musicScoreMakerData.MusicScoreEventDataList;
				long num3 = num2;
				long num4;
				if (num * 1920f == float.PositiveInfinity)
				{
					num4 = long.MinValue;
				}
				else
				{
					float num5 = num * 1920f;
					num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
				}
				UpdateView(num, num2, num3 + num4, musicScoreEventDataList);
			}
		}

		public void UpdateView(float scale, long startTicks, long endTicks, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataArray, bool showQuantizeLines = true, bool showBarNumbers = true)
		{
			if (!(scale <= 0f))
			{
				DisplayBarAndBeatLines(startTicks, endTicks, _rectTransform.rect.height, musicScoreEventDataArray, showQuantizeLines, showBarNumbers);
			}
		}

		private void DisplayBarAndBeatLines(long startTicks, long endTicks, float height, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataArray, bool showQuantizeLines = true, bool showBarNumbers = true)
		{
			bool flag = showQuantizeLines && !CheckSkipQuantizeLines(startTicks, endTicks);
			global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> dictionary = BuildTimeSignatureMap(musicScoreEventDataArray);
			_sortedTimeSignatureTicksCache.Clear();
			foreach (long key in dictionary.Keys)
			{
				_sortedTimeSignatureTicksCache.Add(key);
			}
			_sortedTimeSignatureTicksCache.Sort();
			global::System.Collections.Generic.List<long> sortedTimeSignatureTicksCache = _sortedTimeSignatureTicksCache;
			GetInitialBarState(startTicks, sortedTimeSignatureTicksCache, dictionary, out var currentTimeSignature, out var currentBarStartTicks, out var barNumber);
			bool flag2 = CheckSkipBeatLines(startTicks, endTicks, currentTimeSignature, sortedTimeSignatureTicksCache, dictionary);
			int num = CalculateBarDisplayInterval(startTicks, endTicks, currentTimeSignature, sortedTimeSignatureTicksCache, dictionary);
			int num2;
			int num3;
			int num4;
			if (currentBarStartTicks > endTicks)
			{
				num2 = 0;
				num3 = 0;
				num4 = 0;
			}
			else
			{
				long num5 = currentBarStartTicks;
				num2 = 0;
				int num6 = barNumber;
				num3 = 0;
				num4 = 0;
				TimeSignatureInfo timeSignatureInfo = currentTimeSignature;
				while (true)
				{
					if (dictionary.TryGetValue(num5, out var value))
					{
						timeSignatureInfo = value;
					}
					float positionY = CalculatePositionYFromTicks(num5, startTicks, endTicks, height);
					int num7;
					if (num < 2)
					{
						num7 = 1;
					}
					else
					{
						int num8 = num6;
						int num9 = num6;
						int num10 = num;
						int num11 = num9;
						num7 = ((num8 - num10 switch
						{
							0 => 0, 
							-1 => -num11, 
							_ => num11 / num10, 
						} * num == 0) ? 1 : 0) & 1;
					}
					if (((global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines ? 1 : 0) & num7) != 0)
					{
						num2 = DisplayBarLine(num2, positionY, 1f, (!showBarNumbers) ? (-1) : num6);
					}
					if (!flag2)
					{
						num3 = DisplayBeatLinesForBar(num5, startTicks, endTicks, height, timeSignatureInfo, 0, num3);
					}
					if (flag)
					{
						num4 = DisplayQuantizeLinesForBar(num5, startTicks, endTicks, height, timeSignatureInfo, num4);
					}
					int numerator = timeSignatureInfo.Numerator;
					int denominator = timeSignatureInfo.Denominator;
					long num12;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num12 = long.MinValue;
					}
					else
					{
						float num13 = (float)(numerator * 1920L) / (float)denominator;
						num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372E+18f)) ? long.MaxValue : ((num13 > -9.223372E+18f) ? ((long)num13) : long.MinValue)));
					}
					if (num12 + num5 <= num5)
					{
						break;
					}
					global::System.Collections.Generic.List<long>.Enumerator enumerator2 = sortedTimeSignatureTicksCache.GetEnumerator();
					while (true)
					{
						bool flag3;
						try
						{
							flag3 = enumerator2.MoveNext();
						}
						catch (global::System.Exception ex)
						{
							enumerator2.Dispose();
							if (ex == null)
							{
								long num14;
								if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
								{
									num14 = long.MinValue;
								}
								else
								{
									float num15 = (float)(numerator * 1920L) / (float)denominator;
									num14 = ((num15 != num15) ? 0L : ((!(num15 < 9.223372E+18f)) ? long.MaxValue : ((num15 > -9.223372E+18f) ? ((long)num15) : long.MinValue)));
								}
								num5 = num14 + num5;
								break;
							}
							throw;
						}
						if (flag3)
						{
							if (enumerator2.Current > num5)
							{
								long num16 = enumerator2.Current;
								long num17;
								if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
								{
									num17 = long.MinValue;
								}
								else
								{
									float num18 = (float)(numerator * 1920L) / (float)denominator;
									num17 = ((num18 != num18) ? 0L : ((!(num18 < 9.223372E+18f)) ? long.MaxValue : ((num18 > -9.223372E+18f) ? ((long)num18) : long.MinValue)));
								}
								if (num16 < num17 + num5)
								{
									((global::System.Collections.Generic.List<long>.Enumerator)enumerator2).Dispose();
									if (dictionary.TryGetValue(enumerator2.Current, out var value2))
									{
										timeSignatureInfo = value2;
									}
									num5 = enumerator2.Current;
									break;
								}
							}
							long num19 = enumerator2.Current;
							long num20;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num20 = long.MinValue;
							}
							else
							{
								float num21 = (float)(numerator * 1920L) / (float)denominator;
								num20 = ((num21 != num21) ? 0L : ((!(num21 < 9.223372E+18f)) ? long.MaxValue : ((num21 > -9.223372E+18f) ? ((long)num21) : long.MinValue)));
							}
							if (num19 < num20 + num5)
							{
								continue;
							}
						}
						enumerator2.Dispose();
						long num22;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num22 = long.MinValue;
						}
						else
						{
							float num23 = (float)(numerator * 1920L) / (float)denominator;
							num22 = ((num23 != num23) ? 0L : ((!(num23 < 9.223372E+18f)) ? long.MaxValue : ((num23 > -9.223372E+18f) ? ((long)num23) : long.MinValue)));
						}
						num5 = num22 + num5;
						break;
					}
					if (num5 > endTicks)
					{
						break;
					}
					num6++;
				}
			}
			HideUnusedLines(num2, num3, num4);
		}

		private static bool CheckSkipQuantizeLines(long startTicks, long endTicks)
		{
			if (global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines)
			{
				long quantizeTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks();
				if (quantizeTicks < 1L)
				{
					return false;
				}
				long num = endTicks - startTicks;
				long num2 = quantizeTicks;
				long num3 = num;
				return num2 switch
				{
					0L => 0L, 
					-1L => -num3, 
					_ => num3 / num2, 
				} > 48L;
			}
			return false;
		}

		private static int EstimateBeatLinesPerBar(TimeSignatureInfo timeSignature)
		{
			int numerator = timeSignature.Numerator;
			int denominator = timeSignature.Denominator;
			if (numerator <= 5 || numerator - ((int)((ulong)(numerator * 1431655766L) >> 32) + (int)((ulong)(numerator * 1431655766L) >> 63)) * 3 != 0 || denominator < 8)
			{
				if (denominator < 5)
				{
					return numerator + -1;
				}
				return (int)((uint)denominator >> 2) + -1 + (numerator + -1) + ((int)((uint)denominator >> 2) + -1) * numerator;
			}
			return (int)((uint)denominator >> 2) + -1 + (numerator + (int)((ulong)((long)(uint)numerator * 2863311531L) >> 33) + -2) + ((int)((uint)denominator >> 2) + -1) * numerator;
		}

		private bool CheckSkipBeatLines(long startTicks, long endTicks, TimeSignatureInfo initialTimeSignature, global::System.Collections.Generic.List<long> sortedTimeSignatureTicks, global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> timeSignatureByTicks)
		{
			if (endTicks - startTicks >= 1L)
			{
				int numerator = initialTimeSignature.Numerator;
				int denominator = initialTimeSignature.Denominator;
				long num;
				if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
				{
					num = long.MinValue;
				}
				else
				{
					float num2 = (float)(numerator * 1920L) / (float)denominator;
					num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
				}
				float num3;
				if (num < 1L)
				{
					num3 = 0f;
				}
				else
				{
					int num4 = EstimateBeatLinesPerBar(initialTimeSignature);
					float num5 = num4;
					long num6;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num6 = long.MinValue;
					}
					else
					{
						float num7 = (float)(numerator * 1920L) / (float)denominator;
						num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372E+18f)) ? long.MaxValue : ((num7 > -9.223372E+18f) ? ((long)num7) : long.MinValue)));
					}
					if (!(num5 / (float)num6 > 0f))
					{
						num3 = 0f;
					}
					else
					{
						float num8 = num4;
						long num9;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num9 = long.MinValue;
						}
						else
						{
							float num10 = (float)(numerator * 1920L) / (float)denominator;
							num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
						}
						num3 = num8 / (float)num9;
					}
				}
				if (sortedTimeSignatureTicks.Count >= 1)
				{
					int num11 = 0;
					while (true)
					{
						long num12 = sortedTimeSignatureTicks[num11];
						if (num12 > endTicks)
						{
							return num3 * (float)(endTicks - startTicks) > 48f;
						}
						if (num12 > startTicks)
						{
							TimeSignatureInfo timeSignatureInfo = timeSignatureByTicks[num12];
							int numerator2 = timeSignatureInfo.Numerator;
							int denominator2 = timeSignatureInfo.Denominator;
							long num13;
							if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
							{
								num13 = long.MinValue;
							}
							else
							{
								float num14 = (float)(numerator2 * 1920L) / (float)denominator2;
								num13 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372E+18f)) ? long.MaxValue : ((num14 > -9.223372E+18f) ? ((long)num14) : long.MinValue)));
							}
							if (num13 >= 1L)
							{
								int num15 = EstimateBeatLinesPerBar(timeSignatureInfo);
								float num16 = num15;
								long num17;
								if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
								{
									num17 = long.MinValue;
								}
								else
								{
									float num18 = (float)(numerator2 * 1920L) / (float)denominator2;
									num17 = ((num18 != num18) ? 0L : ((!(num18 < 9.223372E+18f)) ? long.MaxValue : ((num18 > -9.223372E+18f) ? ((long)num18) : long.MinValue)));
								}
								if (num16 / (float)num17 > num3)
								{
									float num19 = num15;
									long num20;
									if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
									{
										num20 = long.MinValue;
									}
									else
									{
										float num21 = (float)(numerator2 * 1920L) / (float)denominator2;
										num20 = ((num21 != num21) ? 0L : ((!(num21 < 9.223372E+18f)) ? long.MaxValue : ((num21 > -9.223372E+18f) ? ((long)num21) : long.MinValue)));
									}
									num3 = num19 / (float)num20;
								}
							}
						}
						if (num11 + 1 >= sortedTimeSignatureTicks.Count)
						{
							break;
						}
						num11++;
					}
					return num3 * (float)(endTicks - startTicks) > 48f;
				}
				return num3 * (float)(endTicks - startTicks) > 48f;
			}
			return false;
		}

		private int CalculateBarDisplayInterval(long startTicks, long endTicks, TimeSignatureInfo initialTimeSignature, global::System.Collections.Generic.List<long> sortedTimeSignatureTicks, global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> timeSignatureByTicks)
		{
			int num18;
			if (endTicks - startTicks >= 1L)
			{
				int numerator = initialTimeSignature.Numerator;
				int denominator = initialTimeSignature.Denominator;
				long num5;
				if (sortedTimeSignatureTicks.Count < 1)
				{
					long num;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num = long.MinValue;
					}
					else
					{
						float num2 = (float)(numerator * 1920L) / (float)denominator;
						num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
					}
					long num3;
					if (num > 0L)
					{
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num3 = long.MinValue;
						}
						else
						{
							float num4 = (float)(numerator * 1920L) / (float)denominator;
							num3 = ((num4 != num4) ? 0L : ((!(num4 < 9.223372E+18f)) ? long.MaxValue : ((num4 > -9.223372E+18f) ? ((long)num4) : long.MinValue)));
						}
					}
					else
					{
						num3 = long.MaxValue;
					}
					num5 = num3;
				}
				else
				{
					long num6;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num6 = long.MinValue;
					}
					else
					{
						float num7 = (float)(numerator * 1920L) / (float)denominator;
						num6 = ((num7 != num7) ? 0L : ((!(num7 < 9.223372E+18f)) ? long.MaxValue : ((num7 > -9.223372E+18f) ? ((long)num7) : long.MinValue)));
					}
					long num8;
					if (num6 > 0L)
					{
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num8 = long.MinValue;
						}
						else
						{
							float num9 = (float)(numerator * 1920L) / (float)denominator;
							num8 = ((num9 != num9) ? 0L : ((!(num9 < 9.223372E+18f)) ? long.MaxValue : ((num9 > -9.223372E+18f) ? ((long)num9) : long.MinValue)));
						}
					}
					else
					{
						num8 = long.MaxValue;
					}
					num5 = num8;
					int num10 = 0;
					while (true)
					{
						long num11 = sortedTimeSignatureTicks[num10];
						if (num11 > endTicks)
						{
							break;
						}
						if (!(num11 <= startTicks))
						{
							TimeSignatureInfo timeSignatureInfo = timeSignatureByTicks[num11];
							int numerator2 = timeSignatureInfo.Numerator;
							int denominator2 = timeSignatureInfo.Denominator;
							long num12;
							if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
							{
								num12 = long.MinValue;
							}
							else
							{
								float num13 = (float)(numerator2 * 1920L) / (float)denominator2;
								num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372E+18f)) ? long.MaxValue : ((num13 > -9.223372E+18f) ? ((long)num13) : long.MinValue)));
							}
							long num16;
							if (num12 < num5)
							{
								long num14;
								if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
								{
									num14 = long.MinValue;
								}
								else
								{
									float num15 = (float)(numerator2 * 1920L) / (float)denominator2;
									num14 = ((num15 != num15) ? 0L : ((!(num15 < 9.223372E+18f)) ? long.MaxValue : ((num15 > -9.223372E+18f) ? ((long)num15) : long.MinValue)));
								}
								if (num14 > 0L)
								{
									if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
									{
										num16 = long.MinValue;
									}
									else
									{
										float num17 = (float)(numerator2 * 1920L) / (float)denominator2;
										num16 = ((num17 != num17) ? 0L : ((!(num17 < 9.223372E+18f)) ? long.MaxValue : ((num17 > -9.223372E+18f) ? ((long)num17) : long.MinValue)));
									}
									num5 = num16;
									goto IL_06a5;
								}
							}
							num16 = num5;
							num5 = num16;
						}
						IL_06a5:
						if (num10 + 1 >= sortedTimeSignatureTicks.Count)
						{
							break;
						}
						num10++;
					}
				}
				if ((ulong)(num5 + -1L) > 9223372036854775805uL)
				{
					num18 = 1;
				}
				else
				{
					int num19;
					if ((float)(endTicks - startTicks) / (float)num5 == float.PositiveInfinity)
					{
						num19 = -2147483647;
					}
					else
					{
						float num20 = (float)(endTicks - startTicks) / (float)num5;
						num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0) + 1;
					}
					if (num19 < 31)
					{
						num18 = 1;
					}
					else
					{
						num18 = 1;
						long num21 = 1L;
						while (true)
						{
							int num22;
							if ((float)(endTicks - startTicks) / (float)num5 == float.PositiveInfinity)
							{
								num22 = -2147483647;
							}
							else
							{
								float num23 = (float)(endTicks - startTicks) / (float)num5;
								num22 = ((num23 == num23) ? ((!(num23 < 2.1474836E+09f)) ? int.MaxValue : ((num23 > -2.1474836E+09f) ? ((int)num23) : int.MinValue)) : 0) + 1;
							}
							int num24 = num22;
							int num25 = num18;
							int num26 = num24;
							if (num25 switch
							{
								0 => 0, 
								-1 => -num26, 
								_ => num26 / num25, 
							} <= 30)
							{
								break;
							}
							num18 = (int)(num21 & 0x7FFFFFFFL) << 1;
							num21 = (num21 & 0x7FFFFFFFL) << 1;
						}
					}
				}
			}
			else
			{
				num18 = 1;
			}
			return num18;
		}

		private global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> BuildTimeSignatureMap(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> musicScoreEventDataArray)
		{
			_timeSignatureByTicksCache.Clear();
			if (musicScoreEventDataArray != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>.Enumerator enumerator = musicScoreEventDataArray.GetEnumerator();
				(int, int) tuple = default;
				try
				{
					while (enumerator.MoveNext())
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData current = enumerator.Current;
						if (current.eventType != global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventType.TimeSignature)
						{
							continue;
						}
						string text = current.changeValue?.ToString();
						if (string.IsNullOrEmpty(text))
						{
							continue;
						}
						int num;
						int num2;
						if (text.Contains("/"))
						{
							string[] array = text.Split('/');
							if (array.Length != 2 || !int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
							{
								num = 4;
								num2 = 4;
								goto IL_031a;
							}
							num = result;
							num2 = result2;
						}
						else
						{
							bool flag = float.TryParse(text, out var result3);
							if (result3 == 4f)
							{
								num = 4;
								num2 = 4;
								goto IL_031a;
							}
							if (!flag)
							{
								num = 4;
								num2 = 4;
							}
							else
							{
								int num3;
								if (result3 == float.PositiveInfinity)
								{
									num3 = int.MinValue;
								}
								else
								{
									float num4 = result3;
									num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
								}
								num2 = 4;
								num = num3;
							}
						}
						IL_031a:
						tuple = (num, num2);
						TimeSignatureInfo value2;
						if (_timeSignatureCache.TryGetValue(tuple, out var value))
						{
							value2 = value;
						}
						else
						{
							value2 = new TimeSignatureInfo(num, num2);
							_timeSignatureCache[tuple] = value2;
						}
						_timeSignatureByTicksCache[current.ticks] = value2;
					}
				}
				finally
				{
					enumerator.Dispose();
				}
			}
			return _timeSignatureByTicksCache;
		}

		private void GetInitialBarState(long startTicks, global::System.Collections.Generic.List<long> sortedTimeSignatureTicks, global::System.Collections.Generic.Dictionary<long, global::Sekai.MusicScoreMaker.Ingame.Views.BarLinePreview.TimeSignatureInfo> timeSignatureByTicks, out TimeSignatureInfo currentTimeSignature, out long currentBarStartTicks, out int barNumber)
		{
			currentTimeSignature = new TimeSignatureInfo(4, 4);
			currentBarStartTicks = 0L;
			barNumber = 0;
			if (sortedTimeSignatureTicks.Count >= 1)
			{
				int num = 0;
				long num2 = 0L;
				long num3;
				while (true)
				{
					if (sortedTimeSignatureTicks[num] <= startTicks)
					{
						num3 = sortedTimeSignatureTicks[num];
						TimeSignatureInfo timeSignatureInfo = currentTimeSignature;
						int numerator = timeSignatureInfo.Numerator;
						int denominator = timeSignatureInfo.Denominator;
						long num4;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num4 = long.MinValue;
						}
						else
						{
							float num5 = (float)(numerator * 1920L) / (float)denominator;
							num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
						}
						if (num4 >= 1L)
						{
							int num6 = barNumber;
							int num7 = num6;
							long num8 = num3 - num2;
							long num9;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num9 = long.MinValue;
							}
							else
							{
								float num10 = (float)(numerator * 1920L) / (float)denominator;
								num9 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
							}
							long num11 = num9;
							long num12 = num8;
							barNumber = num7 + (int)((num11 switch
							{
								0L => 0L, 
								-1L => -num12, 
								_ => num12 / num11, 
							}) & 0xFFFFFFFFL);
							currentBarStartTicks = num3;
						}
						currentTimeSignature = timeSignatureByTicks[num3];
						if (num + 1 >= sortedTimeSignatureTicks.Count)
						{
							break;
						}
						num++;
						num2 = num3;
						continue;
					}
					num3 = num2;
					break;
				}
				TimeSignatureInfo timeSignatureInfo2 = currentTimeSignature;
				int numerator2 = timeSignatureInfo2.Numerator;
				int denominator2 = timeSignatureInfo2.Denominator;
				long num13;
				if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
				{
					num13 = long.MinValue;
				}
				else
				{
					float num14 = (float)(numerator2 * 1920L) / (float)denominator2;
					num13 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372E+18f)) ? long.MaxValue : ((num14 > -9.223372E+18f) ? ((long)num14) : long.MinValue)));
				}
				if (num13 >= 1L)
				{
					int num15 = barNumber;
					int num16 = num15;
					long num17 = startTicks - num3;
					long num18;
					if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
					{
						num18 = long.MinValue;
					}
					else
					{
						float num19 = (float)(numerator2 * 1920L) / (float)denominator2;
						num18 = ((num19 != num19) ? 0L : ((!(num19 < 9.223372E+18f)) ? long.MaxValue : ((num19 > -9.223372E+18f) ? ((long)num19) : long.MinValue)));
					}
					long num20 = num18;
					long num21 = num17;
					barNumber = num16 + (int)((num20 switch
					{
						0L => 0L, 
						-1L => -num21, 
						_ => num21 / num20, 
					}) & 0xFFFFFFFFL);
					long num22 = num3;
					long num23 = startTicks - num3;
					long num24;
					if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
					{
						num24 = long.MinValue;
					}
					else
					{
						float num25 = (float)(numerator2 * 1920L) / (float)denominator2;
						num24 = ((num25 != num25) ? 0L : ((!(num25 < 9.223372E+18f)) ? long.MaxValue : ((num25 > -9.223372E+18f) ? ((long)num25) : long.MinValue)));
					}
					long num26 = num24;
					long num27 = num23;
					ulong num28 = (ulong)(int)((num26 switch
					{
						0L => 0L, 
						-1L => -num27, 
						_ => num27 / num26, 
					}) & 0xFFFFFFFFL);
					long num29;
					if ((float)(numerator2 * 1920L) / (float)denominator2 == float.PositiveInfinity)
					{
						num29 = long.MinValue;
					}
					else
					{
						float num30 = (float)(numerator2 * 1920L) / (float)denominator2;
						num29 = ((num30 != num30) ? 0L : ((!(num30 < 9.223372E+18f)) ? long.MaxValue : ((num30 > -9.223372E+18f) ? ((long)num30) : long.MinValue)));
					}
					currentBarStartTicks = num22 + (long)num28 * num29;
				}
			}
			else
			{
				TimeSignatureInfo timeSignatureInfo3 = currentTimeSignature;
				int numerator3 = timeSignatureInfo3.Numerator;
				int denominator3 = timeSignatureInfo3.Denominator;
				long num31 = startTicks;
				long num32;
				if ((float)(numerator3 * 1920L) / (float)denominator3 == float.PositiveInfinity)
				{
					num32 = long.MinValue;
				}
				else
				{
					float num33 = (float)(numerator3 * 1920L) / (float)denominator3;
					num32 = ((num33 != num33) ? 0L : ((!(num33 < 9.223372E+18f)) ? long.MaxValue : ((num33 > -9.223372E+18f) ? ((long)num33) : long.MinValue)));
				}
				long num34 = num32;
				long num35 = num31;
				barNumber = (int)((num34 switch
				{
					0L => 0L, 
					-1L => -num35, 
					_ => num35 / num34, 
				}) & 0xFFFFFFFFL);
				long num36;
				if ((float)(numerator3 * 1920L) / (float)denominator3 == float.PositiveInfinity)
				{
					num36 = long.MinValue;
				}
				else
				{
					float num37 = (float)(numerator3 * 1920L) / (float)denominator3;
					num36 = ((num37 != num37) ? 0L : ((!(num37 < 9.223372E+18f)) ? long.MaxValue : ((num37 > -9.223372E+18f) ? ((long)num37) : long.MinValue)));
				}
				long num38 = num36;
				long num39 = startTicks;
				long num40;
				if ((float)(numerator3 * 1920L) / (float)denominator3 == float.PositiveInfinity)
				{
					num40 = long.MinValue;
				}
				else
				{
					float num41 = (float)(numerator3 * 1920L) / (float)denominator3;
					num40 = ((num41 != num41) ? 0L : ((!(num41 < 9.223372E+18f)) ? long.MaxValue : ((num41 > -9.223372E+18f) ? ((long)num41) : long.MinValue)));
				}
				long num42 = num40;
				long num43 = num39;
				currentBarStartTicks = num38 * num42 switch
				{
					0L => 0L, 
					-1L => -num43, 
					_ => num43 / num42, 
				};
			}
		}

		private int DisplayBeatLinesForBar(long barStartTicks, long startTicks, long endTicks, float height, TimeSignatureInfo timeSignature, int barLineIndex, int beatLineIndex, bool skipAdditionalBarLines = false)
		{
			if (!global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBeatLines)
			{
				return beatLineIndex;
			}
			int numerator = timeSignature.Numerator;
			int denominator = timeSignature.Denominator;
			if (numerator < 2)
			{
				return beatLineIndex;
			}
			int num = 1;
			int num2 = beatLineIndex;
			while (true)
			{
				float num3 = (float)num / (float)numerator;
				long num4;
				if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
				{
					num4 = long.MinValue;
				}
				else
				{
					float num5 = (float)(numerator * 1920L) / (float)denominator;
					num4 = ((num5 != num5) ? 0L : ((!(num5 < 9.223372E+18f)) ? long.MaxValue : ((num5 > -9.223372E+18f) ? ((long)num5) : long.MinValue)));
				}
				long num6;
				if (num3 * (float)num4 == float.PositiveInfinity)
				{
					num6 = long.MinValue;
				}
				else
				{
					float num7 = (float)num / (float)numerator;
					long num8;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num8 = long.MinValue;
					}
					else
					{
						float num9 = (float)(numerator * 1920L) / (float)denominator;
						num8 = ((num9 != num9) ? 0L : ((!(num9 < 9.223372E+18f)) ? long.MaxValue : ((num9 > -9.223372E+18f) ? ((long)num9) : long.MinValue)));
					}
					float num10 = num7 * (float)num8;
					num6 = ((num10 != num10) ? 0L : ((!(num10 < 9.223372E+18f)) ? long.MaxValue : ((num10 > -9.223372E+18f) ? ((long)num10) : long.MinValue)));
				}
				if (num6 + barStartTicks >= startTicks)
				{
					float num11 = (float)num / (float)numerator;
					long num12;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num12 = long.MinValue;
					}
					else
					{
						float num13 = (float)(numerator * 1920L) / (float)denominator;
						num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372E+18f)) ? long.MaxValue : ((num13 > -9.223372E+18f) ? ((long)num13) : long.MinValue)));
					}
					long num14;
					if (num11 * (float)num12 == float.PositiveInfinity)
					{
						num14 = long.MinValue;
					}
					else
					{
						float num15 = (float)num / (float)numerator;
						long num16;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num16 = long.MinValue;
						}
						else
						{
							float num17 = (float)(numerator * 1920L) / (float)denominator;
							num16 = ((num17 != num17) ? 0L : ((!(num17 < 9.223372E+18f)) ? long.MaxValue : ((num17 > -9.223372E+18f) ? ((long)num17) : long.MinValue)));
						}
						float num18 = num15 * (float)num16;
						num14 = ((num18 != num18) ? 0L : ((!(num18 < 9.223372E+18f)) ? long.MaxValue : ((num18 > -9.223372E+18f) ? ((long)num18) : long.MinValue)));
					}
					if (num14 + barStartTicks <= endTicks)
					{
						float num19 = (float)num / (float)numerator;
						long num20;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num20 = long.MinValue;
						}
						else
						{
							float num21 = (float)(numerator * 1920L) / (float)denominator;
							num20 = ((num21 != num21) ? 0L : ((!(num21 < 9.223372E+18f)) ? long.MaxValue : ((num21 > -9.223372E+18f) ? ((long)num21) : long.MinValue)));
						}
						long num22;
						if (num19 * (float)num20 == float.PositiveInfinity)
						{
							num22 = long.MinValue;
						}
						else
						{
							float num23 = (float)num / (float)numerator;
							long num24;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num24 = long.MinValue;
							}
							else
							{
								float num25 = (float)(numerator * 1920L) / (float)denominator;
								num24 = ((num25 != num25) ? 0L : ((!(num25 < 9.223372E+18f)) ? long.MaxValue : ((num25 > -9.223372E+18f) ? ((long)num25) : long.MinValue)));
							}
							float num26 = num23 * (float)num24;
							num22 = ((num26 != num26) ? 0L : ((!(num26 < 9.223372E+18f)) ? long.MaxValue : ((num26 > -9.223372E+18f) ? ((long)num26) : long.MinValue)));
						}
						float positionY = CalculatePositionYFromTicks(num22 + barStartTicks, startTicks, endTicks, height);
						int index = num2;
						float alpha;
						if (!(4f / (float)denominator * 0.5f < 0.2f))
						{
							float num27 = 4f / (float)denominator * 0.5f;
							float num28 = 0.5f;
							float num29 = num27;
							uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
							uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
							alpha = ((num29 == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | num31)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : ((!(num29 < num28)) ? num28 : num29))))));
						}
						else
						{
							alpha = 0.2f;
						}
						num2 = DisplayBeatLine(index, positionY, alpha);
					}
				}
				if (numerator == num + 1)
				{
					break;
				}
				num++;
			}
			int numerator2 = timeSignature.Numerator;
			if (numerator2 < 6)
			{
				return num2;
			}
			if (numerator2 - ((int)((ulong)(numerator2 * 1431655766L) >> 32) + (int)((ulong)(numerator2 * 1431655766L) >> 63)) * 3 != 0)
			{
				return num2;
			}
			if (timeSignature.Denominator < 8)
			{
				return num2;
			}
			int num32 = numerator2;
			int num33 = 2;
			while (true)
			{
				int num34 = ((num32 < 6) ? 1 : ((num32 - ((int)((ulong)(num32 * 1431655766L) >> 32) + (int)((ulong)(num32 * 1431655766L) >> 63)) * 3 != 0) ? 1 : ((timeSignature.Denominator <= 7) ? 1 : 3)));
				float num35 = (float)(num34 * (num33 + -1)) / (float)num32;
				long num36;
				if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
				{
					num36 = long.MinValue;
				}
				else
				{
					float num37 = (float)(numerator * 1920L) / (float)denominator;
					num36 = ((num37 != num37) ? 0L : ((!(num37 < 9.223372E+18f)) ? long.MaxValue : ((num37 > -9.223372E+18f) ? ((long)num37) : long.MinValue)));
				}
				long num38;
				if (num35 * (float)num36 == float.PositiveInfinity)
				{
					num38 = long.MinValue;
				}
				else
				{
					float num39 = (float)(num34 * (num33 + -1)) / (float)num32;
					long num40;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num40 = long.MinValue;
					}
					else
					{
						float num41 = (float)(numerator * 1920L) / (float)denominator;
						num40 = ((num41 != num41) ? 0L : ((!(num41 < 9.223372E+18f)) ? long.MaxValue : ((num41 > -9.223372E+18f) ? ((long)num41) : long.MinValue)));
					}
					float num42 = num39 * (float)num40;
					num38 = ((num42 != num42) ? 0L : ((!(num42 < 9.223372E+18f)) ? long.MaxValue : ((num42 > -9.223372E+18f) ? ((long)num42) : long.MinValue)));
				}
				if (num38 + barStartTicks >= startTicks)
				{
					float num43 = (float)(num34 * (num33 + -1)) / (float)num32;
					long num44;
					if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
					{
						num44 = long.MinValue;
					}
					else
					{
						float num45 = (float)(numerator * 1920L) / (float)denominator;
						num44 = ((num45 != num45) ? 0L : ((!(num45 < 9.223372E+18f)) ? long.MaxValue : ((num45 > -9.223372E+18f) ? ((long)num45) : long.MinValue)));
					}
					long num46;
					if (num43 * (float)num44 == float.PositiveInfinity)
					{
						num46 = long.MinValue;
					}
					else
					{
						float num47 = (float)(num34 * (num33 + -1)) / (float)num32;
						long num48;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num48 = long.MinValue;
						}
						else
						{
							float num49 = (float)(numerator * 1920L) / (float)denominator;
							num48 = ((num49 != num49) ? 0L : ((!(num49 < 9.223372E+18f)) ? long.MaxValue : ((num49 > -9.223372E+18f) ? ((long)num49) : long.MinValue)));
						}
						float num50 = num47 * (float)num48;
						num46 = ((num50 != num50) ? 0L : ((!(num50 < 9.223372E+18f)) ? long.MaxValue : ((num50 > -9.223372E+18f) ? ((long)num50) : long.MinValue)));
					}
					if (num46 + barStartTicks <= endTicks)
					{
						float num51 = (float)(num34 * (num33 + -1)) / (float)num32;
						long num52;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num52 = long.MinValue;
						}
						else
						{
							float num53 = (float)(numerator * 1920L) / (float)denominator;
							num52 = ((num53 != num53) ? 0L : ((!(num53 < 9.223372E+18f)) ? long.MaxValue : ((num53 > -9.223372E+18f) ? ((long)num53) : long.MinValue)));
						}
						long num54;
						if (num51 * (float)num52 == float.PositiveInfinity)
						{
							num54 = long.MinValue;
						}
						else
						{
							float num55 = (float)(num34 * (num33 + -1)) / (float)num32;
							long num56;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num56 = long.MinValue;
							}
							else
							{
								float num57 = (float)(numerator * 1920L) / (float)denominator;
								num56 = ((num57 != num57) ? 0L : ((!(num57 < 9.223372E+18f)) ? long.MaxValue : ((num57 > -9.223372E+18f) ? ((long)num57) : long.MinValue)));
							}
							float num58 = num55 * (float)num56;
							num54 = ((num58 != num58) ? 0L : ((!(num58 < 9.223372E+18f)) ? long.MaxValue : ((num58 > -9.223372E+18f) ? ((long)num58) : long.MinValue)));
						}
						float positionY2 = CalculatePositionYFromTicks(num54 + barStartTicks, startTicks, endTicks, height);
						int index2 = num2;
						float alpha2;
						if (!(4f / (float)denominator * 0.7f < 0.4f))
						{
							float num59 = 4f / (float)denominator * 0.7f;
							float num60 = 0.7f;
							float num61 = num59;
							uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
							uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
							alpha2 = ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : ((!(num61 < num60)) ? num60 : num61))))));
						}
						else
						{
							alpha2 = 0.4f;
						}
						num2 = DisplayBeatLine(index2, positionY2, alpha2);
					}
				}
				if ((int)((ulong)((long)(uint)numerator2 * 2863311531L) >> 33) == num33)
				{
					break;
				}
				num32 = timeSignature.Numerator;
				num33++;
			}
			return num2;
		}

		private int DisplayQuantizeLinesForBar(long barStartTicks, long startTicks, long endTicks, float height, TimeSignatureInfo timeSignature, int quantizeLineIndex)
		{
			bool showQuantizeLines = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowQuantizeLines;
			if (quantizeLineIndex > 47)
			{
				return quantizeLineIndex;
			}
			if (!showQuantizeLines)
			{
				return quantizeLineIndex;
			}
			int numerator = timeSignature.Numerator;
			int denominator = timeSignature.Denominator;
			long quantizeTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks();
			long num;
			if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
			{
				num = long.MinValue;
			}
			else
			{
				float num2 = (float)(numerator * 1920L) / (float)denominator;
				num = ((num2 != num2) ? 0L : ((!(num2 < 9.223372E+18f)) ? long.MaxValue : ((num2 > -9.223372E+18f) ? ((long)num2) : long.MinValue)));
			}
			if (num + barStartTicks <= barStartTicks)
			{
				return quantizeLineIndex;
			}
			long num3 = barStartTicks;
			int num4 = quantizeLineIndex;
			while (true)
			{
				if (num3 >= startTicks && num3 <= endTicks)
				{
					int numerator2 = timeSignature.Numerator;
					if (numerator2 < 2)
					{
						goto IL_09b6;
					}
					int num5 = 1;
					while (true)
					{
						long num6 = num3 - barStartTicks;
						float num7 = (float)num5 / (float)numerator2;
						long num8;
						if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
						{
							num8 = long.MinValue;
						}
						else
						{
							float num9 = (float)(numerator * 1920L) / (float)denominator;
							num8 = ((num9 != num9) ? 0L : ((!(num9 < 9.223372E+18f)) ? long.MaxValue : ((num9 > -9.223372E+18f) ? ((long)num9) : long.MinValue)));
						}
						long num10;
						if (num7 * (float)num8 == float.PositiveInfinity)
						{
							num10 = long.MinValue;
						}
						else
						{
							float num11 = (float)num5 / (float)numerator2;
							long num12;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num12 = long.MinValue;
							}
							else
							{
								float num13 = (float)(numerator * 1920L) / (float)denominator;
								num12 = ((num13 != num13) ? 0L : ((!(num13 < 9.223372E+18f)) ? long.MaxValue : ((num13 > -9.223372E+18f) ? ((long)num13) : long.MinValue)));
							}
							float num14 = num11 * (float)num12;
							num10 = ((num14 != num14) ? 0L : ((!(num14 < 9.223372E+18f)) ? long.MaxValue : ((num14 > -9.223372E+18f) ? ((long)num14) : long.MinValue)));
						}
						long num24;
						if (num6 - num10 >= 0L)
						{
							long num15 = num3 - barStartTicks;
							float num16 = (float)num5 / (float)numerator2;
							long num17;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num17 = long.MinValue;
							}
							else
							{
								float num18 = (float)(numerator * 1920L) / (float)denominator;
								num17 = ((num18 != num18) ? 0L : ((!(num18 < 9.223372E+18f)) ? long.MaxValue : ((num18 > -9.223372E+18f) ? ((long)num18) : long.MinValue)));
							}
							long num19;
							if (num16 * (float)num17 == float.PositiveInfinity)
							{
								num19 = long.MinValue;
							}
							else
							{
								float num20 = (float)num5 / (float)numerator2;
								long num21;
								if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
								{
									num21 = long.MinValue;
								}
								else
								{
									float num22 = (float)(numerator * 1920L) / (float)denominator;
									num21 = ((num22 != num22) ? 0L : ((!(num22 < 9.223372E+18f)) ? long.MaxValue : ((num22 > -9.223372E+18f) ? ((long)num22) : long.MinValue)));
								}
								float num23 = num20 * (float)num21;
								num19 = ((num23 != num23) ? 0L : ((!(num23 < 9.223372E+18f)) ? long.MaxValue : ((num23 > -9.223372E+18f) ? ((long)num23) : long.MinValue)));
							}
							num24 = num15 - num19;
						}
						else
						{
							long num25 = num3 - barStartTicks;
							float num26 = (float)num5 / (float)numerator2;
							long num27;
							if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
							{
								num27 = long.MinValue;
							}
							else
							{
								float num28 = (float)(numerator * 1920L) / (float)denominator;
								num27 = ((num28 != num28) ? 0L : ((!(num28 < 9.223372E+18f)) ? long.MaxValue : ((num28 > -9.223372E+18f) ? ((long)num28) : long.MinValue)));
							}
							long num29;
							if (num26 * (float)num27 == float.PositiveInfinity)
							{
								num29 = long.MinValue;
							}
							else
							{
								float num30 = (float)num5 / (float)numerator2;
								long num31;
								if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
								{
									num31 = long.MinValue;
								}
								else
								{
									float num32 = (float)(numerator * 1920L) / (float)denominator;
									num31 = ((num32 != num32) ? 0L : ((!(num32 < 9.223372E+18f)) ? long.MaxValue : ((num32 > -9.223372E+18f) ? ((long)num32) : long.MinValue)));
								}
								float num33 = num30 * (float)num31;
								num29 = ((num33 != num33) ? 0L : ((!(num33 < 9.223372E+18f)) ? long.MaxValue : ((num33 > -9.223372E+18f) ? ((long)num33) : long.MinValue)));
							}
							num24 = -(num25 - num29);
						}
						if (num24 < (long)((ulong)((((quantizeTicks != 0L) ? quantizeTicks : 1920L) < 0L) ? (((quantizeTicks != 0L) ? quantizeTicks : 1920L) + 3L) : ((quantizeTicks != 0L) ? quantizeTicks : 1920L)) >> 2 << 2) >> 2)
						{
							break;
						}
						if (numerator2 == num5 + 1)
						{
							goto IL_09b6;
						}
						num5++;
					}
				}
				goto IL_0a2f;
				IL_09b6:
				if (num3 != barStartTicks)
				{
					num4 = DisplayQuantizeLine(num4, CalculatePositionYFromTicks(num3, startTicks, endTicks, height), 0.15f);
					if (num4 > 47)
					{
						return num4;
					}
				}
				IL_0a2f:
				long num34 = num3 + ((quantizeTicks != 0L) ? quantizeTicks : 1920L);
				long num35;
				if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
				{
					num35 = long.MinValue;
				}
				else
				{
					float num36 = (float)(numerator * 1920L) / (float)denominator;
					num35 = ((num36 != num36) ? 0L : ((!(num36 < 9.223372E+18f)) ? long.MaxValue : ((num36 > -9.223372E+18f) ? ((long)num36) : long.MinValue)));
				}
				if (num34 >= num35 + barStartTicks)
				{
					break;
				}
				num3 += ((quantizeTicks != 0L) ? quantizeTicks : 1920L);
			}
			return num4;
		}

		private void HideUnusedLines(int barLineCount, int beatLineCount, int quantizeLineCount)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> barLinePool = _barLinePool;
			for (int num = barLineCount; num < barLinePool.Count; num++)
			{
				barLinePool[num].gameObject.SetActive(value: false);
				barLinePool = _barLinePool;
			}
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> beatLinePool = _beatLinePool;
			for (int num2 = beatLineCount; num2 < beatLinePool.Count; num2++)
			{
				beatLinePool[num2].gameObject.SetActive(value: false);
				beatLinePool = _beatLinePool;
			}
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> quantizeLinePool = _quantizeLinePool;
			for (int num3 = quantizeLineCount; num3 < quantizeLinePool.Count; num3++)
			{
				quantizeLinePool[num3].gameObject.SetActive(value: false);
				quantizeLinePool = _quantizeLinePool;
			}
			global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> barNumberPool = _barNumberPool;
			for (int num4 = barLineCount; num4 < barNumberPool.Count; num4++)
			{
				barNumberPool[num4].gameObject.SetActive(value: false);
				barNumberPool = _barNumberPool;
			}
		}

		private int DisplayBarLine(int index, float positionY, float alpha, int barNumber = -1)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> barLinePool = _barLinePool;
			global::UnityEngine.RectTransform rectTransform;
			if (barLinePool.Count > index)
			{
				rectTransform = barLinePool[index];
			}
			else
			{
				rectTransform = UnityEngine.Object.Instantiate(_barLinePrefab, transform);
				_barLinePool.Add(rectTransform);
			}
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = anchoredPosition.x,
				y = positionY
			};
			global::UnityEngine.UI.Image component = rectTransform.GetComponent<global::UnityEngine.UI.Image>();
			if (component != null)
			{
				global::UnityEngine.Color color = component.color;
				component.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = alpha
				};
			}
			rectTransform.gameObject.SetActive(value: true);
			SetBarNumber(index, positionY, barNumber);
			return index + 1;
		}

		private void SetBarNumber(int index, float positionY, int barNumber)
		{
			if (barNumber != -1 && global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerSettingsManager.ShowBarLines)
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> barNumberPool = _barNumberPool;
				global::Sekai.UI.CustomTextMesh customTextMesh;
				if (barNumberPool.Count > index)
				{
					customTextMesh = barNumberPool[index];
					global::UnityEngine.Vector2 anchoredPosition = customTextMesh.rectTransform.anchoredPosition;
					customTextMesh.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition.x,
						y = positionY
					};
					string text = (barNumber + 1).ToString();
					if (customTextMesh.text != text)
					{
						customTextMesh.text = text;
					}
				}
				else
				{
					customTextMesh = UnityEngine.Object.Instantiate(_barNumberPrefab, transform);
					_barNumberPool.Add(customTextMesh);
					global::UnityEngine.Vector2 anchoredPosition2 = customTextMesh.rectTransform.anchoredPosition;
					customTextMesh.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
					{
						x = anchoredPosition2.x,
						y = positionY
					};
					string text2 = (barNumber + 1).ToString();
					if (customTextMesh.text != text2)
					{
						customTextMesh.text = text2;
					}
				}
				if (!customTextMesh.gameObject.activeSelf)
				{
					customTextMesh.gameObject.SetActive(value: true);
				}
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.UI.CustomTextMesh> barNumberPool2 = _barNumberPool;
				if (barNumberPool2.Count > index && barNumberPool2[index].gameObject.activeSelf)
				{
					_barNumberPool[index].gameObject.SetActive(value: false);
				}
			}
		}

		private int DisplayBeatLine(int index, float positionY, float alpha)
		{
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> beatLinePool = _beatLinePool;
			global::UnityEngine.RectTransform rectTransform;
			if (beatLinePool.Count > index)
			{
				rectTransform = beatLinePool[index];
			}
			else
			{
				rectTransform = UnityEngine.Object.Instantiate(_beatLinePrefab, transform);
				_beatLinePool.Add(rectTransform);
			}
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				y = positionY
			};
			global::UnityEngine.UI.Image component = rectTransform.GetComponent<global::UnityEngine.UI.Image>();
			if (component != null)
			{
				global::UnityEngine.Color color = component.color;
				component.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = alpha
				};
			}
			rectTransform.gameObject.SetActive(value: true);
			return index + 1;
		}

		private int DisplayQuantizeLine(int index, float positionY, float alpha)
		{
			if (_quantizeLinePrefab == null)
			{
				return index;
			}
			global::System.Collections.Generic.List<global::UnityEngine.RectTransform> quantizeLinePool = _quantizeLinePool;
			global::UnityEngine.RectTransform rectTransform;
			if (quantizeLinePool.Count > index)
			{
				rectTransform = quantizeLinePool[index];
			}
			else
			{
				rectTransform = UnityEngine.Object.Instantiate(_quantizeLinePrefab, transform);
				_quantizeLinePool.Add(rectTransform);
			}
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				y = positionY
			};
			global::UnityEngine.UI.Image component = rectTransform.GetComponent<global::UnityEngine.UI.Image>();
			if (component != null)
			{
				global::UnityEngine.Color color = component.color;
				component.color = new global::UnityEngine.Color
				{
					r = color.r,
					g = color.g,
					b = color.b,
					a = alpha
				};
			}
			rectTransform.gameObject.SetActive(value: true);
			return index + 1;
		}

		private float CalculatePositionYFromTicks(long ticks, long startTicks, long endTicks, float height)
		{
			return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcNormalizedPositionFromTicks(startTicks, endTicks, ticks) * height;
		}

		private long GetBarLengthTicks(TimeSignatureInfo timeSignature)
		{
			int numerator = timeSignature.Numerator;
			int denominator = timeSignature.Denominator;
			long result;
			if ((float)(numerator * 1920L) / (float)denominator == float.PositiveInfinity)
			{
				result = long.MinValue;
			}
			else
			{
				float num = (float)(numerator * 1920L) / (float)denominator;
				result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
			}
			return result;
		}
	}
}
