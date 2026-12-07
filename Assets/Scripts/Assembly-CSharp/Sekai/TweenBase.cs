using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using ReSekai.Decompiler;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai
{
	public class TweenBase : global::UnityEngine.MonoBehaviour
	{
		public enum BehaviourType
		{
			Master,
			Reference
		}

		public enum PlayTiming
		{
			PlayOnAwake,
			PlayOnStart,
			PlayOnEnable,
			Manual
		}

		public enum PlayDirection
		{
			Forward,
			Back
		}

		public enum PlayLoopType
		{
			Once,
			Loop,
			PingPong
		}

		public enum PlayComponentType
		{
			Normal,
			UnityUI,
			CanvasGroup
		}

		[global::System.SerializableAttribute]
		public class TweenEvent : global::UnityEngine.Events.UnityEvent<global::Sekai.TweenBase>
		{
		}

		[global::UnityEngine.SerializeField]
		protected BehaviourType behaviour;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.AnimationCurve curve;

		[global::UnityEngine.SerializeField]
		protected float duration = 1f;

		[global::UnityEngine.SerializeField]
		protected float delay;

		[global::UnityEngine.SerializeField]
		protected PlayLoopType loopType;

		[global::UnityEngine.SerializeField]
		protected int loopCount;

		[global::UnityEngine.SerializeField]
		protected PlayComponentType componentType = PlayComponentType.UnityUI;

		[global::UnityEngine.SerializeField]
		protected PlayDirection direction;

		[global::UnityEngine.SerializeField]
		protected PlayTiming startTiming = PlayTiming.PlayOnEnable;

		[global::UnityEngine.SerializeField]
		protected TweenBase reference;

		[global::UnityEngine.SerializeField]
		protected bool dontKillIfDisable;

		[global::UnityEngine.SerializeField]
		protected TweenEvent onFinished;

		[global::UnityEngine.SerializeField]
		protected bool isReflesh;

		[global::UnityEngine.SerializeField]
		protected bool syncGameTime;

		protected global::DG.Tweening.Tweener tweener;

		protected ITweenTargetComponent tweenTarget;

		protected global::System.Collections.IEnumerator referenceCoroutine;

		public global::UnityEngine.AnimationCurve Curve
		{
			get
			{
				return curve;
			}
			set
			{
				curve = value;
			}
		}

		public float Duration
		{
			get
			{
				return duration;
			}
			set
			{
				duration = value;
			}
		}

		public float Delay
		{
			get
			{
				return delay;
			}
			set
			{
				delay = value;
			}
		}

		public PlayLoopType Loop
		{
			get
			{
				return loopType;
			}
			set
			{
				loopType = value;
			}
		}

		public int LoopCount
		{
			get
			{
				return loopCount;
			}
			set
			{
				loopCount = value;
			}
		}

		public PlayComponentType ComponentType
		{
			get
			{
				return componentType;
			}
			set
			{
				componentType = value;
			}
		}

		public PlayDirection Direction
		{
			get
			{
				return direction;
			}
			set
			{
				direction = value;
			}
		}

		public PlayTiming StartTiming
		{
			get
			{
				return startTiming;
			}
			set
			{
				startTiming = value;
			}
		}

		public bool DontKillIfDisable
		{
			get
			{
				return dontKillIfDisable;
			}
			set
			{
				dontKillIfDisable = value;
			}
		}

		public BehaviourType Behaviour
		{
			get
			{
				return behaviour;
			}
			set
			{
				behaviour = value;
			}
		}

		public ITweenTargetComponent TweenTarget => tweenTarget;

		public TweenBase ReferenceTween
		{
			get
			{
				return reference;
			}
			set
			{
				reference = value;
			}
		}

		public bool IsActive
		{
			get
			{
				global::DG.Tweening.Tweener tweener = this.tweener;
				if (tweener != null)
				{
					if (!tweener.IsActive())
					{
						return false;
					}
					return true;
				}
				return false;
			}
		}

		protected virtual void Awake()
		{
			tweener = null;
			SetupTarget();
			if (startTiming == PlayTiming.PlayOnAwake)
			{
				Play(direction);
			}
		}

		public virtual void SetupTarget()
		{
			switch (componentType)
			{
			case PlayComponentType.UnityUI:
				tweenTarget = new TweenTargetUnityUI();
				break;
			case PlayComponentType.Normal:
				tweenTarget = new TweenTargetNormal();
				break;
			}
			tweenTarget.Initialize(gameObject);
		}

		public void AddCallback(global::UnityEngine.Events.UnityAction<global::Sekai.TweenBase> callback)
		{
			onFinished.AddListener(callback);
		}

		public void SetCallback(global::UnityEngine.Events.UnityAction<global::Sekai.TweenBase> callback)
		{
			onFinished.RemoveAllListeners();
			onFinished.AddListener(callback);
		}

		public void ClearCallback()
		{
			onFinished.RemoveAllListeners();
		}

		protected virtual void Start()
		{
			if (startTiming == PlayTiming.PlayOnStart)
			{
				Play(direction);
			}
		}

		protected virtual void OnEnable()
		{
			if (startTiming == PlayTiming.PlayOnEnable)
			{
				Play(direction);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Refresh()
		{
			SetupTarget();
			Stop();
			Play(direction);
		}

		public virtual void Play(PlayDirection playDirection)
		{
			KillTween();
			switch (behaviour)
			{
			case BehaviourType.Master:
				PlayCore(playDirection);
				break;
			case BehaviourType.Reference:
				PlayReference();
				break;
			}
		}

		public virtual void PlayCore(PlayDirection playDirection)
		{
		}

		public virtual void PlayReference()
		{
			referenceCoroutine = PlayReferenceCore();
			StartCoroutine(referenceCoroutine);
		}

		protected global::System.Collections.IEnumerator PlayReferenceCore()
		{
			yield return null;
			while (true)
			{
				if (reference == null)
				{
					yield return null;
					continue;
				}
				if (reference.tweenTarget == null)
				{
					yield return null;
					continue;
				}
				OnReference();
				yield return null;
			}
		}

		protected virtual void OnReference()
		{
		}

		public virtual void Stop()
		{
			KillTween();
		}

		public virtual void Pause()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null && tweener.IsActive())
			{
				tweener.Pause();
			}
		}

		public virtual void Resume()
		{
			tweener?.Play();
		}

		public virtual void Restart()
		{
			tweener?.Restart();
		}

		public virtual void ForceFinish()
		{
			ToTween(1f);
			onFinished?.Invoke(this);
		}

		protected void SetTweenOptionCommon()
		{
			PlayLoopType playLoopType = this.loopType;
			int num = loopCount;
			int loops;
			global::DG.Tweening.LoopType loopType;
			if (playLoopType != PlayLoopType.PingPong)
			{
				if (playLoopType != PlayLoopType.Loop)
				{
					loops = ((playLoopType == PlayLoopType.Once) ? 1 : ((num <= 0) ? (-1) : num));
					loopType = global::DG.Tweening.LoopType.Incremental;
				}
				else
				{
					int num2 = ((num <= 0) ? (-1) : num);
					loopType = global::DG.Tweening.LoopType.Restart;
					loops = num2;
				}
			}
			else
			{
				int num3 = ((num <= 0) ? (-1) : num);
				loopType = global::DG.Tweening.LoopType.Yoyo;
				loops = num3;
			}
			global::DG.Tweening.Tweener tweener = this.tweener.SetEase(curve);
			global::DG.Tweening.Tweener tweener2 = this.tweener.SetDelay(delay);
			global::DG.Tweening.Tweener tweener3 = this.tweener.SetLoops(loops, loopType);
			global::DG.Tweening.Tweener tweener4 = this.tweener.OnComplete(() =>
			{
				KillTween();
				onFinished?.Invoke(this);
			});
			SyncGameTime();
		}

		protected void SyncGameTime()
		{
			if (syncGameTime)
			{
				float num = duration;
				float num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::UnityEngine.Time.realtimeSinceStartup, (loopType != PlayLoopType.PingPong) ? num : (num + num));
				if (!(num2 < duration))
				{
					num2 = global::ReSekai.Decompiler.NativeImports.fmodf(global::UnityEngine.Time.realtimeSinceStartup, duration);
				}
				tweener.Goto(num2, andPlay: true);
			}
		}

		protected virtual void KillTween()
		{
			global::DG.Tweening.Tweener tweener = this.tweener;
			if (tweener != null)
			{
				tweener.Kill();
				this.tweener = null;
			}
			global::System.Collections.IEnumerator enumerator = referenceCoroutine;
			if (enumerator != null)
			{
				global::CP.SystemUtility.StopCoroutine(this, enumerator);
				referenceCoroutine = null;
			}
		}

		protected virtual void ToTween(float normalizeTime)
		{
		}

		protected virtual void OnDisable()
		{
			if (!dontKillIfDisable)
			{
				KillTween();
			}
		}

		protected virtual void OnDestroy()
		{
			KillTween();
		}
	}
}
