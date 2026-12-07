using System;
using System.Collections.Generic;
using System.Reflection;
using Sekai.Core.Live;
using Sekai.Live;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Keyboard play. The live reads only touches (LiveLogic.OnInput), so a key is a finger on the judgment line.
	/// The game draws 6 lanes over its 12 judgment lanes: S D F J K L touch and hold the middle of lane 1–6; W E R U I O,
	/// the keys right above them, flick there (the finger goes down, swipes up in the next frame and lifts).
	/// - Flicks: FlickNote.UpdateDelta only wants a move faster than its threshold; its direction test is
	///   dot(move, (∓1, 1)) ≥ 0, so a move straight up counts for up, up-left and up-right flicks alike.
	///   The live drops a touch higher than the bundle's JudgmentOffsetY above the judgment line (GetJudgmentLane with
	///   checkJudgmentY), and has no lower limit: the swipe starts below the line and ends at it, or just above it.
	/// - Reach: a note judges touches up to the bundle's lane offset (1.25 lanes by default) beyond its ends, so the middle of
	///   each drawn lane reaches every note there; holds follow any touch inside them, so a slide is passed from key to key.
	/// - Esc pauses where the game has no back key. On Android the game's own back key (BaseLiveController.OnUpdate → OnBackKey)
	///   sees the same press and toggles pause and resume, so pausing here first made it resume at once (straight to the countdown).
	/// The fingers are touches of an own touch screen. A key's touch is queued while the Input System handles the key's event,
	/// so the live sees it in the same frame.
	/// </summary>
	public sealed class SLKeys : MonoBehaviour
	{
		public static readonly Key[] TapKeys = { Key.S, Key.D, Key.F, Key.J, Key.K, Key.L };

		public static readonly Key[] FlickKeys = { Key.W, Key.E, Key.R, Key.U, Key.I, Key.O };

		private sealed class Finger
		{
			public Key Key;
			public int Lane;
			public bool Flick;
			public int Id;
			public Vector2 Start;
			public Vector2 End;
			public double StartTime;
			public int Frame;
			public int Stage;
			public bool EndNext;
		}

		private static SLKeys instance;

		private static readonly FieldInfo LogicField = typeof(SoloLiveController).GetField("liveLogic", BindingFlags.Instance | BindingFlags.NonPublic);

		private static readonly FieldInfo FrameField = typeof(LiveLogic).GetField("currentFrameInfo", BindingFlags.Instance | BindingFlags.NonPublic);

		private static readonly FieldInfo BundleField = typeof(LiveLogic).GetField("liveBundleBuildData", BindingFlags.Instance | BindingFlags.NonPublic);

		private readonly List<Finger> fingers = new List<Finger>();

		private Touchscreen screen;

		private int lastId = 100000;

		/// <summary>The input system's own choice for an unfocused window (the project's InputSettings), restored after a script.</summary>
		private InputSettings.BackgroundBehavior? focusBehavior;

		private SoloLiveController live;

		private float flickDistance = 1f;

		private float judgmentOffsetY;

		// Keys pressed by the remote (keys tool), by music time.
		private readonly List<(double time, Key key, bool down)> script = new List<(double, Key, bool)>();

		private readonly HashSet<Key> injected = new HashSet<Key>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Init()
		{
			if (instance != null) return;
			var go = new GameObject("SekaiSL Keys");
			DontDestroyOnLoad(go);
			instance = go.AddComponent<SLKeys>();
		}

		private void OnEnable()
		{
			InputSystem.onEvent += OnInputEvent;
		}

		private void OnDisable()
		{
			InputSystem.onEvent -= OnInputEvent;
		}

		private bool Playing => live != null && live.JustPlayingState && !SLLaunch.Auto;

		private void OnInputEvent(InputEventPtr e, InputDevice device)
		{
			if (!(device is Keyboard kb) || live == null || (e.type != StateEvent.Type && e.type != DeltaStateEvent.Type)) return;
			if (Application.platform != RuntimePlatform.Android && Pressed(kb.escapeKey, e) == true && live.JustPlayingState)
			{
				live.Pause();
				return;
			}
			for (int lane = 0; lane < TapKeys.Length; lane++)
			{
				Edge(kb, TapKeys[lane], lane, false, e);
				Edge(kb, FlickKeys[lane], lane, true, e);
			}
		}

		/// <summary>True when the event presses the key, false when it releases it, null when it leaves it as it was.
		/// onEvent runs before the event is written, so the control still holds the old state.</summary>
		private static bool? Pressed(KeyControl k, InputEventPtr e)
		{
			if (!k.ReadValueFromEvent(e, out float v)) return null;
			bool down = v >= 0.5f;
			return down == k.isPressed ? (bool?)null : down;
		}

		private void Edge(Keyboard kb, Key key, int lane, bool flick, InputEventPtr e)
		{
			bool? pressed = Pressed(kb[key], e);
			if (pressed == true && Playing && screen != null && screen.added)
			{
				var f = new Finger { Key = key, Lane = lane, Flick = flick, Id = ++lastId, StartTime = InputState.currentTime, Frame = Time.frameCount };
				Vector2 line = LanePoint(lane);
				(f.Start, f.End) = flick ? FlickPath(lane, line) : (line, line);
				fingers.Add(f);
				Queue(f, TouchPhase.Began, f.Start);
			}
			else if (pressed == false)
			{
				Finger f = fingers.Find(x => x.Key == key && !x.Flick && !x.EndNext);
				if (f == null) return;
				// A key let go in the frame it went down still shows its touch for a frame (the live reads the touches once a frame).
				if (f.Frame == Time.frameCount) f.EndNext = true;
				else End(f, TouchPhase.Ended);
			}
		}

		private void Update()
		{
			if (live == null && Time.frameCount % 15 == 0)
			{
				live = FindObjectOfType<SoloLiveController>();
				if (live != null && LogicField?.GetValue(live) is LiveLogic logic && BundleField?.GetValue(logic) is LiveBundleBuildData bundle)
				{
					flickDistance = bundle.FlickDistance;
					judgmentOffsetY = bundle.JudgmentOffsetY;
				}
			}
			// Added here, not while the Input System is handling a key. On a phone only for the remote key script: the phone's
			// own touch screen is the input there.
			if (live != null && (screen == null || !screen.added) && (!Application.isMobilePlatform || script.Count > 0))
			{
				screen = InputSystem.AddDevice<Touchscreen>("SekaiSL Keys");
			}
			KeepInputInBackground(script.Count > 0 || injected.Count > 0);
			if (live == null)
			{
				if (fingers.Count > 0) foreach (Finger f in fingers.ToArray()) End(f, TouchPhase.Canceled);
				if (script.Count > 0 || injected.Count > 0) ClearScript();
				return;
			}
			foreach (Finger f in fingers.ToArray())
			{
				if (f.Flick)
				{
					// Down was read this frame or before: move up now (read next frame), lift the frame after.
					if (f.Stage == 0)
					{
						f.Stage = 1;
						Queue(f, TouchPhase.Moved, f.End);
					}
					else
					{
						End(f, TouchPhase.Ended);
					}
				}
				else
				{
					// A key let go too soon, or a key the Input System released itself (focus lost).
					if (f.EndNext || Keyboard.current == null || !Keyboard.current[f.Key].isPressed) End(f, TouchPhase.Ended);
				}
			}
		}

		private void LateUpdate()
		{
			// Scripted keys wait for the song: before it the live's clock still reads 0 and keys are not read.
			if (Playing) RunScript();
		}

		/// <summary>Middle of a drawn lane (two judgment lanes) on the judgment line, in screen pixels.</summary>
		private static Vector2 LanePoint(int lane)
		{
			Vector2[] p = LiveConfig.JudgmentPositions;
			Camera cam = Sekai.Core.CameraUtility.GetFrontCamera();
			if (cam == null || p.Length < 12) return Vector2.zero;
			return cam.WorldToScreenPoint(new Vector3((p[2 * lane].x + p[2 * lane + 1].x) * 0.5f, p[0].y, 0f));
		}

		/// <summary>A flick's swipe in screen pixels: one frame's move well over FlickNote's threshold (the bundle's flick distance
		/// in cm, as a speed per 1/60 s), from below the judgment line up to it, and above it only as far as the live still reads.</summary>
		private (Vector2 from, Vector2 to) FlickPath(int lane, Vector2 line)
		{
			float need = Mathf.Max(Screen.height * 0.04f, Screen.dpi / 2.54f * flickDistance * Mathf.Max(1f, Time.unscaledDeltaTime * 60f) * 1.5f);
			float below = Mathf.Min(need, Mathf.Max(0f, line.y - 1f));
			float above = 0f;
			Camera cam = Sekai.Core.CameraUtility.GetFrontCamera();
			Vector2[] p = LiveConfig.JudgmentPositions;
			if (below < need && cam != null && p.Length >= 12)
			{
				float top = cam.WorldToScreenPoint(new Vector3((p[2 * lane].x + p[2 * lane + 1].x) * 0.5f, p[0].y + judgmentOffsetY * 0.8f, 0f)).y;
				above = Mathf.Clamp(need - below, 0f, Mathf.Max(0f, top - line.y));
			}
			return (line - new Vector2(0f, below), line + new Vector2(0f, above));
		}

		private void Queue(Finger f, TouchPhase phase, Vector2 position)
		{
			if (screen == null || !screen.added) return;
			InputSystem.QueueStateEvent(screen, new TouchState
			{
				touchId = f.Id,
				phase = phase,
				position = position,
				startPosition = f.Start,
				startTime = f.StartTime,
				pressure = 1f
			});
		}

		private void End(Finger f, TouchPhase phase)
		{
			Queue(f, phase, f.End);
			fingers.Remove(f);
		}

		// ------------------------------------------------------------------ remote (keys tool)

		/// <summary>The music time the notes use (LiveLogic's current frame), or null outside a live.</summary>
		/// <summary>A live is on screen and playing (not paused, not counting down, not over).</summary>
		public static bool LiveRunning => instance != null && instance.live != null && instance.live.JustPlayingState;

		public static float? MusicTime
		{
			get
			{
				if (instance == null || instance.live == null || !(LogicField?.GetValue(instance.live) is LiveLogic logic) || FrameField == null) return null;
				return ((MusicScoreInfo)FrameField.GetValue(logic)).time;
			}
		}

		public static int Pending => instance != null ? instance.script.Count : 0;

		/// <summary>Presses keys at music times: each (time, key, hold). The presses are keyboard events, read like a person's.</summary>
		public static void Schedule(IEnumerable<(double time, Key key, float hold)> presses)
		{
			foreach ((double time, Key key, float hold) in presses)
			{
				instance.script.Add((time, key, true));
				instance.script.Add((time + Math.Max(hold, 0.001f), key, false));
			}
			instance.script.Sort((a, b) => a.time != b.time ? a.time.CompareTo(b.time) : a.down.CompareTo(b.down));
		}

		public static void ClearScript()
		{
			if (instance == null) return;
			instance.script.Clear();
			if (instance.injected.Count > 0 && Keyboard.current != null)
			{
				instance.injected.Clear();
				InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
			}
		}

		/// <summary>
		/// The remote control plays from outside the window (an agent, while the user may be in another program). The input
		/// system disables its devices while the window has no focus (BackgroundBehavior.ResetAndDisableNonBackgroundDevices),
		/// which drops the scripted keys; while a script runs they stay enabled. A person's keys need the focus anyway: the
		/// game pauses the live when the window loses it (OnApplicationFocus), and that stays as it is.
		/// </summary>
		private void KeepInputInBackground(bool on)
		{
			if (on == focusBehavior.HasValue) return;
			if (on)
			{
				focusBehavior = InputSystem.settings.backgroundBehavior;
				InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
				if (Keyboard.current != null && !Keyboard.current.enabled) InputSystem.EnableDevice(Keyboard.current);
				if (screen != null && screen.added && !screen.enabled) InputSystem.EnableDevice(screen);
			}
			else
			{
				InputSystem.settings.backgroundBehavior = focusBehavior.Value;
				focusBehavior = null;
			}
		}

		private void RunScript()
		{
			if (script.Count == 0 || Keyboard.current == null) return;
			float? now = MusicTime;
			if (now == null) return;
			// Runs after the live's update; a key queued now is read next frame, about one frame on: send what falls due nearer that frame than the one after.
			double due = now.Value + Time.unscaledDeltaTime * 1.5;
			int n = 0;
			while (n < script.Count && script[n].time <= due)
			{
				(double _, Key key, bool down) = script[n++];
				if (down ? !injected.Add(key) : !injected.Remove(key)) continue;
				var keys = new Key[injected.Count];
				injected.CopyTo(keys);
				InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys));
			}
			script.RemoveRange(0, n);
		}
	}
}
