using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class NotePool : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.GameObject notePrefab;

		private global::System.Collections.Generic.List<global::Sekai.BaseNoteView> noteArray;

		private int nextSpawinIndex;

		private float noteShowRate;

		public void Setup(int poolCount, global::UnityEngine.GameObject notePrefab, float noteShowRate)
		{
			this.notePrefab = notePrefab;
			nextSpawinIndex = 0;
			noteArray = new global::System.Collections.Generic.List<global::Sekai.BaseNoteView>();
			this.noteShowRate = noteShowRate;
			if (poolCount < 1)
			{
				return;
			}
			int num = poolCount;
			while (true)
			{
				BaseNoteView baseNoteView = CreateNote(noteShowRate);
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public void SetupNoteMask(float NoteShowRate)
		{
			if (noteArray.IsNullOrEmpty())
			{
				return;
			}
			foreach (BaseNoteView item in noteArray)
			{
				global::UnityEngine.Renderer[] componentsInChildren = item.GetComponentsInChildren<global::UnityEngine.Renderer>();
				if (componentsInChildren.Length < 1)
				{
					continue;
				}
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					componentsInChildren[(nint)num].material.SetFloat("_NoteShowRate", NoteShowRate);
					if (num2 + 1 >= componentsInChildren.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
		}

		private BaseNoteView CreateNote(float noteShowRate)
		{
			BaseNoteView component = global::CP.GameObjectUtility.Instantiate(notePrefab, transform).GetComponent<BaseNoteView>();
			component.Setup(global::Sekai.Live.LiveConfig.SpawnPosition, global::Sekai.Live.LiveConfig.JudgmentPositions, noteShowRate);
			component.Unspawn();
			noteArray.Add(component);
			return component;
		}

		public BaseNoteView Spawn(global::Sekai.Live.INote note)
		{
			BaseNoteView baseNoteView = noteArray[nextSpawinIndex];
			global::System.Collections.Generic.List<global::Sekai.BaseNoteView> list = noteArray;
			int num = nextSpawinIndex;
			int count = list.Count;
			int num2 = num + 1;
			int num3 = num + 1;
			int num4 = count;
			int num5 = num3;
			nextSpawinIndex = num2 - num4 switch
			{
				0 => 0, 
				-1 => -num5, 
				_ => num5 / num4, 
			} * count;
			if (baseNoteView.gameObject.activeSelf)
			{
				BaseNoteView baseNoteView2 = CreateNote(noteShowRate);
				global::Sekai.Live.MusicScoreInfo musicScoreInfo = note.MusicScoreInfo;
				int laneStart = note.LaneStart;
				baseNoteView2.Spawn(note, musicScoreInfo.time * 0.001f + (float)laneStart * 1E-07f);
				return baseNoteView2;
			}
			global::Sekai.Live.MusicScoreInfo musicScoreInfo2 = note.MusicScoreInfo;
			int laneStart2 = note.LaneStart;
			baseNoteView.Spawn(note, musicScoreInfo2.time * 0.001f + (float)laneStart2 * 1E-07f);
			return baseNoteView;
		}
	}
}
