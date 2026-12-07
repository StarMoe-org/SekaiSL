using System;
using System.Collections.Generic;
using CP;
using Sekai.Live;
using UnityEngine;

namespace Sekai
{
	public class LongTapEffectView : global::UnityEngine.MonoBehaviour
	{
		public class EffectPair
		{
			public ParticleSystemController Aura;

			public ParticleSystemController Gen;

			public uint PlaybackId;

			public bool IsUsed;

			public EffectPair(string bundleName, string genPath, string auraPath, global::UnityEngine.Transform parent)
			{
				Gen = LoadTapEffect(bundleName, genPath, parent);
				Aura = LoadTapEffect(bundleName, auraPath, parent);
				IsUsed = false;
			}

			private ParticleSystemController LoadTapEffect(string bundleName, string name, global::UnityEngine.Transform parent)
			{
				return global::CP.GameObjectUtility.Instantiate(AssetBundleUtility.LoadGameObject(bundleName, name), parent).AddComponent<ParticleSystemController>();
			}
		}

		private EffectPair[] tapKeeps;

		private EffectPair[] criticalTapKeeps;

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.INote, global::Sekai.LongTapEffectView.EffectPair> longNotes = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.INote, global::Sekai.LongTapEffectView.EffectPair>();

		public void Setup()
		{
			tapKeeps = new EffectPair[10];
			criticalTapKeeps = new EffectPair[10];
			EffectPair[] array = tapKeeps;
			long num = -10L;
			long num2 = 0L;
			while (true)
			{
				EffectPair effectPair = new EffectPair(global::Sekai.Live.LiveConfig.EffectBundleName, auraPath: global::Sekai.Live.LivePrefabDefine.FX_LONG_HOLD_AURA, genPath: global::Sekai.Live.LivePrefabDefine.FX_LONG_HOLD_GEN, parent: transform);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (effectPair != null)
				{
					object obj = effectPair;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)(num + 10L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = effectPair;
				EffectPair[] array2 = criticalTapKeeps;
				EffectPair effectPair2 = new EffectPair(global::Sekai.Live.LiveConfig.EffectBundleName, auraPath: global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_LONG_HOLD_AURA, genPath: global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_LONG_HOLD_GEN, parent: transform);
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (effectPair2 != null)
				{
					object obj2 = effectPair2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)(num + 10L) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)num2] = effectPair2;
				array = tapKeeps;
				if ((ulong)num >= ulong.MaxValue)
				{
					break;
				}
				num++;
				num2++;
			}
			array[0].Aura.Play();
			tapKeeps[0].Gen.Play();
			tapKeeps[0].Aura.Stop();
			tapKeeps[0].Gen.Stop();
			criticalTapKeeps[0].Aura.Play();
			criticalTapKeeps[0].Gen.Play();
			criticalTapKeeps[0].Aura.Stop();
			criticalTapKeeps[0].Gen.Stop();
		}

		public void Add(global::Sekai.Live.INote note)
		{
			if (longNotes.ContainsKey(note) || note.ParentNote != null)
			{
				return;
			}
			EffectPair[] array = ((note.Type != global::Sekai.Live.NoteType.Default) ? criticalTapKeeps : tapKeeps);
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			EffectPair effectPair;
			while (true)
			{
				if (num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				effectPair = array[(nint)num3];
				if (!effectPair.IsUsed)
				{
					break;
				}
				if (num == num2 + 1)
				{
					return;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
			longNotes.Add(note, effectPair);
			array[(nint)num3].IsUsed = true;
		}

		public void Remove(global::Sekai.Live.INote note)
		{
			if (longNotes.ContainsKey(note))
			{
				EffectPair effectPair = longNotes[note];
				bool flag = longNotes.Remove(note);
				if (effectPair != null)
				{
					effectPair.Aura.Stop();
					effectPair.Gen.Stop();
					effectPair.IsUsed = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(effectPair.PlaybackId);
				}
			}
		}

		public void Clear()
		{
			foreach (EffectPair value in longNotes.Values)
			{
				if (value != null)
				{
					value.Aura.Stop();
					value.Gen.Stop();
					value.IsUsed = false;
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(value.PlaybackId);
				}
			}
			longNotes.Clear();
		}

		public void Excute(float time)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.Live.INote, global::Sekai.LongTapEffectView.EffectPair> longNote in longNotes)
			{
				if (longNote.Key.State == global::Sekai.Live.NoteState.InputBegan || longNote.Key.State == global::Sekai.Live.NoteState.Input)
				{
					float x = LiveUtility.CalcLaneTransformX((longNote.Key.LaneStartF + longNote.Key.LaneEndF) * 0.5f);
					longNote.Value.Aura.transform.localPosition = new global::UnityEngine.Vector3
					{
						x = x
					};
					longNote.Value.Gen.transform.localPosition = new global::UnityEngine.Vector3
					{
						x = x
					};
					global::UnityEngine.Transform transform = longNote.Value.Aura.transform;
					float laneEndF = longNote.Key.LaneEndF;
					float laneStartF = longNote.Key.LaneStartF;
					transform.localScale = new global::UnityEngine.Vector3
					{
						x = laneEndF + 1f - laneStartF,
						y = 1f,
						z = 1f
					};
					if (!longNote.Value.Aura.IsPlaying || !longNote.Value.Gen.IsPlaying)
					{
						longNote.Value.Aura.Play();
						longNote.Value.Gen.Play();
						string cueName = ((longNote.Key.Type != global::Sekai.Live.NoteType.Critical) ? global::Sekai.Live.LiveSoundDefine.SE_LIVE_LONG : global::Sekai.Live.LiveSoundDefine.SE_LIVE_LONG_CRITICAL);
						uint playbackId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSE(cueName);
						longNote.Value.PlaybackId = playbackId;
					}
				}
				if (longNote.Key.State == global::Sekai.Live.NoteState.Release)
				{
					longNote.Value.Aura.Stop();
					longNote.Value.Gen.Stop();
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(longNote.Value.PlaybackId);
				}
			}
		}
	}
}
