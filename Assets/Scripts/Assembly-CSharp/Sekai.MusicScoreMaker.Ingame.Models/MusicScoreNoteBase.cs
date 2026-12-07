using System;
using System.Collections.Generic;
using MessagePack;
using Newtonsoft.Json;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MusicScoreNoteBase
	{
		public enum NoteBaseType
		{
			Base,
			Normal,
			Long,
			Flick,
			FrictionFlick,
			Connection,
			HiddenConnection,
			LongHoldCombo,
			FrictionLong,
			FrictionHideLong,
			Guide,
			Friction,
			FrictionHide,
			GuideEnd,
			GuideHiddenConnection
		}

		[global::MessagePack.KeyAttribute(0)]
		public int id;

		[global::MessagePack.KeyAttribute(1)]
		public long ticks;

		[global::MessagePack.KeyAttribute(2)]
		public int laneStart;

		[global::MessagePack.KeyAttribute(3)]
		public int laneEnd;

		[global::MessagePack.KeyAttribute(4)]
		public global::Sekai.Live.NoteCategory category;

		[global::MessagePack.KeyAttribute(5)]
		public global::Sekai.Live.NoteType type;

		[global::MessagePack.KeyAttribute(6)]
		public float speedRatio;

		[global::MessagePack.KeyAttribute(7)]
		public global::Sekai.Live.NoteLineType noteLineType;

		[global::MessagePack.KeyAttribute(8)]
		public NoteBaseType noteBaseType;

		[global::MessagePack.KeyAttribute(9)]
		public int previousConnectionId = -1;

		[global::MessagePack.KeyAttribute(10)]
		public int nextConnectionId = -1;

		[global::MessagePack.KeyAttribute(11)]
		public global::Sekai.Live.NoteDirection direction;

		[global::MessagePack.KeyAttribute(12)]
		public bool isSkip;

		[global::MessagePack.IgnoreMemberAttribute]
		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> ConnectedNotes { get; private set; } = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsSingle
		{
			get
			{
				if (previousConnectionId != -1)
				{
					return false;
				}
				return nextConnectionId == -1;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsConnectedFirst
		{
			get
			{
				if (previousConnectionId != -1)
				{
					return false;
				}
				return nextConnectionId != -1;
			}
		}

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsConnectedLast
		{
			get
			{
				if (previousConnectionId != -1)
				{
					return nextConnectionId == -1;
				}
				return false;
			}
		}

		public MusicScoreNoteBase()
		{
		}

		public MusicScoreNoteBase(int id, long ticks, int laneStart, int laneEnd, global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type = global::Sekai.Live.NoteType.Default, float speedRatio = 1f, global::Sekai.Live.NoteLineType noteLineType = global::Sekai.Live.NoteLineType.Linear, NoteBaseType noteBaseType = NoteBaseType.Normal, bool isSkip = false, global::Sekai.Live.NoteDirection direction = global::Sekai.Live.NoteDirection.Default, int previousConnectionId = -1, int nextConnectionId = -1)
		{
			this.id = id;
			this.ticks = ticks;
			this.laneStart = laneStart;
			this.laneEnd = laneEnd;
			this.category = category;
			this.type = type;
			this.speedRatio = speedRatio;
			this.isSkip = isSkip;
			this.direction = direction;
			this.noteLineType = noteLineType;
			this.noteBaseType = noteBaseType;
			this.previousConnectionId = previousConnectionId;
			this.nextConnectionId = nextConnectionId;
		}

		public static MusicScoreNoteBase[] FromNoteBaseArray(global::Sekai.Live.NoteBase noteBase, global::System.Func<int> getNewId, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			return FromNoteBaseArray(noteBase, getNewId, global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSortedMusicScoreInfoList(musicScoreInfoArray));
		}

		public static MusicScoreNoteBase[] FromNoteBaseArray(global::Sekai.Live.NoteBase noteBase, global::System.Func<int> getNewId, global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedMusicScoreInfos)
		{
			MusicScoreNoteBase musicScoreNoteBase = FromNoteBase(noteBase, getNewId, sortedMusicScoreInfos);
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
			MusicScoreNoteBase[] array;
			if (noteList != null)
			{
				int count = noteList.Count;
				if (count >= 2)
				{
					array = new MusicScoreNoteBase[count];
					global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList2;
					long num;
					int num2;
					long num3;
					if (musicScoreNoteBase != null)
					{
						if (!(musicScoreNoteBase is MusicScoreNoteBase))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[0] = musicScoreNoteBase;
						noteList2 = noteBase.NoteList;
						num = 1L;
						num2 = 1;
						num3 = 0L;
					}
					else
					{
						array[0] = musicScoreNoteBase;
						noteList2 = noteBase.NoteList;
						num = 1L;
						num2 = 1;
						num3 = 0L;
					}
					while (num < noteList2.Count)
					{
						MusicScoreNoteBase musicScoreNoteBase3 = FromNoteBase(noteList2[num2], getNewId, sortedMusicScoreInfos);
						int num4 = musicScoreNoteBase3.id;
						int num5 = musicScoreNoteBase.id;
						musicScoreNoteBase.nextConnectionId = num4;
						musicScoreNoteBase3.previousConnectionId = num5;
						if (!(musicScoreNoteBase3 is MusicScoreNoteBase))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						if ((uint)num >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						array[(nint)(num3 + 1L)] = musicScoreNoteBase3;
						noteList2 = noteBase.NoteList;
						num++;
						num2++;
						musicScoreNoteBase = musicScoreNoteBase3;
						num3++;
					}
					return array;
				}
			}
			array = new MusicScoreNoteBase[1];
			if (musicScoreNoteBase != null)
			{
				if (!(musicScoreNoteBase is MusicScoreNoteBase))
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				array[0] = musicScoreNoteBase;
			}
			else
			{
				array[0] = musicScoreNoteBase;
			}
			return array;
		}

		private static MusicScoreNoteBase FromNoteBase(global::Sekai.Live.NoteBase noteBase, global::System.Func<int> newId, global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedMusicScoreInfos)
		{
			long num = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressSorted(noteBase.MusicScoreInfo.bar, noteBase.MusicScoreInfo.barProgress, sortedMusicScoreInfos);
			bool flag;
			int num2;
			int num3;
			if (noteBase is global::Sekai.Live.GuideEndNote)
			{
				global::Sekai.Live.GuideEndNote guideEndNote = noteBase as global::Sekai.Live.GuideEndNote;
				flag = false;
				num2 = 13;
			}
			else
			{
				if (noteBase is global::Sekai.Live.FrictionHideNote)
				{
					global::Sekai.Live.FrictionHideNote frictionHideNote = noteBase as global::Sekai.Live.FrictionHideNote;
					num3 = 0;
					flag = false;
					num2 = 12;
					goto IL_0567;
				}
				if (noteBase is global::Sekai.Live.FrictionNote)
				{
					global::Sekai.Live.FrictionNote frictionNote = noteBase as global::Sekai.Live.FrictionNote;
					flag = true;
					num2 = 11;
				}
				else if (noteBase is global::Sekai.Live.GuideHiddenConnectionNote)
				{
					global::Sekai.Live.GuideHiddenConnectionNote guideHiddenConnectionNote = noteBase as global::Sekai.Live.GuideHiddenConnectionNote;
					flag = false;
					num2 = 14;
				}
				else if (noteBase is global::Sekai.Live.HiddenConnectionNote)
				{
					global::Sekai.Live.HiddenConnectionNote hiddenConnectionNote = noteBase as global::Sekai.Live.HiddenConnectionNote;
					flag = false;
					num2 = 6;
				}
				else if (noteBase is global::Sekai.Live.FrictionHideLongNote)
				{
					global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = noteBase as global::Sekai.Live.FrictionHideLongNote;
					flag = false;
					num2 = 9;
				}
				else if (noteBase is global::Sekai.Live.GuideNote)
				{
					global::Sekai.Live.GuideNote guideNote = noteBase as global::Sekai.Live.GuideNote;
					flag = false;
					num2 = 10;
				}
				else if (noteBase is global::Sekai.Live.FrictionLongNote)
				{
					global::Sekai.Live.FrictionLongNote frictionLongNote = noteBase as global::Sekai.Live.FrictionLongNote;
					flag = false;
					num2 = 8;
				}
				else if (noteBase is global::Sekai.Live.LongNote)
				{
					global::Sekai.Live.LongNote longNote = noteBase as global::Sekai.Live.LongNote;
					flag = false;
					num2 = 2;
				}
				else if (noteBase is global::Sekai.Live.ConnectionNote)
				{
					global::Sekai.Live.ConnectionNote connectionNote = noteBase as global::Sekai.Live.ConnectionNote;
					flag = false;
					num2 = 5;
				}
				else if (noteBase is global::Sekai.Live.FrictionFlickNote)
				{
					global::Sekai.Live.FrictionFlickNote frictionFlickNote = noteBase as global::Sekai.Live.FrictionFlickNote;
					flag = false;
					num2 = 4;
				}
				else
				{
					if (!(noteBase is global::Sekai.Live.FlickNote))
					{
						bool flag2 = noteBase is global::Sekai.Live.NormalNote;
						if (!flag2 || !flag2)
						{
							bool flag3 = noteBase is global::Sekai.Live.LongHoldCombo;
							if (flag3)
							{
								global::Sekai.Live.LongHoldCombo longHoldCombo = noteBase as global::Sekai.Live.LongHoldCombo;
								num2 = ((!flag3) ? 1 : 7);
								flag = false;
								num3 = 1;
								goto IL_0567;
							}
							num3 = 1;
							flag = false;
							num2 = 1;
						}
						else
						{
							num3 = 1;
							flag = false;
							num2 = 1;
						}
						goto IL_0567;
					}
					global::Sekai.Live.FlickNote flickNote = noteBase as global::Sekai.Live.FlickNote;
					flag = false;
					num2 = 3;
				}
			}
			num3 = 1;
			IL_0567:
			global::Sekai.Live.NoteCategory noteCategory = noteBase.Category;
			return new MusicScoreNoteBase(newId(), laneStart: noteBase.LaneStart, laneEnd: noteBase.LaneEnd, type: noteBase.Type, speedRatio: noteBase.speedRatio, noteLineType: noteBase.LineType, isSkip: noteBase.IsSkip, direction: noteBase.Direction, ticks: num, category: ((num3 | (((flag && noteCategory == global::Sekai.Live.NoteCategory.FrictionLong) ? 1 : 0) & 1)) != 0) ? ((!flag || noteCategory != global::Sekai.Live.NoteCategory.FrictionLong) ? noteCategory : global::Sekai.Live.NoteCategory.Friction) : ((noteCategory != global::Sekai.Live.NoteCategory.FrictionHideLong) ? noteCategory : global::Sekai.Live.NoteCategory.FrictionHide), noteBaseType: (NoteBaseType)num2);
		}

		public global::Sekai.Live.NoteBase ToNoteBase(global::Sekai.Live.LiveBundleBuildData bundleBuildData, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteArray, global::Sekai.Live.MusicScoreInfo[] musicScoreInfos, MusicScoreMakerData musicScoreMakerData)
		{
			global::Sekai.Live.NoteBase noteBase;
			if (previousConnectionId != -1)
			{
				noteBase = null;
			}
			else
			{
				noteBase = GenerateNote(this, bundleBuildData, global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GenerateMusicScoreInfoFromTicks(ticks, musicScoreInfos, musicScoreMakerData));
				int num = nextConnectionId;
				if (num != -1)
				{
					if (noteBase != null)
					{
						bool flag = noteBase is global::Sekai.Live.LongNote;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
						global::Sekai.Live.LongNote longNote = noteBase as global::Sekai.Live.LongNote;
						if (!flag)
						{
							throw new global::System.InvalidCastException();
						}
					}
					global::Sekai.Live.LongNote longNote2 = noteBase as global::Sekai.Live.LongNote;
					if (noteArray.Count < 1)
					{
						return longNote2;
					}
					int num2 = 0;
					while (true)
					{
						MusicScoreNoteBase musicScoreNoteBase = noteArray[num2];
						if (musicScoreNoteBase.id == num)
						{
							global::Sekai.Live.NoteBase noteBase2 = GenerateNote(musicScoreNoteBase, bundleBuildData, global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GenerateMusicScoreInfoFromTicks(musicScoreNoteBase.ticks, musicScoreInfos, musicScoreMakerData), longNote2);
							num = musicScoreNoteBase.nextConnectionId;
							if (num == -1)
							{
								return longNote2;
							}
							num2 = 0;
						}
						if (num2 + 1 >= noteArray.Count)
						{
							break;
						}
						num2++;
					}
					noteBase = longNote2;
				}
			}
			return noteBase;
		}

		private static global::Sekai.Live.NoteBase GenerateNote(MusicScoreNoteBase noteBase, global::Sekai.Live.LiveBundleBuildData bundleBuildData, global::Sekai.Live.MusicScoreInfo musicScoreInfo, global::Sekai.Live.LongNote longNote = null)
		{
			NoteBaseType noteBaseType = noteBase.noteBaseType;
			if ((uint)(noteBaseType + -1) <= 13u)
			{
				global::Sekai.Live.NoteBase noteBase2;
				switch (noteBaseType + -1)
				{
				case NoteBaseType.GuideEnd:
				{
					global::Sekai.Live.GuideHiddenConnectionNote guideHiddenConnectionNote = new global::Sekai.Live.GuideHiddenConnectionNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, bundleBuildData, noteBase.type, noteBase.speedRatio, noteBase.noteLineType);
					guideHiddenConnectionNote.SetSkip(noteBase.isSkip);
					if (longNote != null)
					{
						noteBase2 = guideHiddenConnectionNote;
						goto IL_0903;
					}
					noteBase2 = guideHiddenConnectionNote;
					break;
				}
				case NoteBaseType.FrictionHide:
				{
					global::Sekai.Live.GuideEndNote guideEndNote2 = new global::Sekai.Live.GuideEndNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, bundleBuildData, noteBase.type, noteBase.speedRatio, noteBase.noteLineType);
					guideEndNote2.SetSkip(noteBase.isSkip);
					SetParent(longNote, guideEndNote2);
					noteBase2 = guideEndNote2;
					break;
				}
				case NoteBaseType.Friction:
				{
					global::Sekai.Live.FrictionHideNote frictionHideNote = new global::Sekai.Live.FrictionHideNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, bundleBuildData, noteBase.type, noteBase.speedRatio, noteBase.noteLineType);
					frictionHideNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, frictionHideNote);
					noteBase2 = frictionHideNote;
					break;
				}
				case NoteBaseType.Guide:
				{
					global::Sekai.Live.FrictionNote frictionNote = new global::Sekai.Live.FrictionNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, bundleBuildData, noteBase.type, noteBase.speedRatio, noteBase.noteLineType);
					frictionNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, frictionNote);
					noteBase2 = frictionNote;
					break;
				}
				case NoteBaseType.FrictionHideLong:
					if (noteBase.previousConnectionId != -1 && noteBase.nextConnectionId == -1)
					{
						global::Sekai.Live.GuideEndNote guideEndNote = new global::Sekai.Live.GuideEndNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, bundleBuildData, noteBase.type, noteBase.speedRatio, noteBase.noteLineType);
						guideEndNote.SetSkip(noteBase.isSkip);
						SetParent(longNote, guideEndNote);
						noteBase2 = guideEndNote;
					}
					else
					{
						global::Sekai.Live.GuideNote guideNote = new global::Sekai.Live.GuideNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, noteBase.type, bundleBuildData, noteBase.speedRatio, noteBase.noteLineType);
						guideNote.SetSkip(noteBase.isSkip);
						SetParent(longNote, guideNote);
						noteBase2 = guideNote;
					}
					break;
				case NoteBaseType.FrictionLong:
				{
					global::Sekai.Live.FrictionHideLongNote frictionHideLongNote = new global::Sekai.Live.FrictionHideLongNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, noteBase.type, bundleBuildData, noteBase.speedRatio, noteBase.noteLineType);
					frictionHideLongNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, frictionHideLongNote);
					noteBase2 = frictionHideLongNote;
					break;
				}
				case NoteBaseType.LongHoldCombo:
				{
					global::Sekai.Live.FrictionLongNote frictionLongNote = new global::Sekai.Live.FrictionLongNote(musicScoreInfo, 0, noteBase.laneStart, noteBase.laneEnd, noteBase.category, noteBase.type, bundleBuildData, noteBase.speedRatio, noteBase.noteLineType);
					frictionLongNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, frictionLongNote);
					noteBase2 = frictionLongNote;
					break;
				}
				case NoteBaseType.HiddenConnection:
				{
					global::Sekai.Live.LongHoldCombo longHoldCombo = new global::Sekai.Live.LongHoldCombo(speedRatio: noteBase.speedRatio, laneOffset: global::Sekai.LiveUtility.GetLaneOffset(noteBase.category, bundleBuildData), info: musicScoreInfo, type: noteBase.type);
					longHoldCombo.SetSkip(noteBase.isSkip);
					if (longNote == null)
					{
						noteBase2 = longHoldCombo;
						break;
					}
					longNote.AddHoldCombo(longHoldCombo);
					noteBase2 = longHoldCombo;
					break;
				}
				case NoteBaseType.Connection:
				{
					int num11 = noteBase.laneStart;
					int num12 = noteBase.laneEnd;
					global::Sekai.Live.NoteCategory noteCategory5 = noteBase.category;
					global::Sekai.Live.HiddenConnectionNote hiddenConnectionNote = new global::Sekai.Live.HiddenConnectionNote(musicScoreInfo, 0, num11, num12, noteCategory5, noteBase.type, noteBase.speedRatio, global::Sekai.LiveUtility.GetLaneOffset(noteCategory5, bundleBuildData), noteBase.noteLineType);
					hiddenConnectionNote.SetSkip(noteBase.isSkip);
					if (longNote != null)
					{
						noteBase2 = hiddenConnectionNote;
						goto IL_0903;
					}
					noteBase2 = hiddenConnectionNote;
					break;
				}
				case NoteBaseType.FrictionFlick:
				{
					int num9 = noteBase.laneStart;
					int num10 = noteBase.laneEnd;
					global::Sekai.Live.NoteCategory noteCategory4 = noteBase.category;
					global::Sekai.Live.ConnectionNote connectionNote = new global::Sekai.Live.ConnectionNote(musicScoreInfo, 0, num9, num10, noteCategory4, noteBase.type, noteBase.speedRatio, global::Sekai.LiveUtility.GetLaneOffset(noteCategory4, bundleBuildData), noteBase.noteLineType);
					connectionNote.SetSkip(noteBase.isSkip);
					if (longNote != null)
					{
						noteBase2 = connectionNote;
						goto IL_0903;
					}
					noteBase2 = connectionNote;
					break;
				}
				case NoteBaseType.Flick:
				{
					global::Sekai.Live.FrictionFlickNote frictionFlickNote = new global::Sekai.Live.FrictionFlickNote(laneStart: noteBase.laneStart, laneEnd: noteBase.laneEnd, speedRatio: noteBase.speedRatio, info: musicScoreInfo, id: 0, category: noteBase.category, type: noteBase.type, direction: noteBase.direction, screenDpiToInch: global::Sekai.LiveUtility.ScreenDpiToInch(bundleBuildData.FlickDistance), laneOffset: global::Sekai.LiveUtility.GetLaneOffset(noteBase.category, bundleBuildData));
					frictionFlickNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, frictionFlickNote);
					noteBase2 = frictionFlickNote;
					break;
				}
				case NoteBaseType.Long:
				{
					int num6 = noteBase.laneStart;
					int num7 = noteBase.laneEnd;
					float num8 = noteBase.speedRatio;
					global::Sekai.Live.NoteCategory noteCategory3 = noteBase.category;
					global::Sekai.Live.FlickNote flickNote = new global::Sekai.Live.FlickNote(musicScoreInfo, 0, num6, num7, noteCategory3, num8, noteBase.type, noteBase.direction, global::Sekai.LiveUtility.GetLaneOffset(noteCategory3, bundleBuildData), bundleBuildData.FlickDistance);
					flickNote.SetSkip(noteBase.isSkip);
					SetParent(longNote, flickNote);
					noteBase2 = flickNote;
					break;
				}
				case NoteBaseType.Normal:
				{
					int num4 = noteBase.laneStart;
					int num5 = noteBase.laneEnd;
					global::Sekai.Live.NoteCategory noteCategory2 = noteBase.category;
					global::Sekai.Live.LongNote longNote2 = new global::Sekai.Live.LongNote(musicScoreInfo, 0, num4, num5, noteCategory2, noteBase.type, noteBase.speedRatio, global::Sekai.LiveUtility.GetLaneOffset(noteCategory2, bundleBuildData), noteBase.noteLineType);
					longNote2.SetSkip(noteBase.isSkip);
					SetParent(longNote, longNote2);
					noteBase2 = longNote2;
					break;
				}
				default:
					{
						int num = noteBase.laneStart;
						int num2 = noteBase.laneEnd;
						float num3 = noteBase.speedRatio;
						global::Sekai.Live.NoteCategory noteCategory = noteBase.category;
						global::Sekai.Live.NormalNote normalNote = new global::Sekai.Live.NormalNote(musicScoreInfo, 0, num, num2, noteCategory, num3, noteBase.type, global::Sekai.LiveUtility.GetLaneOffset(noteCategory, bundleBuildData));
						normalNote.SetSkip(noteBase.isSkip);
						SetParent(longNote, normalNote);
						noteBase2 = normalNote;
						break;
					}
					IL_0903:
					longNote.AddConnectionNote(noteBase2);
					break;
				}
				return noteBase2;
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private static void SetParent(global::Sekai.Live.LongNote longNote, global::Sekai.Live.NoteBase note)
		{
			if (longNote != null)
			{
				longNote.AddNoteListAndSetupChildNote(note);
				note.SetParentNote(longNote);
			}
		}

		public NoteOperation GetCurrentNoteOperation()
		{
			return new NoteOperation(id, laneStart, laneEnd, ticks);
		}

		public NoteOperation CalcMoveOperation(SelectedTargetOperation selectedTargetOperation, MusicScoreMakerData MusicScoreMakerData)
		{
			long num = ticks;
			if (selectedTargetOperation.deltaTicks != 0L)
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ApplyNoteTicksDeltaWithConnectionConstraint(MusicScoreMakerData, ref num, this, selectedTargetOperation);
			}
			int num2 = ((!isSkip) ? selectedTargetOperation.deltaLane : 0);
			SelectedTargetOperation.NoteTapPosition noteTapPosition = selectedTargetOperation.noteTapPosition;
			int num3;
			int startLane;
			int endLane;
			if ((uint)noteTapPosition >= 2u)
			{
				switch (noteTapPosition)
				{
				case SelectedTargetOperation.NoteTapPosition.right:
					num3 = id;
					startLane = laneStart;
					endLane = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(laneEnd + num2, startLane);
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case SelectedTargetOperation.NoteTapPosition.left:
					num3 = id;
					startLane = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(laneStart + num2, laneEnd);
					endLane = laneEnd;
					break;
				}
			}
			else
			{
				num3 = id;
				startLane = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneStart(laneStart + num2);
				endLane = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampLaneEnd(laneEnd + num2);
			}
			return new NoteOperation(num3, startLane, endLane, num);
		}

		public void SetData(NoteOperation noteData)
		{
			id = noteData.Id;
			laneStart = noteData.StartLane;
			laneEnd = noteData.EndLane;
			ticks = noteData.Ticks;
		}

		public MusicScoreNoteBase FindNextNote(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, bool isSkip = false)
		{
			int num = nextConnectionId;
			if (num != -1)
			{
				if (!noteIdCache.TryGetValue(num, out var value))
				{
					return null;
				}
				if (!isSkip)
				{
					return value;
				}
				if (!value.isSkip)
				{
					return value;
				}
				return value.FindNextNote(noteIdCache, isSkip: true);
			}
			return null;
		}

		public MusicScoreNoteBase FindPrevNote(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, bool isSkip = false)
		{
			int num = previousConnectionId;
			if (num != -1)
			{
				if (!noteIdCache.TryGetValue(num, out var value))
				{
					return null;
				}
				if (!isSkip)
				{
					return value;
				}
				if (!value.isSkip)
				{
					return value;
				}
				return value.FindPrevNote(noteIdCache, isSkip: true);
			}
			return null;
		}

		public void UpdateConnectedNotes(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			FindConnectedNotes(noteIdCache, ConnectedNotes);
		}

		public void FindConnectedNotes(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> result, bool isSkip = false)
		{
			int count = result.Count;
			result.Clear();
			int num;
			long num2;
			if (previousConnectionId == -1)
			{
				num = 0;
				num2 = 0L;
			}
			else
			{
				MusicScoreNoteBase musicScoreNoteBase = this;
				num = 0;
				num2 = 0L;
				while (true)
				{
					musicScoreNoteBase = musicScoreNoteBase.FindPrevNote(noteIdCache, isSkip);
					if (musicScoreNoteBase == null)
					{
						break;
					}
					result.Add(musicScoreNoteBase);
					if (musicScoreNoteBase.previousConnectionId == -1)
					{
						num2 = (uint)(num + 1);
						num++;
						break;
					}
					num2 = (uint)(num + 1);
					num++;
				}
			}
			MusicScoreNoteBase musicScoreNoteBase2;
			if (num >= 2)
			{
				int num3 = 0;
				int num4 = num + -1;
				while (true)
				{
					MusicScoreNoteBase value = result[num3];
					result[num3] = result[num4];
					result[num4] = value;
					if ((int)(((ulong)num2 >> 1) & 0x7FFFFFFFL) == num3 + 1)
					{
						break;
					}
					num3++;
					num4 += -1;
				}
				result.Add(this);
				musicScoreNoteBase2 = this;
			}
			else
			{
				result.Add(this);
				musicScoreNoteBase2 = this;
			}
			while (musicScoreNoteBase2.nextConnectionId != -1)
			{
				musicScoreNoteBase2 = musicScoreNoteBase2.FindNextNote(noteIdCache, isSkip);
				if (musicScoreNoteBase2 == null)
				{
					break;
				}
				result.Add(musicScoreNoteBase2);
			}
		}

		public MusicScoreNoteBase FindEndNote(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			MusicScoreNoteBase musicScoreNoteBase = this;
			while (musicScoreNoteBase.nextConnectionId != -1)
			{
				musicScoreNoteBase = musicScoreNoteBase.FindNextNote(noteIdCache, isSkip: true);
				if (musicScoreNoteBase == null)
				{
					return null;
				}
			}
			return musicScoreNoteBase;
		}

		public MusicScoreNoteBase FindStartNote(global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			MusicScoreNoteBase musicScoreNoteBase = this;
			while (musicScoreNoteBase.previousConnectionId != -1)
			{
				musicScoreNoteBase = musicScoreNoteBase.FindPrevNote(noteIdCache, isSkip: true);
				if (musicScoreNoteBase == null)
				{
					return null;
				}
			}
			return musicScoreNoteBase;
		}

		public MusicScoreNoteBase Clone()
		{
			MusicScoreNoteBase musicScoreNoteBase = new MusicScoreNoteBase();
			musicScoreNoteBase.id = id;
			musicScoreNoteBase.ticks = ticks;
			int num = laneStart;
			int num2 = laneEnd;
			global::Sekai.Live.NoteCategory noteCategory = category;
			global::Sekai.Live.NoteType noteType = type;
			musicScoreNoteBase.laneStart = num;
			musicScoreNoteBase.laneEnd = num2;
			musicScoreNoteBase.category = noteCategory;
			musicScoreNoteBase.type = noteType;
			musicScoreNoteBase.speedRatio = speedRatio;
			global::Sekai.Live.NoteLineType noteLineType = this.noteLineType;
			NoteBaseType noteBaseType = this.noteBaseType;
			int num3 = previousConnectionId;
			int num4 = nextConnectionId;
			musicScoreNoteBase.noteLineType = noteLineType;
			musicScoreNoteBase.noteBaseType = noteBaseType;
			musicScoreNoteBase.previousConnectionId = num3;
			musicScoreNoteBase.nextConnectionId = num4;
			musicScoreNoteBase.ConnectedNotes = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(ConnectedNotes);
			musicScoreNoteBase.direction = direction;
			musicScoreNoteBase.isSkip = isSkip;
			return musicScoreNoteBase;
		}
	}
}
