#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CriWare.CriTimeline.Atom
{
	public class CriAtomTimelinePreviewer : global::System.IDisposable
	{
		private class PlayerSource : global::System.IDisposable
		{
			public readonly global::CriWare.CriAtomExPlayer player;

			public readonly global::CriWare.CriAtomEx3dSource source3d;

			private global::UnityEngine.Vector3? lastPos;

			private bool disposed;

			public PlayerSource()
			{
				player = new global::CriWare.CriAtomExPlayer();
				source3d = new global::CriWare.CriAtomEx3dSource();
				lastPos = null;
				player.Set3dSource(source3d);
				player.UpdateAll();
			}

			~PlayerSource()
			{
				dispose();
			}

			public void Dispose()
			{
				dispose();
				global::System.GC.SuppressFinalize(this);
			}

			private void dispose()
			{
				if (!disposed)
				{
					player.Dispose();
					source3d.Dispose();
				}
				disposed = true;
			}

			public void Set3dTransform(global::UnityEngine.Vector3 pos, global::UnityEngine.Vector3 forward, global::UnityEngine.Vector3 up, float deltaTime)
			{
				source3d.SetPosition(pos.x, pos.y, pos.z);
				if (((global::UnityEngine.Vector3?)lastPos).HasValue)
				{
					if (deltaTime > 0f)
					{
						global::UnityEngine.Vector3 value = lastPos.Value;
						source3d.SetVelocity((pos.x - value.x) / deltaTime, (pos.y - value.y) / deltaTime, (pos.z - value.z) / deltaTime);
						global::UnityEngine.Vector3? vector = null;
						lastPos = pos;
					}
				}
				else
				{
					global::UnityEngine.Vector3? vector = null;
					lastPos = pos;
				}
				source3d.SetOrientation(forward, up);
				source3d.Update();
			}

			public void ClearLastPos()
			{
				lastPos = null;
			}
		}

		private class PreviewListener : global::System.IDisposable
		{
			public readonly global::CriWare.CriAtomEx3dListener listener;

			public readonly global::CriWare.CriAtomListener transformObj;

			private global::UnityEngine.Vector3? lastPos;

			private bool disposed;

			public PreviewListener(global::CriWare.CriAtomListener listenerObj)
			{
				listener = new global::CriWare.CriAtomEx3dListener();
				transformObj = listenerObj;
				lastPos = null;
			}

			~PreviewListener()
			{
				dispose();
			}

			public void Dispose()
			{
				dispose();
				global::System.GC.SuppressFinalize(this);
			}

			private void dispose()
			{
				if (!disposed)
				{
					listener.Dispose();
				}
				disposed = true;
			}

			public void Set3dTransform(float deltaTime)
			{
				if (listener == null || transformObj == null)
				{
					return;
				}
				global::UnityEngine.Transform transform = transformObj.transform;
				global::CriWare.CriAtomEx3dListener criAtomEx3dListener = listener;
				global::UnityEngine.Vector3 position = transform.position;
				global::UnityEngine.Vector3 position2 = transform.position;
				global::UnityEngine.Vector3 position3 = transform.position;
				criAtomEx3dListener.SetPosition(position.x, position2.y, position3.z);
				if (((global::UnityEngine.Vector3?)lastPos).HasValue)
				{
					if (!(deltaTime > 0f))
					{
						goto IL_01d0;
					}
					global::UnityEngine.Vector3 position4 = transform.position;
					global::UnityEngine.Vector3 value = lastPos.Value;
					listener.SetVelocity((position4.x - value.x) / deltaTime, (position4.y - value.y) / deltaTime, (position4.z - value.z) / deltaTime);
				}
				global::UnityEngine.Vector3 position5 = transform.position;
				global::UnityEngine.Vector3? vector = null;
				lastPos = position5;
				IL_01d0:
				global::CriWare.CriAtomEx3dListener criAtomEx3dListener2 = listener;
				global::UnityEngine.Vector3 forward = transform.forward;
				global::UnityEngine.Vector3 forward2 = transform.forward;
				global::UnityEngine.Vector3 forward3 = transform.forward;
				global::UnityEngine.Vector3 up = transform.up;
				global::UnityEngine.Vector3 up2 = transform.up;
				global::UnityEngine.Vector3 up3 = transform.up;
				criAtomEx3dListener2.SetOrientation(forward.x, forward2.y, forward3.z, up.x, up2.y, up3.z);
				listener.Update();
			}

			public void Exile()
			{
				listener.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
				listener.Update();
			}

			public void ClearLastPos()
			{
				lastPos = null;
			}
		}

		private static CriAtomTimelinePreviewer instance;

		private global::CriWare.CriAtom atom;

		private string lastAcfFile = "";

		private global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExAcb> acbTable;

		private global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PlayerSource> playerTable;

		private global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener> listenerTable;

		private global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener>> listenerPurgeList;

		private global::System.Guid? trackIdForListenerUpdate;

		public static CriAtomTimelinePreviewer Instance
		{
			get
			{
				CriAtomTimelinePreviewer criAtomTimelinePreviewer = instance;
				if (criAtomTimelinePreviewer == null)
				{
					instance = new CriAtomTimelinePreviewer();
					criAtomTimelinePreviewer = instance;
				}
				return criAtomTimelinePreviewer;
			}
		}

		public static bool IsInitialized => instance != null;

		public static void InstanceDispose()
		{
			CriAtomTimelinePreviewer criAtomTimelinePreviewer = instance;
			if (criAtomTimelinePreviewer != null)
			{
				criAtomTimelinePreviewer.Dispose();
				instance = null;
			}
		}

		public CriAtomTimelinePreviewer()
		{
			acbTable = new global::System.Collections.Generic.Dictionary<string, global::CriWare.CriAtomExAcb>();
			playerTable = new global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PlayerSource>();
			listenerTable = new global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener>();
			listenerPurgeList = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener>>();
		}

		private PlayerSource GetPlayer(global::System.Guid trackId)
		{
			if (playerTable.ContainsKey(trackId))
			{
				return playerTable[trackId];
			}
			PlayerSource playerSource = new PlayerSource();
			try
			{
				playerTable.Add(trackId, playerSource);
			}
			catch (global::System.Exception ex)
			{
				global::UnityEngine.Debug.LogError("[CRIWARE] Timeline Previewer: Failed adding preview player (" + ex.Message + ")");
			}
			return playerSource;
		}

		public void Update3dTransform(global::System.Guid trackId, global::UnityEngine.Transform transform, float deltaTime)
		{
			GetPlayer(trackId).Set3dTransform(transform.position, transform.forward, transform.up, deltaTime);
		}

		public void InitPreviewListenerList(global::CriWare.CriAtomListener[] listenerList)
		{
			foreach (PreviewListener value in listenerTable.Values)
			{
				value.Dispose();
			}
			listenerTable.Clear();
			if (listenerList == null || listenerList.Length == 0)
			{
				return;
			}
			global::CriWare.CriAtomListener.DummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
			global::CriWare.CriAtomListener.DummyNativeListener?.Update();
			int num = listenerList.Length;
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			long num3 = 0L;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener> dictionary = listenerTable;
				global::CriWare.CriAtomListener criAtomListener = listenerList[(nint)num3];
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!dictionary.ContainsKey(criAtomListener.guid))
				{
					global::CriWare.CriAtomListener criAtomListener2 = listenerList[(nint)num3];
					listenerTable.Add(criAtomListener2.guid, new PreviewListener(criAtomListener2));
				}
				num = listenerList.Length;
				if (num2 + 1 >= num)
				{
					break;
				}
				num3 = (uint)(num2 + 1);
				num2++;
			}
		}

		public void UpdateAllListeners(global::System.Guid trackId, float deltaTime, global::CriWare.CriAtomListener exclusiveObj)
		{
			if (((global::System.Guid?)trackIdForListenerUpdate).HasValue)
			{
				if (((global::System.Guid?)trackIdForListenerUpdate).GetValueOrDefault() != trackId)
				{
					return;
				}
			}
			else
			{
				global::System.Guid? guid = null;
				trackIdForListenerUpdate = trackId;
			}
			if (exclusiveObj != null)
			{
				global::System.Collections.Generic.Dictionary<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener> dictionary = listenerTable;
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (!dictionary.ContainsKey(exclusiveObj.guid))
				{
					listenerTable.Add(exclusiveObj.guid, new PreviewListener(exclusiveObj));
				}
			}
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener>> list = listenerPurgeList;
			int count = list.Count;
			list.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener> item in listenerTable)
			{
				if (item.Value.transformObj == null)
				{
					listenerPurgeList.Add(item);
				}
				else if (exclusiveObj != null)
				{
					global::System.Guid guid2 = exclusiveObj.guid;
					if (item.Key == guid2)
					{
						item.Value.Set3dTransform(deltaTime);
					}
					else
					{
						item.Value.Exile();
					}
				}
				else
				{
					item.Value.Set3dTransform(deltaTime);
				}
			}
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener> listenerPurge in listenerPurgeList)
			{
				listenerPurge.Value.Dispose();
				bool flag = listenerTable.Remove(listenerPurge.Key);
			}
			int count2 = listenerTable.Count;
			global::CriWare.CriAtomEx3dListener dummyNativeListener = global::CriWare.CriAtomListener.DummyNativeListener;
			if (count2 > 0)
			{
				dummyNativeListener?.SetPosition(float.MaxValue, float.MaxValue, float.MaxValue);
			}
			else
			{
				dummyNativeListener?.SetPosition(0f, 0f, 0f);
			}
			global::CriWare.CriAtomListener.DummyNativeListener?.Update();
		}

		public void SetCue(global::System.Guid trackId, global::CriWare.CriAtomExAcb acb, string cueName)
		{
			if (acb != null)
			{
				if (string.IsNullOrEmpty(cueName))
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
				}
				else
				{
					GetPlayer(trackId).player.SetCue(acb, cueName);
				}
			}
			else
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: insufficient ACB or cue name");
			}
		}

		public global::CriWare.CriAtomExAcb GetAcb(string acbPath, string awbPath)
		{
			global::CriWare.CriAtomExAcb criAtomExAcb;
			if (string.IsNullOrEmpty(acbPath))
			{
				global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: cuesheet path is vacant");
				criAtomExAcb = null;
			}
			else
			{
				UnityEngine.Object obj = UnityEngine.Object.FindObjectOfType(typeof(global::CriWare.CriAtom));
				if (obj is not null)
				{
					if (!(obj is global::CriWare.CriAtom))
					{
						throw new global::System.InvalidCastException();
					}
					atom = obj as global::CriWare.CriAtom;
				}
				else
				{
					atom = null;
				}
				global::CriWare.CriAtom criAtom = obj as global::CriWare.CriAtom;
				if (atom != null)
				{
					global::CriWare.CriAtom criAtom2 = atom;
					if (lastAcfFile != criAtom2.acfFile)
					{
						global::CriWare.CriAtomEx.UnregisterAcf();
						bool flag = global::CriWare.CriAtomEx.RegisterAcf(null, global::System.IO.Path.Combine(global::CriWare.Common.streamingAssetsPath, atom.acfFile));
						lastAcfFile = atom.acfFile;
					}
				}
				if (acbTable.ContainsKey(acbPath))
				{
					return acbTable[acbPath];
				}
				criAtomExAcb = global::CriWare.CriAtomExAcb.LoadAcbFile(null, acbPath, awbPath);
				if (criAtomExAcb != null)
				{
					try
					{
						acbTable.Add(acbPath, criAtomExAcb);
					}
					catch (global::System.Exception ex)
					{
						if (ex == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Debug.LogWarning((!(ex is global::System.ArgumentException)) ? ("[CRIWARE] Timeline Previewer: ACB Dictionary exception: " + ex.Message) : "[CRIWARE] Timeline Previewer: ACB already existing.");
					}
				}
				else
				{
					global::UnityEngine.Debug.LogWarning("[CRIWARE] Timeline Previewer: Failed loading ACB/AWB file.");
					criAtomExAcb = null;
				}
			}
			return criAtomExAcb;
		}

		public global::CriWare.CriAtomExPlayback Play(global::System.Guid trackId)
		{
			PlayerSource player = GetPlayer(trackId);
			global::CriWare.CriAtomExPlayer player2 = player.player;
			player.ClearLastPos();
			return player2.Start();
		}

		public void StopTrack(global::System.Guid trackId, bool stopWithoutRelease = true)
		{
			global::CriWare.CriAtomExPlayer player = GetPlayer(trackId).player;
			if (stopWithoutRelease)
			{
				player.StopWithoutReleaseTime();
			}
			else
			{
				player.Stop();
			}
		}

		public void StopAllTracks(bool stopWithoutRelease = true)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PlayerSource> item in playerTable)
			{
				if (stopWithoutRelease)
				{
					item.Value.player.StopWithoutReleaseTime();
				}
				else
				{
					item.Value.player.Stop();
				}
			}
		}

		public void SetStartTime(global::System.Guid trackId, long startTimeMs)
		{
			GetPlayer(trackId).player.SetStartTime(startTimeMs);
		}

		public void SetLoop(global::System.Guid trackId, bool sw)
		{
			GetPlayer(trackId).player.Loop(sw);
		}

		public void SetVolume(global::System.Guid trackId, float volume)
		{
			GetPlayer(trackId).player.SetVolume(volume);
		}

		public void SetPitch(global::System.Guid trackId, float pitch)
		{
			GetPlayer(trackId).player.SetPitch(pitch);
		}

		public void SetAISAC(global::System.Guid trackId, string controlName, float value)
		{
			GetPlayer(trackId).player.SetAisacControl(controlName, value);
		}

		public void PlayerUpdateParameter(global::System.Guid trackId, global::CriWare.CriAtomExPlayback atomExPlayback)
		{
			GetPlayer(trackId).player.Update(atomExPlayback);
		}

		public void UpdateTimelineExtension(global::CriWare.CriAtomSourceBase bindObject, global::System.Guid trackGuid)
		{
			if (GetPlayer(trackGuid) == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		~CriAtomTimelinePreviewer()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: false);
			global::System.GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			foreach (PlayerSource value in playerTable.Values)
			{
				value.Dispose();
			}
			playerTable.Clear();
			foreach (global::CriWare.CriAtomExAcb value2 in acbTable.Values)
			{
				value2.Dispose();
			}
			acbTable.Clear();
			foreach (PreviewListener value3 in listenerTable.Values)
			{
				value3.Dispose();
			}
			listenerTable.Clear();
			global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::System.Guid, global::CriWare.CriTimeline.Atom.CriAtomTimelinePreviewer.PreviewListener>> list = listenerPurgeList;
			int count = list.Count;
			list.Clear();
		}
	}
}

#endif
