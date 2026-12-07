using System;
using System.Collections.Generic;
using CP;
using Sekai.Core;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;
using UnityEngine;

namespace Sekai
{
	public static class LiveUtility
	{
		public const float NoteEndIgnoreFrameTime = 1f / 6f;

		public const int LaneCount = 11;

		public const float OneFrameTime = 1f / 60f;

		public const float HalfFrameTime = 1f / 120f;

		public const float JudgmentLifeTime = 0.3f;

		public const float JudgmentScaleCoefficient = 20f;

		public static readonly global::UnityEngine.Vector2 Vector2Zero = default;

		public static readonly global::UnityEngine.Vector3 Vector3Zero = default;

		public static readonly global::UnityEngine.Vector3 Vector3One = new global::UnityEngine.Vector3
		{
			x = 1f,
			y = 1f,
			z = 1f
		};

		public static readonly global::UnityEngine.Vector3 Vector3OneMinusX = new global::UnityEngine.Vector3
		{
			x = -1f,
			y = 1f,
			z = 1f
		};

		public static readonly global::UnityEngine.Vector2 Vector2Left = new global::UnityEngine.Vector2
		{
			x = -1f,
			y = 1f
		};

		public static readonly global::UnityEngine.Vector2 Vector2Right = new global::UnityEngine.Vector2
		{
			x = 1f,
			y = 1f
		};

		public static readonly global::UnityEngine.Vector3 FlickLeftEulerAngles = new global::UnityEngine.Vector3
		{
			z = 30f
		};

		public static readonly global::UnityEngine.Vector3 FlickRightEulerAngles = new global::UnityEngine.Vector3
		{
			z = -30f
		};

		private static readonly float NoteViewProgressStartValue = 0.072650254f;

		private static int baseOrderInLayer = 30;

		private static int progressOrderInLayer = 100;

		public static float ScreenDpiToInch(float distance)
		{
			return global::UnityEngine.Screen.dpi / 2.54f * distance;
		}

		public static bool IsNotPublishMusicError(APIResult result)
		{
			ClientErrorInfomation clientErrorInfo = result.ClientErrorInfo;
			if (clientErrorInfo != null)
			{
				ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return false;
				}
				if (response.HttpStatus != 404)
				{
					return false;
				}
				return response.ErrorCode == "music_not_published";
			}
			return false;
		}

		public static bool IsCustomMusicScoreUnavailableError(APIResult result)
		{
			ClientErrorInfomation clientErrorInfo = result.ClientErrorInfo;
			if (clientErrorInfo != null)
			{
				ClientErrorResponse response = clientErrorInfo.Response;
				if (response == null)
				{
					return false;
				}
				string errorCode = response.ErrorCode;
				if (!(errorCode == "custom_music_score_not_found"))
				{
					if (errorCode == "custom_music_score_banned")
					{
						return true;
					}
					return errorCode == "custom_music_score_deleted";
				}
				return true;
			}
			return false;
		}

		public static void OpenNotPublishMusicErrorDialog(global::System.Action onNotPublish)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_NOT_PUBLISH_MUSIC_ERROR_TITLE", "MSG_NOT_PUBLISH_MUSIC_ERROR", "WORD_OK", () =>
			{
				onNotPublish?.Invoke();
			}, DisplayLayerType.Layer_Overlay);
		}

		public static void OpenStartLiveAPIErrorRetryCancelDialog(global::System.Action onRetry, global::System.Action onCancel)
		{
			Common2ButtonDialog common2ButtonDialog = ScreenManager.Instance.Show2ButtonDialog<Common2ButtonDialog>(DialogType.Common2ButtonDialog, "WORD_API_ERROR", "MSG_API_CLIENT_ERROR", "WORD_RETRY", "WORD_CANCEL", onRetry, onCancel, DisplayLayerType.Layer_Overlay);
		}

		public static void OpenStartLiveAPIErrorCancelDialog(global::System.Action callback)
		{
			Common1ButtonDialog common1ButtonDialog = ScreenManager.Instance.Show1ButtonDialog<Common1ButtonDialog>(DialogType.Common1ButtonDialog, "WORD_API_ERROR", "MSG_API_CLIENT_ERROR", "WORD_OK", callback, DisplayLayerType.Layer_Overlay);
		}

		public static MusicCategory GetMusicCategoryByLiveMode(LiveSettingData.LiveModeType liveMode)
		{
			if ((uint)liveMode <= 4u)
			{
				return liveMode switch
				{
					LiveSettingData.LiveModeType.High3D => MusicCategory.mv, 
					LiveSettingData.LiveModeType.Default3D => MusicCategory.mv, 
					LiveSettingData.LiveModeType.Mode2D => MusicCategory.mv_2d, 
					LiveSettingData.LiveModeType.Low => MusicCategory.image, 
					_ => MusicCategory.original, 
				};
			}
			return MusicCategory.image;
		}

		public static global::System.Collections.Generic.Queue<global::Sekai.CutinData> GetValidateCutinQueue(global::System.Collections.Generic.List<global::Sekai.CutinData> data)
		{
			global::System.Collections.Generic.Queue<global::Sekai.CutinData> queue = new global::System.Collections.Generic.Queue<global::Sekai.CutinData>(data.Count);
			if (data.Count >= 1)
			{
				int count;
				do
				{
					global::System.Collections.Generic.List<(int, int)> list = new global::System.Collections.Generic.List<(int, int)>();
					count = data.Count;
					if (count >= 1)
					{
						int num = 0;
						do
						{
							CutinData cutinData = data[num];
							int characterId = cutinData.CharacterId1;
							int characterId2 = cutinData.CharacterId2;
							(int, int) tuple = default;
							if (!list.Contains((characterId, characterId2)))
							{
								(int, int) tuple2 = default;
								if (!list.Contains((characterId2, characterId)))
								{
									(int, int) tuple3 = default;
									list.Add((characterId, characterId2));
									queue.Enqueue(cutinData);
									bool flag = data.Remove(cutinData);
									count = data.Count;
									continue;
								}
							}
							count = data.Count;
							num++;
						}
						while (count > num);
					}
					list.Clear();
				}
				while (count > 0);
				return queue;
			}
			return queue;
		}

		public static JudgeFrameType GetINoteToJudgeFrameType(global::Sekai.Live.INote note)
		{
			global::Sekai.Live.NoteCategory category = note.Category;
			if ((uint)category > 8u)
			{
				return JudgeFrameType.Normal;
			}
			global::Sekai.Live.NoteType type2;
			global::Sekai.Live.NoteType type3;
			int result;
			global::Sekai.Live.NoteType type;
			bool flag4;
			bool flag6;
			int num;
			int num2;
			bool flag7;
			int num3;
			switch (category)
			{
			case global::Sekai.Live.NoteCategory.Connection:
				return JudgeFrameType.Normal;
			case global::Sekai.Live.NoteCategory.FrictionFlick:
			{
				global::Sekai.Live.INote parentNote4 = note.ParentNote;
				type2 = note.Type;
				if (parentNote4 != null)
				{
					goto IL_02bf;
				}
				bool flag3 = type2 == global::Sekai.Live.NoteType.Default;
				num3 = 13;
				return (JudgeFrameType)((!flag3) ? (num3 + 1) : num3);
			}
			case global::Sekai.Live.NoteCategory.FrictionLong:
			case global::Sekai.Live.NoteCategory.FrictionHideLong:
			{
				global::Sekai.Live.INote parentNote3 = note.ParentNote;
				type3 = note.Type;
				if (parentNote3 != null)
				{
					goto IL_01ef;
				}
				bool flag2 = type3 == global::Sekai.Live.NoteType.Default;
				num3 = 15;
				return (JudgeFrameType)((!flag2) ? (num3 + 1) : num3);
			}
			case global::Sekai.Live.NoteCategory.Friction:
			case global::Sekai.Live.NoteCategory.FrictionHide:
			{
				global::Sekai.Live.INote parentNote6 = note.ParentNote;
				type3 = note.Type;
				if (parentNote6 != null)
				{
					goto IL_01ef;
				}
				bool flag8 = type3 == global::Sekai.Live.NoteType.Default;
				num3 = 11;
				return (JudgeFrameType)((!flag8) ? (num3 + 1) : num3);
			}
			case global::Sekai.Live.NoteCategory.Flick:
			{
				global::Sekai.Live.INote parentNote2 = note.ParentNote;
				type2 = note.Type;
				if (parentNote2 != null)
				{
					goto IL_02bf;
				}
				bool flag = type2 == global::Sekai.Live.NoteType.Default;
				num = 7;
				num2 = 2;
				result = ((!flag) ? num : num2);
				break;
			}
			case global::Sekai.Live.NoteCategory.Long:
			{
				global::Sekai.Live.INote parentNote5 = note.ParentNote;
				type = note.Type;
				if (parentNote5 != null)
				{
					goto IL_03e6;
				}
				bool flag5 = type == global::Sekai.Live.NoteType.Default;
				num = 8;
				num2 = 3;
				return (JudgeFrameType)((!flag5) ? num : num2);
			}
			default:
				{
					global::Sekai.Live.INote parentNote = note.ParentNote;
					type = note.Type;
					if (parentNote != null)
					{
						goto IL_03e6;
					}
					return (type == global::Sekai.Live.NoteType.Default) ? JudgeFrameType.Normal : JudgeFrameType.Normal_Critical;
				}
				IL_02bf:
				flag4 = type2 == global::Sekai.Live.NoteType.Default;
				num = 10;
				num2 = 5;
				return (JudgeFrameType)((!flag4) ? num : num2);
				IL_03e6:
				flag6 = type == global::Sekai.Live.NoteType.Default;
				num = 9;
				num2 = 4;
				return (JudgeFrameType)((!flag6) ? num : num2);
				IL_01ef:
				flag7 = type3 == global::Sekai.Live.NoteType.Default;
				num3 = 17;
				return (JudgeFrameType)((!flag7) ? (num3 + 1) : num3);
			}
			return (JudgeFrameType)result;
		}

		public static bool IsJudgmentTiming(JudgeFrameType frameType, float offsetJudgeTime)
		{
			global::Sekai.Live.JudgeTimeData judgeTimeData = global::Sekai.Live.LiveConfig.noteTypeJudgeData.JudgeTimes[frameType];
			return judgeTimeData.BadBeforeJudgeTime > offsetJudgeTime && -judgeTimeData.BadAfterJudgeTime < offsetJudgeTime;
		}

		public static bool GreaterEqual(ref global::Sekai.Live.MusicScoreInfo a, ref global::Sekai.Live.MusicScoreInfo b)
		{
			int bar = a.bar;
			int bar2 = b.bar;
			if (bar >= bar2)
			{
				if (bar == bar2)
				{
					if (!(a.barProgress <= b.barProgress))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public static bool GreaterEqual(int bar, float barProgress, ref global::Sekai.Live.MusicScoreInfo b)
		{
			int bar2 = b.bar;
			if (bar2 <= bar)
			{
				if (bar2 == bar)
				{
					if (!(b.barProgress >= barProgress))
					{
						return false;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public static global::UnityEngine.Vector2 EarlyVec2Lerp(global::UnityEngine.Vector2 a, global::UnityEngine.Vector2 b, float t)
		{
			global::UnityEngine.Vector2 result = default;
			float x = a.x;
			float num = b.x - a.x;
			float num2 = 0f;
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			result.x = x + num * ((t == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(t > num2)) ? num2 : t))))));
			float y = a.y;
			float num5 = b.y - a.y;
			float num6 = 0f;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(t);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			result.y = y + num5 * ((t == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(t > num6)) ? num6 : t))))));
			return result;
		}

		public static float CalcNoteShowRate(float settingsNoteShowRate)
		{
			global::UnityEngine.Vector2 vector = CalcNoteShowRatePosition(settingsNoteShowRate);
			global::UnityEngine.Vector3 vector2 = global::Sekai.Core.CameraUtility.GetFrontCamera().WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = vector.x,
				y = vector.y
			});
			int height = global::UnityEngine.Screen.height;
			return vector2.y / (float)height;
		}

		public static float CalcNoteShowRate(global::UnityEngine.Vector2 position)
		{
			global::UnityEngine.Vector3 vector = global::Sekai.Core.CameraUtility.GetFrontCamera().WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = position.x,
				y = position.y
			});
			int height = global::UnityEngine.Screen.height;
			return vector.y / (float)height;
		}

		public static global::UnityEngine.Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate)
		{
			global::UnityEngine.Vector2 vector = global::Sekai.Live.LiveConfig.JudgmentPositions.First();
			global::UnityEngine.Vector2 spawnPosition = global::Sekai.Live.LiveConfig.SpawnPosition;
			float noteViewProgressStartValue = NoteViewProgressStartValue;
			global::UnityEngine.Vector2 result = default;
			float x = spawnPosition.x;
			float num = vector.x - spawnPosition.x;
			float num2 = 0f;
			float num3 = noteViewProgressStartValue;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = x + num * ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			float x2 = vector.x;
			float x3 = spawnPosition.x;
			float num7 = vector.x - spawnPosition.x;
			float num8 = 0f;
			float num9 = noteViewProgressStartValue;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float num12 = x2 - (x3 + num7 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))));
			float num13 = 1f - settingsNoteShowRate;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			result.x = num6 + num12 * ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
			float y = spawnPosition.y;
			float num18 = vector.y - spawnPosition.y;
			float num19 = 0f;
			float num20 = noteViewProgressStartValue;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			float num23 = y + num18 * ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20))))));
			float y2 = vector.y;
			float y3 = spawnPosition.y;
			float num24 = vector.y - spawnPosition.y;
			float num25 = 0f;
			float num26 = noteViewProgressStartValue;
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			float num29 = y2 - (y3 + num24 * ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26)))))));
			float num30 = 1f - settingsNoteShowRate;
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			result.y = num23 + num29 * ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 > num31)) ? num31 : num32))))));
			return result;
		}

		public static global::UnityEngine.Vector2 CalcNoteShowRatePosition(float settingsNoteShowRate, global::UnityEngine.Vector2 spawnPosition, global::UnityEngine.Vector2 judgmentPosition)
		{
			float noteViewProgressStartValue = NoteViewProgressStartValue;
			global::UnityEngine.Vector2 result = default;
			float x = spawnPosition.x;
			float num = judgmentPosition.x - spawnPosition.x;
			float num2 = 0f;
			float num3 = noteViewProgressStartValue;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			float num6 = x + num * ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3))))));
			float x2 = judgmentPosition.x;
			float x3 = spawnPosition.x;
			float num7 = judgmentPosition.x - spawnPosition.x;
			float num8 = 0f;
			float num9 = noteViewProgressStartValue;
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
			uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			float num12 = x2 - (x3 + num7 * ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(num9 > num8)) ? num8 : num9)))))));
			float num13 = 1f - settingsNoteShowRate;
			float num14 = 0f;
			float num15 = num13;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			result.x = num6 + num12 * ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15))))));
			float y = spawnPosition.y;
			float num18 = judgmentPosition.y - spawnPosition.y;
			float num19 = 0f;
			float num20 = noteViewProgressStartValue;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			float num23 = y + num18 * ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20))))));
			float y2 = judgmentPosition.y;
			float y3 = spawnPosition.y;
			float num24 = judgmentPosition.y - spawnPosition.y;
			float num25 = 0f;
			float num26 = noteViewProgressStartValue;
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num26);
			uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			float num29 = y2 - (y3 + num24 * ((num26 == num25) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 & num28)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : ((!(num26 > num25)) ? num25 : num26)))))));
			float num30 = 1f - settingsNoteShowRate;
			float num31 = 0f;
			float num32 = num30;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
			result.y = num23 + num29 * ((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(num32 > num31)) ? num31 : num32))))));
			return result;
		}

		public static float CalcNoteShowRateProgress(float showRate)
		{
			float noteViewProgress = global::Sekai.Live.LiveConfig.GetNoteViewProgress(showRate);
			global::UnityEngine.Vector2 vector = global::Sekai.Live.LiveConfig.JudgmentPositions.First();
			return noteViewProgress - (1f - showRate) * ((1f - showRate) * NoteViewProgressStartValue);
		}

		public static int CalcNoteSortingOrder(float progress)
		{
			int num = baseOrderInLayer;
			int num2 = progressOrderInLayer;
			int result;
			if ((float)num2 * progress + (float)num == float.PositiveInfinity)
			{
				result = int.MinValue;
			}
			else
			{
				float num3 = (float)num2 * progress + (float)num;
				result = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
			}
			return result;
		}

		public static float GetLaneOffset(global::Sekai.Live.NoteCategory category, global::Sekai.Live.LiveBundleBuildData bundleBuildData)
		{
			if ((uint)category <= 15u)
			{
				switch (category)
				{
				case global::Sekai.Live.NoteCategory.Guide:
				case global::Sekai.Live.NoteCategory.GuideEnd:
				case global::Sekai.Live.NoteCategory.GuideHidden:
					return 0f;
				case global::Sekai.Live.NoteCategory.Flick:
				case global::Sekai.Live.NoteCategory.FrictionFlick:
					return bundleBuildData.FlickNoteOffsetX;
				case global::Sekai.Live.NoteCategory.Long:
				case global::Sekai.Live.NoteCategory.Connection:
				case global::Sekai.Live.NoteCategory.FrictionLong:
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
				case global::Sekai.Live.NoteCategory.Combo:
				case global::Sekai.Live.NoteCategory.Hidden:
				case global::Sekai.Live.NoteCategory.Skip:
				case global::Sekai.Live.NoteCategory.Error:
					return bundleBuildData.LongNoteOffsetX;
				default:
					return bundleBuildData.NormalNoteOffsetX;
				}
			}
			throw new global::System.ArgumentOutOfRangeException("category", category, null);
		}

		public static global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int> CalculateMaxSimultaneousNotes(global::Sekai.Live.MusicScore musicScore, float baseDisplayTime)
		{
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> allNoteDisplayTime = new global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>>();
			CalculateAllNoteDisplayTime(musicScore.NoteArray, musicScore.musicScoreInfoArray, baseDisplayTime, ref allNoteDisplayTime);
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int> dictionary = new global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int>(14);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple2 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple3 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple4 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple5 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple6 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple7 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple8 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple9 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple10 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple11 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple12 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple13 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default), 0);
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple14 = default;
			dictionary.Add((global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical), 0);
			foreach (global::System.Collections.Generic.KeyValuePair<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> item in allNoteDisplayTime)
			{
				if (dictionary.ContainsKey(item.Key))
				{
					int num = dictionary[item.Key];
					int num2 = CalculateMaxSimultaneousNotes(item.Value);
					dictionary[item.Key] = num2 + num;
				}
			}
			return dictionary;
		}

		private static void CalculateAllNoteDisplayTime(global::Sekai.Live.NoteBase[] noteArray, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, ref global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> allNoteDisplayTime)
		{
			if (noteArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.Live.NoteBase noteBase = noteArray[(nint)num];
				float num3 = CalculateNoteDisplayTime(noteBase, musicScoreInfoArray, baseDisplayTime);
				global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary = allNoteDisplayTime;
				global::Sekai.Live.NoteCategory category = noteBase.Category;
				global::Sekai.Live.NoteType type = noteBase.Type;
				(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple = default;
				if (!dictionary.ContainsKey((category, type)))
				{
					global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary2 = allNoteDisplayTime;
					global::Sekai.Live.NoteCategory category2 = noteBase.Category;
					global::Sekai.Live.NoteType type2 = noteBase.Type;
					(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple2 = default;
					dictionary2[(category2, type2)] = new global::System.Collections.Generic.List<(float, float)>();
				}
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
				global::System.Collections.Generic.List<(float, float)> list;
				float time;
				float item;
				if (noteList.Count >= 2)
				{
					int num4 = 1;
					(float, float) tuple4;
					while (true)
					{
						CalculateChilledNoteDisplayTime(noteList[num4], musicScoreInfoArray, baseDisplayTime, ref allNoteDisplayTime);
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList2 = noteBase.NoteList;
						global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary3 = allNoteDisplayTime;
						global::Sekai.Live.NoteCategory category3 = noteList2[num4].Category;
						global::Sekai.Live.NoteType type3 = noteBase.NoteList[num4].Type;
						(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple3 = default;
						tuple4 = dictionary3[(category3, type3)].Last();
						noteList = noteBase.NoteList;
						if (num4 + 1 >= noteList.Count)
						{
							break;
						}
						num4++;
					}
					global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary4 = allNoteDisplayTime;
					global::Sekai.Live.NoteCategory category4 = noteBase.Category;
					global::Sekai.Live.NoteType type4 = noteBase.Type;
					(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple5 = default;
					list = dictionary4[(category4, type4)];
					time = noteBase.MusicScoreInfo.time;
					item = tuple4.Item2;
				}
				else
				{
					global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary5 = allNoteDisplayTime;
					global::Sekai.Live.NoteCategory category5 = noteBase.Category;
					global::Sekai.Live.NoteType type5 = noteBase.Type;
					(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple6 = default;
					list = dictionary5[(category5, type5)];
					time = noteBase.MusicScoreInfo.time;
					item = num3 + time;
				}
				(float, float) tuple7 = default;
				list.Add((time, item));
				if (num2 + 1 >= noteArray.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private static void CalculateChilledNoteDisplayTime(global::Sekai.Live.NoteBase note, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, ref global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> allNoteDisplayTime)
		{
			float num = CalculateNoteDisplayTime(note, musicScoreInfoArray, baseDisplayTime);
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary = allNoteDisplayTime;
			global::Sekai.Live.NoteCategory category = note.Category;
			global::Sekai.Live.NoteType type = note.Type;
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple = default;
			if (!dictionary.ContainsKey((category, type)))
			{
				global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary2 = allNoteDisplayTime;
				global::Sekai.Live.NoteCategory category2 = note.Category;
				global::Sekai.Live.NoteType type2 = note.Type;
				(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple2 = default;
				dictionary2[(category2, type2)] = new global::System.Collections.Generic.List<(float, float)>();
			}
			global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), global::System.Collections.Generic.List<(float, float)>> dictionary3 = allNoteDisplayTime;
			global::Sekai.Live.NoteCategory category3 = note.Category;
			global::Sekai.Live.NoteType type3 = note.Type;
			(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType) tuple3 = default;
			global::System.Collections.Generic.List<(float, float)> list = dictionary3[(category3, type3)];
			float time = note.MusicScoreInfo.time;
			(float, float) tuple4 = default;
			list.Add((time, num + time));
		}

		private static float CalculateNoteDisplayTime(global::Sekai.Live.NoteBase note, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime)
		{
			int num = musicScoreInfoArray.Length;
			float time = note.MusicScoreInfo.time;
			uint num2 = (uint)num;
			while ((int)num2 + -1 >= 0)
			{
				if (!(musicScoreInfoArray[(int)num2 + -1].time < time))
				{
					num2 += uint.MaxValue;
					continue;
				}
				if ((uint)((int)num2 + -1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num3 = (uint)((int)num2 + -1);
				uint num4 = num2 + uint.MaxValue;
				float num5 = 0f;
				float num6 = 0f;
				float speedRatio;
				float speedRatio2;
				while (num3 != 0L)
				{
					float time2 = musicScoreInfoArray[num4].time;
					if (num5 + (time - time2) > baseDisplayTime)
					{
						speedRatio = musicScoreInfoArray[num4].speedRatio;
						speedRatio2 = note.speedRatio;
						float num7 = num6;
						float num8 = baseDisplayTime - num5;
						float num9 = speedRatio * speedRatio2;
						float num10 = 100f;
						float num11 = num9;
						uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
						return (num7 + num8 / ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num13)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : ((!(num11 < num10)) ? num10 : num11))))))) * 1.2f + 0.25f;
					}
					float speedRatio3 = musicScoreInfoArray[num4].speedRatio;
					float speedRatio4 = note.speedRatio;
					if ((uint)(num3 + -1L) >= (uint)musicScoreInfoArray.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num3 += -1L;
					num4 += uint.MaxValue;
					num5 += time - time2;
					float num14 = num6;
					float num15 = time - time2;
					float num16 = speedRatio3 * speedRatio4;
					float num17 = 100f;
					float num18 = num16;
					uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
					uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
					num6 = num14 + num15 / ((num18 != num17) ? (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) <= 2139095040) ? (((num20 & 0x7FFFFFFF) <= 2139095040) ? ((!(num18 < num17)) ? num17 : num18) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19))) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20))))) : global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)));
				}
				speedRatio = musicScoreInfoArray[num4].speedRatio;
				speedRatio2 = note.speedRatio;
				float num21 = num6;
				float num22 = baseDisplayTime - num5;
				float num23 = speedRatio * speedRatio2;
				float num24 = 100f;
				float num25 = num23;
				uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
				uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
				return (num21 + num22 / ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num27)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num26)) : ((!(num25 < num24)) ? num24 : num25))))))) * 1.2f + 0.25f;
			}
			return 0.25f;
		}

		private static float SafeCalcDisplayTime(float useTime, float eventSpeedRatio, float noteSpeedRatio)
		{
			float num = eventSpeedRatio * noteSpeedRatio;
			float num2 = 100f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			return useTime / ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 < num2)) ? num2 : num3))))));
		}

		private static int CalculateMaxSimultaneousNotes(global::System.Collections.Generic.List<(float, float)> noteTypeDisplayTimes)
		{
			if (noteTypeDisplayTimes.Count >= 1)
			{
				int num = 0;
				int num2 = 0;
				int num4;
				while (true)
				{
					(float, float) tuple = noteTypeDisplayTimes[num];
					int count = noteTypeDisplayTimes.Count;
					if (count >= 1)
					{
						int num3 = 0;
						num4 = 0;
						while (true)
						{
							(float, float) tuple2 = noteTypeDisplayTimes[num3];
							if ((tuple.Item1 >= tuple2.Item1 && tuple.Item1 <= tuple2.Item2) || ((!(!(tuple.Item1 <= tuple2.Item2) | (tuple.Item2 >= tuple2.Item1 && (tuple.Item2 <= tuple2.Item2 || tuple2.Item1 >= tuple.Item1)))) ? (((tuple2.Item2 <= tuple.Item2) ? 1 : 0) & 1) : (((tuple.Item2 >= tuple2.Item1 && (tuple.Item2 <= tuple2.Item2 || tuple2.Item1 >= tuple.Item1)) ? 1 : 0) & 1)) == 1)
							{
								num4++;
							}
							count = noteTypeDisplayTimes.Count;
							if (num3 + 1 >= count)
							{
								break;
							}
							num3++;
						}
					}
					else
					{
						num4 = 0;
					}
					if (num + 1 >= count)
					{
						break;
					}
					int num5 = num + 1;
					num2 = ((num4 <= num2) ? num2 : num4);
					num = num5;
				}
				return (num4 <= num2) ? num2 : num4;
			}
			return 0;
		}

		private static bool IsOverlapping((float, float) note1, (float, float) note2)
		{
			if (note1.Item1 >= note2.Item1 && note1.Item1 <= note2.Item2)
			{
				return true;
			}
			return (((!(!(note1.Item1 <= note2.Item2) | (note1.Item2 >= note2.Item1 && (note1.Item2 <= note2.Item2 || note2.Item1 >= note1.Item1)))) ? (((note2.Item2 <= note1.Item2) ? 1 : 0) & 1) : (((note1.Item2 >= note2.Item1 && (note1.Item2 <= note2.Item2 || note2.Item1 >= note1.Item1)) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		public static float CalcLaneTransformX(int lane)
		{
			return (float)lane * 0.84f + -4.62f;
		}

		public static float CalcLaneTransformX(float lane)
		{
			return lane * 0.84f + -4.62f;
		}

		public static global::Sekai.Live.MusicScore ConvertToMusicScore(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData musicScoreMakerData)
		{
			if (musicScoreMakerData != null)
			{
				global::Sekai.Live.LiveBundleBuildData liveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
				if (!(liveBundleBuildData == null))
				{
					return musicScoreMakerData.ToMusicScore(liveBundleBuildData, null, LiveSettingData.LoadFromStorage().IsMirror);
				}
				global::CP.LogUtility.LogError("LiveBundleBuildDataが取得できませんでした");
			}
			return null;
		}

		public static void CalcExcuteNoteLane(global::Sekai.Live.NoteBase noteBase, ref global::Sekai.Live.INote currentNote, ref global::Sekai.Live.INote nextNote, ref global::Sekai.Live.MusicScoreInfo currentFrameInfo, global::Sekai.Live.MusicScoreInfo MusicScoreInfo, global::Sekai.Live.INote childNote)
		{
			float noteLineParentProgress = global::Sekai.Live.LiveConfig.GetNoteLineParentProgress(currentFrameInfo.time, currentNote, nextNote);
			int defaultLeftLane = currentNote.DefaultLeftLane;
			int defaultLeftLane2 = nextNote.DefaultLeftLane;
			float num5;
			if (!(noteLineParentProgress < 0f))
			{
				float num = 1f;
				float num2 = noteLineParentProgress;
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				num5 = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 < num)) ? num : num2))))));
			}
			else
			{
				num5 = 0f;
			}
			noteBase.LaneStartF = num5 * ((float)defaultLeftLane2 - (float)defaultLeftLane) + (float)defaultLeftLane;
			int defaultRightLane = currentNote.DefaultRightLane;
			int defaultRightLane2 = nextNote.DefaultRightLane;
			float num10;
			if (!(noteLineParentProgress < 0f))
			{
				float num6 = 1f;
				float num7 = noteLineParentProgress;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				num10 = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
			}
			else
			{
				num10 = 0f;
			}
			noteBase.LaneEndF = num10 * ((float)defaultRightLane2 - (float)defaultRightLane) + (float)defaultRightLane;
			float time = currentFrameInfo.time;
			global::Sekai.Live.MusicScoreInfo musicScoreInfo = childNote.MusicScoreInfo;
			float num11 = time - MusicScoreInfo.time;
			float num12 = time - musicScoreInfo.time;
			float num13 = 0f;
			float num14 = num12;
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			float offsetJudgeTime;
			if (num11 < ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))))
			{
				offsetJudgeTime = time - MusicScoreInfo.time;
			}
			else
			{
				float num17 = time - musicScoreInfo.time;
				float num18 = 0f;
				float num19 = num17;
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				offsetJudgeTime = ((num19 == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 & num21)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num21)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num20)) : ((!(num19 > num18)) ? num18 : num19))))));
			}
			noteBase.OffsetJudgeTime = offsetJudgeTime;
		}

		public static global::UnityEngine.Vector2 CalcSpriteRendererSize(float size)
		{
			return new global::UnityEngine.Vector2
			{
				x = size * 1.217778f + 2.06f,
				y = 1.722222f
			};
		}
	}
}
