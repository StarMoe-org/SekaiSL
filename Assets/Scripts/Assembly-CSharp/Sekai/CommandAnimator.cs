using System;
using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using CriWare;
using UnityEngine;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	[global::UnityEngine.ExecuteInEditMode]
	public class CommandAnimator : global::UnityEngine.MonoBehaviour
	{
		public enum StopBehaviour
		{
			None,
			DestroyMySelf
		}

		public enum FinishBehaviour
		{
			None,
			AutoStop
		}

		public enum State
		{
			Ready,
			Play,
			Stopping,
			Stopped
		}

		private string STOP_ANIMATION_NAME = "Stop";

		[global::UnityEngine.SerializeField]
		protected StopBehaviour stopBehaviour;

		[global::UnityEngine.SerializeField]
		protected FinishBehaviour finishBehaviour;

		[global::UnityEngine.SerializeField]
		protected bool playOnEnable = true;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Animator mainAnimator;

		[global::UnityEngine.SerializeField]
		protected CommandAnimator[] dependAnimators;

		protected float loopSeVolume = 1f;

		protected float loopSeFadeTime = 0.25f;

		protected global::UnityEngine.ParticleSystem[] dependParticles;

		protected global::System.Collections.Generic.Dictionary<string, uint> playLoopSeMap;

		private bool isSetDeleteMySelf;

		protected State state;

		private float stopAnimationWait;

		private global::System.Collections.IEnumerator autoStopCoroutine;

		private global::System.Collections.Generic.HashSet<string> _ignoreSeMap;

		public State CurrentState => state;

		protected virtual void Awake()
		{
			state = State.Ready;
			autoStopCoroutine = null;
			isSetDeleteMySelf = false;
			playLoopSeMap = new global::System.Collections.Generic.Dictionary<string, uint>();
			if (mainAnimator == null)
			{
				mainAnimator = GetComponent<global::UnityEngine.Animator>();
			}
			_ignoreSeMap = null;
		}

		protected virtual void Start()
		{
			dependParticles = GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
		}

		public virtual void OnEnable()
		{
			if (playOnEnable)
			{
				Play();
			}
		}

		public virtual void Play()
		{
			if (mainAnimator != null)
			{
				mainAnimator.enabled = true;
				if (finishBehaviour == FinishBehaviour.AutoStop)
				{
					SetupAutoStop();
				}
				state = State.Play;
			}
		}

		public void Play(string animationName)
		{
			if (mainAnimator != null)
			{
				mainAnimator.enabled = true;
				mainAnimator.Play(animationName, 0, 0f);
				if (finishBehaviour == FinishBehaviour.AutoStop)
				{
					SetupAutoStop();
				}
			}
		}

		public void AddIgnoreSe(string seName)
		{
			global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
			if (ignoreSeMap == null)
			{
				_ignoreSeMap = new global::System.Collections.Generic.HashSet<string>();
				ignoreSeMap = _ignoreSeMap;
			}
			if (!ignoreSeMap.Contains(seName))
			{
				_ignoreSeMap.Add(seName);
			}
		}

		public void RemoveIgnoreSe(string seName)
		{
			global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
			if (ignoreSeMap != null && ignoreSeMap.Contains(seName))
			{
				_ignoreSeMap.Remove(seName);
			}
		}

		public void ClearIgnoreSe()
		{
			_ignoreSeMap?.Clear();
		}

		protected void SetupAutoStop()
		{
			if (isSetDeleteMySelf)
			{
				return;
			}
			global::UnityEngine.Animator animator = mainAnimator;
			try
			{
				if (animator != null)
				{
					float length = mainAnimator.GetCurrentAnimatorStateInfo(0).length;
					isSetDeleteMySelf = true;
					autoStopCoroutine = AutoStopCurrent();
					global::UnityEngine.Coroutine coroutine = StartCoroutine(autoStopCoroutine);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private global::System.Collections.IEnumerator AutoStopCurrent()
		{
			yield return new global::UnityEngine.WaitForEndOfFrame();
			yield return new global::UnityEngine.WaitForSeconds(mainAnimator.GetCurrentAnimatorStateInfo(0).length);
			if (gameObject != null)
			{
				Stop();
			}
			autoStopCoroutine = null;
		}

		private global::System.Collections.IEnumerator AutoStop(float time)
		{
			yield return new global::UnityEngine.WaitForSeconds(time);
			if (gameObject != null)
			{
				Stop();
			}
			autoStopCoroutine = null;
		}

		public virtual void Stop()
		{
			try
			{
				global::System.Collections.IEnumerator enumerator = autoStopCoroutine;
				state = State.Stopping;
				stopAnimationWait = 0f;
				if (enumerator != null)
				{
					StopCoroutine(enumerator);
					autoStopCoroutine = null;
				}
				global::UnityEngine.ParticleSystem[] array = dependParticles;
				if (array != null && array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						array[(nint)num].Stop();
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				CommandAnimator[] array2 = dependAnimators;
				if (array2 != null && array2.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						array2[(nint)num3].Stop();
						if (num4 + 1 >= array2.Length)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				if (mainAnimator != null && mainAnimator.runtimeAnimatorController != null)
				{
					global::UnityEngine.AnimationClip animationClip = mainAnimator.runtimeAnimatorController.animationClips.FirstOrDefault((global::UnityEngine.AnimationClip x) => x.name == STOP_ANIMATION_NAME);
					if (!(mainAnimator != null) || !(animationClip == null))
					{
						mainAnimator.enabled = true;
						mainAnimator.Play(STOP_ANIMATION_NAME, 0, 0f);
						float length = animationClip.length;
						stopAnimationWait = length;
						goto IL_03a0;
					}
					mainAnimator.enabled = false;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			IL_03a0:
			StartCoroutine(WaitAllStop());
		}

		private void FinishLoopSE()
		{
			if (playLoopSeMap.Count < 1)
			{
				return;
			}
			foreach (uint value in playLoopSeMap.Values)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopSE(value);
			}
			playLoopSeMap.Clear();
		}

		public virtual void ForceStop()
		{
			try
			{
				global::System.Collections.IEnumerator enumerator = autoStopCoroutine;
				state = State.Stopped;
				stopAnimationWait = 0f;
				if (enumerator != null)
				{
					StopCoroutine(enumerator);
					autoStopCoroutine = null;
				}
				global::UnityEngine.ParticleSystem[] array = dependParticles;
				if (array != null && array.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						array[(nint)num].gameObject.SetActive(value: false);
						if (num2 + 1 >= array.Length)
						{
							break;
						}
						num++;
						num2++;
					}
				}
				CommandAnimator[] array2 = dependAnimators;
				if (array2 != null && array2.Length >= 1)
				{
					long num3 = 0L;
					int num4 = 0;
					while (true)
					{
						array2[(nint)num3].ForceStop();
						if (num4 + 1 >= array2.Length)
						{
							break;
						}
						num3++;
						num4++;
					}
				}
				FinishLoopSE();
				if (mainAnimator != null)
				{
					mainAnimator.enabled = false;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
			if (stopBehaviour == StopBehaviour.DestroyMySelf)
			{
				DestroyMySelf();
			}
		}

		private global::System.Collections.IEnumerator WaitAllStop()
		{
			float startTime = global::UnityEngine.Time.realtimeSinceStartup;
			while (IsAliveParticles())
			{
				yield return null;
			}
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			float num = stopAnimationWait;
			if (num > 0f)
			{
				float num2 = startTime;
				stopAnimationWait = num - (realtimeSinceStartup - num2);
				yield return new global::UnityEngine.WaitForSeconds(num - (realtimeSinceStartup - num2));
				mainAnimator.enabled = false;
			}
			FinishLoopSE();
			StopBehaviour stopBehaviour = this.stopBehaviour;
			state = State.Stopped;
			if (stopBehaviour == StopBehaviour.DestroyMySelf)
			{
				DestroyMySelf();
			}
		}

		protected virtual void DestroyMySelf()
		{
			UnityEngine.Object.Destroy(gameObject);
		}

		protected virtual bool IsAliveParticles()
		{
			global::UnityEngine.ParticleSystem[] array = dependParticles;
			if (array == null || array.Length < 1)
			{
				return false;
			}
			long num = 0L;
			try
			{
				while (true)
				{
					global::UnityEngine.ParticleSystem particleSystem = array[(nint)num];
					if (!(particleSystem == null) && particleSystem.IsAlive())
					{
						break;
					}
					if (num + 1L >= array.Length)
					{
						return false;
					}
					num++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
				return false;
			}
			return true;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPlaySE(string seName)
		{
			try
			{
				global::System.Collections.Generic.HashSet<string> ignoreSeMap = _ignoreSeMap;
				if (ignoreSeMap != null)
				{
					if (!ignoreSeMap.Contains(seName))
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
					}
				}
				else
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot(seName);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnSetEnvironmentSEVolume(float volume)
		{
			loopSeVolume = volume;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnSetEnvironmentSEFadeTime(float fadeTime)
		{
			loopSeFadeTime = fadeTime;
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPlayEnvironmentSE(string seName)
		{
			try
			{
				uint num = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayEnvironmentSE(seName, loopSeFadeTime, loopSeVolume);
				global::CriWare.CriAtomExPlayback? playback = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.GetPlayback(num);
				if (!playLoopSeMap.ContainsKey(seName))
				{
					playLoopSeMap.Add(seName, num);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnStopEnvironmentSE(string seName)
		{
			try
			{
				if (playLoopSeMap.ContainsKey(seName))
				{
					uint num = playLoopSeMap[seName];
					bool flag = playLoopSeMap.Remove(seName);
				}
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopEnvironmentSE(loopSeFadeTime);
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnPlayParticle(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					global::UnityEngine.ParticleSystem component = transform.GetComponent<global::UnityEngine.ParticleSystem>();
					if (!(component == null))
					{
						component.Play(withChildren: true);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnStopParticle(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					global::UnityEngine.ParticleSystem component = transform.GetComponent<global::UnityEngine.ParticleSystem>();
					if (!(component == null))
					{
						component.Stop();
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnPlayAnimator(string animatorCommand)
		{
			try
			{
				string[] array = animatorCommand.Split(new char[1] { ',' });
				if (array == null || array.Length < 2)
				{
					return;
				}
				string n = array[0];
				string animationName = array[1];
				global::UnityEngine.Transform transform = base.transform.Find(n);
				if (!(transform == null))
				{
					CommandAnimator component = transform.GetComponent<CommandAnimator>();
					if (!(component == null))
					{
						component.Play(animationName);
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnStopAnimator(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					CommandAnimator component = transform.GetComponent<CommandAnimator>();
					if (!(component == null))
					{
						component.Stop();
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnPlayColorFader(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					ColorFader component = transform.GetComponent<ColorFader>();
					if (!(component == null))
					{
						component.PlayColorTable();
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnStopColorFader(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					ColorFader component = transform.GetComponent<ColorFader>();
					if (!(component == null))
					{
						component.Stop();
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnStopAndResetColorFader(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (!(transform == null))
				{
					ColorFader component = transform.GetComponent<ColorFader>();
					if (!(component == null))
					{
						component.Set(component.DefaultColor);
						component.Stop();
					}
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnPlayTweener(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (transform == null)
				{
					return;
				}
				TweenBase[] components = transform.GetComponents<TweenBase>();
				if (components == null)
				{
					return;
				}
				int num = components.Length;
				if (num == 0 || num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					TweenBase tweenBase = components[(nint)num2];
					tweenBase.enabled = true;
					tweenBase.Restart();
					tweenBase.Play(TweenBase.PlayDirection.Forward);
					if (num3 + 1 >= components.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnPlayTweenerReverse(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (transform == null)
				{
					return;
				}
				TweenBase[] components = transform.GetComponents<TweenBase>();
				if (components == null)
				{
					return;
				}
				int num = components.Length;
				if (num == 0 || num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					TweenBase tweenBase = components[(nint)num2];
					tweenBase.enabled = true;
					tweenBase.Play(TweenBase.PlayDirection.Back);
					if (num3 + 1 >= components.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void OnStopUITweener(string objectPath)
		{
			try
			{
				global::UnityEngine.Transform transform = base.transform.Find(objectPath);
				if (transform == null)
				{
					return;
				}
				TweenBase[] components = transform.GetComponents<TweenBase>();
				if (components == null)
				{
					return;
				}
				int num = components.Length;
				if (num == 0 || num < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					components[(nint)num2].enabled = false;
					if (num3 + 1 >= components.Length)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}
	}
}
