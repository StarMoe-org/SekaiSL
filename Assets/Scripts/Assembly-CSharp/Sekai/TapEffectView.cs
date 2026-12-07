using System;
using System.Collections.Generic;
using CP;
using CP.NativePlugin;
using Sekai.Core.Live;
using Sekai.Live;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sekai
{
	public class TapEffectView : global::UnityEngine.MonoBehaviour
	{
		private struct NoteInfo
		{
			public global::Sekai.Live.NoteResult result;

			public global::Sekai.Live.NoteCategory category;

			public global::Sekai.Live.NoteType type;

			public global::Sekai.Live.NoteDirection direction;

			public int laneStart;

			public int laneEnd;

			public global::Sekai.Live.INote pairNote;

			public int noteId;
		}

		private static readonly int LaneCount = 12;

		private const string COLLABORATION_SE_CATEGORY_1 = "collaborationTap1";

		private const string COLLABORATION_SE_CATEGORY_2 = "collaborationTap2";

		private ParticleSystemController[] tapLaneEffectList;

		private ParticleSystemController[] defaultLaneEffectList;

		private ParticleSystemController[] criticalLaneEffectList;

		private ParticleSystemController[] flickLaneEffectList;

		private ParticleSystemController[] criticalFlickLaneEffectList;

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool> auraPoolDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool> genPoolDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.EffectPool> flashPoolDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.EffectPool>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.EffectPool> connectionPoolDict = new global::System.Collections.Generic.Dictionary<global::Sekai.Live.NoteType, global::Sekai.EffectPool>();

		private global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool> frictionPoolDict = new global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool>();

		private global::System.Collections.Generic.Dictionary<int, string> tapSEDict = new global::System.Collections.Generic.Dictionary<int, string>();

		private global::System.Collections.Generic.Dictionary<int, string> pairNoteSeMap = new global::System.Collections.Generic.Dictionary<int, string>();

		private NoteInfo noteInfo;

		private int lastFrame;

		private int[] lastTapLanes = new int[10];

		private bool isEnableVibration = true;

		private global::System.Action _playSeAction;

		public void Setup(global::Sekai.Core.Live.BaseLiveController liveBaseController)
		{
			isEnableVibration = liveBaseController.Settings.UseVibration;
			tapLaneEffectList = new ParticleSystemController[LaneCount];
			defaultLaneEffectList = new ParticleSystemController[LaneCount];
			criticalLaneEffectList = new ParticleSystemController[LaneCount];
			flickLaneEffectList = new ParticleSystemController[LaneCount];
			criticalFlickLaneEffectList = new ParticleSystemController[LaneCount];
			pairNoteSeMap = new global::System.Collections.Generic.Dictionary<int, string>();
			long num = 0L;
			bool isCollaborationMode;
			while (true)
			{
				ParticleSystemController[] array = tapLaneEffectList;
				ParticleSystemController particleSystemController = LoadTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LANE_TAP);
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (particleSystemController is not null)
				{
					object obj = particleSystemController;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array[(nint)num] = particleSystemController;
				ParticleSystemController[] array2 = defaultLaneEffectList;
				ParticleSystemController particleSystemController2 = LoadTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LANE_DEFAULT);
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (particleSystemController2 is not null)
				{
					object obj2 = particleSystemController2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array2[(nint)num] = particleSystemController2;
				ParticleSystemController[] array3 = criticalLaneEffectList;
				ParticleSystemController particleSystemController3 = LoadTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LANE_CRITICAL);
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (particleSystemController3 is not null)
				{
					object obj3 = particleSystemController3;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array3[(nint)num] = particleSystemController3;
				ParticleSystemController[] array4 = flickLaneEffectList;
				ParticleSystemController particleSystemController4 = LoadTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LANE_DEFAULT_FLICK);
				if (array4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (particleSystemController4 is not null)
				{
					object obj4 = particleSystemController4;
					if (((!array4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array4[(nint)num] = particleSystemController4;
				ParticleSystemController[] array5 = criticalFlickLaneEffectList;
				ParticleSystemController particleSystemController5 = LoadTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LANE_CRITICAL_FLICK);
				if (array5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (particleSystemController5 is not null)
				{
					object obj5 = particleSystemController5;
					if (((!array5.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				array5[(nint)num] = particleSystemController5;
				if (num * 8L + 40L != 128L)
				{
					num++;
					continue;
				}
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_NORMAL_PERFECT_AURA, global::Sekai.Live.LivePrefabDefine.FX_NORMAL_PERFECT_GEN, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_NORMAL_GREAT_AURA, global::Sekai.Live.LivePrefabDefine.FX_NORMAL_GREAT_GEN, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteResult.Great);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_NORMAL_GOOD_AURA, global::Sekai.Live.LivePrefabDefine.FX_NORMAL_GOOD_GEN, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Default, global::Sekai.Live.NoteResult.Good);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_AURA, global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_GEN, global::Sekai.Live.NoteCategory.Normal, global::Sekai.Live.NoteType.Critical);
				CreateFrictionEffect(global::Sekai.Live.LivePrefabDefine.FX_FRICITION_AURA, global::Sekai.Live.NoteType.Default);
				CreateFrictionEffect(global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_FRICITION_AURA, global::Sekai.Live.NoteType.Critical);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_FLICK_AURA, global::Sekai.Live.LivePrefabDefine.FX_FLICK_GEN, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Default);
				EffectPool component = new global::UnityEngine.GameObject("FlickFlashPool", typeof(EffectPool)).GetComponent<EffectPool>();
				component.transform.SetParent(transform, worldPositionStays: false);
				component.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, global::Sekai.Live.LivePrefabDefine.FX_FLICK_FLASH), 5);
				flashPoolDict.Add(global::Sekai.Live.NoteType.Default, component);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_FLICK_AURA, global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_FLICK_GEN, global::Sekai.Live.NoteCategory.Flick, global::Sekai.Live.NoteType.Critical);
				EffectPool component2 = new global::UnityEngine.GameObject("FlickCriticalFlashPool", typeof(EffectPool)).GetComponent<EffectPool>();
				component2.transform.SetParent(transform, worldPositionStays: false);
				component2.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_FLICK_FLASH), 5);
				flashPoolDict.Add(global::Sekai.Live.NoteType.Critical, component2);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_LONG_AURA, global::Sekai.Live.LivePrefabDefine.FX_LONG_GEN, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Default);
				CreateTapEffect(global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_LONG_AURA, global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_LONG_GEN, global::Sekai.Live.NoteCategory.Long, global::Sekai.Live.NoteType.Critical);
				EffectPool component3 = new global::UnityEngine.GameObject("LongHoldAuraPool", typeof(EffectPool)).GetComponent<EffectPool>();
				component3.transform.SetParent(transform, worldPositionStays: false);
				component3.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, global::Sekai.Live.LivePrefabDefine.FX_CONNECT_AURA), 5);
				EffectPool component4 = new global::UnityEngine.GameObject("LongCriticalHoldAuraPool", typeof(EffectPool)).GetComponent<EffectPool>();
				component4.transform.SetParent(transform, worldPositionStays: false);
				component4.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, global::Sekai.Live.LivePrefabDefine.FX_CRITICAL_CONNECT_AURA), 5);
				connectionPoolDict.Add(global::Sekai.Live.NoteType.Default, component3);
				connectionPoolDict.Add(global::Sekai.Live.NoteType.Critical, component4);
				LiveBootDataBase bootData = liveBaseController.BootData;
				isCollaborationMode = bootData != null && bootData.MusicData.CollaboModeState == LiveMusicData.CollaborationModeState.On;
				break;
			}
			SetupSEDict(isCollaborationMode);
			SetupPlaySE(isCollaborationMode);
		}

		private bool IsCollaborationMode(LiveBootDataBase bootData)
		{
			if (bootData != null)
			{
				return bootData.MusicData.CollaboModeState == LiveMusicData.CollaborationModeState.On;
			}
			return false;
		}

		private void SetupPlaySE(bool isCollaborationMode)
		{
			_playSeAction = ((!isCollaborationMode) ? new global::System.Action(PlaySe) : new global::System.Action(PlayCollaborationSE));
		}

		public void Clear()
		{
			pairNoteSeMap.Clear();
		}

		public void Dispose()
		{
			_playSeAction = null;
		}

		private void SetupSEDict(bool isCollaborationMode)
		{
			tapSEDict[0] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
			tapSEDict[10] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CRITICAL;
			tapSEDict[3] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK;
			tapSEDict[13] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK_CRITICAL;
			tapSEDict[1] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
			tapSEDict[11] = ((!isCollaborationMode) ? global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT : global::Sekai.Live.LiveSoundDefine.SE_LIVE_CRITICAL);
			tapSEDict[4] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION;
			tapSEDict[14] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION_CRITICAL;
			tapSEDict[6] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION;
			tapSEDict[16] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FRICTION_CRITICAL;
			tapSEDict[8] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK;
			tapSEDict[18] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_FLICK_CRITICAL;
			tapSEDict[2] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CONNECT;
			tapSEDict[12] = global::Sekai.Live.LiveSoundDefine.SE_LIVE_CONNECT_CRITICAL;
		}

		private void CreateTapEffect(string effectName, string genName, global::Sekai.Live.NoteCategory category, global::Sekai.Live.NoteType type, global::Sekai.Live.NoteResult result = global::Sekai.Live.NoteResult.Perfect)
		{
			global::System.Type[] array = new global::System.Type[1];
			global::System.Type typeFromHandle = typeof(EffectPool);
			int key = (int)(category + (int)type * 10 + (int)result * 100);
			array[0] = typeFromHandle;
			EffectPool component = new global::UnityEngine.GameObject("TapAuraPool", array).GetComponent<EffectPool>();
			component.transform.SetParent(transform, worldPositionStays: false);
			component.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, effectName), 12);
			auraPoolDict.Add(key, component);
			global::System.Type[] array2 = new global::System.Type[1];
			global::System.Type typeFromHandle2 = typeof(EffectPool);
			int key2 = (int)(category + (int)type * 10 + (int)result * 100);
			array2[0] = typeFromHandle2;
			EffectPool component2 = new global::UnityEngine.GameObject("TapGenPool", array2).GetComponent<EffectPool>();
			component2.transform.SetParent(transform, worldPositionStays: false);
			component2.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, genName), 6);
			genPoolDict.Add(key2, component2);
		}

		private void CreateFrictionEffect(string effectName, global::Sekai.Live.NoteType type)
		{
			EffectPool component = new global::UnityEngine.GameObject("TapAuraPool", typeof(EffectPool)).GetComponent<EffectPool>();
			component.transform.SetParent(transform, worldPositionStays: false);
			component.Setup(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, effectName), 12);
			frictionPoolDict.Add((int)type, component);
		}

		private void TapLane(int lane)
		{
			global::Sekai.Live.NoteCategory category = noteInfo.category;
			ParticleSystemController particleSystemController = ((category != global::Sekai.Live.NoteCategory.FrictionFlick && category != global::Sekai.Live.NoteCategory.Flick) ? ((noteInfo.type != global::Sekai.Live.NoteType.Critical) ? defaultLaneEffectList : criticalLaneEffectList) : ((noteInfo.type != global::Sekai.Live.NoteType.Critical) ? flickLaneEffectList : criticalFlickLaneEffectList))[lane];
			global::UnityEngine.Transform transform = particleSystemController.transform;
			float x = LiveUtility.CalcLaneTransformX(lane);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			particleSystemController.Play();
		}

		private void TapAura()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool> dictionary = auraPoolDict;
			global::Sekai.Live.NoteResult result = noteInfo.result;
			EffectPool effectPool;
			if (dictionary.TryGetValue((int)(noteInfo.category + (int)result * 100 + (int)noteInfo.type * 10), out var value))
			{
				effectPool = value;
			}
			else
			{
				if (!auraPoolDict.TryGetValue((int)(noteInfo.category + (int)noteInfo.type * 10 + 700), out var value2))
				{
					return;
				}
				effectPool = value2;
			}
			int num = noteInfo.laneStart;
			if (num > noteInfo.laneEnd)
			{
				return;
			}
			while (true)
			{
				ParticleSystemController particleSystemController = effectPool.Spawn();
				global::UnityEngine.Transform transform = particleSystemController.transform;
				float x = LiveUtility.CalcLaneTransformX(num);
				transform.localPosition = new global::UnityEngine.Vector3
				{
					x = x
				};
				particleSystemController.Play();
				if (num + 1 > noteInfo.laneEnd)
				{
					break;
				}
				num++;
			}
		}

		private void TapGen()
		{
			global::System.Collections.Generic.Dictionary<int, global::Sekai.EffectPool> dictionary = genPoolDict;
			global::Sekai.Live.NoteResult result = noteInfo.result;
			EffectPool effectPool;
			if (dictionary.TryGetValue((int)(noteInfo.category + (int)result * 100 + (int)noteInfo.type * 10), out var value))
			{
				effectPool = value;
			}
			else
			{
				if (!genPoolDict.TryGetValue((int)(noteInfo.category + (int)noteInfo.type * 10 + 700), out var value2))
				{
					return;
				}
				effectPool = value2;
			}
			ParticleSystemController particleSystemController = effectPool.Spawn();
			global::UnityEngine.Transform transform = particleSystemController.transform;
			int laneStart = noteInfo.laneStart;
			float x = LiveUtility.CalcLaneTransformX((float)(noteInfo.laneEnd - laneStart) * 0.5f + (float)laneStart);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			particleSystemController.Play();
		}

		private void FlickSlash()
		{
			ParticleSystemController particleSystemController = flashPoolDict[noteInfo.type].Spawn();
			global::Sekai.Live.NoteDirection direction = noteInfo.direction;
			global::UnityEngine.Transform transform = particleSystemController.transform;
			int laneStart = noteInfo.laneStart;
			float x = LiveUtility.CalcLaneTransformX((float)(noteInfo.laneEnd - laneStart) * 0.5f + (float)laneStart);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			int laneStart2 = noteInfo.laneStart;
			int laneEnd = noteInfo.laneEnd;
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = laneEnd - laneStart2 + 1,
				y = 1f,
				z = 1f
			};
			transform.localEulerAngles = new global::UnityEngine.Vector3
			{
				z = direction switch
				{
					global::Sekai.Live.NoteDirection.Left => 15f, 
					global::Sekai.Live.NoteDirection.Right => -15f, 
					_ => 0f, 
				}
			};
			particleSystemController.Play();
		}

		private void PlayUnpickedEffect(int lane)
		{
			ParticleSystemController particleSystemController = tapLaneEffectList[lane];
			global::UnityEngine.Transform transform = particleSystemController.transform;
			float x = LiveUtility.CalcLaneTransformX(lane);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			particleSystemController.Play();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_TAP);
		}

		public void Unpicked(int lane, ref global::Sekai.Live.LiveTouch touch)
		{
			if (touch.phase == UnityEngine.InputSystem.TouchPhase.Began)
			{
				PlayUnpickedEffect(lane);
				int frameCount = global::UnityEngine.Time.frameCount;
				int[] array = lastTapLanes;
				lastFrame = frameCount;
				int fingerId = touch.fingerId;
				if (fingerId < array.Length)
				{
					array[fingerId] = lane;
				}
			}
			else
			{
				if (lastFrame < global::UnityEngine.Time.frameCount + -1)
				{
					return;
				}
				int[] array2 = lastTapLanes;
				int fingerId2 = touch.fingerId;
				if (fingerId2 < array2.Length)
				{
					if (array2[fingerId2] == lane)
					{
						lastFrame = global::UnityEngine.Time.frameCount;
						return;
					}
					PlayUnpickedEffect(lane);
					lastTapLanes[touch.fingerId] = lane;
					lastFrame = global::UnityEngine.Time.frameCount;
				}
				else
				{
					lastFrame = global::UnityEngine.Time.frameCount;
				}
			}
		}

		public void Excute(global::Sekai.Live.INote note, global::System.Func<bool> checkPlayedHaptic)
		{
			global::Sekai.Live.NoteResult result = note.Result;
			noteInfo.result = result;
			if ((uint)(result + -1) < 2u)
			{
				return;
			}
			global::Sekai.Live.NoteCategory category = note.Category;
			noteInfo.category = category;
			global::Sekai.Live.NoteType type = note.Type;
			noteInfo.type = type;
			global::Sekai.Live.NoteDirection direction = note.Direction;
			noteInfo.direction = direction;
			int laneStart = note.LaneStart;
			noteInfo.laneStart = laneStart;
			int laneEnd = note.LaneEnd;
			noteInfo.laneEnd = laneEnd;
			global::Sekai.Live.INote pairNote = note.PairNote;
			noteInfo.pairNote = pairNote;
			int id = note.Id;
			global::Sekai.Live.NoteCategory category2 = noteInfo.category;
			noteInfo.noteId = id;
			if (!((uint)(category2 + -2) > 11u))
			{
				int num2;
				int laneEnd3;
				switch (category2 + -2)
				{
				case global::Sekai.Live.NoteCategory.Flick:
					return;
				case global::Sekai.Live.NoteCategory.FrictionHide:
					return;
				case global::Sekai.Live.NoteCategory.GuideEnd:
					return;
				case global::Sekai.Live.NoteCategory.GuideHidden:
					return;
				case global::Sekai.Live.NoteCategory.Connection:
				case global::Sekai.Live.NoteCategory.Friction:
					break;
				case global::Sekai.Live.NoteCategory.Long:
				case global::Sekai.Live.NoteCategory.FrictionLong:
					num2 = noteInfo.laneStart;
					laneEnd3 = noteInfo.laneEnd;
					while (num2 <= laneEnd3)
					{
						TapLane(num2);
						laneEnd3 = noteInfo.laneEnd;
						num2++;
					}
					TapAura();
					TapGen();
					FlickSlash();
					goto IL_02ed;
				default:
					Connection();
					goto IL_02ed;
				case global::Sekai.Live.NoteCategory.FrictionHideLong:
				case global::Sekai.Live.NoteCategory.FrictionFlick:
				case global::Sekai.Live.NoteCategory.Guide:
					goto IL_026c;
				}
				Friction();
				goto IL_02ed;
			}
			IL_026c:
			int num = noteInfo.laneStart;
			int laneEnd2 = noteInfo.laneEnd;
			while (num <= laneEnd2)
			{
				TapLane(num);
				laneEnd2 = noteInfo.laneEnd;
				num++;
			}
			TapAura();
			TapGen();
			IL_02ed:
			_playSeAction?.Invoke();
			if (!checkPlayedHaptic())
			{
				PlayHaptic();
			}
			return;
		}

		private void PlayLaneEffect()
		{
			int num = noteInfo.laneStart;
			if (num > noteInfo.laneEnd)
			{
				return;
			}
			while (true)
			{
				TapLane(num);
				if (num + 1 > noteInfo.laneEnd)
				{
					break;
				}
				num++;
			}
		}

		private void Connection()
		{
			ParticleSystemController particleSystemController = connectionPoolDict[noteInfo.type].Spawn();
			global::UnityEngine.Transform transform = particleSystemController.transform;
			int laneStart = noteInfo.laneStart;
			float x = LiveUtility.CalcLaneTransformX((float)(noteInfo.laneEnd - laneStart) * 0.5f + (float)laneStart);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			particleSystemController.Play();
		}

		private void Friction()
		{
			ParticleSystemController particleSystemController = frictionPoolDict[(int)noteInfo.type].Spawn();
			global::UnityEngine.Transform transform = particleSystemController.transform;
			int laneStart = noteInfo.laneStart;
			float x = LiveUtility.CalcLaneTransformX((float)(noteInfo.laneEnd - laneStart) * 0.5f + (float)laneStart);
			transform.localPosition = new global::UnityEngine.Vector3
			{
				x = x
			};
			particleSystemController.Play();
		}

		private void PlaySe()
		{
			if (!tapSEDict.TryGetValue((int)(noteInfo.category + (int)noteInfo.type * 10), out var value))
			{
				return;
			}
			if (noteInfo.category == global::Sekai.Live.NoteCategory.Normal)
			{
				int noteId;
				global::Sekai.Live.INote pairNote;
				string seName;
				string category;
				if (noteInfo.type != global::Sekai.Live.NoteType.Default)
				{
					noteId = noteInfo.noteId;
					pairNote = noteInfo.pairNote;
					seName = value;
					category = value;
				}
				else
				{
					global::Sekai.Live.NoteResult result = noteInfo.result;
					if ((uint)(result + -4) > 4u)
					{
						return;
					}
					switch (result + -4)
					{
					case global::Sekai.Live.NoteResult.Pass:
						noteId = noteInfo.noteId;
						pairNote = noteInfo.pairNote;
						seName = global::Sekai.Live.LiveSoundDefine.SE_LIVE_GREAT;
						category = "tap1";
						break;
					case global::Sekai.Live.NoteResult.Miss:
						noteId = noteInfo.noteId;
						pairNote = noteInfo.pairNote;
						seName = global::Sekai.Live.LiveSoundDefine.SE_LIVE_GOOD;
						category = "tap2";
						break;
					default:
						noteId = noteInfo.noteId;
						pairNote = noteInfo.pairNote;
						seName = global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT;
						category = "tap1";
						break;
					}
				}
				PlaySE(seName, category, noteId, pairNote);
			}
			else
			{
				PlaySE(value, value, noteInfo.noteId, noteInfo.pairNote);
			}
		}

		private void PlayCollaborationSE()
		{
			if (!tapSEDict.TryGetValue((int)(noteInfo.category + (int)noteInfo.type * 10), out var value))
			{
				return;
			}
			string collaborationSECategory = GetCollaborationSECategory(noteInfo);
			if (noteInfo.category == global::Sekai.Live.NoteCategory.Normal)
			{
				if (noteInfo.type != global::Sekai.Live.NoteType.Default)
				{
					PlaySE(value, collaborationSECategory, noteInfo.noteId, noteInfo.pairNote);
					return;
				}
				global::Sekai.Live.NoteResult result = noteInfo.result;
				if ((uint)(result + -4) <= 4u)
				{
					switch (result + -4)
					{
					case global::Sekai.Live.NoteResult.Pass:
						PlaySE(global::Sekai.Live.LiveSoundDefine.SE_LIVE_GREAT, collaborationSECategory, noteInfo.noteId, noteInfo.pairNote);
						break;
					case global::Sekai.Live.NoteResult.Miss:
						PlaySE(global::Sekai.Live.LiveSoundDefine.SE_LIVE_GOOD, collaborationSECategory, noteInfo.noteId, noteInfo.pairNote);
						break;
					default:
						PlaySE(global::Sekai.Live.LiveSoundDefine.SE_LIVE_PERFECT, collaborationSECategory, noteInfo.noteId, noteInfo.pairNote);
						break;
					}
				}
			}
			else
			{
				PlaySE(value, collaborationSECategory, noteInfo.noteId, noteInfo.pairNote);
			}
		}

		private string GetCollaborationSECategory(NoteInfo noteInfo)
		{
			if ((uint)(noteInfo.category + -3) < 13u && ((8129u >> (int)(noteInfo.category + -3)) & 1) != 0)
			{
				return (noteInfo.category != global::Sekai.Live.NoteCategory.Flick) ? "" : "collaborationTap2";
			}
			return (noteInfo.type != global::Sekai.Live.NoteType.Default) ? "collaborationTap2" : "collaborationTap1";
		}

		private void PlayHaptic()
		{
			if (!isEnableVibration || noteInfo.result == global::Sekai.Live.NoteResult.Auto)
			{
				return;
			}
			global::Sekai.Live.NoteCategory category = noteInfo.category;
			if ((uint)category > 8u)
			{
				return;
			}
			if ((((((uint)(1 << (int)category) >> 2) & 1) << 2) | ((((uint)(1 << (int)category) >> 4) & 3) << 4) | ((((uint)(1 << (int)category) >> 7) & 1) << 7)) == 0)
			{
				if ((((1 << (int)category) & 3) | (int)((((uint)(1 << (int)category) >> 6) & 1) << 6)) == 0)
				{
					if (noteInfo.type == global::Sekai.Live.NoteType.Critical)
					{
						global::CP.NativePlugin.Haptic.Medium();
					}
					else
					{
						global::CP.NativePlugin.Haptic.Heavy();
					}
					return;
				}
				if (noteInfo.type != global::Sekai.Live.NoteType.Critical)
				{
					global::CP.NativePlugin.Haptic.Medium();
					return;
				}
			}
			else if (noteInfo.type == global::Sekai.Live.NoteType.Critical)
			{
				global::CP.NativePlugin.Haptic.Selection();
				return;
			}
			global::CP.NativePlugin.Haptic.Light();
		}

		private void PlaySE(string seName, string category, int myNoteId, global::Sekai.Live.INote pairNote)
		{
			if (pairNote != null)
			{
				bool flag = pairNoteSeMap.ContainsKey(pairNote.Id);
				global::System.Collections.Generic.Dictionary<int, string> dictionary = pairNoteSeMap;
				global::System.Collections.Generic.Dictionary<int, string> dictionary2;
				int key;
				if (flag)
				{
					if (dictionary[pairNote.Id] != category)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(seName);
					}
					dictionary2 = pairNoteSeMap;
					key = pairNote.Id;
				}
				else
				{
					bool flag2 = dictionary.ContainsKey(myNoteId);
					global::System.Collections.Generic.Dictionary<int, string> dictionary3 = pairNoteSeMap;
					if (!flag2)
					{
						dictionary3.Add(myNoteId, category);
						goto IL_01aa;
					}
					if (dictionary3[myNoteId] != category)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(seName);
					}
					dictionary2 = pairNoteSeMap;
					key = myNoteId;
				}
				dictionary2.Remove(key);
				return;
			}
			IL_01aa:
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(seName);
		}

		private ParticleSystemController LoadTapEffect(string name)
		{
			return global::CP.GameObjectUtility.Instantiate(AssetBundleUtility.LoadGameObject(global::Sekai.Live.LiveConfig.EffectBundleName, name), transform).AddComponent<ParticleSystemController>();
		}
	}
}
