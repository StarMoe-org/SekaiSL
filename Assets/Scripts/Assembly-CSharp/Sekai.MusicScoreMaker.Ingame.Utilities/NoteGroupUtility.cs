using System.Collections.Generic;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Models;

namespace Sekai.MusicScoreMaker.Ingame.Utilities
{
	public static class NoteGroupUtility
	{
		public static NoteGroupType GetNoteGroupType(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			return GetNoteGroupType(note, null);
		}

		public static NoteGroupType GetNoteGroupType(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			if (note == null)
			{
				return NoteGroupType.Unknown;
			}
			int previousConnectionId = note.previousConnectionId;
			int nextConnectionId = note.nextConnectionId;
			global::Sekai.Live.NoteCategory category = note.category;
			if (previousConnectionId != -1)
			{
				if (nextConnectionId != -1)
				{
					return (category != global::Sekai.Live.NoteCategory.GuideHidden) ? NoteGroupType.Connection : NoteGroupType.Guide;
				}
				if ((uint)(category + -3) < 6u || category == global::Sekai.Live.NoteCategory.Long)
				{
					if (noteIdCache != null)
					{
						global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = note.FindStartNote(noteIdCache);
						if (musicScoreNoteBase == null)
						{
							return NoteGroupType.LongEnd;
						}
						if (musicScoreNoteBase.type != global::Sekai.Live.NoteType.Critical)
						{
							return NoteGroupType.LongEnd;
						}
						return NoteGroupType.CriticalLongEnd;
					}
					return NoteGroupType.LongEnd;
				}
			}
			else if (nextConnectionId != -1)
			{
				if ((uint)(category + -1) < 9u)
				{
					return (category + -1 == global::Sekai.Live.NoteCategory.Normal) ? NoteGroupType.LongStart : ((category + -1 != global::Sekai.Live.NoteCategory.Long) ? ((category + -1 != global::Sekai.Live.NoteCategory.Connection) ? ((category + -1 != global::Sekai.Live.NoteCategory.Flick) ? ((category + -1 != global::Sekai.Live.NoteCategory.Friction) ? ((category + -1 == global::Sekai.Live.NoteCategory.FrictionHide) ? NoteGroupType.LongStart : ((category + -1 == global::Sekai.Live.NoteCategory.FrictionLong) ? NoteGroupType.LongStart : ((category + -1 != global::Sekai.Live.NoteCategory.FrictionHideLong) ? NoteGroupType.LongStart : NoteGroupType.Unknown))) : NoteGroupType.Unknown) : NoteGroupType.Unknown) : NoteGroupType.Unknown) : NoteGroupType.Unknown);
				}
			}
			else if ((uint)category < 9u)
			{
				return category switch
				{
					global::Sekai.Live.NoteCategory.Normal => NoteGroupType.Single, 
					global::Sekai.Live.NoteCategory.Long => NoteGroupType.Unknown, 
					global::Sekai.Live.NoteCategory.Connection => NoteGroupType.Unknown, 
					global::Sekai.Live.NoteCategory.Flick => NoteGroupType.Single, 
					global::Sekai.Live.NoteCategory.Friction => NoteGroupType.Single, 
					global::Sekai.Live.NoteCategory.FrictionHide => NoteGroupType.Single, 
					global::Sekai.Live.NoteCategory.FrictionLong => NoteGroupType.Unknown, 
					_ => (NoteGroupType)(((category != global::Sekai.Live.NoteCategory.FrictionHideLong) ? 1 : 0) & 1), 
				};
			}
			return NoteGroupType.Unknown;
		}

		private static bool IsSingleNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			if (note.previousConnectionId == -1)
			{
				if (note.nextConnectionId != -1)
				{
					return false;
				}
				global::Sekai.Live.NoteCategory category = note.category;
				if ((uint)category > 8u)
				{
					return false;
				}
				return ((313u >> (int)category) & 1) != 0;
			}
			return false;
		}

		private static bool IsGuideMiddleNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			if (note.previousConnectionId != -1)
			{
				if (note.nextConnectionId == -1)
				{
					return false;
				}
				return note.category == global::Sekai.Live.NoteCategory.GuideHidden;
			}
			return false;
		}

		private static bool IsLongStartNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			if (note.previousConnectionId == -1)
			{
				if (note.nextConnectionId == -1)
				{
					return false;
				}
				global::Sekai.Live.NoteCategory category = note.category;
				if ((uint)(category + -1) > 8u)
				{
					return false;
				}
				return ((353u >> (int)(category + -1)) & 1) != 0;
			}
			return false;
		}

		private static bool IsLongEndNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			if (note.previousConnectionId != -1)
			{
				if (note.nextConnectionId != -1)
				{
					return false;
				}
				global::Sekai.Live.NoteCategory category = note.category;
				if ((uint)(category + -1) > 7u)
				{
					return false;
				}
				return ((253u >> (int)(category + -1)) & 1) != 0;
			}
			return false;
		}

		private static bool IsConnectionNote(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase note)
		{
			if (note.previousConnectionId != -1)
			{
				if (note.nextConnectionId == -1)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		private static bool IsLongStartCritical(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase endNote, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache)
		{
			if (endNote == null)
			{
				return false;
			}
			if (noteIdCache == null)
			{
				return false;
			}
			global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase musicScoreNoteBase = endNote.FindStartNote(noteIdCache);
			if (musicScoreNoteBase == null)
			{
				return false;
			}
			return musicScoreNoteBase.type == global::Sekai.Live.NoteType.Critical;
		}

		public static bool IsSameNoteGroup(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
		{
			groupType = NoteGroupType.Unknown;
			if (notes != null)
			{
				if (notes.Count == 0)
				{
					return false;
				}
				NoteGroupType noteGroupType = (groupType = GetNoteGroupType(notes[0], noteIdCache));
				if (noteGroupType == NoteGroupType.Unknown)
				{
					return (byte)(noteGroupType & (NoteGroupType)0xFF) != 0;
				}
				if (notes.Count >= 1)
				{
					int num = 0;
					while (GetNoteGroupType(notes[num], noteIdCache) == groupType)
					{
						if (num + 1 < notes.Count)
						{
							num++;
							continue;
						}
						return true;
					}
					groupType = NoteGroupType.Unknown;
					return false;
				}
				return true;
			}
			return false;
		}

		public static bool IsSameNoteGroup(global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase[] notes, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache, out NoteGroupType groupType)
		{
			groupType = NoteGroupType.Unknown;
			if (notes == null)
			{
				return false;
			}
			if (notes.Length != 0)
			{
				groupType = GetNoteGroupType(notes[0], noteIdCache);
				if (notes.Length >= 1)
				{
					long num = 0L;
					while (GetNoteGroupType(notes[(nint)num], noteIdCache) == groupType)
					{
						if (num + 1L < notes.Length)
						{
							num++;
							continue;
						}
						return true;
					}
					groupType = NoteGroupType.Unknown;
					return false;
				}
				return true;
			}
			return false;
		}

		public static global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> GetAvailableVariations(NoteGroupType groupType, global::Sekai.Live.NoteType currentType, global::Sekai.Live.NoteDirection currentDirection, global::Sekai.Live.NoteLineType currentLineType)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation>();
			if ((uint)(groupType + -1) <= 5u)
			{
				switch (groupType + -1)
				{
				case NoteGroupType.CriticalLongEnd:
					AddConnectionNoteVariations(list);
					break;
				case NoteGroupType.LongEnd:
					AddCriticalLongEndNoteVariations(list);
					break;
				case NoteGroupType.Guide:
					AddLongEndNoteVariations(list);
					break;
				case NoteGroupType.LongStart:
					AddGuideNoteVariations(list);
					break;
				case NoteGroupType.Single:
					AddLongStartNoteVariations(list);
					break;
				default:
					AddSingleNoteVariations(list);
					break;
				}
			}
			return list;
		}

		private static void AddSingleNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
		}

		private static void AddGuideNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.GuideHidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
		}

		private static void AddLongStartNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHideLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionLong, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Guide, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
		}

		private static void AddLongEndNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHide, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
		}

		private static void AddCriticalLongEndNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionHide, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Friction, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Left, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.FrictionFlick, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Right, global::Sekai.Live.NoteLineType.Linear));
		}

		private static void AddConnectionNoteVariations(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Utilities.NoteVariation> variations)
		{
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear, isSkip: true));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear, isSkip: true));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Connection, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.Linear));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseOut));
			variations.Add(new NoteVariation(global::Sekai.Live.NoteCategory.Hidden, global::Sekai.Live.NoteType.Critical, global::Sekai.Live.NoteDirection.Default, global::Sekai.Live.NoteLineType.EaseIn));
		}
	}
}
