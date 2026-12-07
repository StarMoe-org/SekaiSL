using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sekai.Live
{
	[global::System.SerializableAttribute]
	public struct LiveTouch
	{
		public int fingerId;

		public int touchId;

		public global::UnityEngine.Vector2 delta;

		public global::UnityEngine.Vector3 worldPosition;

		public UnityEngine.InputSystem.TouchPhase phase;

		public float musicTime;

		public LiveTouch(int fingerId, int touchId, global::UnityEngine.Vector2 delta, global::UnityEngine.Vector3 worldPosition, UnityEngine.InputSystem.TouchPhase phase, float musicTime)
		{
			this.fingerId = fingerId;
			this.touchId = touchId;
			this.delta = delta;
			this.worldPosition = worldPosition;
			this.phase = phase;
			this.musicTime = musicTime;
		}

		public LiveTouch(int fingerId, int touchId, global::UnityEngine.Vector2 delta, global::UnityEngine.Vector3 worldPosition, UnityEngine.TouchPhase phase, float musicTime)
		{
			this.fingerId = fingerId;
			this.touchId = touchId;
			this.delta = delta;
			this.worldPosition = worldPosition;
			this.phase = (((uint)phase <= 4u) ? (phase switch
			{
				UnityEngine.TouchPhase.Began => UnityEngine.InputSystem.TouchPhase.Began, 
				UnityEngine.TouchPhase.Moved => UnityEngine.InputSystem.TouchPhase.Moved, 
				UnityEngine.TouchPhase.Stationary => UnityEngine.InputSystem.TouchPhase.Stationary, 
				UnityEngine.TouchPhase.Ended => UnityEngine.InputSystem.TouchPhase.Ended, 
				_ => UnityEngine.InputSystem.TouchPhase.Canceled, 
			}) : UnityEngine.InputSystem.TouchPhase.None);
			this.musicTime = musicTime;
		}
	}
}
