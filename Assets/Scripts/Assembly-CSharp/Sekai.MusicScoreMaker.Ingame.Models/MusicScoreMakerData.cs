using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Sekai.Live;
using Sekai.MusicScoreMaker.Ingame.Utilities;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public class MusicScoreMakerData
	{
		public const int VERSION_1 = 1;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		internal global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> _noteIdCache = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _noteIdCacheValid;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _noteListOrderDirty = true;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _drawingOrderDirty;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> _eventIdCache = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _eventIdCacheValid;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<int> SelectedNoteIdList = new global::System.Collections.Generic.List<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<int> SelectedTemporaryNoteIdList = new global::System.Collections.Generic.List<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private global::System.Collections.Generic.HashSet<int> _selectedNoteTargetIdSetCache = new global::System.Collections.Generic.HashSet<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _selectedNoteTargetIdSetCacheValid;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<int> SelectedEventIdList = new global::System.Collections.Generic.List<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<int> SelectedTemporaryEventIdList = new global::System.Collections.Generic.List<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private global::System.Collections.Generic.HashSet<int> _selectedEventTargetIdSetCache = new global::System.Collections.Generic.HashSet<int>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		private bool _selectedEventTargetIdSetCacheValid;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> CopiedNoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> CopiedEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public SelectedTargetOperation SelectedTargetOperation;

		private int _idCount;

		private static readonly global::System.Collections.Generic.List<int> EmptyNoteIdsForGap = new global::System.Collections.Generic.List<int>();

		private static readonly global::System.Lazy<int> _longNoteMeshSplitCount = new global::System.Lazy<int>(() =>
		{
			int noteLineSplitMeshCount = global::Sekai.ClientConfig.MusicScoreMaker.NoteLineSplitMeshCount;
			return (noteLineSplitMeshCount <= 0) ? 100 : noteLineSplitMeshCount;
		});

		private static readonly global::System.Lazy<int> _longNoteMeshOverflowThreshold = new global::System.Lazy<int>(() =>
		{
			int longNoteMeshOverflowThreshold = global::Sekai.ClientConfig.MusicScoreMaker.LongNoteMeshOverflowThreshold;
			return (longNoteMeshOverflowThreshold <= 0) ? 990 : longNoteMeshOverflowThreshold;
		});

		private static readonly global::System.Collections.Generic.HashSet<global::Sekai.Live.NoteCategory> ExcludedCategories;

		private static readonly global::System.Collections.Generic.IComparer<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> NoteTicksComparer;

		public static int CURRENT_VERSION => GetVersionCodeFromDataVersion();

		public int VersionCode { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.HashSet<int> SelectedNoteTargetIdSet
		{
			get
			{
				if (!_selectedNoteTargetIdSetCacheValid)
				{
					_selectedNoteTargetIdSetCache.Clear();
					global::System.Collections.Generic.List<int> selectedNoteIdList = SelectedNoteIdList;
					global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList = SelectedTemporaryNoteIdList;
					global::System.Collections.Generic.HashSet<int> selectedNoteTargetIdSetCache = _selectedNoteTargetIdSetCache;
					int count = selectedTemporaryNoteIdList.Count;
					int num = selectedNoteTargetIdSetCache.EnsureCapacity(selectedNoteIdList.Count + count);
					global::System.Collections.Generic.List<int> selectedNoteIdList2 = SelectedNoteIdList;
					for (int num2 = 0; num2 < selectedNoteIdList2.Count; num2++)
					{
						bool flag = _selectedNoteTargetIdSetCache.Add(selectedNoteIdList2[num2]);
						selectedNoteIdList2 = SelectedNoteIdList;
					}
					global::System.Collections.Generic.List<int> selectedTemporaryNoteIdList2 = SelectedTemporaryNoteIdList;
					for (int num3 = 0; num3 < selectedTemporaryNoteIdList2.Count; num3++)
					{
						bool flag2 = _selectedNoteTargetIdSetCache.Add(selectedTemporaryNoteIdList2[num3]);
						selectedTemporaryNoteIdList2 = SelectedTemporaryNoteIdList;
					}
					_selectedNoteTargetIdSetCacheValid = true;
				}
				return _selectedNoteTargetIdSetCache;
			}
		}

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.HashSet<int> SelectedEventTargetIdSet
		{
			get
			{
				if (!_selectedEventTargetIdSetCacheValid)
				{
					_selectedEventTargetIdSetCache.Clear();
					global::System.Collections.Generic.List<int> selectedEventIdList = SelectedEventIdList;
					global::System.Collections.Generic.List<int> selectedTemporaryEventIdList = SelectedTemporaryEventIdList;
					global::System.Collections.Generic.HashSet<int> selectedEventTargetIdSetCache = _selectedEventTargetIdSetCache;
					int count = selectedTemporaryEventIdList.Count;
					int num = selectedEventTargetIdSetCache.EnsureCapacity(selectedEventIdList.Count + count);
					global::System.Collections.Generic.List<int> selectedEventIdList2 = SelectedEventIdList;
					for (int num2 = 0; num2 < selectedEventIdList2.Count; num2++)
					{
						bool flag = _selectedEventTargetIdSetCache.Add(selectedEventIdList2[num2]);
						selectedEventIdList2 = SelectedEventIdList;
					}
					global::System.Collections.Generic.List<int> selectedTemporaryEventIdList2 = SelectedTemporaryEventIdList;
					for (int num3 = 0; num3 < selectedTemporaryEventIdList2.Count; num3++)
					{
						bool flag2 = _selectedEventTargetIdSetCache.Add(selectedTemporaryEventIdList2[num3]);
						selectedTemporaryEventIdList2 = SelectedTemporaryEventIdList;
					}
					_selectedEventTargetIdSetCacheValid = true;
				}
				return _selectedEventTargetIdSetCache;
			}
		}

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public bool HasCopyAny
		{
			get
			{
				if (CopiedNoteList.Count > 0)
				{
					return true;
				}
				return CopiedEventDataList.Count > 0;
			}
		}

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public SelectedTargetOperation LeftExpandOperation { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public SelectedTargetOperation RightExpandOperation { get; set; }

		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> MusicScoreEventDataList { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::Sekai.Live.EventBase[] EventArray { get; set; } = global::System.Array.Empty<global::Sekai.Live.EventBase>();

		private readonly global::System.Collections.Generic.List<long> _recalcWorkTickList = new global::System.Collections.Generic.List<long>(128);

		private readonly global::System.Collections.Generic.List<int>[] _recalcWorkLaneNoteIds = new global::System.Collections.Generic.List<int>[MusicScoreMakerModel.LaneCount];

		private readonly global::System.Collections.Generic.HashSet<int> _recalcWorkNoteIdSet = new global::System.Collections.Generic.HashSet<int>();

		private readonly global::System.Collections.Generic.List<int> _tmpNoteIdsList = new global::System.Collections.Generic.List<int>(32);

		private readonly global::System.Collections.Generic.List<(long start, long end)> _judgmentNoteGapWorkRanges = new global::System.Collections.Generic.List<(long, long)>(128);

		private readonly global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> _updateExistingGapWorkList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo>(32);

		private readonly global::System.Collections.Generic.List<long> _noteDensityWorkTicks = new global::System.Collections.Generic.List<long>(1024);

		private readonly global::System.Collections.Generic.List<(long start, long end)> _noteDensityOverflowWorkRanges = new global::System.Collections.Generic.List<(long, long)>(32);

		private readonly global::System.Collections.Generic.List<(float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime)> _longNoteMeshWorkSegments = new global::System.Collections.Generic.List<(float, float, long, long, float)>(256);

		private readonly global::System.Collections.Generic.List<(long startTicks, long endTicks, int maxMesh, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType speedType)> _longNoteMeshOverflowResults = new global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)>(32);

		private readonly global::System.Collections.Generic.List<(float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime)> _guideMeshWorkSegments = new global::System.Collections.Generic.List<(float, float, long, long, float)>(256);

		private readonly global::System.Collections.Generic.List<(long startTicks, long endTicks, int maxMesh, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType speedType)> _guideMeshOverflowResults = new global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)>(32);

		private const int DefaultLongNoteMeshSplitCount = 100;

		private const int DefaultLongNoteMeshOverflowThreshold = 990;

		private const float LongNoteMeshDisplayTimeFastest = 0.35f;

		private const float LongNoteMeshDisplayTimeSlowest = 4f;

		[global::Newtonsoft.Json.JsonPropertyAttribute("EventArray")]
		private global::Sekai.Live.EventBase[] SerializedEventArray
		{
			get
			{
				return FilterOutSkillFeverEvents(EventArray);
			}
			set
			{
				EventArray = ((value == null) ? global::System.Array.Empty<global::Sekai.Live.EventBase>() : FilterOutSkillFeverEvents(value));
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> NoteList { get; set; }

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> InvalidPlacements { get; set; }

		public long MusicScoreTicksMax { get; set; }

		public int MusicId { get; set; }

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public string FullComboDataHash { get; set; }

		private static int LongNoteMeshSplitCount => _longNoteMeshSplitCount.Value;

		private static int LongNoteMeshOverflowThreshold => _longNoteMeshOverflowThreshold.Value;

		[global::Newtonsoft.Json.JsonIgnoreAttribute]
		public QuantizeSettings QuantizeSettings { get; private set; } = new QuantizeSettings();

		public bool ConsumeDrawingOrderDirty()
		{
			bool drawingOrderDirty = _drawingOrderDirty;
			_drawingOrderDirty = false;
			return drawingOrderDirty;
		}

		public void MarkDrawingOrderDirty()
		{
			_drawingOrderDirty = true;
		}

		public int GetVersionCode()
		{
			return VersionCode;
		}

		public static int GetCurrentVersion()
		{
			return CURRENT_VERSION;
		}

		private static int GetVersionCodeFromDataVersion()
		{
			int result = default;
			global::Sekai.PlayerSettingConfig configData = global::Sekai.EnvironmentConfig.ConfigData;
			int num;
			int num2;
			try
			{
				if (configData == null)
				{
					global::Sekai.EnvironmentConfig.LoadPlayerSettingConfig();
				}
				global::Sekai.PlayerSettingConfig configData2 = global::Sekai.EnvironmentConfig.ConfigData;
				if (!(configData2 == null) && int.TryParse(configData2.ClientDataMajorVersion, out result))
				{
					if (string.IsNullOrEmpty(configData2.ClientDataMinorVersion))
					{
						num = 0;
					}
					else
					{
						bool flag = int.TryParse(configData2.ClientDataMinorVersion, out var result2);
						num = result2;
					}
					if (string.IsNullOrEmpty(configData2.ClientDataBuildVersion))
					{
						num2 = 0;
						goto IL_01b4;
					}
					bool flag2 = int.TryParse(configData2.ClientDataBuildVersion, out var result3);
					num2 = result3;
					goto IL_01b4;
				}
			}
			catch (global::System.Exception ex)
			{
				if (!(ex is object))
				{
					throw ex;
				}
			}
			return 1;
			IL_01b4:
			return (result * 10000 + num * 100 + num2 <= 1) ? 1 : (result * 10000 + num * 100 + num2);
		}

		public static bool IsOlderVersion(int version)
		{
			if (version != 0)
			{
				return CURRENT_VERSION > version;
			}
			return true;
		}

		public static bool IsCurrentVersion(int version)
		{
			return CURRENT_VERSION == version;
		}

		public static bool IsNewerVersion(int version)
		{
			return CURRENT_VERSION < version;
		}

		public MusicScoreMakerData()
		{
			MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			NoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			InvalidPlacements = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo>();
			SelectedNoteIdList = new global::System.Collections.Generic.List<int>();
			SelectedTemporaryNoteIdList = new global::System.Collections.Generic.List<int>();
			SelectedEventIdList = new global::System.Collections.Generic.List<int>();
			SelectedTemporaryEventIdList = new global::System.Collections.Generic.List<int>();
			CopiedNoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			CopiedEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
		}

		public MusicScoreMakerData(global::Sekai.Live.MusicScore musicScore)
		{
			MigrateToCurrentVersion();
			_idCount = 0;
			MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			AddEventRange(ConvertEventList(musicScore.musicScoreInfoArray));
			EventArray = FilterOutSkillFeverEvents(musicScore.EventArray);
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedMusicScoreInfos = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSortedMusicScoreInfoList(musicScore.musicScoreInfoArray);
			NoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>((musicScore.NoteArray.Length & 0x7FFFFFFF) << 1);
			global::Sekai.Live.NoteBase[] noteArray = musicScore.NoteArray;
			if (noteArray.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::Sekai.Live.NoteBase noteBase = noteArray[(nint)num];
					if (noteBase != null)
					{
						MusicScoreNoteBase[] collection = MusicScoreNoteBase.FromNoteBaseArray(noteBase, GetNewId, sortedMusicScoreInfos);
						NoteList.AddRange(collection);
					}
					if (num + 1L >= noteArray.Length)
					{
						break;
					}
					num++;
				}
			}
			SortNoteListByTicks();
			_noteIdCacheValid = false;
			RebuildNoteIdCache();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = _noteIdCache;
			foreach (MusicScoreNoteBase item in list)
			{
				item.UpdateConnectedNotes(noteIdCache);
			}
			MusicScoreTicksMax = GetMaxTicks();
			InvalidPlacements = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo>();
		}

		private void InvalidateSelectedNoteTargetIdSetCache()
		{
			_selectedNoteTargetIdSetCacheValid = false;
		}

		private void InvalidateSelectedEventTargetIdSetCache()
		{
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void ResetNoteIdCount()
		{
			_idCount = 0;
		}

		public void InitializeIdCount()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			int num;
			if (list != null)
			{
				if (list.Count < 1)
				{
					num = 0;
				}
				else
				{
					int num2 = 0;
					num = 0;
					while (true)
					{
						if (list[num2].id > num)
						{
							num = NoteList[num2].id;
						}
						list = NoteList;
						if (num2 + 1 >= list.Count)
						{
							break;
						}
						num2++;
					}
				}
			}
			else
			{
				num = 0;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list2 = MusicScoreEventDataList;
			if (list2 != null)
			{
				if (list2.Count < 1)
				{
					_idCount = num;
					return;
				}
				int num3 = 0;
				while (true)
				{
					if (list2[num3].id > num)
					{
						num = MusicScoreEventDataList[num3].id;
					}
					list2 = MusicScoreEventDataList;
					if (num3 + 1 >= list2.Count)
					{
						break;
					}
					num3++;
				}
				_idCount = num;
			}
			else
			{
				_idCount = num;
			}
		}

		public int GetNewId()
		{
			int idCount = _idCount;
			_idCount = idCount + 1;
			return idCount + 1;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> ConvertEventList(global::Sekai.Live.MusicScoreInfo[] infos)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedInfos = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CreateSortedMusicScoreInfoList(infos);
			SetFirstEvents(infos, list, sortedInfos);
			int num = infos.Length;
			if (num >= 2)
			{
				long num2 = 1L;
				uint num3 = (uint)num;
				long num4 = 0L;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::Sekai.Live.MusicScoreInfo musicScoreInfo = infos[(nint)(num4 + 1L)];
					if ((uint)(num2 + -1L) >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					AddChangedEvent(musicScoreInfo, infos[(nint)num4], list, sortedInfos);
					int num5 = infos.Length;
					if (num2 + 1L >= num5)
					{
						break;
					}
					num2++;
					num3 = (uint)num5;
					num4++;
				}
				return list;
			}
			return list;
		}

		private void SetFirstEvents(global::Sekai.Live.MusicScoreInfo[] infos, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list, global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedInfos)
		{
			int bar = infos[0].bar;
			float barProgress = infos[0].barProgress;
			float bpm = infos[0].bpm;
			float timeSignature = infos[0].timeSignature;
			float speedRatio = infos[0].speedRatio;
			float seVolume = infos[0].seVolume;
			long ticks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressSorted(bar, barProgress, sortedInfos);
			MusicScoreEventData musicScoreEventData = new MusicScoreEventData();
			int idCount = _idCount;
			_idCount = idCount + 1;
			musicScoreEventData.ticks = ticks;
			musicScoreEventData.id = idCount + 1;
			musicScoreEventData.eventType = MusicScoreEventType.BPM;
			musicScoreEventData.changeValue = bpm;
			list.Add(musicScoreEventData);
			MusicScoreEventData musicScoreEventData2 = new MusicScoreEventData();
			int idCount2 = _idCount;
			_idCount = idCount2 + 1;
			musicScoreEventData2.ticks = ticks;
			musicScoreEventData2.id = idCount2 + 1;
			musicScoreEventData2.eventType = MusicScoreEventType.TimeSignature;
			musicScoreEventData2.changeValue = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText(timeSignature);
			list.Add(musicScoreEventData2);
			MusicScoreEventData musicScoreEventData3 = new MusicScoreEventData();
			int idCount3 = _idCount;
			_idCount = idCount3 + 1;
			musicScoreEventData3.ticks = ticks;
			musicScoreEventData3.id = idCount3 + 1;
			musicScoreEventData3.eventType = MusicScoreEventType.HighSpeed;
			musicScoreEventData3.changeValue = speedRatio;
			list.Add(musicScoreEventData3);
			MusicScoreEventData musicScoreEventData4 = new MusicScoreEventData();
			int idCount4 = _idCount;
			_idCount = idCount4 + 1;
			musicScoreEventData4.ticks = ticks;
			musicScoreEventData4.id = idCount4 + 1;
			musicScoreEventData4.eventType = MusicScoreEventType.SeVolume;
			musicScoreEventData4.changeValue = seVolume;
			list.Add(musicScoreEventData4);
		}

		private void AddChangedEvent(global::Sekai.Live.MusicScoreInfo musicScoreInfo, global::Sekai.Live.MusicScoreInfo beforeScoreInfo, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> result, global::System.Collections.Generic.List<global::Sekai.Live.MusicScoreInfo> sortedInfos)
		{
			long ticks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgressSorted(musicScoreInfo.bar, musicScoreInfo.barProgress, sortedInfos);
			if (musicScoreInfo.bpm != beforeScoreInfo.bpm)
			{
				MusicScoreEventData musicScoreEventData = new MusicScoreEventData();
				int idCount = _idCount;
				_idCount = idCount + 1;
				musicScoreEventData.ticks = ticks;
				musicScoreEventData.id = idCount + 1;
				musicScoreEventData.eventType = MusicScoreEventType.BPM;
				musicScoreEventData.changeValue = musicScoreInfo.bpm;
				result.Add(musicScoreEventData);
			}
			if (musicScoreInfo.timeSignature != beforeScoreInfo.timeSignature)
			{
				MusicScoreEventData musicScoreEventData2 = new MusicScoreEventData();
				int idCount2 = _idCount;
				_idCount = idCount2 + 1;
				musicScoreEventData2.ticks = ticks;
				musicScoreEventData2.id = idCount2 + 1;
				musicScoreEventData2.eventType = MusicScoreEventType.TimeSignature;
				musicScoreEventData2.changeValue = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText(musicScoreInfo.timeSignature);
				result.Add(musicScoreEventData2);
			}
			if (musicScoreInfo.speedRatio != beforeScoreInfo.speedRatio)
			{
				MusicScoreEventData musicScoreEventData3 = new MusicScoreEventData();
				int idCount3 = _idCount;
				_idCount = idCount3 + 1;
				musicScoreEventData3.ticks = ticks;
				musicScoreEventData3.id = idCount3 + 1;
				musicScoreEventData3.eventType = MusicScoreEventType.HighSpeed;
				musicScoreEventData3.changeValue = musicScoreInfo.speedRatio;
				result.Add(musicScoreEventData3);
			}
			if (musicScoreInfo.seVolume != beforeScoreInfo.seVolume)
			{
				MusicScoreEventData musicScoreEventData4 = new MusicScoreEventData();
				int idCount4 = _idCount;
				_idCount = idCount4 + 1;
				musicScoreEventData4.ticks = ticks;
				musicScoreEventData4.id = idCount4 + 1;
				musicScoreEventData4.eventType = MusicScoreEventType.SeVolume;
				musicScoreEventData4.changeValue = musicScoreInfo.seVolume;
				result.Add(musicScoreEventData4);
			}
		}

		private static bool IsNoteIdBasedPlacementType(InvalidPlacementType type)
		{
			return type == InvalidPlacementType.LaneOverlap;
		}

		private global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> EnsureInvalidPlacements()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list == null)
			{
				InvalidPlacements = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo>();
				list = InvalidPlacements;
			}
			return list;
		}

		private void RemoveInvalidPlacementsByType(InvalidPlacementType type)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			if ((uint)count < 1u || (uint)(count + -1) >> 31 << 31 != 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (list[num].Type == type)
				{
					InvalidPlacements.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = InvalidPlacements;
				num += -1;
			}
		}

		private void RemoveInvalidPlacementsByTypes(InvalidPlacementType type1, InvalidPlacementType type2)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			if ((uint)count < 1u || (uint)(count + -1) >> 31 << 31 != 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				InvalidPlacementType type3 = list[num].Type;
				if (type3 == type1 || type3 == type2)
				{
					InvalidPlacements.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = InvalidPlacements;
				num += -1;
			}
		}

		private void RemoveInvalidPlacementsByTypeAndTicks(InvalidPlacementType type, long ticks)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			if ((uint)count < 1u || (uint)(count + -1) >> 31 << 31 != 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (list[num].Type == type && InvalidPlacements[num].Ticks == ticks)
				{
					InvalidPlacements.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = InvalidPlacements;
				num += -1;
			}
		}

		private void AddInvalidPlacement(InvalidPlacementInfo info)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = EnsureInvalidPlacements();
			InvalidPlacements.Add(info);
		}

		private bool HasInvalidPlacementOfType(InvalidPlacementType type)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list != null)
			{
				if (list.Count < 1)
				{
					return false;
				}
				int num = 0;
				InvalidPlacementType type2;
				while (true)
				{
					type2 = list[num].Type;
					if (type2 == type)
					{
						return type2 == type;
					}
					list = InvalidPlacements;
					if (num + 1 >= list.Count)
					{
						break;
					}
					num++;
				}
				return type2 == type;
			}
			return false;
		}

		public void ClearAllInvalidPlacements()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
			}
		}

		public void ClearNotesAndSpeedEvents()
		{
			ClearNoteList();
			ClearSpeedChangeEvents();
			ClearSelectedNotes();
			ClearSelectedEvents();
			ClearAllInvalidPlacements();
			InitializeIdCount();
		}

		public void ClearSpeedChangeEvents()
		{
			if (MusicScoreEventDataList != null)
			{
				RemoveEventsWhere((MusicScoreEventData e) => e.eventType == MusicScoreEventType.HighSpeed);
				MusicScoreEventData musicScoreEventData = new MusicScoreEventData();
				int idCount = _idCount;
				_idCount = idCount + 1;
				musicScoreEventData.ticks = 0L;
				musicScoreEventData.id = idCount + 1;
				musicScoreEventData.eventType = MusicScoreEventType.HighSpeed;
				musicScoreEventData.changeValue = 1f;
				AddEvent(musicScoreEventData);
			}
		}

		public void DiscardDifficultyScoreInfo()
		{
			if (MusicScoreEventDataList != null)
			{
				RemoveEventsWhere(IsTimeSignatureEvent);
				EventArray = global::System.Array.Empty<global::Sekai.Live.EventBase>();
			}
		}

		private static bool IsTimeSignatureEvent(MusicScoreEventData e)
		{
			return e.eventType == MusicScoreEventType.TimeSignature;
		}

		private static int CompareEventTicks(MusicScoreEventData a, MusicScoreEventData b)
		{
			if (a == null)
			{
				throw new global::System.NullReferenceException();
			}
			long ticks = b.ticks;
			return a.ticks.CompareTo(ticks);
		}

		public void ApplyInfoOverlay(global::Sekai.Live.MusicScore infoScore)
		{
			if (MusicScoreEventDataList == null)
			{
				MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			}
			RemoveEventsWhere(IsTimeSignatureEvent);
			if (infoScore != null)
			{
				global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = infoScore.musicScoreInfoArray;
				if (musicScoreInfoArray != null)
				{
					int num = musicScoreInfoArray.Length;
					if (num != 0)
					{
						if (num >= 1)
						{
							long num2 = 0L;
							float num3 = -1f;
							uint num4 = (uint)num;
							while (true)
							{
								int bar = musicScoreInfoArray[(nint)num2].bar;
								float barProgress = musicScoreInfoArray[(nint)num2].barProgress;
								float timeSignature = musicScoreInfoArray[(nint)num2].timeSignature;
								if (num2 == 0L || timeSignature != num3)
								{
									long ticks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalculateTicksFromBarAndProgress(bar, barProgress, musicScoreInfoArray);
									MusicScoreEventData musicScoreEventData = new MusicScoreEventData();
									int idCount = _idCount;
									_idCount = idCount + 1;
									musicScoreEventData.id = idCount + 1;
									musicScoreEventData.eventType = MusicScoreEventType.TimeSignature;
									musicScoreEventData.ticks = ticks;
									musicScoreEventData.changeValue = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText(timeSignature);
									AddEvent(musicScoreEventData);
									num4 = (uint)musicScoreInfoArray.Length;
									num3 = timeSignature;
								}
								if (num2 + 1L >= (int)num4)
								{
									break;
								}
								num2++;
							}
							SortEventListByTicks();
						}
						else
						{
							SortEventListByTicks();
						}
						goto IL_030d;
					}
				}
			}
			int idCount2 = _idCount;
			_idCount = idCount2 + 1;
			MusicScoreEventData musicScoreEventData2 = new MusicScoreEventData();
			musicScoreEventData2.id = idCount2 + 1;
			musicScoreEventData2.eventType = MusicScoreEventType.TimeSignature;
			musicScoreEventData2.ticks = 0L;
			musicScoreEventData2.changeValue = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.FormatTimeSignatureText(4f);
			AddEvent(musicScoreEventData2);
			IL_030d:
			EventArray = FilterOutSkillFeverEvents(EventArray);
		}

		public static global::Sekai.Live.EventBase[] BuildMergedSkillFeverEvents(global::Sekai.Live.MusicScore infoScore, global::Sekai.Live.MusicScore difficultyScore, global::Sekai.Live.MusicScore feverEndReferenceScore = null, global::Sekai.Live.MusicScoreInfo[] targetMusicScoreInfoArray = null)
		{
			if (infoScore != null)
			{
				global::Sekai.Live.EventBase[] eventArray = infoScore.EventArray;
				if (eventArray == null)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				if (eventArray.Length == 0)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>(eventArray.Length);
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list2 = BuildJudgeSortedNotes((feverEndReferenceScore != null) ? feverEndReferenceScore : difficultyScore);
				if (list2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (eventArray.Length >= 1)
				{
					int count = list2.Count;
					long num = 0L;
					global::Sekai.Live.FeverBeginEvent feverBeginEvent = null;
					while (true)
					{
						global::Sekai.Live.EventBase eventBase = eventArray[(nint)num];
						if (eventBase != null)
						{
							global::Sekai.Live.MusicScoreInfo info = ((targetMusicScoreInfoArray == null) ? eventBase.MusicScoreInfo : global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(eventBase.MusicScoreInfo.bar, eventBase.MusicScoreInfo.barProgress, targetMusicScoreInfoArray));
							if (eventBase is global::Sekai.Live.SkillEvent)
							{
								global::Sekai.Live.SkillEvent skillEvent = eventBase as global::Sekai.Live.SkillEvent;
								list.Add(new global::Sekai.Live.SkillEvent(info));
							}
							else if (eventBase is global::Sekai.Live.FeverBeginEvent)
							{
								global::Sekai.Live.FeverBeginEvent feverBeginEvent2 = eventBase as global::Sekai.Live.FeverBeginEvent;
								feverBeginEvent = new global::Sekai.Live.FeverBeginEvent(info);
							}
							else
							{
								bool flag = eventBase is global::Sekai.Live.FeverStartEvent;
								if (flag)
								{
									if (feverBeginEvent == null)
									{
										feverBeginEvent = null;
									}
									else if (flag)
									{
										global::Sekai.Live.FeverStartEvent feverStartEvent = new global::Sekai.Live.FeverStartEvent(info);
										if (count >= 1)
										{
											float time = feverBeginEvent.MusicScoreInfo.time;
											float time2 = feverStartEvent.MusicScoreInfo.time;
											int num2 = 0;
											int num3 = 0;
											float time3;
											while (true)
											{
												time3 = list2[num2].MusicScoreInfo.time;
												if (count == num2 + 1)
												{
													break;
												}
												int num4 = num2 + 1;
												num3 += ((time3 >= time && time3 < time + (time2 - time) * 0.9f) ? 1 : 0) & 1;
												num2 = num4;
											}
											feverBeginEvent.Setup(num3 + (((time3 >= time && time3 < time + (time2 - time) * 0.9f) ? 1 : 0) & 1));
											if (count >= 1)
											{
												float time4 = feverStartEvent.MusicScoreInfo.time;
												int num5 = 0;
												while (true)
												{
													if (!(list2[num5].MusicScoreInfo.time >= time4))
													{
														if (count == num5 + 1)
														{
															break;
														}
														num5++;
														continue;
													}
													int num6 = global::System.Math.Max(1, (int)(((long)((ulong)(count * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(count * 1717986919L) >> 63));
													global::Sekai.Live.NoteBase noteBase = list2[(num6 + num5 + -1 >= count) ? (count + -1) : (num6 + num5 + -1)];
													if (noteBase != null)
													{
														info = noteBase.MusicScoreInfo;
													}
													break;
												}
											}
										}
										else
										{
											feverBeginEvent.Setup(0);
										}
										list.Add(feverBeginEvent);
										list.Add(feverStartEvent);
										list.Add(new global::Sekai.Live.FeverEndEvent(info));
										feverBeginEvent = null;
									}
								}
							}
						}
						if (num + 1L >= eventArray.Length)
						{
							break;
						}
						num++;
					}
				}
				list.Sort(CompareEventBaseByTime);
				return list.ToArray();
			}
			return global::System.Array.Empty<global::Sekai.Live.EventBase>();
		}

		public static global::Sekai.Live.EventBase[] BuildCreatorScoreSkillFeverEvents(global::Sekai.Live.MusicScore infoScore, global::Sekai.Live.MusicScore creatorScore, global::Sekai.Live.MusicScoreInfo[] targetMusicScoreInfoArray = null)
		{
			if (infoScore != null)
			{
				global::Sekai.Live.EventBase[] eventArray = infoScore.EventArray;
				if (eventArray == null)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				if (eventArray.Length == 0)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>(eventArray.Length);
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list2 = BuildJudgeSortedNotes(creatorScore);
				int count = list2.Count;
				if (count >= 1)
				{
					int num = 0;
					while (true)
					{
						list2[num].SetFever(fever: false);
						if (count == num + 1)
						{
							break;
						}
						num++;
					}
				}
				if (eventArray.Length >= 1)
				{
					long num2 = 0L;
					global::Sekai.Live.FeverBeginEvent feverBeginEvent = null;
					while (true)
					{
						global::Sekai.Live.EventBase eventBase = eventArray[(nint)num2];
						if (eventBase != null)
						{
							global::Sekai.Live.MusicScoreInfo info = ((targetMusicScoreInfoArray == null) ? eventBase.MusicScoreInfo : global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(eventBase.MusicScoreInfo.bar, eventBase.MusicScoreInfo.barProgress, targetMusicScoreInfoArray));
							if (eventBase is global::Sekai.Live.SkillEvent)
							{
								global::Sekai.Live.SkillEvent skillEvent = eventBase as global::Sekai.Live.SkillEvent;
								list.Add(new global::Sekai.Live.SkillEvent(info));
							}
							else if (eventBase is global::Sekai.Live.FeverBeginEvent)
							{
								global::Sekai.Live.FeverBeginEvent feverBeginEvent2 = eventBase as global::Sekai.Live.FeverBeginEvent;
								feverBeginEvent = new global::Sekai.Live.FeverBeginEvent(info);
							}
							else
							{
								bool flag = eventBase is global::Sekai.Live.FeverStartEvent;
								if (flag)
								{
									if (feverBeginEvent == null)
									{
										feverBeginEvent = null;
									}
									else if (flag)
									{
										global::Sekai.Live.FeverStartEvent feverStartEvent = new global::Sekai.Live.FeverStartEvent(info);
										if (count >= 1)
										{
											float time = feverBeginEvent.MusicScoreInfo.time;
											float time2 = feverStartEvent.MusicScoreInfo.time;
											int num3 = 0;
											int num4 = 0;
											while (true)
											{
												global::Sekai.Live.NoteBase noteBase = list2[num3];
												float time3 = noteBase.MusicScoreInfo.time;
												if (time3 >= time && time3 < time + (time2 - time) * 0.9f)
												{
													noteBase.SetFever(fever: true);
													num4++;
												}
												if (count == num3 + 1)
												{
													break;
												}
												num3++;
											}
											feverBeginEvent.Setup(num4);
											if (count >= 1)
											{
												float time4 = feverStartEvent.MusicScoreInfo.time;
												int num5 = 0;
												while (true)
												{
													if (!(list2[num5].MusicScoreInfo.time >= time4))
													{
														if (count == num5 + 1)
														{
															break;
														}
														num5++;
														continue;
													}
													int num6 = global::System.Math.Max(1, (int)(((long)((ulong)(count * 1717986919L) >> 34 << 34) >> 34) & 0xFFFFFFFFL) + (int)((ulong)(count * 1717986919L) >> 63));
													global::Sekai.Live.NoteBase noteBase2 = list2[(num6 + num5 + -1 >= count) ? (count + -1) : (num6 + num5 + -1)];
													if (noteBase2 != null)
													{
														info = noteBase2.MusicScoreInfo;
													}
													break;
												}
											}
										}
										else
										{
											feverBeginEvent.Setup(0);
										}
										list.Add(feverBeginEvent);
										list.Add(feverStartEvent);
										list.Add(new global::Sekai.Live.FeverEndEvent(info));
										feverBeginEvent = null;
									}
								}
							}
						}
						if (num2 + 1L >= eventArray.Length)
						{
							break;
						}
						num2++;
					}
				}
				list.Sort(CompareEventBaseByTime);
				return list.ToArray();
			}
			return global::System.Array.Empty<global::Sekai.Live.EventBase>();
		}

		private static global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> BuildJudgeSortedNotes(global::Sekai.Live.MusicScore difficultyScore)
		{
			global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list;
			if (difficultyScore != null)
			{
				global::Sekai.Live.NoteBase[] noteArray = difficultyScore.NoteArray;
				if (noteArray == null)
				{
					list = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(0);
				}
				else
				{
					int num = noteArray.Length;
					if (num == 0)
					{
						list = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(0);
					}
					else
					{
						int num4;
						if (num >= 1)
						{
							long num2 = 0L;
							long num3 = (uint)num;
							num4 = 0;
							while (true)
							{
								global::Sekai.Live.NoteBase noteBase = noteArray[(nint)num2];
								if (noteBase != null)
								{
									global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
									if (noteList != null)
									{
										num4 = noteList.Count + num4;
									}
								}
								if (num3 == 1L)
								{
									break;
								}
								num2++;
								num3 += -1L;
							}
						}
						else
						{
							num4 = 0;
						}
						list = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(num4);
						int num5 = noteArray.Length;
						if (num5 >= 1)
						{
							long num6 = 0L;
							uint num7 = (uint)num5;
							while (true)
							{
								global::Sekai.Live.NoteBase noteBase2 = noteArray[(nint)num6];
								if (noteBase2 != null)
								{
									global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList2 = noteBase2.NoteList;
									if (noteList2 != null && noteList2.Count >= 1)
									{
										int num8 = 0;
										while (true)
										{
											global::Sekai.Live.NoteBase noteBase3 = noteList2[num8];
											if (noteBase3 != null && noteBase3.HasJudgment)
											{
												list.Add(noteBase3);
											}
											if (num8 + 1 >= noteList2.Count)
											{
												break;
											}
											num8++;
										}
										num7 = (uint)noteArray.Length;
									}
								}
								if (num6 + 1L >= (int)num7)
								{
									break;
								}
								num6++;
							}
						}
						list.Sort(CompareNoteBaseByTime);
					}
				}
			}
			else
			{
				list = new global::System.Collections.Generic.List<global::Sekai.Live.NoteBase>(0);
			}
			return list;
		}

		private static int CompareNoteBaseByTime(global::Sekai.Live.NoteBase a, global::Sekai.Live.NoteBase b)
		{
			int bar = a.MusicScoreInfo.bar;
			float barProgress = a.MusicScoreInfo.barProgress;
			float time = a.MusicScoreInfo.time;
			float bpm = a.MusicScoreInfo.bpm;
			return time.CompareTo(b.MusicScoreInfo.time);
		}

		private static int CompareEventBaseByTime(global::Sekai.Live.EventBase a, global::Sekai.Live.EventBase b)
		{
			int bar = a.MusicScoreInfo.bar;
			float barProgress = a.MusicScoreInfo.barProgress;
			float time = a.MusicScoreInfo.time;
			float bpm = a.MusicScoreInfo.bpm;
			return time.CompareTo(b.MusicScoreInfo.time);
		}

		private static bool IsExcludedCategory(global::Sekai.Live.NoteCategory category)
		{
			return ExcludedCategories.Contains(category);
		}

		public static bool HasThreeOrMoreJudgmentNotesAtSameTicks(MusicScoreMakerData data)
		{
			if (data != null)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = data.NoteList;
				if (list == null)
				{
					return false;
				}
				if (list.Count == 0)
				{
					return false;
				}
				global::System.Collections.Generic.HashSet<global::Sekai.Live.NoteCategory> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Live.NoteCategory>();
				bool flag = hashSet.Add(global::Sekai.Live.NoteCategory.Connection);
				bool flag2 = hashSet.Add(global::Sekai.Live.NoteCategory.Guide);
				bool flag3 = hashSet.Add(global::Sekai.Live.NoteCategory.GuideEnd);
				bool flag4 = hashSet.Add(global::Sekai.Live.NoteCategory.GuideHidden);
				bool flag5 = hashSet.Add(global::Sekai.Live.NoteCategory.Hidden);
				bool flag6 = hashSet.Add(global::Sekai.Live.NoteCategory.FrictionHide);
				bool flag7 = hashSet.Add(global::Sekai.Live.NoteCategory.FrictionHideLong);
				global::System.Collections.Generic.Dictionary<long, int> dictionary = new global::System.Collections.Generic.Dictionary<long, int>();
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>.Enumerator enumerator = data.NoteList.GetEnumerator();
				bool flag8;
				int num3;
				while (true)
				{
					int num2;
					try
					{
						flag8 = enumerator.MoveNext();
						if (flag8)
						{
							if (enumerator.Current == null || hashSet.Contains(enumerator.Current.category))
							{
								continue;
							}
							long ticks = enumerator.Current.ticks;
							int num;
							if (dictionary.TryGetValue(ticks, out var value))
							{
								num = value;
								num2 = value;
							}
							else
							{
								num = 0;
								num2 = 0;
							}
							dictionary[ticks] = num + 1;
							goto IL_0284;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag8 = false;
							num3 = 0;
							break;
						}
						throw;
					}
					num3 = 10;
					IL_02c7:
					enumerator.Dispose();
					break;
					IL_0284:
					if (num2 + 1 < 3)
					{
						continue;
					}
					num3 = 9;
					goto IL_02c7;
				}
				return flag8 && num3 == 9;
			}
			return false;
		}

		public long GetMaxTicks()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>.Enumerator enumerator = NoteList.GetEnumerator();
			long num = 0L;
			try
			{
				while (enumerator.MoveNext())
				{
					long ticks = enumerator.Current.ticks;
					num = ((ticks <= num) ? num : ticks);
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			foreach (MusicScoreEventData item in MusicScoreEventDataList)
			{
				long ticks2 = item.ticks;
				num = ((ticks2 <= num) ? num : ticks2);
			}
			MusicScoreTicksMax = ((num <= 7680L) ? 7680L : num);
			return (num <= 7680L) ? 7680L : num;
		}

		private void CleanupInvalidPlacementNoteIds()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			if (list == null || list.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<int> existingNoteIds = new global::System.Collections.Generic.HashSet<int>();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
			for (int num = 0; num < list2.Count; num++)
			{
				if (list2[num] != null)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = NoteList;
					bool flag = existingNoteIds.Add(list3[num].id);
				}
				list2 = NoteList;
			}
			global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list5 = InvalidPlacements;
			for (int num2 = 0; num2 < list5.Count; list5 = InvalidPlacements, num2++)
			{
				InvalidPlacementInfo invalidPlacementInfo = list5[num2];
				if (invalidPlacementInfo.Type != InvalidPlacementType.LaneOverlap)
				{
					continue;
				}
				global::System.Collections.Generic.List<int> ids = invalidPlacementInfo.Ids;
				if (ids != null && ids.Count != 0)
				{
					int num3 = ids.RemoveAll((int id) => !existingNoteIds.Contains(id));
					if (invalidPlacementInfo.Ids.Count > 1)
					{
						continue;
					}
				}
				list4.Add(num2);
			}
			int count = list4.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int index = list4[count + -1];
			bool flag2 = (uint)(count + -2) >> 31 != 0;
			int num4 = count + -2;
			bool flag3 = flag2;
			while (true)
			{
				list5.RemoveAt(index);
				if (flag3)
				{
					break;
				}
				list5 = InvalidPlacements;
				index = list4[num4];
				bool flag4 = (uint)(num4 + -1) >> 31 != 0;
				num4 += -1;
				flag3 = flag4;
			}
		}

		public void RecalculateInvalidPlacementsForTicks(global::System.Collections.Generic.IEnumerable<long> ticks)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = EnsureInvalidPlacements();
			CleanupInvalidPlacementNoteIds();
			if (ticks == null)
			{
				return;
			}
			global::System.Collections.Generic.List<long> recalcWorkTickList = _recalcWorkTickList;
			recalcWorkTickList.Clear();
			recalcWorkTickList.AddRange(ticks);
			global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SortAndUniqueInPlace(_recalcWorkTickList);
			global::System.Collections.Generic.List<long> recalcWorkTickList2 = _recalcWorkTickList;
			for (int num = 0; num < recalcWorkTickList2.Count; num++)
			{
				long num2 = recalcWorkTickList2[num];
				RemoveInvalidPlacementsByTypeAndTicks(InvalidPlacementType.LaneOverlap, num2);
				global::System.Collections.Generic.List<int>[] recalcWorkLaneNoteIds = _recalcWorkLaneNoteIds;
				if (recalcWorkLaneNoteIds.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::System.Collections.Generic.List<int> list2 = recalcWorkLaneNoteIds[(nint)num3];
						if (list2 != null)
						{
							list2.Clear();
						}
						else
						{
							global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>(8);
							if (list3 != null)
							{
								object obj = list3;
								if (((!recalcWorkLaneNoteIds.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							recalcWorkLaneNoteIds[(nint)num3] = list3;
						}
						if (num3 + 1L >= recalcWorkLaneNoteIds.Length)
						{
							break;
						}
						num3++;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = NoteList;
				int num4 = 0;
				int num5 = 0;
				while (num4 < list4.Count)
				{
					MusicScoreNoteBase musicScoreNoteBase = list4[num4];
					if (musicScoreNoteBase != null && musicScoreNoteBase.ticks == num2 && !IsExcludedCategory(musicScoreNoteBase.category))
					{
						int laneStart = musicScoreNoteBase.laneStart;
						int laneEnd = musicScoreNoteBase.laneEnd;
						int laneCountMinus = MusicScoreMakerModel.LaneCountMinus1;
						long num6 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneEnd < 0) ? 0L : ((laneEnd <= laneCountMinus) ? ((uint)laneEnd) : ((uint)laneCountMinus))) : ((laneStart < 0) ? 0L : ((laneStart <= laneCountMinus) ? ((uint)laneStart) : ((uint)laneCountMinus))));
						int num7 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) : ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0));
						long num8 = num6;
						while (true)
						{
							recalcWorkLaneNoteIds[(nint)num8].Add(musicScoreNoteBase.id);
							if (num7 + 1 > ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0) : ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0)))
							{
								break;
							}
							num8 = (uint)(num7 + 1);
							num7++;
						}
						num5++;
					}
					list4 = NoteList;
					num4++;
				}
				if (num5 >= 2)
				{
					global::System.Collections.Generic.HashSet<int> recalcWorkNoteIdSet = _recalcWorkNoteIdSet;
					recalcWorkNoteIdSet.Clear();
					int num9 = 0;
					long num10 = 0L;
					bool flag = false;
					int num11 = 0;
					for (; num9 <= MusicScoreMakerModel.LaneCountMinus1; num10 = (uint)(num9 + 1), num9++)
					{
						global::System.Collections.Generic.List<int> list5 = recalcWorkLaneNoteIds[(nint)num10];
						if (list5 != null && list5.Count >= 2)
						{
							if (!flag)
							{
								recalcWorkNoteIdSet.Clear();
								if (list5.Count < 1)
								{
									num11 = num9;
									goto IL_0891;
								}
								num11 = num9;
							}
							int num12 = 0;
							while (true)
							{
								bool flag2 = recalcWorkNoteIdSet.Add(list5[num12]);
								if (num12 + 1 >= list5.Count)
								{
									break;
								}
								num12++;
							}
							goto IL_0891;
						}
						int num13;
						if (flag)
						{
							num13 = num9 + -1;
						}
						else
						{
							goto IL_0a50;
						}
						IL_092b:
						if (num13 >= num11)
						{
							_tmpNoteIdsList.Clear();
							foreach (int item in recalcWorkNoteIdSet)
							{
								_tmpNoteIdsList.Add(item);
							}
							InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
							invalidPlacementInfo.Type = InvalidPlacementType.LaneOverlap;
							invalidPlacementInfo.Ticks = num2;
							invalidPlacementInfo.OverlapLaneStart = num11;
							invalidPlacementInfo.OverlapLaneEnd = num13;
							invalidPlacementInfo.Ids = new global::System.Collections.Generic.List<int>(_tmpNoteIdsList);
							AddInvalidPlacement(invalidPlacementInfo);
						}
						goto IL_0a50;
						IL_0891:
						if (num9 == MusicScoreMakerModel.LaneCountMinus1)
						{
							if (num9 != MusicScoreMakerModel.LaneCountMinus1)
							{
								num13 = num9 + -1;
								goto IL_092b;
							}
							num13 = num9;
							goto IL_092b;
						}
						flag = true;
						continue;
						IL_0a50:
						flag = false;
					}
				}
				recalcWorkTickList2 = _recalcWorkTickList;
			}
		}

		public void RecalculateInvalidPlacements()
		{
			ClearAllInvalidPlacements();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null)
			{
				return;
			}
			int count = list.Count;
			if (count == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<long> recalcWorkTickList = _recalcWorkTickList;
			recalcWorkTickList.Clear();
			global::System.Collections.Generic.List<long> recalcWorkTickList2;
			int num2;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					recalcWorkTickList.Add(list[num].ticks);
					list = NoteList;
					int count2 = list.Count;
					recalcWorkTickList = _recalcWorkTickList;
					if (num + 1 >= count2)
					{
						break;
					}
					num++;
				}
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SortAndUniqueInPlace(recalcWorkTickList);
				recalcWorkTickList2 = _recalcWorkTickList;
				num2 = 0;
			}
			else
			{
				global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SortAndUniqueInPlace(recalcWorkTickList);
				recalcWorkTickList2 = _recalcWorkTickList;
				num2 = 0;
			}
			while (num2 < recalcWorkTickList2.Count)
			{
				long num3 = recalcWorkTickList2[num2];
				global::System.Collections.Generic.List<int>[] recalcWorkLaneNoteIds = _recalcWorkLaneNoteIds;
				if (recalcWorkLaneNoteIds.Length >= 1)
				{
					long num4 = 0L;
					while (true)
					{
						global::System.Collections.Generic.List<int> list2 = recalcWorkLaneNoteIds[(nint)num4];
						if (list2 != null)
						{
							list2.Clear();
						}
						else
						{
							global::System.Collections.Generic.List<int> list3 = new global::System.Collections.Generic.List<int>(8);
							if (list3 != null)
							{
								object obj = list3;
								if (((!recalcWorkLaneNoteIds.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
								{
									throw new global::System.ArrayTypeMismatchException();
								}
							}
							recalcWorkLaneNoteIds[(nint)num4] = list3;
						}
						if (num4 + 1L >= recalcWorkLaneNoteIds.Length)
						{
							break;
						}
						num4++;
					}
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = NoteList;
				int num5 = 0;
				int num6 = 0;
				while (num5 < list4.Count)
				{
					MusicScoreNoteBase musicScoreNoteBase = list4[num5];
					if (musicScoreNoteBase != null && musicScoreNoteBase.ticks == num3 && !IsExcludedCategory(musicScoreNoteBase.category))
					{
						int laneStart = musicScoreNoteBase.laneStart;
						int laneEnd = musicScoreNoteBase.laneEnd;
						int laneCountMinus = MusicScoreMakerModel.LaneCountMinus1;
						long num7 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneEnd < 0) ? 0L : ((laneEnd <= laneCountMinus) ? ((uint)laneEnd) : ((uint)laneCountMinus))) : ((laneStart < 0) ? 0L : ((laneStart <= laneCountMinus) ? ((uint)laneStart) : ((uint)laneCountMinus))));
						int num8 = ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) : ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0));
						long num9 = num7;
						while (true)
						{
							recalcWorkLaneNoteIds[(nint)num9].Add(musicScoreNoteBase.id);
							if (num8 + 1 > ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0) : ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0)))
							{
								break;
							}
							num9 = (uint)(num8 + 1);
							num8++;
						}
						num6++;
					}
					list4 = NoteList;
					num5++;
				}
				if (num6 >= 2)
				{
					global::System.Collections.Generic.HashSet<int> recalcWorkNoteIdSet = _recalcWorkNoteIdSet;
					recalcWorkNoteIdSet.Clear();
					int num10 = 0;
					long num11 = 0L;
					bool flag = false;
					int num12 = 0;
					for (; num10 <= MusicScoreMakerModel.LaneCountMinus1; num11 = (uint)(num10 + 1), num10++)
					{
						global::System.Collections.Generic.List<int> list5 = recalcWorkLaneNoteIds[(nint)num11];
						if (list5 != null && list5.Count >= 2)
						{
							if (!flag)
							{
								recalcWorkNoteIdSet.Clear();
								if (list5.Count < 1)
								{
									num12 = num10;
									goto IL_0977;
								}
								num12 = num10;
							}
							int num13 = 0;
							while (true)
							{
								bool flag2 = recalcWorkNoteIdSet.Add(list5[num13]);
								if (num13 + 1 >= list5.Count)
								{
									break;
								}
								num13++;
							}
							goto IL_0977;
						}
						int num14;
						if (flag)
						{
							num14 = num10 + -1;
						}
						else
						{
							goto IL_0b36;
						}
						IL_0a11:
						if (num14 >= num12)
						{
							_tmpNoteIdsList.Clear();
							foreach (int item in recalcWorkNoteIdSet)
							{
								_tmpNoteIdsList.Add(item);
							}
							InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
							invalidPlacementInfo.Type = InvalidPlacementType.LaneOverlap;
							invalidPlacementInfo.Ticks = num3;
							invalidPlacementInfo.OverlapLaneStart = num12;
							invalidPlacementInfo.OverlapLaneEnd = num14;
							invalidPlacementInfo.Ids = new global::System.Collections.Generic.List<int>(_tmpNoteIdsList);
							AddInvalidPlacement(invalidPlacementInfo);
						}
						goto IL_0b36;
						IL_0977:
						if (num10 == MusicScoreMakerModel.LaneCountMinus1)
						{
							if (num10 != MusicScoreMakerModel.LaneCountMinus1)
							{
								num14 = num10 + -1;
								goto IL_0a11;
							}
							num14 = num10;
							goto IL_0a11;
						}
						flag = true;
						continue;
						IL_0b36:
						flag = false;
					}
				}
				recalcWorkTickList2 = _recalcWorkTickList;
				num2++;
			}
		}

		public void RecalculateJudgmentNoteGapPlacements(float scoreLengthSec)
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.JudgmentNoteGap);
			if (MusicScoreEventDataList != null && NoteList != null)
			{
				float judgmentNoteGapExcludeMarginSec = global::Sekai.ClientConfig.MusicScoreMaker.JudgmentNoteGapExcludeMarginSec;
				float judgmentNoteGapExcludeMarginSec2 = global::Sekai.ClientConfig.MusicScoreMaker.JudgmentNoteGapExcludeMarginSec;
				if (!(scoreLengthSec - judgmentNoteGapExcludeMarginSec2 <= judgmentNoteGapExcludeMarginSec))
				{
					CollectJudgmentNoteCoveredRanges();
					MergeOverlappingRanges(_judgmentNoteGapWorkRanges);
					global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(MusicScoreEventDataList);
					long ticksFromTime = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(judgmentNoteGapExcludeMarginSec, MusicScoreEventDataList);
					long ticksFromTime2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(scoreLengthSec - judgmentNoteGapExcludeMarginSec2, MusicScoreEventDataList);
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = EnsureInvalidPlacements();
					AddGapPlacementsFromMergedRanges(musicScoreInfoArray, judgmentNoteGapExcludeMarginSec, scoreLengthSec - judgmentNoteGapExcludeMarginSec2, ticksFromTime, ticksFromTime2);
				}
			}
		}

		public void RecalculateNoteDensityPlacements(float scoreLengthSec)
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.NoteDensityOverflow);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null || scoreLengthSec <= 0f || NoteList == null)
			{
				return;
			}
			global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(list);
			long ticksFromTime = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(0f, MusicScoreEventDataList);
			long ticksFromTime2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(scoreLengthSec, MusicScoreEventDataList);
			_noteDensityWorkTicks.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
			int count = list2.Count;
			if (count >= 1)
			{
				int num = 0;
				while (true)
				{
					MusicScoreNoteBase musicScoreNoteBase = list2[num];
					if (musicScoreNoteBase != null)
					{
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
						if ((uint)category > 13u || (((((uint)(1 << (int)category) >> 5) & 1) << 5) | ((((uint)(1 << (int)category) >> 7) & 1) << 7) | ((((uint)(1 << (int)category) >> 11) & 1) << 11) | ((((uint)(1 << (int)category) >> 13) & 1) << 13)) == 0)
						{
							long ticks = musicScoreNoteBase.ticks;
							if (ticks >= ticksFromTime && ticks < ticksFromTime2)
							{
								_noteDensityWorkTicks.Add(ticks);
							}
						}
					}
					if (count == num + 1)
					{
						break;
					}
					list2 = NoteList;
					num++;
				}
			}
			int noteDensityThresholdCount = global::Sekai.ClientConfig.MusicScoreMaker.NoteDensityThresholdCount;
			int count2 = _noteDensityWorkTicks.Count;
			if (count2 < noteDensityThresholdCount)
			{
				return;
			}
			float noteDensityWindowSec = global::Sekai.ClientConfig.MusicScoreMaker.NoteDensityWindowSec;
			global::System.Collections.Generic.List<(long, long)> noteDensityOverflowWorkRanges = _noteDensityOverflowWorkRanges;
			noteDensityOverflowWorkRanges.Clear();
			global::System.Collections.Generic.List<long> noteDensityWorkTicks = _noteDensityWorkTicks;
			if (count2 >= 1)
			{
				int num2 = 0;
				while (true)
				{
					long num3 = noteDensityWorkTicks[num2];
					float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num3, musicScoreInfoArray);
					if (!(noteDensityWindowSec + timeFromTicks > scoreLengthSec))
					{
						long ticksFromTime3 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(noteDensityWindowSec + timeFromTicks, MusicScoreEventDataList);
						int num4 = num2;
						int num5 = count2;
						int num7;
						long num8;
						while (true)
						{
							int num6 = (int)((uint)(num4 + num5) >> 1 << 1) >> 1;
							num7 = num6 + 1;
							num8 = noteDensityWorkTicks[num6];
							if (((num8 < ticksFromTime3) ? num7 : num4) >= ((num8 >= ticksFromTime3) ? num6 : num5))
							{
								break;
							}
							int num9 = ((num8 < ticksFromTime3) ? num7 : num4);
							num5 = ((num8 >= ticksFromTime3) ? num6 : num5);
							num4 = num9;
						}
						if (((num8 < ticksFromTime3) ? num7 : num4) - num2 >= noteDensityThresholdCount)
						{
							global::System.Collections.Generic.List<(long, long)> noteDensityOverflowWorkRanges2 = _noteDensityOverflowWorkRanges;
							(long, long) tuple = default;
							noteDensityOverflowWorkRanges2.Add((num3, ticksFromTime3));
						}
						if (num2 + 1 != count2)
						{
							num2++;
							continue;
						}
						noteDensityOverflowWorkRanges = _noteDensityOverflowWorkRanges;
						break;
					}
					noteDensityOverflowWorkRanges = _noteDensityOverflowWorkRanges;
					break;
				}
			}
			if (noteDensityOverflowWorkRanges.Count == 0)
			{
				return;
			}
			MergeOverlappingRanges(noteDensityOverflowWorkRanges);
			global::System.Collections.Generic.List<(long, long)> noteDensityOverflowWorkRanges3 = _noteDensityOverflowWorkRanges;
			int count3 = noteDensityOverflowWorkRanges3.Count;
			if (count3 < 1)
			{
				return;
			}
			int num10 = 0;
			while (true)
			{
				(long, long) tuple2 = noteDensityOverflowWorkRanges3[num10];
				int noteDensityActualCount = CountTicksInRange(noteDensityWorkTicks, count2, tuple2.Item1, tuple2.Item2);
				InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
				invalidPlacementInfo.Type = InvalidPlacementType.NoteDensityOverflow;
				invalidPlacementInfo.Ticks = tuple2.Item1;
				invalidPlacementInfo.EndTicks = tuple2.Item2;
				invalidPlacementInfo.OverlapLaneStart = 0;
				invalidPlacementInfo.OverlapLaneEnd = 0;
				invalidPlacementInfo.Ids = EmptyNoteIdsForGap;
				invalidPlacementInfo.NoteDensityThreshold = noteDensityThresholdCount;
				invalidPlacementInfo.NoteDensityActualCount = noteDensityActualCount;
				invalidPlacementInfo.NoteDensityWindowSec = noteDensityWindowSec;
				AddInvalidPlacement(invalidPlacementInfo);
				if (count3 == num10 + 1)
				{
					break;
				}
				num10++;
			}
		}

		public (int maxCount, long maxStartTicks, long maxEndTicks) CalculateMaxNoteDensity(float scoreLengthSec)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			int num;
			long num2;
			long num3;
			if (list != null)
			{
				if (NoteList != null)
				{
					if (scoreLengthSec <= 0f)
					{
						num = 0;
						num2 = 0L;
						num3 = 0L;
					}
					else
					{
						global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(list);
						long ticksFromTime = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(0f, MusicScoreEventDataList);
						long ticksFromTime2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(scoreLengthSec, MusicScoreEventDataList);
						global::System.Collections.Generic.List<long> noteDensityWorkTicks = _noteDensityWorkTicks;
						noteDensityWorkTicks.Clear();
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
						int count = list2.Count;
						if (count >= 1)
						{
							int num4 = 0;
							while (true)
							{
								MusicScoreNoteBase musicScoreNoteBase = list2[num4];
								if (musicScoreNoteBase != null)
								{
									global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
									if ((uint)category > 13u || (((((uint)(1 << (int)category) >> 5) & 1) << 5) | ((((uint)(1 << (int)category) >> 7) & 1) << 7) | ((((uint)(1 << (int)category) >> 11) & 1) << 11) | ((((uint)(1 << (int)category) >> 13) & 1) << 13)) == 0)
									{
										long ticks = musicScoreNoteBase.ticks;
										if (ticks >= ticksFromTime && ticks < ticksFromTime2)
										{
											_noteDensityWorkTicks.Add(ticks);
										}
									}
								}
								if (count == num4 + 1)
								{
									break;
								}
								list2 = NoteList;
								num4++;
							}
							noteDensityWorkTicks = _noteDensityWorkTicks;
						}
						noteDensityWorkTicks.Sort();
						int count2 = _noteDensityWorkTicks.Count;
						if (count2 != 0)
						{
							float noteDensityWindowSec = global::Sekai.ClientConfig.MusicScoreMaker.NoteDensityWindowSec;
							if (count2 >= 1)
							{
								global::System.Collections.Generic.List<long> noteDensityWorkTicks2 = _noteDensityWorkTicks;
								int num5 = 0;
								num = 0;
								num2 = 0L;
								num3 = 0L;
								while (true)
								{
									long num6 = noteDensityWorkTicks2[num5];
									float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num6, musicScoreInfoArray);
									if (noteDensityWindowSec + timeFromTicks > scoreLengthSec)
									{
										break;
									}
									long ticksFromTime3 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(noteDensityWindowSec + timeFromTicks, MusicScoreEventDataList);
									int num7 = num5;
									int num8 = count2;
									int num10;
									long num11;
									while (true)
									{
										int num9 = (int)((uint)(num7 + num8) >> 1 << 1) >> 1;
										num10 = num9 + 1;
										num11 = noteDensityWorkTicks2[num9];
										if (((num11 < ticksFromTime3) ? num10 : num7) >= ((num11 >= ticksFromTime3) ? num9 : num8))
										{
											break;
										}
										int num12 = ((num11 < ticksFromTime3) ? num10 : num7);
										num8 = ((num11 >= ticksFromTime3) ? num9 : num8);
										num7 = num12;
									}
									if (num5 + 1 != count2)
									{
										int num13 = num5 + 1;
										int num14 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num : (((num11 < ticksFromTime3) ? num10 : num7) - num5));
										long num15 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num2 : num6);
										num3 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num3 : ticksFromTime3);
										num2 = num15;
										num = num14;
										num5 = num13;
										continue;
									}
									int num16 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num : (((num11 < ticksFromTime3) ? num10 : num7) - num5));
									long num17 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num2 : num6);
									num3 = ((((num11 < ticksFromTime3) ? num10 : num7) - num5 <= num) ? num3 : ticksFromTime3);
									num2 = num17;
									num = num16;
									break;
								}
							}
							else
							{
								num = 0;
								num2 = 0L;
								num3 = 0L;
							}
						}
						else
						{
							num = 0;
							num2 = 0L;
							num3 = 0L;
						}
					}
				}
				else
				{
					num = 0;
					num2 = 0L;
					num3 = 0L;
				}
			}
			else
			{
				num = 0;
				num2 = 0L;
				num3 = 0L;
			}
			(int, long, long) tuple = default;
			return (maxCount: num, maxStartTicks: num2, maxEndTicks: num3);
		}

		public void RecalculateComboCountValidation(int minCombo)
		{
			RemoveInvalidPlacementsByTypes(InvalidPlacementType.ComboCountUnderflow, InvalidPlacementType.ComboCountOverflow);
			if (NoteList != null)
			{
				NoteAndComboCountInfo noteAndComboCountInfo = NoteAndComboCountInfo.Calculate(this);
				int comboCountMaximum = global::Sekai.ClientConfig.MusicScoreMaker.ComboCountMaximum;
				if (noteAndComboCountInfo.TotalComboCount < minCombo || noteAndComboCountInfo.TotalComboCount > comboCountMaximum)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
					long ticks = ((list.Count < 1) ? 0L : ((list[0] != null) ? NoteList[0].ticks : 0L));
					InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
					invalidPlacementInfo.Ticks = ticks;
					invalidPlacementInfo.EndTicks = 0L;
					invalidPlacementInfo.OverlapLaneStart = 0;
					invalidPlacementInfo.OverlapLaneEnd = 0;
					invalidPlacementInfo.Type = ((noteAndComboCountInfo.TotalComboCount >= minCombo) ? InvalidPlacementType.ComboCountOverflow : InvalidPlacementType.ComboCountUnderflow);
					invalidPlacementInfo.Ids = new global::System.Collections.Generic.List<int>();
					invalidPlacementInfo.ActualComboCount = noteAndComboCountInfo.TotalComboCount;
					invalidPlacementInfo.ComboCountMinimum = minCombo;
					invalidPlacementInfo.ComboCountMaximum = comboCountMaximum;
					AddInvalidPlacement(invalidPlacementInfo);
				}
			}
		}

		public void RecalculateTapNotesMinimumValidation()
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.TapNotesUnderflow);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			while (num < list.Count)
			{
				MusicScoreNoteBase musicScoreNoteBase = list[num];
				if (musicScoreNoteBase != null)
				{
					global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
					if ((uint)category <= 3u && category != global::Sekai.Live.NoteCategory.Connection)
					{
						num2++;
					}
				}
				list = NoteList;
				num++;
			}
			int tapNotesMinimumCount = global::Sekai.ClientConfig.MusicScoreMaker.TapNotesMinimumCount;
			if (num2 < tapNotesMinimumCount)
			{
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
				long ticks = ((list2.Count < 1) ? 0L : ((list2[0] != null) ? NoteList[0].ticks : 0L));
				InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
				invalidPlacementInfo.Ticks = ticks;
				invalidPlacementInfo.Type = InvalidPlacementType.TapNotesUnderflow;
				invalidPlacementInfo.ActualTapNotesCount = num2;
				invalidPlacementInfo.TapNotesMinimum = tapNotesMinimumCount;
				AddInvalidPlacement(invalidPlacementInfo);
			}
		}

		private void CollectJudgmentNoteCoveredRanges()
		{
			_judgmentNoteGapWorkRanges.Clear();
			if (!_noteIdCacheValid)
			{
				RebuildNoteIdCache();
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = _noteIdCache;
			for (int num = 0; num < list.Count; list = NoteList, num++)
			{
				MusicScoreNoteBase musicScoreNoteBase = list[num];
				if (musicScoreNoteBase == null || musicScoreNoteBase.previousConnectionId != -1)
				{
					continue;
				}
				int nextConnectionId = musicScoreNoteBase.nextConnectionId;
				global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
				long ticks;
				long item;
				if (nextConnectionId != -1)
				{
					if ((uint)(category + -9) < 3u)
					{
						continue;
					}
					ticks = musicScoreNoteBase.ticks;
					item = GetEndTicks(musicScoreNoteBase, noteIdCache);
				}
				else
				{
					if (IsExcludedCategory(category))
					{
						continue;
					}
					ticks = musicScoreNoteBase.ticks;
					item = ticks;
				}
				global::System.Collections.Generic.List<(long, long)> judgmentNoteGapWorkRanges = _judgmentNoteGapWorkRanges;
				(long, long) tuple = default;
				judgmentNoteGapWorkRanges.Add((ticks, item));
			}
		}

		private static void MergeOverlappingRanges(global::System.Collections.Generic.List<(long start, long end)> ranges)
		{
			if (ranges.Count < 2)
			{
				return;
			}
			ranges.Sort(((long start, long end) a, (long start, long end) b) => ((long)a.start).CompareTo(b.start));
			int count = ranges.Count;
			int num;
			if (count >= 2)
			{
				num = 0;
				int num2 = 1;
				while (true)
				{
					(long, long) tuple = ranges[num];
					(long, long) value = ranges[num2];
					int num3;
					if (value.Item1 > tuple.Item2)
					{
						num3 = num + 1;
						num++;
					}
					else
					{
						if (value.Item2 <= tuple.Item2)
						{
							goto IL_01c6;
						}
						(long, long) tuple2 = default;
						value = (tuple.Item1, value.Item2);
						num3 = num;
					}
					ranges[num] = value;
					num = num3;
					IL_01c6:
					count = ranges.Count;
					if (num2 + 1 >= count)
					{
						break;
					}
					num2++;
				}
			}
			else
			{
				num = 0;
			}
			ranges.RemoveRange(num + 1, count + ~num);
		}

		private static int CountTicksInRange(global::System.Collections.Generic.List<long> sortedTicks, int count, long startTicks, long endTicks)
		{
			int num7;
			if (count >= 1)
			{
				int num = 0;
				int num2 = count;
				int num4;
				long num5;
				while (true)
				{
					int num3 = (int)((uint)(num + num2) >> 1 << 1) >> 1;
					num4 = num3 + 1;
					num5 = sortedTicks[num3];
					if (((num5 < startTicks) ? num4 : num) >= ((num5 >= startTicks) ? num3 : num2))
					{
						break;
					}
					int num6 = ((num5 < startTicks) ? num4 : num);
					num2 = ((num5 >= startTicks) ? num3 : num2);
					num = num6;
				}
				num7 = ((num5 < startTicks) ? num4 : num);
			}
			else
			{
				num7 = 0;
			}
			if (num7 < count)
			{
				int num8 = num7;
				int num9 = count;
				int num11;
				long num12;
				while (true)
				{
					int num10 = (int)((uint)(num8 + num9) >> 1 << 1) >> 1;
					num11 = num10 + 1;
					num12 = sortedTicks[num10];
					if (((num12 < endTicks) ? num11 : num8) >= ((num12 >= endTicks) ? num10 : num9))
					{
						break;
					}
					int num13 = ((num12 < endTicks) ? num11 : num8);
					num9 = ((num12 >= endTicks) ? num10 : num9);
					num8 = num13;
				}
				return ((num12 < endTicks) ? num11 : num8) - num7;
			}
			return num7 - num7;
		}

		private void AddGapPlacementsFromMergedRanges(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float startCheckSec, float endCheckSec, long startCheckTicks, long endCheckTicks)
		{
			float judgmentNoteGapThresholdSec = global::Sekai.ClientConfig.MusicScoreMaker.JudgmentNoteGapThresholdSec;
			global::System.Collections.Generic.List<(long, long)> judgmentNoteGapWorkRanges = _judgmentNoteGapWorkRanges;
			int count = judgmentNoteGapWorkRanges.Count;
			InvalidPlacementInfo invalidPlacementInfo2;
			float gapActualSec;
			if (count != 0)
			{
				float num2;
				long ticks;
				if (count >= 1)
				{
					int num = 0;
					num2 = startCheckSec;
					ticks = startCheckTicks;
					while (true)
					{
						float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(judgmentNoteGapWorkRanges[num].Item1, musicScoreInfoArray);
						float timeFromTicks2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(judgmentNoteGapWorkRanges[num].Item2, musicScoreInfoArray);
						if (!(timeFromTicks > endCheckSec) && !(timeFromTicks2 < startCheckSec))
						{
							if (timeFromTicks - num2 >= judgmentNoteGapThresholdSec)
							{
								InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
								invalidPlacementInfo.Type = InvalidPlacementType.JudgmentNoteGap;
								invalidPlacementInfo.Ticks = ticks;
								invalidPlacementInfo.EndTicks = judgmentNoteGapWorkRanges[num].Item1;
								invalidPlacementInfo.OverlapLaneStart = 0;
								invalidPlacementInfo.OverlapLaneEnd = 0;
								invalidPlacementInfo.Ids = EmptyNoteIdsForGap;
								invalidPlacementInfo.GapThresholdSec = judgmentNoteGapThresholdSec;
								invalidPlacementInfo.GapActualSec = timeFromTicks - num2;
								AddInvalidPlacement(invalidPlacementInfo);
							}
							float num3 = global::System.Math.Min(timeFromTicks2, endCheckSec);
							if (num3 > num2)
							{
								ticks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime(num3, MusicScoreEventDataList);
								num2 = num3;
							}
						}
						if (num + 1 >= judgmentNoteGapWorkRanges.Count)
						{
							break;
						}
						num++;
					}
				}
				else
				{
					num2 = startCheckSec;
					ticks = startCheckTicks;
				}
				if (!(endCheckSec - num2 >= judgmentNoteGapThresholdSec))
				{
					return;
				}
				invalidPlacementInfo2 = new InvalidPlacementInfo();
				invalidPlacementInfo2.OverlapLaneStart = 0;
				invalidPlacementInfo2.OverlapLaneEnd = 0;
				invalidPlacementInfo2.Ticks = ticks;
				invalidPlacementInfo2.EndTicks = endCheckTicks;
				invalidPlacementInfo2.Ids = EmptyNoteIdsForGap;
				invalidPlacementInfo2.Type = InvalidPlacementType.JudgmentNoteGap;
				invalidPlacementInfo2.GapThresholdSec = judgmentNoteGapThresholdSec;
				gapActualSec = endCheckSec - num2;
			}
			else
			{
				invalidPlacementInfo2 = new InvalidPlacementInfo();
				invalidPlacementInfo2.Ticks = startCheckTicks;
				invalidPlacementInfo2.EndTicks = endCheckTicks;
				invalidPlacementInfo2.Type = InvalidPlacementType.JudgmentNoteGap;
				invalidPlacementInfo2.OverlapLaneStart = 0;
				invalidPlacementInfo2.OverlapLaneEnd = 0;
				invalidPlacementInfo2.Ids = EmptyNoteIdsForGap;
				invalidPlacementInfo2.GapThresholdSec = judgmentNoteGapThresholdSec;
				gapActualSec = endCheckSec - startCheckSec;
			}
			invalidPlacementInfo2.GapActualSec = gapActualSec;
			AddInvalidPlacement(invalidPlacementInfo2);
		}

		public void UpdateExistingJudgmentNoteGapPlacements(float scoreLengthSec)
		{
			if (InvalidPlacements == null || MusicScoreEventDataList == null || NoteList == null || !HasInvalidPlacementOfType(InvalidPlacementType.JudgmentNoteGap))
			{
				return;
			}
			global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(MusicScoreEventDataList);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> updateExistingGapWorkList = _updateExistingGapWorkList;
			int count = updateExistingGapWorkList.Count;
			updateExistingGapWorkList.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> list = InvalidPlacements;
			for (int num = 0; num < list.Count; num++)
			{
				InvalidPlacementInfo invalidPlacementInfo = list[num];
				if (invalidPlacementInfo.Type == InvalidPlacementType.JudgmentNoteGap)
				{
					_judgmentNoteGapWorkRanges.Clear();
					long num2 = invalidPlacementInfo.Ticks;
					long endTicks = invalidPlacementInfo.EndTicks;
					if (!_noteIdCacheValid)
					{
						RebuildNoteIdCache();
					}
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = _noteIdCache;
					for (int num3 = 0; num3 < list2.Count; list2 = NoteList, num3++)
					{
						MusicScoreNoteBase musicScoreNoteBase = list2[num3];
						if (musicScoreNoteBase == null || musicScoreNoteBase.previousConnectionId != -1)
						{
							continue;
						}
						int nextConnectionId = musicScoreNoteBase.nextConnectionId;
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
						long num4;
						long num5;
						if (nextConnectionId != -1)
						{
							if ((uint)(category + -9) < 3u)
							{
								continue;
							}
							num4 = GetStartNote(musicScoreNoteBase, noteIdCache).ticks;
							num5 = GetEndTicks(musicScoreNoteBase, noteIdCache);
						}
						else
						{
							if (IsExcludedCategory(category))
							{
								continue;
							}
							num5 = musicScoreNoteBase.ticks;
							num4 = num5;
						}
						if (num5 >= num2 && num4 <= endTicks)
						{
							long num6 = global::System.Math.Max(num4, num2);
							long num7 = global::System.Math.Min(num5, endTicks);
							if (num6 <= num7)
							{
								global::System.Collections.Generic.List<(long, long)> judgmentNoteGapWorkRanges = _judgmentNoteGapWorkRanges;
								(long, long) tuple = default;
								judgmentNoteGapWorkRanges.Add((num6, num7));
							}
						}
					}
					MergeOverlappingRanges(_judgmentNoteGapWorkRanges);
					float judgmentNoteGapThresholdSec = global::Sekai.ClientConfig.MusicScoreMaker.JudgmentNoteGapThresholdSec;
					global::System.Collections.Generic.List<(long, long)> judgmentNoteGapWorkRanges2 = _judgmentNoteGapWorkRanges;
					int num8 = 0;
					while (num8 < judgmentNoteGapWorkRanges2.Count)
					{
						(long, long) tuple2 = judgmentNoteGapWorkRanges2[num8];
						float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num2, musicScoreInfoArray);
						float timeFromTicks2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(tuple2.Item1, musicScoreInfoArray);
						if (timeFromTicks2 - timeFromTicks >= judgmentNoteGapThresholdSec)
						{
							global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> updateExistingGapWorkList2 = _updateExistingGapWorkList;
							InvalidPlacementInfo invalidPlacementInfo2 = new InvalidPlacementInfo();
							invalidPlacementInfo2.Ticks = num2;
							invalidPlacementInfo2.EndTicks = tuple2.Item1;
							invalidPlacementInfo2.OverlapLaneStart = 0;
							invalidPlacementInfo2.OverlapLaneEnd = 0;
							invalidPlacementInfo2.Ids = EmptyNoteIdsForGap;
							invalidPlacementInfo2.Type = InvalidPlacementType.JudgmentNoteGap;
							invalidPlacementInfo2.GapThresholdSec = judgmentNoteGapThresholdSec;
							invalidPlacementInfo2.GapActualSec = timeFromTicks2 - timeFromTicks;
							updateExistingGapWorkList2.Add(invalidPlacementInfo2);
						}
						judgmentNoteGapWorkRanges2 = _judgmentNoteGapWorkRanges;
						if (judgmentNoteGapWorkRanges2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						int num9 = num8 + 1;
						num2 = tuple2.Item2;
						num8 = num9;
					}
					float timeFromTicks3 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num2, musicScoreInfoArray);
					float timeFromTicks4 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(endTicks, musicScoreInfoArray);
					if (timeFromTicks4 - timeFromTicks3 >= judgmentNoteGapThresholdSec)
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> updateExistingGapWorkList3 = _updateExistingGapWorkList;
						InvalidPlacementInfo invalidPlacementInfo3 = new InvalidPlacementInfo();
						invalidPlacementInfo3.Ticks = num2;
						invalidPlacementInfo3.EndTicks = endTicks;
						invalidPlacementInfo3.OverlapLaneStart = 0;
						invalidPlacementInfo3.OverlapLaneEnd = 0;
						invalidPlacementInfo3.Ids = EmptyNoteIdsForGap;
						invalidPlacementInfo3.Type = InvalidPlacementType.JudgmentNoteGap;
						invalidPlacementInfo3.GapThresholdSec = judgmentNoteGapThresholdSec;
						invalidPlacementInfo3.GapActualSec = timeFromTicks4 - timeFromTicks3;
						updateExistingGapWorkList3.Add(invalidPlacementInfo3);
					}
				}
				list = InvalidPlacements;
			}
			RemoveInvalidPlacementsByType(InvalidPlacementType.JudgmentNoteGap);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.InvalidPlacementInfo> updateExistingGapWorkList4 = _updateExistingGapWorkList;
			for (int num10 = 0; num10 < updateExistingGapWorkList4.Count; num10++)
			{
				AddInvalidPlacement(updateExistingGapWorkList4[num10]);
				updateExistingGapWorkList4 = _updateExistingGapWorkList;
			}
		}

		public void RecalculateInvalidTimeSignaturePlacements()
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.TimeSignatureOffset);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null || list.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list2 = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
			foreach (MusicScoreEventData item in MusicScoreEventDataList)
			{
				if (item.eventType == MusicScoreEventType.TimeSignature)
				{
					list2.Add(item);
				}
			}
			if (list2.Count == 0)
			{
				return;
			}
			foreach (MusicScoreEventData item2 in list2)
			{
				MusicScoreEventData eventData = item2;
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list3 = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>(MusicScoreEventDataList);
				int num = list3.RemoveAll((MusicScoreEventData e) =>
				{
					MusicScoreEventData musicScoreEventData = eventData;
					return e.id == musicScoreEventData.id;
				});
				long num2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.SnapToBarStartPhysical(eventData.ticks, list3);
				if (eventData.ticks != num2)
				{
					InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
					invalidPlacementInfo.Type = InvalidPlacementType.TimeSignatureOffset;
					global::System.Collections.Generic.List<int> list4 = new global::System.Collections.Generic.List<int>();
					list4.Add(eventData.id);
					invalidPlacementInfo.Ids = list4;
					long ticks = eventData.ticks;
					invalidPlacementInfo.CorrectBarStartTicks = num2;
					invalidPlacementInfo.Ticks = ticks;
					AddInvalidPlacement(invalidPlacementInfo);
				}
			}
		}

		public void RecalculateLongNoteMeshOverflowPlacements(float scoreLengthSec)
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.LongNoteMeshOverflow);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
			if (list2 == null || list2.Count == 0)
			{
				return;
			}
			global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(list);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = NoteList;
			int count = list3.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MusicScoreNoteBase musicScoreNoteBase = list3[num];
				if (musicScoreNoteBase != null && !musicScoreNoteBase.IsSingle)
				{
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(count);
					int num2 = 0;
					while (true)
					{
						if (NoteList[num2] != null)
						{
							MusicScoreNoteBase musicScoreNoteBase2 = NoteList[num2];
							global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = NoteList;
							dictionary[musicScoreNoteBase2.id] = list4[num2];
						}
						if (count == num2 + 1)
						{
							break;
						}
						num2++;
					}
					if (dictionary == null)
					{
						break;
					}
					global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> longNoteMeshOverflowResults = _longNoteMeshOverflowResults;
					longNoteMeshOverflowResults.Clear();
					DetectLongNoteMeshOverflow(musicScoreInfoArray, dictionary, 0.35f, scoreLengthSec, MeshOverflowSpeedType.Fastest, longNoteMeshOverflowResults);
					DetectLongNoteMeshOverflow(musicScoreInfoArray, dictionary, 4f, scoreLengthSec, MeshOverflowSpeedType.Slowest, _longNoteMeshOverflowResults);
					global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> longNoteMeshOverflowResults2 = _longNoteMeshOverflowResults;
					if (longNoteMeshOverflowResults2.Count == 0)
					{
						break;
					}
					longNoteMeshOverflowResults2.Sort(((long startTicks, long endTicks, int maxMesh, MeshOverflowSpeedType speedType) a, (long startTicks, long endTicks, int maxMesh, MeshOverflowSpeedType speedType) b) => ((long)a.startTicks).CompareTo(b.startTicks));
					(long, long, int, MeshOverflowSpeedType) tuple = _longNoteMeshOverflowResults[0];
					global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> longNoteMeshOverflowResults3 = _longNoteMeshOverflowResults;
					long item = tuple.Item2;
					long item2 = tuple.Item1;
					int item3 = tuple.Item3;
					MeshOverflowSpeedType meshOverflowSpeedType = tuple.Item4;
					int num3 = item3;
					long startTicks = item2;
					long num4 = item;
					for (int num5 = 1; num5 < longNoteMeshOverflowResults3.Count; num5++)
					{
						(long, long, int, MeshOverflowSpeedType) tuple2 = longNoteMeshOverflowResults3[num5];
						if (tuple2.Item1 > num4)
						{
							AddLongNoteMeshOverflowPlacement(startTicks, num4, num3, meshOverflowSpeedType);
							long item4 = tuple2.Item2;
							long item5 = tuple2.Item1;
							int item6 = tuple2.Item3;
							meshOverflowSpeedType = tuple2.Item4;
							num3 = item6;
							startTicks = item5;
							num4 = item4;
						}
						else
						{
							num4 = global::System.Math.Max(num4, tuple2.Item2);
							num3 = global::System.Math.Max(num3, tuple2.Item3);
							meshOverflowSpeedType = tuple2.Item4 | meshOverflowSpeedType;
						}
						longNoteMeshOverflowResults3 = _longNoteMeshOverflowResults;
					}
					AddLongNoteMeshOverflowPlacement(startTicks, num4, num3, meshOverflowSpeedType);
					break;
				}
				if (count == num + 1)
				{
					break;
				}
				list3 = NoteList;
				num++;
			}
		}

		private void DetectLongNoteMeshOverflow(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById, float displayTime, float scoreLengthSec, MeshOverflowSpeedType speedType, global::System.Collections.Generic.List<(long startTicks, long endTicks, int maxMesh, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType speedType)> results)
		{
			_longNoteMeshWorkSegments.Clear();
			CollectLongNoteSegments(musicScoreInfoArray, displayTime, scoreLengthSec, noteById);
			global::System.Collections.Generic.List<(float, float, long, long, float)> longNoteMeshWorkSegments = _longNoteMeshWorkSegments;
			if (longNoteMeshWorkSegments.Count == 0)
			{
				return;
			}
			longNoteMeshWorkSegments.Sort(((float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime) a, (float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime) b) => ((float)a.segStartTime).CompareTo(b.segStartTime));
			global::System.Collections.Generic.List<(float, float, long, long, float)> longNoteMeshWorkSegments2 = _longNoteMeshWorkSegments;
			int num = 0;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			while (num < longNoteMeshWorkSegments2.Count)
			{
				(float, float, long, long, float) tuple = longNoteMeshWorkSegments2[num];
				longNoteMeshWorkSegments2 = _longNoteMeshWorkSegments;
				if (longNoteMeshWorkSegments2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = num + 1;
				float num5 = tuple.Item1 - tuple.Item5;
				float num6 = 0f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				float num15;
				if (((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 > num6)) ? num6 : num7)))))) < num2)
				{
					float num10 = tuple.Item1 - tuple.Item5;
					float num11 = 0f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = num2;
				}
				num3 = ((!(tuple.Item2 > num3)) ? num3 : tuple.Item2);
				num2 = num15;
				num = num4;
			}
			float num16 = num2;
			float num17 = 0f;
			float num18 = num16;
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			if (((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18)))))) >= ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3))
			{
				return;
			}
			float num21 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
			float num22 = num2;
			float num23 = 0f;
			float num24 = num22;
			uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
			int num27;
			if ((float)global::System.Math.Ceiling((num21 - ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24))))))) / (1f / 60f)) == float.PositiveInfinity)
			{
				num27 = -2147483647;
			}
			else
			{
				float num28 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
				float num29 = num2;
				float num30 = 0f;
				float num31 = num29;
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				float num34 = (float)global::System.Math.Ceiling((num28 - ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 & num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 > num30)) ? num30 : num31))))))) / (1f / 60f));
				num27 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0) + 1;
			}
			if (num27 < 1)
			{
				return;
			}
			int num35 = 0;
			bool flag = false;
			long item = 0L;
			int num36 = 0;
			int num37 = 0;
			int num44;
			int num158;
			while (true)
			{
				global::System.Collections.Generic.List<(float, float, long, long, float)> longNoteMeshWorkSegments3 = _longNoteMeshWorkSegments;
				while (num37 < longNoteMeshWorkSegments3.Count)
				{
					float item2 = longNoteMeshWorkSegments3[num37].Item2;
					float num38 = num2;
					float num39 = 0f;
					float num40 = num38;
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					if (item2 < ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 > num39)) ? num39 : num40)))))) + (float)num35 * (1f / 60f))
					{
						longNoteMeshWorkSegments3 = _longNoteMeshWorkSegments;
						num37++;
						continue;
					}
					longNoteMeshWorkSegments3 = _longNoteMeshWorkSegments;
					break;
				}
				int num43 = num37;
				num44 = 0;
				long num45 = 0L;
				bool flag2 = false;
				while (num43 < longNoteMeshWorkSegments3.Count)
				{
					(float, float, long, long, float) tuple2 = longNoteMeshWorkSegments3[num43];
					float num46 = tuple2.Item1 - tuple2.Item5;
					float num47 = num2;
					float num48 = 0f;
					float num49 = num47;
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
					if (num46 > ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 & num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 > num48)) ? num48 : num49)))))) + (float)num35 * (1f / 60f))
					{
						break;
					}
					float item3 = tuple2.Item2;
					float num52 = num2;
					float num53 = 0f;
					float num54 = num52;
					uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
					uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
					if (!(item3 < ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 & num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 > num53)) ? num53 : num54)))))) + (float)num35 * (1f / 60f)))
					{
						float num57 = num2;
						float num58 = 0f;
						float num59 = num57;
						uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
						uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
						float num72;
						if (!((((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 > num58)) ? num58 : num59)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
						{
							float num62 = num2;
							float num63 = 0f;
							float num64 = num62;
							uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
							uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
							float num67 = (((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 & num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 > num63)) ? num63 : num64)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
							float num68 = 1f;
							float num69 = num67;
							uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
							uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
							num72 = ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : ((!(num69 < num68)) ? num68 : num69))))));
						}
						else
						{
							num72 = 0f;
						}
						float num73 = num2;
						float num74 = 0f;
						float num75 = num73;
						uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
						uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
						float num88;
						if (!((((num75 == num74) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 & num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(num75 > num74)) ? num74 : num75)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
						{
							float num78 = num2;
							float num79 = 0f;
							float num80 = num78;
							uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
							uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
							float num83 = (((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 & num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 > num79)) ? num79 : num80)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
							float num84 = 1f;
							float num85 = num83;
							uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
							uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
							num88 = ((num85 == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(num85 < num84)) ? num84 : num85))))));
						}
						else
						{
							num88 = 0f;
						}
						if (!(num72 - num88 <= 0f))
						{
							int longNoteMeshSplitCount = LongNoteMeshSplitCount;
							float num89 = num2;
							float num90 = 0f;
							float num91 = num89;
							uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num91);
							uint num93 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
							float num104;
							if (!((((num91 == num90) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 & num93)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : ((!(num91 > num90)) ? num90 : num91)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
							{
								float num94 = num2;
								float num95 = 0f;
								float num96 = num94;
								uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
								uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
								float num99 = (((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 & num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 > num95)) ? num95 : num96)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
								float num100 = 1f;
								float num101 = num99;
								uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
								uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
								num104 = ((num101 == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | num103)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : ((!(num101 < num100)) ? num100 : num101))))));
							}
							else
							{
								num104 = 0f;
							}
							float num105 = num2;
							float num106 = 0f;
							float num107 = num105;
							uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
							uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
							float num120;
							if (!((((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 & num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : ((!(num107 > num106)) ? num106 : num107)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
							{
								float num110 = num2;
								float num111 = 0f;
								float num112 = num110;
								uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
								uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
								float num115 = (((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 & num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : ((!(num112 > num111)) ? num111 : num112)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
								float num116 = 1f;
								float num117 = num115;
								uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
								uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
								num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
							}
							else
							{
								num120 = 0f;
							}
							int num121;
							if ((float)global::System.Math.Ceiling((num104 - num120) * (float)longNoteMeshSplitCount) == float.PositiveInfinity)
							{
								num121 = int.MinValue;
							}
							else
							{
								float num122 = num2;
								float num123 = 0f;
								float num124 = num122;
								uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
								uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
								float num137;
								if (!((((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 & num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : ((!(num124 > num123)) ? num123 : num124)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
								{
									float num127 = num2;
									float num128 = 0f;
									float num129 = num127;
									uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
									uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
									float num132 = (((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 & num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 > num128)) ? num128 : num129)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
									float num133 = 1f;
									float num134 = num132;
									uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
									uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
									num137 = ((num134 == num133) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | num136)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : ((!(num134 < num133)) ? num133 : num134))))));
								}
								else
								{
									num137 = 0f;
								}
								float num138 = num2;
								float num139 = 0f;
								float num140 = num138;
								uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num140);
								uint num142 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
								float num153;
								if (!((((num140 == num139) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 & num142)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040 && (num142 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : ((!(num140 > num139)) ? num139 : num140)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
								{
									float num143 = num2;
									float num144 = 0f;
									float num145 = num143;
									uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
									uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
									float num148 = (((num145 == num144) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 & num147)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : ((!(num145 > num144)) ? num144 : num145)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
									float num149 = 1f;
									float num150 = num148;
									uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
									uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
									num153 = ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 < num149)) ? num149 : num150))))));
								}
								else
								{
									num153 = 0f;
								}
								float num154 = (float)global::System.Math.Ceiling((num137 - num153) * (float)longNoteMeshSplitCount);
								num121 = ((num154 == num154) ? ((!(num154 < 2.1474836E+09f)) ? int.MaxValue : ((num154 > -2.1474836E+09f) ? ((int)num154) : int.MinValue)) : 0);
							}
							int num155 = num121 + num44;
							long num156 = ((!flag2) ? tuple2.Item3 : num45);
							flag2 = true;
							num45 = num156;
							num44 = num155;
						}
					}
					longNoteMeshWorkSegments3 = _longNoteMeshWorkSegments;
					num43++;
				}
				if (num44 > LongNoteMeshOverflowThreshold)
				{
					if (flag)
					{
						int num157 = ((num44 <= num36) ? num36 : num44);
						flag = true;
						num44 = num157;
						num158 = 1;
					}
					else
					{
						num158 = 1;
						item = num45;
						flag = true;
					}
				}
				else
				{
					if (flag)
					{
						(long, long, int, MeshOverflowSpeedType) tuple3 = default;
						results.Add((item, num45, num36, speedType));
					}
					num158 = 0;
					num44 = num36;
					flag = false;
				}
				int num159 = num35 + 1;
				float num160 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
				float num161 = num2;
				float num162 = 0f;
				float num163 = num161;
				uint num164 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
				uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num162);
				int num166;
				if ((float)global::System.Math.Ceiling((num160 - ((num163 == num162) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 & num165)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : ((!(num163 > num162)) ? num162 : num163))))))) / (1f / 60f)) == float.PositiveInfinity)
				{
					num166 = -2147483647;
				}
				else
				{
					float num167 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
					float num168 = num2;
					float num169 = 0f;
					float num170 = num168;
					uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num170);
					uint num172 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
					float num173 = (float)global::System.Math.Ceiling((num167 - ((num170 == num169) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 & num172)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040 && (num172 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : ((!(num170 > num169)) ? num169 : num170))))))) / (1f / 60f));
					num166 = ((num173 == num173) ? ((!(num173 < 2.1474836E+09f)) ? int.MaxValue : ((num173 > -2.1474836E+09f) ? ((int)num173) : int.MinValue)) : 0) + 1;
				}
				if (num159 == num166)
				{
					break;
				}
				num35++;
				num36 = num44;
			}
			if (num158 != 0)
			{
				global::System.Collections.Generic.List<(float, float, long, long, float)> longNoteMeshWorkSegments4 = _longNoteMeshWorkSegments;
				(float, float, long, long, float) tuple4 = longNoteMeshWorkSegments4[longNoteMeshWorkSegments4.Count + -1];
				(long, long, int, MeshOverflowSpeedType) tuple5 = default;
				results.Add((item, tuple4.Item4, num44, speedType));
			}
		}

		private void AddLongNoteMeshOverflowPlacement(long startTicks, long endTicks, int maxMeshCount, MeshOverflowSpeedType speedType)
		{
			InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
			invalidPlacementInfo.Ticks = startTicks;
			invalidPlacementInfo.EndTicks = endTicks;
			invalidPlacementInfo.Type = InvalidPlacementType.LongNoteMeshOverflow;
			invalidPlacementInfo.EstimatedMeshCount = maxMeshCount;
			invalidPlacementInfo.MeshPoolLimit = LongNoteMeshOverflowThreshold;
			invalidPlacementInfo.OverflowSpeedType = speedType;
			invalidPlacementInfo.Ids = new global::System.Collections.Generic.List<int>();
			AddInvalidPlacement(invalidPlacementInfo);
		}

		private void CollectLongNoteSegments(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, float scoreLengthSec, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MusicScoreNoteBase musicScoreNoteBase = list[num];
				if (musicScoreNoteBase != null && musicScoreNoteBase.IsConnectedFirst && (uint)(musicScoreNoteBase.category + -9) >= 3u)
				{
					while (true)
					{
						int nextConnectionId = musicScoreNoteBase.nextConnectionId;
						if (nextConnectionId == -1 || !noteById.TryGetValue(nextConnectionId, out var value))
						{
							break;
						}
						MusicScoreNoteBase musicScoreNoteBase2;
						if (!value.isSkip)
						{
							musicScoreNoteBase2 = value;
						}
						else
						{
							int nextConnectionId2 = value.nextConnectionId;
							if (nextConnectionId2 == -1)
							{
								break;
							}
							MusicScoreNoteBase value2;
							while (noteById.TryGetValue(nextConnectionId2, out value2))
							{
								if (!value2.isSkip)
								{
									musicScoreNoteBase2 = value2;
									goto IL_020b;
								}
								nextConnectionId2 = value2.nextConnectionId;
								if (nextConnectionId2 != -1)
								{
									continue;
								}
								break;
							}
							break;
						}
						IL_020b:
						float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(musicScoreNoteBase.ticks, musicScoreInfoArray);
						float timeFromTicks2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(musicScoreNoteBase2.ticks, musicScoreInfoArray);
						float minHighSpeedRatioInRange = GetMinHighSpeedRatioInRange(musicScoreInfoArray, timeFromTicks - baseDisplayTime, timeFromTicks2);
						float speedRatio = musicScoreNoteBase.speedRatio;
						float speedRatio2 = musicScoreNoteBase2.speedRatio;
						long ticks = musicScoreNoteBase.ticks;
						long ticks2 = musicScoreNoteBase2.ticks;
						global::System.Collections.Generic.List<(float, float, long, long, float)> longNoteMeshWorkSegments = _longNoteMeshWorkSegments;
						(float, float, long, long, float) item = default;
						item = (timeFromTicks, timeFromTicks2, ticks, ticks2, (!(baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio <= 0f) ? 1f : speedRatio) > baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio2 <= 0f) ? 1f : speedRatio2))) ? (baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio2 <= 0f) ? 1f : speedRatio2)) : (baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio <= 0f) ? 1f : speedRatio)));
						longNoteMeshWorkSegments.Add(item);
						if (musicScoreNoteBase2 == null)
						{
							break;
						}
						musicScoreNoteBase = musicScoreNoteBase2;
					}
				}
				if (num + 1 == count)
				{
					break;
				}
				list = NoteList;
				num++;
			}
		}

		public void RecalculateGuideMeshOverflowPlacements(float scoreLengthSec)
		{
			RemoveInvalidPlacementsByType(InvalidPlacementType.GuideMeshOverflow);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
			if (list2 == null || list2.Count == 0)
			{
				return;
			}
			global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(list);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = NoteList;
			int count = list3.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> dictionary = null;
			bool flag = false;
			while (true)
			{
				MusicScoreNoteBase musicScoreNoteBase = list3[num];
				if (musicScoreNoteBase != null && !musicScoreNoteBase.IsSingle)
				{
					if (musicScoreNoteBase.IsConnectedFirst)
					{
						global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
						flag = flag || (uint)(category + -9) < 3u;
					}
					if (dictionary == null)
					{
						dictionary = new global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>(count);
						int num2 = 0;
						while (true)
						{
							if (NoteList[num2] != null)
							{
								MusicScoreNoteBase musicScoreNoteBase2 = NoteList[num2];
								global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list4 = NoteList;
								dictionary[musicScoreNoteBase2.id] = list4[num2];
							}
							if (count == num2 + 1)
							{
								break;
							}
							num2++;
						}
					}
				}
				if (num + 1 == count)
				{
					break;
				}
				list3 = NoteList;
				num++;
			}
			if (dictionary == null || !flag)
			{
				return;
			}
			global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> guideMeshOverflowResults = _guideMeshOverflowResults;
			guideMeshOverflowResults.Clear();
			DetectGuideMeshOverflow(musicScoreInfoArray, dictionary, 0.35f, scoreLengthSec, MeshOverflowSpeedType.Fastest, guideMeshOverflowResults);
			DetectGuideMeshOverflow(musicScoreInfoArray, dictionary, 4f, scoreLengthSec, MeshOverflowSpeedType.Slowest, _guideMeshOverflowResults);
			global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> guideMeshOverflowResults2 = _guideMeshOverflowResults;
			if (guideMeshOverflowResults2.Count == 0)
			{
				return;
			}
			guideMeshOverflowResults2.Sort(((long startTicks, long endTicks, int maxMesh, MeshOverflowSpeedType speedType) a, (long startTicks, long endTicks, int maxMesh, MeshOverflowSpeedType speedType) b) => ((long)a.startTicks).CompareTo(b.startTicks));
			(long, long, int, MeshOverflowSpeedType) tuple = _guideMeshOverflowResults[0];
			global::System.Collections.Generic.List<(long, long, int, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType)> guideMeshOverflowResults3 = _guideMeshOverflowResults;
			long item = tuple.Item2;
			long item2 = tuple.Item1;
			int item3 = tuple.Item3;
			MeshOverflowSpeedType meshOverflowSpeedType = tuple.Item4;
			int num3 = item3;
			long startTicks = item2;
			long num4 = item;
			for (int num5 = 1; num5 < guideMeshOverflowResults3.Count; num5++)
			{
				(long, long, int, MeshOverflowSpeedType) tuple2 = guideMeshOverflowResults3[num5];
				if (tuple2.Item1 > num4)
				{
					AddGuideMeshOverflowPlacement(startTicks, num4, num3, meshOverflowSpeedType);
					long item4 = tuple2.Item2;
					long item5 = tuple2.Item1;
					int item6 = tuple2.Item3;
					meshOverflowSpeedType = tuple2.Item4;
					num3 = item6;
					startTicks = item5;
					num4 = item4;
				}
				else
				{
					num4 = global::System.Math.Max(num4, tuple2.Item2);
					num3 = global::System.Math.Max(num3, tuple2.Item3);
					meshOverflowSpeedType = tuple2.Item4 | meshOverflowSpeedType;
				}
				guideMeshOverflowResults3 = _guideMeshOverflowResults;
			}
			AddGuideMeshOverflowPlacement(startTicks, num4, num3, meshOverflowSpeedType);
		}

		private void DetectGuideMeshOverflow(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById, float displayTime, float scoreLengthSec, MeshOverflowSpeedType speedType, global::System.Collections.Generic.List<(long startTicks, long endTicks, int maxMesh, global::Sekai.MusicScoreMaker.Ingame.Models.MeshOverflowSpeedType speedType)> results)
		{
			_guideMeshWorkSegments.Clear();
			CollectGuideSegments(musicScoreInfoArray, displayTime, scoreLengthSec, noteById);
			global::System.Collections.Generic.List<(float, float, long, long, float)> guideMeshWorkSegments = _guideMeshWorkSegments;
			if (guideMeshWorkSegments.Count == 0)
			{
				return;
			}
			guideMeshWorkSegments.Sort(((float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime) a, (float segStartTime, float segEndTime, long startTicks, long endTicks, float displayTime) b) => ((float)a.segStartTime).CompareTo(b.segStartTime));
			global::System.Collections.Generic.List<(float, float, long, long, float)> guideMeshWorkSegments2 = _guideMeshWorkSegments;
			int num = 0;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			while (num < guideMeshWorkSegments2.Count)
			{
				(float, float, long, long, float) tuple = guideMeshWorkSegments2[num];
				guideMeshWorkSegments2 = _guideMeshWorkSegments;
				if (guideMeshWorkSegments2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				int num4 = num + 1;
				float num5 = tuple.Item1 - tuple.Item5;
				float num6 = 0f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				float num15;
				if (((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 > num6)) ? num6 : num7)))))) < num2)
				{
					float num10 = tuple.Item1 - tuple.Item5;
					float num11 = 0f;
					float num12 = num10;
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
					uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					num15 = ((num12 == num11) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 & num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(num12 > num11)) ? num11 : num12))))));
				}
				else
				{
					num15 = num2;
				}
				num3 = ((!(tuple.Item2 > num3)) ? num3 : tuple.Item2);
				num2 = num15;
				num = num4;
			}
			float num16 = num2;
			float num17 = 0f;
			float num18 = num16;
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
			uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			if (((num18 == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 & num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(num18 > num17)) ? num17 : num18)))))) >= ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3))
			{
				return;
			}
			float num21 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
			float num22 = num2;
			float num23 = 0f;
			float num24 = num22;
			uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num23);
			int num27;
			if ((float)global::System.Math.Ceiling((num21 - ((num24 == num23) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(num24 > num23)) ? num23 : num24))))))) / (1f / 60f)) == float.PositiveInfinity)
			{
				num27 = -2147483647;
			}
			else
			{
				float num28 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
				float num29 = num2;
				float num30 = 0f;
				float num31 = num29;
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
				float num34 = (float)global::System.Math.Ceiling((num28 - ((num31 == num30) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 & num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(num31 > num30)) ? num30 : num31))))))) / (1f / 60f));
				num27 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0) + 1;
			}
			if (num27 < 1)
			{
				return;
			}
			int num35 = 0;
			bool flag = false;
			long item = 0L;
			int num36 = 0;
			int num37 = 0;
			int num44;
			int num158;
			while (true)
			{
				global::System.Collections.Generic.List<(float, float, long, long, float)> guideMeshWorkSegments3 = _guideMeshWorkSegments;
				while (num37 < guideMeshWorkSegments3.Count)
				{
					float item2 = guideMeshWorkSegments3[num37].Item2;
					float num38 = num2;
					float num39 = 0f;
					float num40 = num38;
					uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num40);
					uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
					if (item2 < ((num40 == num39) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 & num42)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : ((!(num40 > num39)) ? num39 : num40)))))) + (float)num35 * (1f / 60f))
					{
						guideMeshWorkSegments3 = _guideMeshWorkSegments;
						num37++;
						continue;
					}
					guideMeshWorkSegments3 = _guideMeshWorkSegments;
					break;
				}
				int num43 = num37;
				num44 = 0;
				long num45 = 0L;
				bool flag2 = false;
				while (num43 < guideMeshWorkSegments3.Count)
				{
					(float, float, long, long, float) tuple2 = guideMeshWorkSegments3[num43];
					float num46 = tuple2.Item1 - tuple2.Item5;
					float num47 = num2;
					float num48 = 0f;
					float num49 = num47;
					uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
					uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
					if (num46 > ((num49 == num48) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 & num51)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : ((!(num49 > num48)) ? num48 : num49)))))) + (float)num35 * (1f / 60f))
					{
						break;
					}
					float item3 = tuple2.Item2;
					float num52 = num2;
					float num53 = 0f;
					float num54 = num52;
					uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num54);
					uint num56 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
					if (!(item3 < ((num54 == num53) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 & num56)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040 && (num56 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num56 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num56 | 0x400000)) : ((!(num54 > num53)) ? num53 : num54)))))) + (float)num35 * (1f / 60f)))
					{
						float num57 = num2;
						float num58 = 0f;
						float num59 = num57;
						uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num59);
						uint num61 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
						float num72;
						if (!((((num59 == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 & num61)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040 && (num61 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num61 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num61 | 0x400000)) : ((!(num59 > num58)) ? num58 : num59)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
						{
							float num62 = num2;
							float num63 = 0f;
							float num64 = num62;
							uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num64);
							uint num66 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
							float num67 = (((num64 == num63) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 & num66)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040 && (num66 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num66 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num66 | 0x400000)) : ((!(num64 > num63)) ? num63 : num64)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
							float num68 = 1f;
							float num69 = num67;
							uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
							uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
							num72 = ((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : ((!(num69 < num68)) ? num68 : num69))))));
						}
						else
						{
							num72 = 0f;
						}
						float num73 = num2;
						float num74 = 0f;
						float num75 = num73;
						uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num75);
						uint num77 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
						float num88;
						if (!((((num75 == num74) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 & num77)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040 && (num77 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num77 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num77 | 0x400000)) : ((!(num75 > num74)) ? num74 : num75)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
						{
							float num78 = num2;
							float num79 = 0f;
							float num80 = num78;
							uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
							uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
							float num83 = (((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 & num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 > num79)) ? num79 : num80)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
							float num84 = 1f;
							float num85 = num83;
							uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
							uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
							num88 = ((num85 == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(num85 < num84)) ? num84 : num85))))));
						}
						else
						{
							num88 = 0f;
						}
						if (!(num72 - num88 <= 0f))
						{
							int longNoteMeshSplitCount = LongNoteMeshSplitCount;
							float num89 = num2;
							float num90 = 0f;
							float num91 = num89;
							uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num91);
							uint num93 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
							float num104;
							if (!((((num91 == num90) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 & num93)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040 && (num93 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num93 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num93 | 0x400000)) : ((!(num91 > num90)) ? num90 : num91)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
							{
								float num94 = num2;
								float num95 = 0f;
								float num96 = num94;
								uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
								uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
								float num99 = (((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 & num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 > num95)) ? num95 : num96)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
								float num100 = 1f;
								float num101 = num99;
								uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
								uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
								num104 = ((num101 == num100) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | num103)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : ((!(num101 < num100)) ? num100 : num101))))));
							}
							else
							{
								num104 = 0f;
							}
							float num105 = num2;
							float num106 = 0f;
							float num107 = num105;
							uint num108 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
							uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num106);
							float num120;
							if (!((((num107 == num106) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 & num109)) : (((num108 & 0x7FFFFFFF) > 2139095040 && (num108 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num108 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num108 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : ((!(num107 > num106)) ? num106 : num107)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
							{
								float num110 = num2;
								float num111 = 0f;
								float num112 = num110;
								uint num113 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
								uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num111);
								float num115 = (((num112 == num111) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 & num114)) : (((num113 & 0x7FFFFFFF) > 2139095040 && (num113 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num113 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num113 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : ((!(num112 > num111)) ? num111 : num112)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
								float num116 = 1f;
								float num117 = num115;
								uint num118 = (uint)global::System.BitConverter.SingleToInt32Bits(num117);
								uint num119 = (uint)global::System.BitConverter.SingleToInt32Bits(num116);
								num120 = ((num117 == num116) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | num119)) : (((num118 & 0x7FFFFFFF) > 2139095040 && (num118 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040 && (num119 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : (((num118 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num118 | 0x400000)) : (((num119 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num119 | 0x400000)) : ((!(num117 < num116)) ? num116 : num117))))));
							}
							else
							{
								num120 = 0f;
							}
							int num121;
							if ((float)global::System.Math.Ceiling((num104 - num120) * (float)longNoteMeshSplitCount) == float.PositiveInfinity)
							{
								num121 = int.MinValue;
							}
							else
							{
								float num122 = num2;
								float num123 = 0f;
								float num124 = num122;
								uint num125 = (uint)global::System.BitConverter.SingleToInt32Bits(num124);
								uint num126 = (uint)global::System.BitConverter.SingleToInt32Bits(num123);
								float num137;
								if (!((((num124 == num123) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 & num126)) : (((num125 & 0x7FFFFFFF) > 2139095040 && (num125 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040 && (num126 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : (((num125 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num125 | 0x400000)) : (((num126 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num126 | 0x400000)) : ((!(num124 > num123)) ? num123 : num124)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5 < 0f))
								{
									float num127 = num2;
									float num128 = 0f;
									float num129 = num127;
									uint num130 = (uint)global::System.BitConverter.SingleToInt32Bits(num129);
									uint num131 = (uint)global::System.BitConverter.SingleToInt32Bits(num128);
									float num132 = (((num129 == num128) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 & num131)) : (((num130 & 0x7FFFFFFF) > 2139095040 && (num130 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040 && (num131 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : (((num130 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num130 | 0x400000)) : (((num131 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num131 | 0x400000)) : ((!(num129 > num128)) ? num128 : num129)))))) + (float)num35 * (1f / 60f) - tuple2.Item1 + tuple2.Item5) / tuple2.Item5;
									float num133 = 1f;
									float num134 = num132;
									uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
									uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
									num137 = ((num134 == num133) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | num136)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : ((!(num134 < num133)) ? num133 : num134))))));
								}
								else
								{
									num137 = 0f;
								}
								float num138 = num2;
								float num139 = 0f;
								float num140 = num138;
								uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num140);
								uint num142 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
								float num153;
								if (!((((num140 == num139) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 & num142)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040 && (num142 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num142 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num142 | 0x400000)) : ((!(num140 > num139)) ? num139 : num140)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5 < 0f))
								{
									float num143 = num2;
									float num144 = 0f;
									float num145 = num143;
									uint num146 = (uint)global::System.BitConverter.SingleToInt32Bits(num145);
									uint num147 = (uint)global::System.BitConverter.SingleToInt32Bits(num144);
									float num148 = (((num145 == num144) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 & num147)) : (((num146 & 0x7FFFFFFF) > 2139095040 && (num146 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040 && (num147 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : (((num146 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num146 | 0x400000)) : (((num147 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num147 | 0x400000)) : ((!(num145 > num144)) ? num144 : num145)))))) + (float)num35 * (1f / 60f) - tuple2.Item2 + tuple2.Item5) / tuple2.Item5;
									float num149 = 1f;
									float num150 = num148;
									uint num151 = (uint)global::System.BitConverter.SingleToInt32Bits(num150);
									uint num152 = (uint)global::System.BitConverter.SingleToInt32Bits(num149);
									num153 = ((num150 == num149) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | num152)) : (((num151 & 0x7FFFFFFF) > 2139095040 && (num151 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040 && (num152 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : (((num151 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num151 | 0x400000)) : (((num152 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num152 | 0x400000)) : ((!(num150 < num149)) ? num149 : num150))))));
								}
								else
								{
									num153 = 0f;
								}
								float num154 = (float)global::System.Math.Ceiling((num137 - num153) * (float)longNoteMeshSplitCount);
								num121 = ((num154 == num154) ? ((!(num154 < 2.1474836E+09f)) ? int.MaxValue : ((num154 > -2.1474836E+09f) ? ((int)num154) : int.MinValue)) : 0);
							}
							int num155 = num121 + num44;
							long num156 = ((!flag2) ? tuple2.Item3 : num45);
							flag2 = true;
							num45 = num156;
							num44 = num155;
						}
					}
					guideMeshWorkSegments3 = _guideMeshWorkSegments;
					num43++;
				}
				if (num44 > LongNoteMeshOverflowThreshold)
				{
					if (flag)
					{
						int num157 = ((num44 <= num36) ? num36 : num44);
						flag = true;
						num44 = num157;
						num158 = 1;
					}
					else
					{
						num158 = 1;
						item = num45;
						flag = true;
					}
				}
				else
				{
					if (flag)
					{
						(long, long, int, MeshOverflowSpeedType) tuple3 = default;
						results.Add((item, num45, num36, speedType));
					}
					num158 = 0;
					num44 = num36;
					flag = false;
				}
				int num159 = num35 + 1;
				float num160 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
				float num161 = num2;
				float num162 = 0f;
				float num163 = num161;
				uint num164 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
				uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num162);
				int num166;
				if ((float)global::System.Math.Ceiling((num160 - ((num163 == num162) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 & num165)) : (((num164 & 0x7FFFFFFF) > 2139095040 && (num164 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num164 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num164 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : ((!(num163 > num162)) ? num162 : num163))))))) / (1f / 60f)) == float.PositiveInfinity)
				{
					num166 = -2147483647;
				}
				else
				{
					float num167 = ((!(num3 < scoreLengthSec)) ? scoreLengthSec : num3);
					float num168 = num2;
					float num169 = 0f;
					float num170 = num168;
					uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num170);
					uint num172 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
					float num173 = (float)global::System.Math.Ceiling((num167 - ((num170 == num169) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 & num172)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040 && (num172 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : ((!(num170 > num169)) ? num169 : num170))))))) / (1f / 60f));
					num166 = ((num173 == num173) ? ((!(num173 < 2.1474836E+09f)) ? int.MaxValue : ((num173 > -2.1474836E+09f) ? ((int)num173) : int.MinValue)) : 0) + 1;
				}
				if (num159 == num166)
				{
					break;
				}
				num35++;
				num36 = num44;
			}
			if (num158 != 0)
			{
				global::System.Collections.Generic.List<(float, float, long, long, float)> guideMeshWorkSegments4 = _guideMeshWorkSegments;
				(float, float, long, long, float) tuple4 = guideMeshWorkSegments4[guideMeshWorkSegments4.Count + -1];
				(long, long, int, MeshOverflowSpeedType) tuple5 = default;
				results.Add((item, tuple4.Item4, num44, speedType));
			}
		}

		private void AddGuideMeshOverflowPlacement(long startTicks, long endTicks, int maxMeshCount, MeshOverflowSpeedType speedType)
		{
			InvalidPlacementInfo invalidPlacementInfo = new InvalidPlacementInfo();
			invalidPlacementInfo.Ticks = startTicks;
			invalidPlacementInfo.EndTicks = endTicks;
			invalidPlacementInfo.Type = InvalidPlacementType.GuideMeshOverflow;
			invalidPlacementInfo.EstimatedMeshCount = maxMeshCount;
			invalidPlacementInfo.MeshPoolLimit = LongNoteMeshOverflowThreshold;
			invalidPlacementInfo.OverflowSpeedType = speedType;
			invalidPlacementInfo.Ids = new global::System.Collections.Generic.List<int>();
			AddInvalidPlacement(invalidPlacementInfo);
		}

		private void CollectGuideSegments(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float baseDisplayTime, float scoreLengthSec, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			int count = list.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				MusicScoreNoteBase musicScoreNoteBase = list[num];
				if (musicScoreNoteBase != null && musicScoreNoteBase.IsConnectedFirst && (uint)(musicScoreNoteBase.category + -9) <= 2u)
				{
					while (true)
					{
						int nextConnectionId = musicScoreNoteBase.nextConnectionId;
						if (nextConnectionId == -1 || !noteById.TryGetValue(nextConnectionId, out var value))
						{
							break;
						}
						MusicScoreNoteBase musicScoreNoteBase2;
						if (!value.isSkip)
						{
							musicScoreNoteBase2 = value;
						}
						else
						{
							int nextConnectionId2 = value.nextConnectionId;
							if (nextConnectionId2 == -1)
							{
								break;
							}
							MusicScoreNoteBase value2;
							while (noteById.TryGetValue(nextConnectionId2, out value2))
							{
								if (!value2.isSkip)
								{
									musicScoreNoteBase2 = value2;
									goto IL_020b;
								}
								nextConnectionId2 = value2.nextConnectionId;
								if (nextConnectionId2 != -1)
								{
									continue;
								}
								break;
							}
							break;
						}
						IL_020b:
						float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(musicScoreNoteBase.ticks, musicScoreInfoArray);
						float timeFromTicks2 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(musicScoreNoteBase2.ticks, musicScoreInfoArray);
						float minHighSpeedRatioInRange = GetMinHighSpeedRatioInRange(musicScoreInfoArray, timeFromTicks - baseDisplayTime, timeFromTicks2);
						float speedRatio = musicScoreNoteBase.speedRatio;
						float speedRatio2 = musicScoreNoteBase2.speedRatio;
						long ticks = musicScoreNoteBase.ticks;
						long ticks2 = musicScoreNoteBase2.ticks;
						global::System.Collections.Generic.List<(float, float, long, long, float)> guideMeshWorkSegments = _guideMeshWorkSegments;
						(float, float, long, long, float) item = default;
						item = (timeFromTicks, timeFromTicks2, ticks, ticks2, (!(baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio <= 0f) ? 1f : speedRatio) > baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio2 <= 0f) ? 1f : speedRatio2))) ? (baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio2 <= 0f) ? 1f : speedRatio2)) : (baseDisplayTime / ((minHighSpeedRatioInRange <= 0f) ? 1f : minHighSpeedRatioInRange) / ((speedRatio <= 0f) ? 1f : speedRatio)));
						guideMeshWorkSegments.Add(item);
						if (musicScoreNoteBase2 == null)
						{
							break;
						}
						musicScoreNoteBase = musicScoreNoteBase2;
					}
				}
				if (num + 1 == count)
				{
					break;
				}
				list = NoteList;
				num++;
			}
		}

		private static float GetMinHighSpeedRatioInRange(global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float startTime, float endTime)
		{
			if (musicScoreInfoArray == null)
			{
				return 1f;
			}
			int num = musicScoreInfoArray.Length;
			if (num == 0)
			{
				return 1f;
			}
			if (num < 1)
			{
				return 1f;
			}
			float num2;
			if (!(musicScoreInfoArray[0].time <= startTime))
			{
				num2 = 1f;
			}
			else
			{
				long num3 = (uint)num;
				long num4 = 0L;
				while (true)
				{
					if (num3 != 1L)
					{
						if (musicScoreInfoArray[(nint)(num4 + 1L)].time <= startTime)
						{
							num3 += -1L;
							num4++;
							continue;
						}
						num2 = musicScoreInfoArray[(nint)num4].speedRatio;
						break;
					}
					num2 = musicScoreInfoArray[(nint)num4].speedRatio;
					break;
				}
			}
			if (num < 1)
			{
				float num5 = num2;
				float num6 = 1f;
				float num7 = num5;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				return (num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7)))));
			}
			long num10 = 0L;
			long num11 = (uint)num;
			float num12 = num2;
			float num13 = 1f;
			float num14 = num12;
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			float num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
			while (true)
			{
				float time = musicScoreInfoArray[(nint)num10].time;
				if (time > endTime)
				{
					return num17;
				}
				if (time >= startTime)
				{
					float speedRatio = musicScoreInfoArray[(nint)num10].speedRatio;
					num17 = ((!(num17 < speedRatio)) ? speedRatio : num17);
				}
				if (num11 == 1L)
				{
					break;
				}
				num10++;
				num11 += -1L;
			}
			return num17;
		}

		public global::Sekai.Live.MusicScore ToMusicScore(global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, long? filterBeforeTicks = null, bool isMirror = false)
		{
			MusicScoreMakerData musicScoreMakerData = global::Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.DeepCopy(this);
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = musicScoreMakerData.MusicScoreEventDataList;
			if (list == null)
			{
				musicScoreMakerData.MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
				list = musicScoreMakerData.MusicScoreEventDataList;
			}
			MusicScoreEventData musicScoreEventData = list.FirstOrDefault((MusicScoreEventData e) => e.eventType == MusicScoreEventType.TimeSignature);
			int id;
			if (musicScoreEventData != null)
			{
				id = musicScoreEventData.id;
			}
			else
			{
				int idCount = _idCount;
				_idCount = idCount + 1;
				id = idCount + 1;
			}
			musicScoreMakerData.RemoveEventsWhere((MusicScoreEventData e) => e.eventType == MusicScoreEventType.TimeSignature);
			MusicScoreEventData musicScoreEventData2 = new MusicScoreEventData();
			musicScoreEventData2.id = id;
			musicScoreEventData2.eventType = MusicScoreEventType.TimeSignature;
			musicScoreEventData2.ticks = 0L;
			musicScoreEventData2.changeValue = "4/4";
			musicScoreMakerData.AddEvent(musicScoreEventData2);
			global::Sekai.Live.MusicScoreInfo[] array = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(musicScoreMakerData.MusicScoreEventDataList);
			global::Sekai.Live.NoteBase[] noteArray = ConvertNoteArray(musicScoreMakerData.NoteList, array, liveBundleBuildData, musicScoreMakerData, filterBeforeTicks);
			global::Sekai.Live.MusicScore musicScore = new global::Sekai.Live.MusicScore(array, FilterEventArray(EventArray, filterBeforeTicks, array), noteArray);
			if (filterBeforeTicks.HasValue)
			{
				long? num = filterBeforeTicks;
				if (num.Value >= 1L)
				{
					float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num.Value, array);
					float? num2 = null;
					musicScore.FilterBeforeTimeSec = timeFromTicks;
				}
			}
			if (isMirror)
			{
				ApplyMirrorToNoteArray(noteArray);
			}
			return musicScore;
		}

		private static void ApplyMirrorToNoteArray(global::Sekai.Live.NoteBase[] noteArray)
		{
			if (noteArray.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				global::Sekai.Live.NoteBase noteBase = noteArray[(nint)num];
				if (noteBase != null)
				{
					global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
					for (int num2 = 0; num2 < noteList.Count; num2++)
					{
						ApplyMirrorToNote(noteList[num2]);
						noteList = noteBase.NoteList;
					}
				}
				if (num + 1L >= noteArray.Length)
				{
					break;
				}
				num++;
			}
		}

		private static void ApplyMirrorToNote(global::Sekai.Live.NoteBase note)
		{
			int defaultLeftLane = note.DefaultLeftLane;
			note.DefaultLeftLane = 11 - note.DefaultRightLane;
			note.DefaultRightLane = 11 - defaultLeftLane;
			int laneStart = note.LaneStart;
			note.LaneStart = 11 - note.LaneEnd;
			note.LaneEnd = 11 - laneStart;
			float laneStartF = note.LaneStartF;
			note.LaneStartF = 11f - note.LaneEndF;
			note.LaneEndF = 11f - laneStartF;
			float judgeLaneStart = note.JudgeLaneStart;
			note.JudgeLaneStart = 11f - note.JudgeLaneEnd;
			note.JudgeLaneEnd = 11f - judgeLaneStart;
			switch (note.Direction)
			{
			case global::Sekai.Live.NoteDirection.Right:
				note.Direction = global::Sekai.Live.NoteDirection.Left;
				break;
			case global::Sekai.Live.NoteDirection.Left:
				note.Direction = global::Sekai.Live.NoteDirection.Right;
				break;
			}
		}

		private global::Sekai.Live.NoteBase[] ConvertNoteArray(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteArray, global::Sekai.Live.MusicScoreInfo[] eventBaseArray, global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, MusicScoreMakerData musicScoreMakerDataForConversion, long? filterBeforeTicks = null)
		{
			ConvertLongNoteTraceToNoJudgment(noteArray);
			global::System.Collections.Generic.HashSet<int> validStartNoteIds = new global::System.Collections.Generic.HashSet<int>();
			if (((long?)filterBeforeTicks).HasValue && filterBeforeTicks.Value >= 1L)
			{
				MusicScoreMakerData musicScoreMakerData = musicScoreMakerDataForConversion;
				if (!musicScoreMakerData._noteIdCacheValid)
				{
					musicScoreMakerData.RebuildNoteIdCache();
				}
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = noteArray;
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = musicScoreMakerData._noteIdCache;
				foreach (MusicScoreNoteBase item in list)
				{
					if (GetEndTicks(item, noteIdCache) >= filterBeforeTicks.Value)
					{
						MusicScoreNoteBase startNote = GetStartNote(item, noteIdCache);
						if (startNote != null)
						{
							bool flag = validStartNoteIds.Add(startNote.id);
						}
					}
				}
			}
			global::Sekai.Live.NoteBase[] array = (from x in noteArray
				where x.previousConnectionId == -1
				where !((long?)filterBeforeTicks).HasValue || filterBeforeTicks.Value < 1L || validStartNoteIds.Contains(x.id)
				orderby x.ticks
				select SetupNote(x, noteArray, eventBaseArray, liveBundleBuildData, musicScoreMakerDataForConversion)).ToArray();
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					int num4 = 0;
					while (true)
					{
						global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = array[(nint)num2].NoteList;
						if (noteList.Count <= num4)
						{
							break;
						}
						global::Sekai.Live.NoteBase noteBase = noteList[num4];
						int idCount = _idCount;
						_idCount = idCount + 1;
						noteBase.Id = idCount + 1;
						num = array.Length;
						if ((uint)num3 >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num4++;
					}
					if (num3 + 1 >= num)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
				SetPairNotes(array);
				return array;
			}
			SetPairNotes(array);
			return array;
		}

		private static long GetEndTicks(MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById)
		{
			MusicScoreNoteBase musicScoreNoteBase = note;
			while (true)
			{
				int nextConnectionId = musicScoreNoteBase.nextConnectionId;
				if (nextConnectionId == -1)
				{
					break;
				}
				if (!noteById.TryGetValue(nextConnectionId, out var value))
				{
					return musicScoreNoteBase.ticks;
				}
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				musicScoreNoteBase = value;
			}
			return musicScoreNoteBase.ticks;
		}

		private static MusicScoreNoteBase GetStartNote(MusicScoreNoteBase note, global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteById)
		{
			MusicScoreNoteBase musicScoreNoteBase = note;
			while (true)
			{
				int previousConnectionId = musicScoreNoteBase.previousConnectionId;
				if (previousConnectionId == -1)
				{
					break;
				}
				if (!noteById.TryGetValue(previousConnectionId, out var value))
				{
					return musicScoreNoteBase;
				}
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				musicScoreNoteBase = value;
			}
			return musicScoreNoteBase;
		}

		private static global::Sekai.Live.EventBase[] FilterEventArray(global::Sekai.Live.EventBase[] eventArray, long? filterBeforeTicks, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray)
		{
			if (!filterBeforeTicks.HasValue)
			{
				return eventArray;
			}
			long? num = filterBeforeTicks;
			long value = num.Value;
			if (eventArray == null)
			{
				return null;
			}
			if (value < 1L)
			{
				return eventArray;
			}
			if (eventArray.Length == 0)
			{
				return eventArray;
			}
			float timeFromTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(num.Value, musicScoreInfoArray);
			global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>(eventArray.Length);
			if (eventArray.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					global::Sekai.Live.EventBase eventBase = eventArray[(nint)num2];
					if (eventBase != null && eventBase.MusicScoreInfo.time >= timeFromTicks)
					{
						list.Add(eventBase);
					}
					if (num2 + 1L >= eventArray.Length)
					{
						break;
					}
					num2++;
				}
				return list.ToArray();
			}
			return list.ToArray();
		}

		private static global::Sekai.Live.EventBase[] FilterOutSkillFeverEvents(global::Sekai.Live.EventBase[] eventArray)
		{
			if (eventArray != null)
			{
				if (eventArray.Length == 0)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				global::System.Collections.Generic.List<global::Sekai.Live.EventBase> list = new global::System.Collections.Generic.List<global::Sekai.Live.EventBase>(eventArray.Length);
				if (eventArray.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						global::Sekai.Live.EventBase eventBase = eventArray[(nint)num];
						if (eventBase == null)
						{
							goto IL_020f;
						}
						bool flag = eventBase is global::Sekai.Live.SkillEvent;
						if (!flag || !flag)
						{
							bool flag2 = eventBase is global::Sekai.Live.FeverBeginEvent;
							if (!flag2 || !flag2)
							{
								bool flag3 = eventBase is global::Sekai.Live.FeverStartEvent;
								if (!flag3 || !flag3)
								{
									bool flag4 = eventBase is global::Sekai.Live.FeverEndEvent;
									if (!flag4 || !flag4)
									{
										goto IL_020f;
									}
								}
							}
						}
						IL_0222:
						if (num + 1L >= eventArray.Length)
						{
							break;
						}
						num++;
						continue;
						IL_020f:
						list.Add(eventBase);
						goto IL_0222;
					}
				}
				if (list.Count <= 0)
				{
					return global::System.Array.Empty<global::Sekai.Live.EventBase>();
				}
				return list.ToArray();
			}
			return global::System.Array.Empty<global::Sekai.Live.EventBase>();
		}

		private static void ConvertLongNoteTraceToNoJudgment(global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteArray)
		{
			int num = ((noteArray.Count < 1) ? 1 : (noteArray.Max((MusicScoreNoteBase n) => n.id) + 1));
			foreach (MusicScoreNoteBase item in noteArray.ToList())
			{
				int previousConnectionId = item.previousConnectionId;
				int nextConnectionId = item.nextConnectionId;
				if (previousConnectionId != -1)
				{
					if (nextConnectionId != -1 || item.category != global::Sekai.Live.NoteCategory.Friction)
					{
						continue;
					}
					item.category = global::Sekai.Live.NoteCategory.FrictionHide;
					item.noteBaseType = MusicScoreNoteBase.NoteBaseType.FrictionHide;
					noteArray.Add(CreateTraceNote(num, item));
				}
				else
				{
					if (nextConnectionId == -1 || item.category != global::Sekai.Live.NoteCategory.FrictionLong)
					{
						continue;
					}
					item.category = global::Sekai.Live.NoteCategory.FrictionHideLong;
					item.noteBaseType = MusicScoreNoteBase.NoteBaseType.FrictionHideLong;
					noteArray.Add(CreateTraceNote(num, item));
				}
				num++;
			}
			noteArray.Sort((MusicScoreNoteBase a, MusicScoreNoteBase b) =>
			{
				if (a == null)
				{
					throw new global::System.NullReferenceException();
				}
				long ticks = b.ticks;
				return a.ticks.CompareTo(ticks);
			});
		}

		private static MusicScoreNoteBase CreateTraceNote(int id, MusicScoreNoteBase sourceNote)
		{
			return new MusicScoreNoteBase(id, sourceNote.ticks, sourceNote.laneStart, sourceNote.laneEnd, global::Sekai.Live.NoteCategory.Friction, sourceNote.type, sourceNote.speedRatio, sourceNote.noteLineType, MusicScoreNoteBase.NoteBaseType.Friction, isSkip: true, sourceNote.direction);
		}

		private global::Sekai.Live.NoteBase SetupNote(MusicScoreNoteBase note, global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteArray, global::Sekai.Live.MusicScoreInfo[] musicScoreInfos, global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, MusicScoreMakerData musicScoreMakerData)
		{
			global::Sekai.Live.NoteBase noteBase = note.ToNoteBase(liveBundleBuildData, noteArray, musicScoreInfos, musicScoreMakerData);
			if (noteBase != null)
			{
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList = noteBase.NoteList;
				for (int num = 1; num < noteList.Count; num++)
				{
					global::Sekai.Live.NoteBase noteBase2 = noteList[num];
					if (noteBase2.IsSkip)
					{
						CalcSkipNoteLane(liveBundleBuildData, noteBase2);
					}
					noteList = noteBase.NoteList;
				}
				if (noteBase.Category != global::Sekai.Live.NoteCategory.Long && noteBase.Category != global::Sekai.Live.NoteCategory.FrictionLong && noteBase.Category != global::Sekai.Live.NoteCategory.FrictionHideLong)
				{
					return noteBase;
				}
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> noteList2 = noteBase.NoteList;
				global::Sekai.Live.NoteBase note2 = noteList2[noteList2.Count + -1];
				int longNoteComboBeat = liveBundleBuildData.LongNoteComboBeat;
				float speedRatio = noteBase.speedRatio;
				if (!(noteBase is global::Sekai.Live.LongNote))
				{
					throw new global::System.InvalidCastException();
				}
				AddComboNote(note2, noteBase as global::Sekai.Live.LongNote, longNoteComboBeat, liveBundleBuildData, musicScoreInfos, speedRatio);
			}
			return noteBase;
		}

		private static void CalcSkipNoteLane(global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, global::Sekai.Live.NoteBase childNote)
		{
			(float, float) tuple = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.CalcSkipNoteLane(childNote);
			int laneStart;
			if ((float)global::System.Math.Floor(tuple.Item1) == float.PositiveInfinity)
			{
				laneStart = int.MinValue;
			}
			else
			{
				float num = (float)global::System.Math.Floor(tuple.Item1);
				laneStart = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			childNote.LaneStart = laneStart;
			int laneEnd;
			if ((float)global::System.Math.Floor(tuple.Item2) == float.PositiveInfinity)
			{
				laneEnd = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Floor(tuple.Item2);
				laneEnd = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			childNote.LaneEnd = laneEnd;
			childNote.LaneStartF = tuple.Item1;
			childNote.LaneEndF = tuple.Item2;
			float laneOffset = global::Sekai.LiveUtility.GetLaneOffset(global::Sekai.Live.NoteCategory.Combo, liveBundleBuildData);
			childNote.JudgeLaneStart = tuple.Item1 - laneOffset;
			childNote.JudgeLaneEnd = tuple.Item2 + laneOffset;
		}

		private static void AddComboNote(global::Sekai.Live.NoteBase note, global::Sekai.Live.LongNote longNote, int longNoteComboBeat, global::Sekai.Live.LiveBundleBuildData liveBundleBuildData, global::Sekai.Live.MusicScoreInfo[] musicScoreInfoArray, float speedRatio)
		{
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
			if (num3 <= num4 + bar2 * longNoteComboBeat)
			{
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
					global::Sekai.Live.LongHoldCombo longHoldCombo = new global::Sekai.Live.LongHoldCombo(global::Sekai.Live.MusicScore.GenerateNoteMusicScoreInfo(bar3, (float)(num12 - num13 * num15 switch
					{
						0 => 0, 
						-1 => -num16, 
						_ => num16 / num15, 
					}) / (float)longNoteComboBeat, musicScoreInfoArray), longNote.Type, speedRatio, global::Sekai.LiveUtility.GetLaneOffset(global::Sekai.Live.NoteCategory.Combo, liveBundleBuildData));
					longNote.AddHoldCombo(longHoldCombo);
					longHoldCombo.SetSkip(skip: true);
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
				longNote.SortNoteList();
			}
			else
			{
				longNote.SortNoteList();
			}
		}

		private static void SetPairNotes(global::Sekai.Live.NoteBase[] noteArray)
		{
			bool useSimultaneousPushingLine = global::Sekai.LiveSettingData.LoadFromStorage().UseSimultaneousPushingLine;
			foreach (global::System.Linq.IGrouping<float, global::Sekai.Live.NoteBase> item in (from n in noteArray.SelectMany((global::Sekai.Live.NoteBase notes) => notes.NoteList).ToArray()
				where !IsNotPairNoteTarget(n)
				select n).GroupBy((global::Sekai.Live.NoteBase n) =>
			{
				int bar = n.MusicScoreInfo.bar;
				return n.MusicScoreInfo.barProgress + (float)bar;
			}))
			{
				global::System.Collections.Generic.List<global::Sekai.Live.NoteBase> list = item.ToList();
				if (list.Count >= 2)
				{
					list.Sort((global::Sekai.Live.NoteBase a, global::Sekai.Live.NoteBase b) => a.DefaultLeftLane.CompareTo(b.DefaultLeftLane));
					SetPairNote(list[0], list[list.Count + -1], useSimultaneousPushingLine);
				}
			}
		}

		public static bool IsNotPairNoteTarget(global::Sekai.Live.NoteBase note)
		{
			if (note == null)
			{
				throw new global::System.NullReferenceException();
			}
			bool flag = note is global::Sekai.Live.FrictionHideNote;
			if (!flag || !flag)
			{
				bool flag2 = note is global::Sekai.Live.FrictionHideLongNote;
				if (flag2 && flag2)
				{
					return true;
				}
				if (note.Category == global::Sekai.Live.NoteCategory.Guide)
				{
					return true;
				}
				bool flag3 = note is global::Sekai.Live.GuideHiddenConnectionNote;
				if (flag3 && flag3)
				{
					return true;
				}
				return note.Category == global::Sekai.Live.NoteCategory.Combo;
			}
			return true;
		}

		public static void ReapplySetPairNotes(global::Sekai.Live.NoteBase[] noteArray)
		{
			SetPairNotes(noteArray);
		}

		private static void SetPairNote(global::Sekai.Live.NoteBase first, global::Sekai.Live.NoteBase last, bool isShowPair)
		{
			if (!isShowPair)
			{
				return;
			}
			global::Sekai.Live.INote pairNote = first.PairNote;
			if (pairNote != null)
			{
				first.SetPairNote(null);
				if (!(pairNote is global::Sekai.Live.NoteBase))
				{
					throw new global::System.InvalidCastException();
				}
				(pairNote as global::Sekai.Live.NoteBase).SetPairNote(null);
			}
			global::Sekai.Live.INote pairNote2 = last.PairNote;
			if (pairNote2 != null)
			{
				last.SetPairNote(null);
				if (!(pairNote2 is global::Sekai.Live.NoteBase))
				{
					throw new global::System.InvalidCastException();
				}
				(pairNote2 as global::Sekai.Live.NoteBase).SetPairNote(null);
			}
			first.SetPairNote(last);
			last.SetPairNote(first);
		}

		public int QuantizeSelectedNotes()
		{
			QuantizeSettings quantizeSettings = QuantizeSettings;
			int num;
			if (quantizeSettings.CurrentQuantizeType != QuantizeSettings.QuantizeType.None)
			{
				global::System.Collections.Generic.List<int> selectedNoteIdList = SelectedNoteIdList;
				if (selectedNoteIdList.Count == 0)
				{
					num = 0;
				}
				else if (quantizeSettings.QuantizeStrength <= 0f)
				{
					num = 0;
				}
				else
				{
					global::System.Collections.Generic.List<int>.Enumerator enumerator = selectedNoteIdList.GetEnumerator();
					num = 0;
					try
					{
						while (enumerator.MoveNext())
						{
							num += (QuantizeNote(FindNote(enumerator.Current)) ? 1 : 0);
						}
					}
					finally
					{
						enumerator.Dispose();
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		private bool QuantizeNote(MusicScoreNoteBase note)
		{
			if (note != null)
			{
				if (QuantizeSettings.CurrentQuantizeType == QuantizeSettings.QuantizeType.None)
				{
					return false;
				}
				long quantizeTicks = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetQuantizeTicks();
				if (quantizeTicks < 1L)
				{
					return false;
				}
				long ticks = note.ticks;
				long num = ticks + (long)((ulong)quantizeTicks >> 1);
				long num2 = quantizeTicks;
				long num3 = num;
				long num4 = global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ClampTicksToValidRange(num2 switch
				{
					0L => 0L, 
					-1L => -num3, 
					_ => num3 / num2, 
				} * quantizeTicks);
				if (ticks == num4)
				{
					return false;
				}
				note.ticks = num4;
				_noteListOrderDirty = true;
				_drawingOrderDirty = true;
				return true;
			}
			return false;
		}

		public int QuantizeAllNotes()
		{
			QuantizeSettings quantizeSettings = QuantizeSettings;
			int num;
			if (quantizeSettings.CurrentQuantizeType != QuantizeSettings.QuantizeType.None)
			{
				if (quantizeSettings.QuantizeStrength <= 0f)
				{
					num = 0;
				}
				else
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
					int num2 = 0;
					num = 0;
					while (num2 < list.Count)
					{
						bool flag = QuantizeNote(list[num2]);
						list = NoteList;
						num2++;
						num += (flag ? 1 : 0);
					}
					if (num >= 1)
					{
						SortNoteListByTicks();
					}
				}
			}
			else
			{
				num = 0;
			}
			return num;
		}

		public float GetTimeFromTicks(long ticks)
		{
			return global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTimeFromTicks(ticks, global::Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.ConvertMusicScoreInfo(MusicScoreEventDataList));
		}

		private void RebuildNoteIdCache()
		{
			_noteIdCache.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = _noteIdCache;
				int count = list.Count;
				int num = noteIdCache.EnsureCapacity(count);
				if (count < 1)
				{
					_noteIdCacheValid = true;
					return;
				}
				int num2 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache2 = _noteIdCache;
					MusicScoreNoteBase musicScoreNoteBase = list2[num2];
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = NoteList;
					noteIdCache2[musicScoreNoteBase.id] = list3[num2];
					if (count == num2 + 1)
					{
						break;
					}
					num2++;
				}
				_noteIdCacheValid = true;
			}
			else
			{
				_noteIdCacheValid = true;
			}
		}

		private void InvalidateNoteIdCache()
		{
			_noteIdCacheValid = false;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> GetNoteIdCacheOrRebuild()
		{
			if (!_noteIdCacheValid)
			{
				RebuildNoteIdCache();
			}
			return _noteIdCache;
		}

		private void RebuildEventIdCache()
		{
			_eventIdCache.Clear();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list != null)
			{
				global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventIdCache = _eventIdCache;
				int count = list.Count;
				int num = eventIdCache.EnsureCapacity(count);
				if (count < 1)
				{
					_eventIdCacheValid = true;
					return;
				}
				int num2 = 0;
				while (true)
				{
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list2 = MusicScoreEventDataList;
					global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> eventIdCache2 = _eventIdCache;
					MusicScoreEventData musicScoreEventData = list2[num2];
					global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list3 = MusicScoreEventDataList;
					eventIdCache2[musicScoreEventData.id] = list3[num2];
					if (count == num2 + 1)
					{
						break;
					}
					num2++;
				}
				_eventIdCacheValid = true;
			}
			else
			{
				_eventIdCacheValid = true;
			}
		}

		private void InvalidateEventIdCache()
		{
			_eventIdCacheValid = false;
		}

		public global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> GetEventIdCacheOrRebuild()
		{
			if (!_eventIdCacheValid)
			{
				RebuildEventIdCache();
			}
			return _eventIdCache;
		}

		public MusicScoreNoteBase FindNote(int id)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list != null)
			{
				if (list.Count == 0)
				{
					return null;
				}
				if (!_noteIdCacheValid)
				{
					RebuildNoteIdCache();
				}
				MusicScoreNoteBase value;
				return (!_noteIdCache.TryGetValue(id, out value)) ? null : value;
			}
			return null;
		}

		public MusicScoreNoteBase FindRootNote(int noteId)
		{
			MusicScoreNoteBase musicScoreNoteBase = FindNote(noteId);
			if (musicScoreNoteBase != null)
			{
				while (true)
				{
					int previousConnectionId = musicScoreNoteBase.previousConnectionId;
					if (previousConnectionId == -1)
					{
						break;
					}
					MusicScoreNoteBase musicScoreNoteBase2 = FindNote(previousConnectionId);
					if (musicScoreNoteBase2 == null)
					{
						break;
					}
					musicScoreNoteBase = musicScoreNoteBase2;
				}
			}
			else
			{
				musicScoreNoteBase = null;
			}
			return musicScoreNoteBase;
		}

		public void UpdateConnectionNotes()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null || list.Count == 0)
			{
				return;
			}
			if (!_noteIdCacheValid)
			{
				RebuildNoteIdCache();
				list = NoteList;
			}
			global::System.Collections.Generic.Dictionary<int, global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> noteIdCache = _noteIdCache;
			foreach (MusicScoreNoteBase item in list)
			{
				item.UpdateConnectedNotes(noteIdCache);
			}
		}

		private static int CompareNoteByTicks(MusicScoreNoteBase a, MusicScoreNoteBase b)
		{
			long ticks = b.ticks;
			int num = a.ticks.CompareTo(ticks);
			if (num != 0)
			{
				return num;
			}
			int id = b.id;
			return a.id.CompareTo(id);
		}

		private void SortNoteListByTicks()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list != null && list.Count >= 2)
			{
				list.Sort(NoteTicksComparer);
			}
		}

		public void AddNote(MusicScoreNoteBase note)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null)
			{
				NoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				list = NoteList;
			}
			int num = list.Count;
			int num2;
			if (num >= 1)
			{
				long ticks = note.ticks;
				int id = note.id;
				num2 = 0;
				while (true)
				{
					MusicScoreNoteBase musicScoreNoteBase = NoteList[(int)((uint)(num2 + num) >> 1 << 1) >> 1];
					long ticks2 = musicScoreNoteBase.ticks;
					if (ticks2 >= ticks && (ticks2 != ticks || musicScoreNoteBase.id >= id))
					{
						int num3 = (int)((uint)(num2 + num) >> 1 << 1) >> 1;
						if (num2 >= num3)
						{
							break;
						}
						num = num3;
						continue;
					}
					int num4 = ((int)((uint)(num2 + num) >> 1 << 1) >> 1) + 1;
					if (num4 < num)
					{
						num2 = num4;
						continue;
					}
					num2 = num4;
					break;
				}
			}
			else
			{
				num2 = num;
			}
			NoteList.Insert(num2, note);
			_noteIdCacheValid = false;
			_noteListOrderDirty = true;
		}

		public void AddNoteRange(global::System.Collections.Generic.IEnumerable<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null)
			{
				NoteList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
				list = NoteList;
			}
			list.AddRange(notes);
			SortNoteListByTicks();
			_noteIdCacheValid = false;
			_noteListOrderDirty = true;
		}

		public bool RemoveNote(MusicScoreNoteBase note)
		{
			bool flag = NoteList.Remove(note);
			if (flag)
			{
				_noteIdCacheValid = false;
				_noteListOrderDirty = true;
			}
			return flag;
		}

		public void RemoveNoteRange(global::System.Collections.Generic.IEnumerable<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> notes)
		{
			foreach (MusicScoreNoteBase note in notes)
			{
				bool flag = NoteList.Remove(note);
			}
			_noteIdCacheValid = false;
			_noteListOrderDirty = true;
		}

		public void ClearNoteList()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
				_noteIdCacheValid = false;
				_noteListOrderDirty = true;
			}
		}

		public void EnsureTicksOrder()
		{
			SortNoteListByTicks();
			SortEventListByTicks();
			_noteListOrderDirty = true;
			_drawingOrderDirty = true;
		}

		public void MarkNoteListOrderDirty()
		{
			_noteListOrderDirty = true;
			_drawingOrderDirty = true;
		}

		public void EnsureNoteListTicksOrderIfNeeded()
		{
			if (!_noteListOrderDirty)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list != null)
			{
				int count = list.Count;
				if (count < 2)
				{
					_noteListOrderDirty = false;
					return;
				}
				int num9;
				int num8;
				if (count + -1 >= 1)
				{
					int num = 0;
					bool flag = true;
					bool flag2 = false;
					int num2 = -1;
					int num3 = -1;
					int num4;
					while (true)
					{
						num4 = CompareNoteByTicks(list[num], NoteList[num + 1]);
						list = NoteList;
						if (num + 1 >= list.Count + -1)
						{
							break;
						}
						int num5 = num + 1;
						bool flag3 = ((num4 >= 1 && num2 <= -1) ? flag2 : flag);
						bool flag4 = (uint)(num + 1) >> 31 != 0;
						int num6 = ((num4 >= 1 && num2 <= -1) ? num : num2);
						num3 = ((num4 >= 1) ? num : num3);
						num2 = num6;
						flag2 = flag4;
						flag = flag3;
						num = num5;
					}
					if ((num4 >= 1 && num2 <= -1) ? flag2 : flag)
					{
						_noteListOrderDirty = false;
						return;
					}
					int num7 = ((num4 >= 1 && num2 <= -1) ? num : num2);
					num8 = ((num4 >= 1) ? num : num3);
					num9 = num7;
				}
				else
				{
					if (true)
					{
						_noteListOrderDirty = false;
						return;
					}
					num9 = -1;
					num8 = -1;
				}
				list.Sort(num9, num8 + 2 - num9, NoteTicksComparer);
				global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
				if (num8 + 2 < list2.Count)
				{
					int num10 = CompareNoteByTicks(list2[num8 + 1], NoteList[num8 + 2]);
					if (num9 < 1 || num10 > 0)
					{
						if (num10 >= 1)
						{
							goto IL_0547;
						}
						_drawingOrderDirty = true;
						_noteListOrderDirty = false;
						return;
					}
				}
				else if (num9 < 1)
				{
					_drawingOrderDirty = true;
					_noteListOrderDirty = false;
					return;
				}
				if (CompareNoteByTicks(NoteList[num9 + -1], NoteList[num9]) > 0)
				{
					goto IL_0547;
				}
				_drawingOrderDirty = true;
				_noteListOrderDirty = false;
				return;
			}
			_noteListOrderDirty = false;
			return;
			IL_0547:
			NoteList.Sort(NoteTicksComparer);
			_drawingOrderDirty = true;
			_noteListOrderDirty = false;
		}

		private void SortEventListByTicks()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list != null && list.Count >= 2)
			{
				list.Sort(CompareEventTicks);
			}
		}

		public void AddEvent(MusicScoreEventData evt)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null)
			{
				MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
				list = MusicScoreEventDataList;
			}
			int num = list.Count;
			if (num >= 1)
			{
				long ticks = evt.ticks;
				long num2 = (uint)num;
				int num3 = 0;
				int num5;
				long ticks2;
				while (true)
				{
					int num4 = (int)(((ulong)num2 >> 1) & 0x7FFFFFFFL) << 1 >> 1;
					num5 = num4 + 1;
					ticks2 = list[num4].ticks;
					list = MusicScoreEventDataList;
					if (((ticks2 < ticks) ? num5 : num3) >= ((ticks2 >= ticks) ? num4 : num))
					{
						break;
					}
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					ulong num6 = (uint)(((ticks2 < ticks) ? num5 : num3) + ((ticks2 >= ticks) ? num4 : num));
					int num7 = ((ticks2 < ticks) ? num5 : num3);
					num = ((ticks2 >= ticks) ? num4 : num);
					num3 = num7;
					num2 = (long)num6;
				}
				num = ((ticks2 < ticks) ? num5 : num3);
			}
			list.Insert(num, evt);
			_eventIdCacheValid = false;
		}

		public void AddEventRange(global::System.Collections.Generic.IEnumerable<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null)
			{
				MusicScoreEventDataList = new global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData>();
				list = MusicScoreEventDataList;
			}
			list.AddRange(events);
			SortEventListByTicks();
			_eventIdCacheValid = false;
		}

		public bool RemoveEvent(MusicScoreEventData evt)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list == null)
			{
				return false;
			}
			if (list.Remove(evt))
			{
				_eventIdCacheValid = false;
				return true;
			}
			return false;
		}

		public void RemoveEventRange(global::System.Collections.Generic.IEnumerable<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> events)
		{
			if (MusicScoreEventDataList == null)
			{
				return;
			}
			foreach (MusicScoreEventData @event in events)
			{
				bool flag = MusicScoreEventDataList.Remove(@event);
			}
			_eventIdCacheValid = false;
		}

		public void RemoveEventsWhere(global::System.Predicate<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> match)
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list != null)
			{
				int num = list.RemoveAll(match);
				_eventIdCacheValid = false;
			}
		}

		public void ClearEventList()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData> list = MusicScoreEventDataList;
			if (list != null)
			{
				int count = list.Count;
				list.Clear();
				_eventIdCacheValid = false;
			}
		}

		public void RemoveOverlappingTraceGuideSingleNotes()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list = NoteList;
			if (list == null || list.Count == 0)
			{
				return;
			}
			global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>();
			global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list2 = NoteList;
			for (int num = 0; num < list2.Count; num++)
			{
				MusicScoreNoteBase musicScoreNoteBase = list2[num];
				if (musicScoreNoteBase != null && !hashSet.Contains(musicScoreNoteBase))
				{
					global::Sekai.Live.NoteCategory category = musicScoreNoteBase.category;
					if ((uint)category <= 13u && (((((uint)(1 << (int)category) >> 5) & 1) << 5) | ((((uint)(1 << (int)category) >> 9) & 1) << 9) | ((((uint)(1 << (int)category) >> 11) & 1) << 11) | ((((uint)(1 << (int)category) >> 13) & 1) << 13)) != 0 && musicScoreNoteBase.previousConnectionId == -1 && musicScoreNoteBase.nextConnectionId == -1)
					{
						global::System.Collections.Generic.List<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase> list3 = NoteList;
						for (int num2 = 0; num2 < list3.Count; num2++)
						{
							MusicScoreNoteBase musicScoreNoteBase2 = list3[num2];
							if (musicScoreNoteBase2 != null && musicScoreNoteBase2 != musicScoreNoteBase && !hashSet.Contains(musicScoreNoteBase2) && musicScoreNoteBase2.ticks == musicScoreNoteBase.ticks && IsLaneOverlappingForTraceGuide(musicScoreNoteBase, musicScoreNoteBase2) && (musicScoreNoteBase2.previousConnectionId != -1 || musicScoreNoteBase2.nextConnectionId != -1))
							{
								bool flag = hashSet.Add(musicScoreNoteBase);
								break;
							}
							list3 = NoteList;
						}
					}
				}
				list2 = NoteList;
			}
			if (hashSet.Count >= 1)
			{
				RemoveNoteRange(hashSet);
			}
		}

		private static bool IsLaneOverlappingForTraceGuide(MusicScoreNoteBase a, MusicScoreNoteBase b)
		{
			int laneStart = a.laneStart;
			int laneEnd = a.laneEnd;
			int laneCountMinus = MusicScoreMakerModel.LaneCountMinus1;
			int laneStart2 = b.laneStart;
			int laneCountMinus2 = MusicScoreMakerModel.LaneCountMinus1;
			int laneEnd2 = b.laneEnd;
			return ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) : ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) <= ((((laneEnd2 >= 0) ? ((laneEnd2 <= laneCountMinus2) ? laneEnd2 : laneCountMinus2) : 0) < ((laneStart2 >= 0) ? ((laneStart2 <= laneCountMinus2) ? laneStart2 : laneCountMinus2) : 0)) ? ((laneStart2 >= 0) ? ((laneStart2 <= laneCountMinus2) ? laneStart2 : laneCountMinus2) : 0) : ((laneEnd2 >= 0) ? ((laneEnd2 <= laneCountMinus2) ? laneEnd2 : laneCountMinus2) : 0)) && ((((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0) < ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0)) ? ((laneStart >= 0) ? ((laneStart <= laneCountMinus) ? laneStart : laneCountMinus) : 0) : ((laneEnd >= 0) ? ((laneEnd <= laneCountMinus) ? laneEnd : laneCountMinus) : 0)) >= ((((laneEnd2 >= 0) ? ((laneEnd2 <= laneCountMinus2) ? laneEnd2 : laneCountMinus2) : 0) < ((laneStart2 >= 0) ? ((laneStart2 <= laneCountMinus2) ? laneStart2 : laneCountMinus2) : 0)) ? ((laneEnd2 >= 0) ? ((laneEnd2 <= laneCountMinus2) ? laneEnd2 : laneCountMinus2) : 0) : ((laneStart2 >= 0) ? ((laneStart2 <= laneCountMinus2) ? laneStart2 : laneCountMinus2) : 0));
		}

		public void ClearNotes()
		{
			ClearNoteList();
			InitializeIdCount();
		}

		public void AddSelectedNote(int noteId)
		{
			SelectedNoteIdList.Add(noteId);
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void AddSelectedNoteRange(global::System.Collections.Generic.IEnumerable<int> noteIds)
		{
			SelectedNoteIdList.AddRange(noteIds);
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public bool RemoveSelectedNote(int noteId)
		{
			bool flag = SelectedNoteIdList.Remove(noteId);
			if (flag)
			{
				_selectedNoteTargetIdSetCacheValid = false;
			}
			return flag;
		}

		public void RemoveSelectedNoteRange(global::System.Collections.Generic.IEnumerable<int> noteIds)
		{
			foreach (int noteId in noteIds)
			{
				bool flag = SelectedNoteIdList.Remove(noteId);
			}
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void ClearSelectedNotes()
		{
			SelectedNoteIdList.Clear();
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void AddSelectedTemporaryNote(int noteId)
		{
			SelectedTemporaryNoteIdList.Add(noteId);
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void AddSelectedTemporaryNoteRange(global::System.Collections.Generic.IEnumerable<int> noteIds)
		{
			SelectedTemporaryNoteIdList.AddRange(noteIds);
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public bool RemoveSelectedTemporaryNote(int noteId)
		{
			bool flag = SelectedTemporaryNoteIdList.Remove(noteId);
			if (flag)
			{
				_selectedNoteTargetIdSetCacheValid = false;
			}
			return flag;
		}

		public void RemoveSelectedTemporaryNoteRange(global::System.Collections.Generic.IEnumerable<int> noteIds)
		{
			foreach (int noteId in noteIds)
			{
				bool flag = SelectedTemporaryNoteIdList.Remove(noteId);
			}
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void ClearSelectedTemporaryNotes()
		{
			SelectedTemporaryNoteIdList.Clear();
			_selectedNoteTargetIdSetCacheValid = false;
		}

		public void AddSelectedEvent(int eventId)
		{
			SelectedEventIdList.Add(eventId);
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void AddSelectedEventRange(global::System.Collections.Generic.IEnumerable<int> eventIds)
		{
			SelectedEventIdList.AddRange(eventIds);
			_selectedEventTargetIdSetCacheValid = false;
		}

		public bool RemoveSelectedEvent(int eventId)
		{
			bool flag = SelectedEventIdList.Remove(eventId);
			if (flag)
			{
				_selectedEventTargetIdSetCacheValid = false;
			}
			return flag;
		}

		public void RemoveSelectedEventRange(global::System.Collections.Generic.IEnumerable<int> eventIds)
		{
			foreach (int eventId in eventIds)
			{
				bool flag = SelectedEventIdList.Remove(eventId);
			}
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void ClearSelectedEvents()
		{
			SelectedEventIdList.Clear();
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void AddSelectedTemporaryEvent(int eventId)
		{
			SelectedTemporaryEventIdList.Add(eventId);
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void AddSelectedTemporaryEventRange(global::System.Collections.Generic.IEnumerable<int> eventIds)
		{
			SelectedTemporaryEventIdList.AddRange(eventIds);
			_selectedEventTargetIdSetCacheValid = false;
		}

		public bool RemoveSelectedTemporaryEvent(int eventId)
		{
			bool flag = SelectedTemporaryEventIdList.Remove(eventId);
			if (flag)
			{
				_selectedEventTargetIdSetCacheValid = false;
			}
			return flag;
		}

		public void RemoveSelectedTemporaryEventRange(global::System.Collections.Generic.IEnumerable<int> eventIds)
		{
			foreach (int eventId in eventIds)
			{
				bool flag = SelectedTemporaryEventIdList.Remove(eventId);
			}
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void ClearSelectedTemporaryEvents()
		{
			SelectedTemporaryEventIdList.Clear();
			_selectedEventTargetIdSetCacheValid = false;
		}

		public void MigrateToCurrentVersion()
		{
			int num = VersionCode;
			int cURRENT_VERSION = CURRENT_VERSION;
			if (num != 0)
			{
				VersionCode = CURRENT_VERSION;
				if (num < cURRENT_VERSION)
				{
					SortNoteListByTicks();
					SortEventListByTicks();
				}
			}
			else
			{
				VersionCode = cURRENT_VERSION;
			}
		}

		private static float GetJudgmentNoteGapThresholdSec()
		{
			return global::Sekai.ClientConfig.MusicScoreMaker.JudgmentNoteGapThresholdSec;
		}

		private static float GetNoteDensityWindowSec()
		{
			return global::Sekai.ClientConfig.MusicScoreMaker.NoteDensityWindowSec;
		}

		private static int GetNoteDensityThresholdCount()
		{
			return global::Sekai.ClientConfig.MusicScoreMaker.NoteDensityThresholdCount;
		}

		static MusicScoreMakerData()
		{
			global::System.Collections.Generic.HashSet<global::Sekai.Live.NoteCategory> hashSet = new global::System.Collections.Generic.HashSet<global::Sekai.Live.NoteCategory>();
			bool flag = hashSet.Add(global::Sekai.Live.NoteCategory.Connection);
			bool flag2 = hashSet.Add(global::Sekai.Live.NoteCategory.Guide);
			bool flag3 = hashSet.Add(global::Sekai.Live.NoteCategory.GuideEnd);
			bool flag4 = hashSet.Add(global::Sekai.Live.NoteCategory.GuideHidden);
			bool flag5 = hashSet.Add(global::Sekai.Live.NoteCategory.FrictionHideLong);
			bool flag6 = hashSet.Add(global::Sekai.Live.NoteCategory.FrictionHide);
			bool flag7 = hashSet.Add(global::Sekai.Live.NoteCategory.Hidden);
			ExcludedCategories = hashSet;
			NoteTicksComparer = global::System.Collections.Generic.Comparer<global::Sekai.MusicScoreMaker.Ingame.Models.MusicScoreNoteBase>.Create(CompareNoteByTicks);
		}
	}
}
