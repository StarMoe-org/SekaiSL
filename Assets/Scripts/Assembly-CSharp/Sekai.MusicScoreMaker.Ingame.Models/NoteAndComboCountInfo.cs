using System;
using System.Collections.Generic;
using Sekai.Live;
using UnityEngine;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public struct NoteAndComboCountInfo
	{
		public int TapCount;

		public int LongCount;

		public int FlickCount;

		public int TraceCount;

		public int MiddleNoteCount;

		public int TotalComboCount;

		private static global::Sekai.Live.LiveBundleBuildData _cachedLiveBundleBuildData;

		public static NoteAndComboCountInfo Calculate(MusicScoreMakerData data)
		{
			NoteAndComboCountInfo info;
			if (data == null)
			{
				info = default;
			}
			else if (data.NoteList == null)
			{
				info = default;
			}
			else
			{
				if (_cachedLiveBundleBuildData == null)
				{
					_cachedLiveBundleBuildData = global::UnityEngine.Resources.Load<global::Sekai.Live.LiveBundleBuildData>(global::Sekai.Live.LiveConfig.ConfigBundleNamePath);
				}
				if (_cachedLiveBundleBuildData == null)
				{
					info = CalculateFromNoteList(data);
				}
				else
				{
					global::Sekai.Live.MusicScore musicScore = data.ToMusicScore(_cachedLiveBundleBuildData);
					if (musicScore == null)
					{
						info = default;
					}
					else
					{
						global::Sekai.Live.NoteBase[] noteArray = musicScore.NoteArray;
						if (noteArray == null)
						{
							info = default;
						}
						else if (noteArray.Length < 1)
						{
							info = default;
						}
						else
						{
							info = default;
							long num = 0L;
							while (true)
							{
								global::Sekai.Live.NoteBase noteBase = noteArray[(nint)num];
								if (noteBase != null)
								{
									foreach (global::Sekai.Live.NoteBase note in noteBase.NoteList)
									{
										if (note != null && note.HasJudgment)
										{
											UpdateCountInfo(ref info, note.Category);
										}
									}
								}
								if (num + 1L >= noteArray.Length)
								{
									break;
								}
								num++;
							}
						}
					}
				}
			}
			return info;
		}

		private static NoteAndComboCountInfo CalculateFromNoteList(MusicScoreMakerData data)
		{
			NoteAndComboCountInfo info;
			if (data == null)
			{
				info = default;
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteList = data.NoteList;
				if (noteList == null)
				{
					info = default;
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>.Enumerator enumerator = noteList.GetEnumerator();
					info = default;
					try
					{
						while (enumerator.MoveNext())
						{
							UpdateCountInfo(ref info, enumerator.Current.category);
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
			}
			return info;
		}

		private static void UpdateCountInfo(ref NoteAndComboCountInfo info, global::Sekai.Live.NoteCategory category)
		{
			if ((uint)category <= 12u)
			{
				switch (category)
				{
				case global::Sekai.Live.NoteCategory.Guide:
					break;
				case global::Sekai.Live.NoteCategory.GuideEnd:
					break;
				case global::Sekai.Live.NoteCategory.GuideHidden:
					break;
				case global::Sekai.Live.NoteCategory.Friction:
				case global::Sekai.Live.NoteCategory.FrictionHide:
				case global::Sekai.Live.NoteCategory.FrictionLong:
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
					info.TraceCount++;
					info.TotalComboCount++;
					break;
				case global::Sekai.Live.NoteCategory.Flick:
				case global::Sekai.Live.NoteCategory.FrictionFlick:
					info.FlickCount++;
					info.TotalComboCount++;
					break;
				case global::Sekai.Live.NoteCategory.Connection:
				case global::Sekai.Live.NoteCategory.Combo:
					info.MiddleNoteCount++;
					info.TotalComboCount++;
					break;
				case global::Sekai.Live.NoteCategory.Long:
					info.LongCount++;
					info.TotalComboCount++;
					break;
				default:
					info.TapCount++;
					info.TotalComboCount++;
					break;
				}
			}
		}
	}
}
