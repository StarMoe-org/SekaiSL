using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// Fingers for the remote control. A gesture is fed into the two places a real finger reaches: the uGUI
	/// StandaloneInputModule (this component is its inputOverride) and <see cref="NativeInput.Touches"/>, which the card
	/// editor reads for selecting, dragging, pinching and rotating elements. So a remote tap is handled by exactly the
	/// code that handles the user's own, buttons, lists and the editor's gestures alike.
	/// The module drops every event while the window is in the background, so during a gesture the EventSystem is told
	/// it has focus. Gestures are coroutines: each touch state is set after one frame's Updates and read by the next.
	/// Positions are screen pixels with the origin at the bottom left (Unity's); the tools convert from picture pixels.
	/// </summary>
	public sealed class SLRemoteInput : BaseInput
	{
		private static readonly FieldInfo FocusField = typeof(EventSystem).GetField("m_HasFocus", BindingFlags.Instance | BindingFlags.NonPublic);
		private static readonly Touch[] None = new Touch[0];

		public static SLRemoteInput Instance { get; private set; }

		private Touch[] touches = None;
		private bool wheel;
		private Vector2 wheelPosition;
		private Vector2 wheelDelta;

		/// <summary>A gesture is running (the user's own mouse is ignored by the UI meanwhile).</summary>
		public bool Active => touches.Length > 0 || wheel;

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
		}

		protected override void OnDestroy()
		{
			Release();
			if (Instance == this)
			{
				Instance = null;
			}
			base.OnDestroy();
		}

		/// <summary>Each scene brings its own EventSystem; point its module at us (we pass the real input through when idle).</summary>
		private void Hook()
		{
			EventSystem system = EventSystem.current;
			StandaloneInputModule module = system != null ? system.GetComponent<StandaloneInputModule>() : null;
			if (module != null && module.inputOverride != this)
			{
				module.inputOverride = this;
			}
		}

		private void Update()
		{
			Hook();
		}

		// ------------------------------------------------------------------ BaseInput

		// The wheel is a mouse event: on a touch screen !touchSupported is false and the module would skip it.
		public override bool mousePresent => wheel || (Active ? !touchSupported : base.mousePresent);

		public override bool touchSupported => touches.Length > 0 || base.touchSupported;

		public override int touchCount => Active ? touches.Length : base.touchCount;

		public override Touch GetTouch(int index) => Active ? touches[index] : base.GetTouch(index);

		public override bool GetMouseButtonDown(int button) => !Active && base.GetMouseButtonDown(button);

		public override bool GetMouseButtonUp(int button) => !Active && base.GetMouseButtonUp(button);

		public override bool GetMouseButton(int button) => !Active && base.GetMouseButton(button);

		public override Vector2 mousePosition => wheel ? wheelPosition : touches.Length > 0 ? touches[0].position : base.mousePosition;

		public override Vector2 mouseScrollDelta => wheel ? wheelDelta : Active ? Vector2.zero : base.mouseScrollDelta;

		// ------------------------------------------------------------------ frames

		private void Set(Touch[] next)
		{
			Hook();
			touches = next;
			NativeInput.Injected = next.Length > 0 ? next : null;
			SetFocus(true);
		}

		/// <summary>Back to the real input and the window's real focus.</summary>
		public void Release()
		{
			touches = None;
			wheel = false;
			NativeInput.Injected = null;
			SetFocus(Application.isFocused);
		}

		private static void SetFocus(bool focused)
		{
			EventSystem system = EventSystem.current;
			if (system != null && FocusField != null)
			{
				FocusField.SetValue(system, focused);
			}
		}

		private static Touch Finger(int id, Vector2 position, Vector2 previous, TouchPhase phase, int taps)
		{
			return new Touch
			{
				fingerId = id,
				position = position,
				rawPosition = position,
				deltaPosition = phase == TouchPhase.Began ? Vector2.zero : position - previous,
				deltaTime = Time.unscaledDeltaTime,
				tapCount = taps,
				phase = phase,
				type = TouchType.Direct,
				pressure = 1f,
				maximumPossiblePressure = 1f,
				radius = 8f
			};
		}

		// ------------------------------------------------------------------ gestures

		/// <summary>One finger down and up at <paramref name="p"/>; <paramref name="taps"/> = 2 for a double tap.</summary>
		public IEnumerator Tap(Vector2 p, int taps = 1)
		{
			try
			{
				for (int t = 1; t <= taps; t++)
				{
					Set(new[] { Finger(0, p, p, TouchPhase.Began, t) });
					yield return null;
					Set(new[] { Finger(0, p, p, TouchPhase.Stationary, t) });
					yield return null;
					Set(new[] { Finger(0, p, p, TouchPhase.Ended, t) });
					yield return null;
					Set(None);
					yield return null;
				}
			}
			finally
			{
				Release();
			}
		}

		/// <summary>Finger held still for <paramref name="seconds"/>.</summary>
		public IEnumerator Hold(Vector2 p, float seconds)
		{
			try
			{
				Set(new[] { Finger(0, p, p, TouchPhase.Began, 1) });
				yield return null;
				float end = Time.unscaledTime + seconds;
				while (Time.unscaledTime < end)
				{
					Set(new[] { Finger(0, p, p, TouchPhase.Stationary, 1) });
					yield return null;
				}
				Set(new[] { Finger(0, p, p, TouchPhase.Ended, 1) });
				yield return null;
			}
			finally
			{
				Release();
			}
		}

		/// <summary>
		/// Press at <paramref name="from"/>, optionally hold still (<paramref name="hold"/> seconds, e.g. to grab an element
		/// for dragging), move evenly to <paramref name="to"/> in <paramref name="seconds"/>, rest one frame, lift.
		/// </summary>
		public IEnumerator Drag(Vector2 from, Vector2 to, float seconds, float hold)
		{
			try
			{
				Set(new[] { Finger(0, from, from, TouchPhase.Began, 1) });
				yield return null;
				float holdEnd = Time.unscaledTime + hold;
				while (Time.unscaledTime < holdEnd)
				{
					Set(new[] { Finger(0, from, from, TouchPhase.Stationary, 1) });
					yield return null;
				}
				Vector2 last = from;
				float start = Time.unscaledTime;
				int frames = 0;
				while (true)
				{
					float k = seconds <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - start) / seconds);
					// At least a few moves, so drag thresholds and velocity checks see a real drag.
					if (frames < 4)
					{
						k = Mathf.Min(k, (frames + 1) / 4f);
					}
					Vector2 p = Vector2.Lerp(from, to, k);
					Set(new[] { Finger(0, p, last, TouchPhase.Moved, 1) });
					last = p;
					frames++;
					yield return null;
					if (k >= 1f)
					{
						break;
					}
				}
				Set(new[] { Finger(0, to, to, TouchPhase.Stationary, 1) });
				yield return null;
				Set(new[] { Finger(0, to, to, TouchPhase.Ended, 1) });
				yield return null;
			}
			finally
			{
				Release();
			}
		}

		/// <summary>
		/// Two fingers around <paramref name="center"/>, <paramref name="radius"/> apart from it, spreading by
		/// <paramref name="scale"/> and turning by <paramref name="degrees"/> (counterclockwise on screen).
		/// </summary>
		public IEnumerator Pinch(Vector2 center, float radius, float scale, float degrees, float seconds)
		{
			try
			{
				Vector2 a0 = center + new Vector2(-radius, 0f);
				Vector2 b0 = center + new Vector2(radius, 0f);
				Set(new[] { Finger(0, a0, a0, TouchPhase.Began, 1), Finger(1, b0, b0, TouchPhase.Began, 1) });
				yield return null;
				Set(new[] { Finger(0, a0, a0, TouchPhase.Stationary, 1), Finger(1, b0, b0, TouchPhase.Stationary, 1) });
				yield return null;
				Vector2 la = a0, lb = b0;
				float start = Time.unscaledTime;
				int frames = 0;
				while (true)
				{
					float k = seconds <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - start) / seconds);
					if (frames < 6)
					{
						k = Mathf.Min(k, (frames + 1) / 6f);
					}
					float r = radius * Mathf.Lerp(1f, scale, k);
					float angle = degrees * k * Mathf.Deg2Rad;
					var offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
					Vector2 a = center - offset, b = center + offset;
					Set(new[] { Finger(0, a, la, TouchPhase.Moved, 1), Finger(1, b, lb, TouchPhase.Moved, 1) });
					la = a;
					lb = b;
					frames++;
					yield return null;
					if (k >= 1f)
					{
						break;
					}
				}
				Set(new[] { Finger(0, la, la, TouchPhase.Ended, 1), Finger(1, lb, lb, TouchPhase.Ended, 1) });
				yield return null;
			}
			finally
			{
				Release();
			}
		}

		/// <summary>Mouse wheel over <paramref name="p"/> (positive = up), as one notch per frame.</summary>
		public IEnumerator Wheel(Vector2 p, float notches)
		{
			try
			{
				int steps = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(notches)));
				float each = notches / steps;
				for (int i = 0; i < steps; i++)
				{
					Hook();
					wheel = true;
					wheelPosition = p;
					wheelDelta = new Vector2(0f, each);
					SetFocus(true);
					yield return null;
				}
			}
			finally
			{
				Release();
			}
		}

		// ------------------------------------------------------------------ what can be touched

		/// <summary>A touchable UI element found by <see cref="Scan"/>.</summary>
		public sealed class Item
		{
			public Component Target;
			public string Kind;
			public string Text;
			public Rect ScreenRect;
		}

		/// <summary>
		/// Every UI element a finger could use right now: buttons, toggles, input fields, sliders, scroll views and other
		/// pointer handlers, kept only when a raycast at its centre really reaches it (not covered, not off screen).
		/// Sorted top to bottom, left to right.
		/// </summary>
		public static List<Item> Scan()
		{
			var result = new List<Item>();
			EventSystem system = EventSystem.current;
			if (system == null)
			{
				return result;
			}
			var seen = new HashSet<GameObject>();
			var hits = new List<RaycastResult>();
			var pointer = new PointerEventData(system);
			var screen = new Rect(0f, 0f, Screen.width, Screen.height);
			foreach (MonoBehaviour behaviour in UnityEngine.Object.FindObjectsOfType<MonoBehaviour>())
			{
				if (!behaviour.isActiveAndEnabled || !(behaviour.transform is RectTransform rt) || seen.Contains(behaviour.gameObject))
				{
					continue;
				}
				string kind = KindOf(behaviour);
				if (kind == null)
				{
					continue;
				}
				Rect rect = ScreenRectOf(rt);
				if (rect.width < 2f || rect.height < 2f || !rect.Overlaps(screen))
				{
					continue;
				}
				Rect visible = Rect.MinMaxRect(Mathf.Max(rect.xMin, 0f), Mathf.Max(rect.yMin, 0f), Mathf.Min(rect.xMax, Screen.width), Mathf.Min(rect.yMax, Screen.height));
				pointer.position = visible.center;
				hits.Clear();
				system.RaycastAll(pointer, hits);
				if (hits.Count == 0 || !hits[0].gameObject.transform.IsChildOf(behaviour.transform))
				{
					continue;
				}
				seen.Add(behaviour.gameObject);
				result.Add(new Item { Target = behaviour, Kind = kind, Text = TextOf(behaviour), ScreenRect = rect });
			}
			result.Sort((a, b) =>
			{
				float ay = Mathf.Round(Screen.height - a.ScreenRect.yMax), by = Mathf.Round(Screen.height - b.ScreenRect.yMax);
				return Mathf.Abs(ay - by) > 8f ? ay.CompareTo(by) : a.ScreenRect.xMin.CompareTo(b.ScreenRect.xMin);
			});
			return result;
		}

		private static string KindOf(MonoBehaviour b)
		{
			switch (b)
			{
			case Selectable s when !s.IsInteractable():
				return null;
			case TMPro.TMP_InputField _:
			case InputField _:
				return "input";
			case Toggle _:
				return "toggle";
			case Slider _:
				return "slider";
			case Scrollbar _:
				return null;
			case Button _:
				return "button";
			case ScrollRect _:
				return "scroll";
			case Selectable _:
				return "control";
			case IPointerClickHandler _:
			case IPointerDownHandler _:
				return "touch";
			default:
				return null;
			}
		}

		/// <summary>The element's visible text (an input field's current value), shortened.</summary>
		public static string TextOf(Component c)
		{
			string text = null;
			if (c is TMPro.TMP_InputField tmpInput)
			{
				text = tmpInput.text;
			}
			else if (c is InputField input)
			{
				text = input.text;
			}
			if (string.IsNullOrEmpty(text))
			{
				foreach (TMPro.TMP_Text t in c.GetComponentsInChildren<TMPro.TMP_Text>(false))
				{
					if (!string.IsNullOrWhiteSpace(t.text))
					{
						text = t.text;
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				foreach (Text t in c.GetComponentsInChildren<Text>(false))
				{
					if (!string.IsNullOrWhiteSpace(t.text))
					{
						text = t.text;
						break;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				return string.Empty;
			}
			text = text.Replace('\n', ' ').Trim();
			return text.Length > 40 ? text.Substring(0, 40) + "…" : text;
		}

		/// <summary>Bounding box on screen (pixels, origin bottom left) of a UI rect, whatever its canvas mode.</summary>
		public static Rect ScreenRectOf(RectTransform rt)
		{
			Canvas canvas = rt.GetComponentInParent<Canvas>();
			Camera camera = null;
			if (canvas != null)
			{
				canvas = canvas.rootCanvas;
				if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
				{
					camera = canvas.worldCamera != null ? canvas.worldCamera : Camera.main;
				}
			}
			var corners = new Vector3[4];
			rt.GetWorldCorners(corners);
			Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
			foreach (Vector3 corner in corners)
			{
				Vector2 p = RectTransformUtility.WorldToScreenPoint(camera, corner);
				min = Vector2.Min(min, p);
				max = Vector2.Max(max, p);
			}
			return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
		}

		// ------------------------------------------------------------------ pictures

		/// <summary>True for the frame being captured, so the remote badge stays out of the picture.</summary>
		public static bool Capturing { get; private set; }

		/// <summary>
		/// JPG of the whole window as drawn (game UI and overlays), or of <paramref name="region"/> (screen pixels, origin
		/// bottom left), scaled to <paramref name="width"/> pixels wide.
		/// </summary>
		public static IEnumerator Capture(int width, Rect? region, Action<byte[], int, int> done)
		{
			Capturing = true;
			yield return null;
			yield return new WaitForEndOfFrame();
			Texture2D screen = ScreenCapture.CaptureScreenshotAsTexture();
			Capturing = false;
			try
			{
				Rect r = region ?? new Rect(0f, 0f, screen.width, screen.height);
				r = Rect.MinMaxRect(Mathf.Max(0f, r.xMin), Mathf.Max(0f, r.yMin), Mathf.Min(screen.width, r.xMax), Mathf.Min(screen.height, r.yMax));
				if (r.width < 2f || r.height < 2f)
				{
					throw new InvalidOperationException("要截的区域不在画面里");
				}
				int w = Mathf.Max(2, width);
				int h = Mathf.Max(2, Mathf.RoundToInt(w * r.height / r.width));
				RenderTexture target = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
				var picture = new Texture2D(w, h, TextureFormat.RGB24, false);
				try
				{
					Graphics.Blit(screen, target, new Vector2(r.width / screen.width, r.height / screen.height), new Vector2(r.x / screen.width, r.y / screen.height));
					RenderTexture previous = RenderTexture.active;
					RenderTexture.active = target;
					picture.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
					picture.Apply();
					RenderTexture.active = previous;
					done(picture.EncodeToJPG(85), w, h);
				}
				finally
				{
					RenderTexture.ReleaseTemporary(target);
					UnityEngine.Object.Destroy(picture);
				}
			}
			finally
			{
				UnityEngine.Object.Destroy(screen);
			}
		}
	}
}
