using System;
using System.Collections.Generic;
using Sekai.Core.Live;
using UnityEngine;

namespace Sekai.Live
{
	public class NotesViewManager
	{
		private static readonly int DefaultNoteDictCapacity = 128;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.INote, global::Sekai.BaseNoteView> spawnNoteDict;

		private global::UnityEngine.Transform noteRoot;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>> notePoolDict;

		private global::Sekai.NoteLineView noteLineView;

		private global::Sekai.NoteLineView guideLineView;

		private global::Sekai.PairNoteLineView pairNoteLineView;

		private bool isEnablePairNotesLine = true;

		public void Setup(global::UnityEngine.Transform liveRoot)
		{
			spawnNoteDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.INote, global::Sekai.BaseNoteView>(DefaultNoteDictCapacity);
			noteRoot = new global::UnityEngine.GameObject("NoteRoot").transform;
			noteRoot.SetParent(liveRoot);
		}

		public void CreateNotePool(global::Sekai.Core.Live.BaseLiveController baseController, global::System.Collections.Generic.Dictionary<(global::Sekai.Live.NoteCategory, global::Sekai.Live.NoteType), int> noteCountDictionary)
		{
			global::Sekai.LiveSettingData settings = baseController.Settings;
			bool useSimultaneousPushingLine = settings.UseSimultaneousPushingLine;
			global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>> dictionary = notePoolDict;
			isEnablePairNotesLine = useSimultaneousPushingLine;
			if (dictionary == null)
			{
				float noteShowRate = settings.NoteShowRate;
				float noteShowRate2 = ((!noteShowRate.Equals(1f)) ? global::Sekai.LiveUtility.CalcNoteShowRate(noteShowRate) : 1f);
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>> dictionary2 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteCategory, global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>>(7);
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary3 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple = default;
				dictionary3[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.Normal, NoteType.Default)], "NormalNotePool", "NormalNote", noteShowRate2);
				(NoteCategory, NoteType) tuple2 = default;
				dictionary3[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.Normal, NoteType.Critical)], "NormalCriticalNotePool", "NormalCrtNote", noteShowRate2);
				dictionary2[NoteCategory.Normal] = dictionary3;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary4 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple3 = default;
				dictionary4[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.Long, NoteType.Default)], "LongNotePool", "LongNote", noteShowRate2);
				(NoteCategory, NoteType) tuple4 = default;
				dictionary4[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.Long, NoteType.Critical)], "LongCriticalPool", "LongCrtNote", noteShowRate2);
				dictionary2[NoteCategory.Long] = dictionary4;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary5 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple5 = default;
				dictionary5[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.Connection, NoteType.Default)], "ConnectionNotePool", "ConnectionNote", noteShowRate2);
				(NoteCategory, NoteType) tuple6 = default;
				dictionary5[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.Connection, NoteType.Critical)], "ConnectionCriticalPool", "ConnectionCrtNote", noteShowRate2);
				dictionary2[NoteCategory.Connection] = dictionary5;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary6 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple7 = default;
				dictionary6[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.Flick, NoteType.Default)], "FlickNotePool", "FlickNote", noteShowRate2);
				(NoteCategory, NoteType) tuple8 = default;
				dictionary6[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.Flick, NoteType.Critical)], "FlickCriticalPool", "FlickCrtNote", noteShowRate2);
				dictionary2[NoteCategory.Flick] = dictionary6;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary7 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple9 = default;
				dictionary7[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.Friction, NoteType.Default)], "FrictionNotePool", "FrictionNote", noteShowRate2);
				(NoteCategory, NoteType) tuple10 = default;
				dictionary7[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.Friction, NoteType.Critical)], "FrictionCriticalNotePool", "FrictionCrtNote", noteShowRate2);
				dictionary2[NoteCategory.Friction] = dictionary7;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary8 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple11 = default;
				dictionary8[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.FrictionLong, NoteType.Default)], "FrictionLongNotePool", "FrictionNote", noteShowRate2);
				(NoteCategory, NoteType) tuple12 = default;
				dictionary8[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.FrictionLong, NoteType.Critical)], "FrictionLongCriticalNotePool", "FrictionCrtNote", noteShowRate2);
				dictionary2[NoteCategory.FrictionLong] = dictionary8;
				global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool> dictionary9 = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.NotePool>(2);
				(NoteCategory, NoteType) tuple13 = default;
				dictionary9[NoteType.Default] = CreateNotePool(noteCountDictionary[(NoteCategory.FrictionFlick, NoteType.Default)], "FrictionFlickNotePool", "FrictionFlickNote", noteShowRate2);
				(NoteCategory, NoteType) tuple14 = default;
				dictionary9[NoteType.Critical] = CreateNotePool(noteCountDictionary[(NoteCategory.FrictionFlick, NoteType.Critical)], "FrictionFlickCriticalNotePool", "FrictionFlickCrtNote", noteShowRate2);
				dictionary2[NoteCategory.FrictionFlick] = dictionary9;
				notePoolDict = dictionary2;
				bool isCustomMusicScore = baseController.BootData.IsCustomMusicScore;
				noteLineView = new global::UnityEngine.GameObject("NoteLineView", typeof(global::Sekai.NoteLineView)).GetComponent<global::Sekai.NoteLineView>();
				noteLineView.transform.SetParent(noteRoot);
				global::Sekai.LiveBootDataBase bootData = baseController.BootData;
				noteLineView.Setup(bootData.BundleBuildData, "longNoteLine.png", LiveConfig.LongNoteAlpha, isCustomMusicScore);
				guideLineView = new global::UnityEngine.GameObject("GuideLineView", typeof(global::Sekai.NoteLineView)).GetComponent<global::Sekai.NoteLineView>();
				guideLineView.transform.SetParent(noteRoot);
				global::Sekai.LiveBootDataBase bootData2 = baseController.BootData;
				guideLineView.Setup(bootData2.BundleBuildData, "traceLine_eff.png", LiveConfig.GuideAlpha, isCustomMusicScore);
				if (isEnablePairNotesLine)
				{
					pairNoteLineView = new global::UnityEngine.GameObject("PairNoteLineView", typeof(global::Sekai.PairNoteLineView)).GetComponent<global::Sekai.PairNoteLineView>();
					pairNoteLineView.transform.SetParent(noteRoot);
					pairNoteLineView.Setup();
				}
				SetupNoteMask(noteShowRate2);
			}
		}

		private void SetupNoteMask(float NoteShowRate)
		{
			noteLineView.Material.SetFloat("_NoteShowRate", NoteShowRate);
			guideLineView.Material.SetFloat("_NoteShowRate", NoteShowRate);
			if (isEnablePairNotesLine)
			{
				pairNoteLineView.Material.SetFloat("_NoteShowRate", NoteShowRate);
			}
		}

		public void OnUpdate(float time)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<INote, global::Sekai.BaseNoteView> pair in spawnNoteDict)
			{
				try
				{
					pair.Value.Move();
				}
				catch (global::System.Exception ex)
				{
					global::Sekai.SLPlayer.SLFaults.Report("音符画面", ex, time, pair.Key); // SekaiSL: the other notes still move
				}
			}
			noteLineView.Excute(time);
			guideLineView.Excute(time);
			if (isEnablePairNotesLine)
			{
				pairNoteLineView.Execute();
			}
		}

		public void Clear()
		{
			foreach (global::Sekai.BaseNoteView value in spawnNoteDict.Values)
			{
				if (value != null)
				{
					value.Unspawn();
				}
			}
			spawnNoteDict.Clear();
			noteLineView.Clear();
			guideLineView.Clear();
			if (isEnablePairNotesLine)
			{
				pairNoteLineView.Clear();
			}
		}

		public void SpawnNote(INote note)
		{
			if (spawnNoteDict.ContainsKey(note))
			{
				return;
			}
			if (note == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (note is GuideNote)
			{
				guideLineView.Add(note as GuideNote);
				return;
			}
			if (note is LongNote)
			{
				noteLineView.Add(note as LongNote);
			}
			if (notePoolDict.ContainsKey(note.Category) && notePoolDict[note.Category].ContainsKey(note.Type))
			{
				global::Sekai.BaseNoteView value = notePoolDict[note.Category][note.Type].Spawn(note);
				spawnNoteDict.Add(note, value);
			}
			if (isEnablePairNotesLine)
			{
				pairNoteLineView.Add(note);
			}
		}

		public void UnspawnNote(INote note)
		{
			if (note != null)
			{
				if (note is GuideNote)
				{
					guideLineView.Remove(note as GuideNote);
					return;
				}
				if (note is LongNote)
				{
					noteLineView.Remove(note as LongNote);
				}
			}
			if (spawnNoteDict.ContainsKey(note) && spawnNoteDict.ContainsKey(note))
			{
				spawnNoteDict[note].Unspawn();
				spawnNoteDict.Remove(note);
			}
		}

		private global::Sekai.NotePool CreateNotePool(int poolCount, string poolName, string noteResourceName, float noteShowRate)
		{
			global::Sekai.NotePool notePool = new global::UnityEngine.GameObject(poolName).AddComponent<global::Sekai.NotePool>();
			notePool.transform.SetParent(noteRoot);
			notePool.Setup(poolCount, global::Sekai.AssetBundleUtility.LoadGameObject(LiveConfig.NoteBundleName, noteResourceName), noteShowRate);
			return notePool;
		}
	}
}
