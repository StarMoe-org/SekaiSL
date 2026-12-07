using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DG.Tweening.Core
{
	[global::UnityEngine.AddComponentMenu("")]
	public class DOTweenComponent : global::UnityEngine.MonoBehaviour, global::DG.Tweening.IDOTweenInit
	{
		public int inspectorUpdater;

		private float _unscaledTime;

		private float _unscaledDeltaTime;

		private bool _duplicateToDestroy;

		/// <summary>
		/// SekaiMV (ported from SekaiVL): the player clock drives Time.timeScale and Time.captureDeltaTime (pause, speed,
		/// fixed-step video rendering), so "time-scale independent" tweens follow game time too. The game uses
		/// them through DOVirtual.DelayedCall (ignoreTimeScale defaults to true) to end MC walks and turns; on
		/// wall-clock time those fire early while a video renders slower than real time, during pause and at
		/// low speed, and the performer slides to its mark in the standing pose.
		/// </summary>
		public static bool IndependentUpdateFollowsGameTime;

		private void Awake()
		{
			inspectorUpdater = 0;
			_unscaledTime = global::UnityEngine.Time.realtimeSinceStartup;
		}

		private void Start()
		{
			if (global::DG.Tweening.DOTween.instance != this)
			{
				_duplicateToDestroy = true;
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private void Update()
		{
			_unscaledDeltaTime = global::UnityEngine.Time.realtimeSinceStartup - _unscaledTime;
			if (global::DG.Tweening.DOTween.useSmoothDeltaTime && _unscaledDeltaTime > global::DG.Tweening.DOTween.maxSmoothUnscaledTime)
			{
				_unscaledDeltaTime = global::DG.Tweening.DOTween.maxSmoothUnscaledTime;
			}
			if (TweenManager.hasActiveDefaultTweens)
			{
				float num = ((!global::DG.Tweening.DOTween.useSmoothDeltaTime) ? global::UnityEngine.Time.deltaTime : global::UnityEngine.Time.smoothDeltaTime);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
				float unscaledDeltaTime = IndependentUpdateFollowsGameTime ? num : _unscaledDeltaTime;
				float timeScale = global::DG.Tweening.DOTween.timeScale;
				TweenManager.Update(global::DG.Tweening.UpdateType.Normal, num * timeScale, timeScale * unscaledDeltaTime);
			}
			_unscaledTime = global::UnityEngine.Time.realtimeSinceStartup;
			if (!global::DG.Tweening.DOTween.isUnityEditor)
			{
				return;
			}
			inspectorUpdater++;
			if (global::DG.Tweening.DOTween.showUnityEditorReport && TweenManager.hasActiveTweens)
			{
				if (TweenManager.totActiveTweeners > global::DG.Tweening.DOTween.maxActiveTweenersReached)
				{
					global::DG.Tweening.DOTween.maxActiveTweenersReached = TweenManager.totActiveTweeners;
				}
				if (TweenManager.totActiveSequences > global::DG.Tweening.DOTween.maxActiveSequencesReached)
				{
					global::DG.Tweening.DOTween.maxActiveSequencesReached = TweenManager.totActiveSequences;
				}
			}
		}

		private void LateUpdate()
		{
			if (TweenManager.hasActiveLateTweens)
			{
				float num = ((!global::DG.Tweening.DOTween.useSmoothDeltaTime) ? global::UnityEngine.Time.deltaTime : global::UnityEngine.Time.smoothDeltaTime);
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::DG.Tweening.DOTween).TypeHandle);
				float unscaledDeltaTime = IndependentUpdateFollowsGameTime ? num : _unscaledDeltaTime;
				float timeScale = global::DG.Tweening.DOTween.timeScale;
				TweenManager.Update(global::DG.Tweening.UpdateType.Late, num * timeScale, timeScale * unscaledDeltaTime);
			}
		}

		private void FixedUpdate()
		{
			if (TweenManager.hasActiveFixedTweens && global::UnityEngine.Time.timeScale > 0f)
			{
				float num = ((!global::DG.Tweening.DOTween.useSmoothDeltaTime) ? global::UnityEngine.Time.deltaTime : global::UnityEngine.Time.smoothDeltaTime);
				bool useSmoothDeltaTime = global::DG.Tweening.DOTween.useSmoothDeltaTime;
				float timeScale = global::DG.Tweening.DOTween.timeScale;
				float num2 = ((!useSmoothDeltaTime) ? global::UnityEngine.Time.deltaTime : global::UnityEngine.Time.smoothDeltaTime);
				float timeScale2 = global::UnityEngine.Time.timeScale;
				float timeScale3 = global::DG.Tweening.DOTween.timeScale;
				TweenManager.Update(global::DG.Tweening.UpdateType.Fixed, num * timeScale, (IndependentUpdateFollowsGameTime ? num2 : num2 / timeScale2) * timeScale3);
			}
		}

		private void OnDrawGizmos()
		{
			if (!global::DG.Tweening.DOTween.drawGizmos || !global::DG.Tweening.DOTween.isUnityEditor)
			{
				return;
			}
			int count = global::DG.Tweening.DOTween.GizmosDelegates.Count;
			if (count < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::DG.Tweening.DOTween.GizmosDelegates[num]();
				if (count + -1 == num)
				{
					break;
				}
				num++;
			}
		}

		private void OnDestroy()
		{
			if (_duplicateToDestroy)
			{
				return;
			}
			if (global::DG.Tweening.DOTween.showUnityEditorReport)
			{
				object[] array = new object[4];
				string text;
				if ("REPORT > Max overall simultaneous active Tweeners/Sequences: " != null)
				{
					if (!("REPORT > Max overall simultaneous active Tweeners/Sequences: " is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text = "REPORT > Max overall simultaneous active Tweeners/Sequences: ";
				}
				else
				{
					text = null;
				}
				array[0] = text;
				array[1] = global::DG.Tweening.DOTween.maxActiveTweenersReached;
				string text2;
				if ("/" != null)
				{
					if (!("/" is object))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					text2 = "/";
				}
				else
				{
					text2 = null;
				}
				array[2] = text2;
				object obj3 = global::DG.Tweening.DOTween.maxActiveSequencesReached;
				if (obj3 != null)
				{
					array[3] = obj3;
					Debugger.LogReport(string.Concat(array));
				}
				else
				{
					array[3] = obj3;
					Debugger.LogReport(string.Concat(array));
				}
			}
			if (global::DG.Tweening.DOTween.instance == this)
			{
				global::DG.Tweening.DOTween.instance = null;
			}
		}

		private void OnApplicationQuit()
		{
			global::DG.Tweening.DOTween.isQuitting = true;
		}

		public global::DG.Tweening.IDOTweenInit SetCapacity(int tweenersCapacity, int sequencesCapacity)
		{
			TweenManager.SetCapacities(tweenersCapacity, sequencesCapacity);
			return this;
		}

		internal global::System.Collections.IEnumerator WaitForCompletion(global::DG.Tweening.Tween t)
		{
			while (t.active && !t.isComplete)
			{
				yield return null;
			}
		}

		internal global::System.Collections.IEnumerator WaitForRewind(global::DG.Tweening.Tween t)
		{
			while (t.active)
			{
				if (!t.playedOnce)
				{
					yield return null;
					continue;
				}
				int completedLoops = t.completedLoops;
				if (!(t.position * (float)(completedLoops + 1) > 0f))
				{
					break;
				}
				yield return null;
			}
		}

		internal global::System.Collections.IEnumerator WaitForKill(global::DG.Tweening.Tween t)
		{
			while (t.active)
			{
				yield return null;
			}
		}

		internal global::System.Collections.IEnumerator WaitForElapsedLoops(global::DG.Tweening.Tween t, int elapsedLoops)
		{
			while (t.active && t.completedLoops < elapsedLoops)
			{
				yield return null;
			}
		}

		internal global::System.Collections.IEnumerator WaitForPosition(global::DG.Tweening.Tween t, float position)
		{
			while (t.active)
			{
				int completedLoops = t.completedLoops;
				if (!(t.position * (float)(completedLoops + 1) < position))
				{
					break;
				}
				yield return null;
			}
		}

		internal global::System.Collections.IEnumerator WaitForStart(global::DG.Tweening.Tween t)
		{
			while (t.active && !t.playedOnce)
			{
				yield return null;
			}
		}

		internal static void Create()
		{
			if (!(global::DG.Tweening.DOTween.instance != null))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("[DOTween]");
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				global::DG.Tweening.DOTween.instance = gameObject.AddComponent<DOTweenComponent>();
			}
		}

		internal static void DestroyInstance()
		{
			if (global::DG.Tweening.DOTween.instance != null)
			{
				UnityEngine.Object.Destroy(global::DG.Tweening.DOTween.instance.gameObject);
			}
			global::DG.Tweening.DOTween.instance = null;
		}
	}
}
