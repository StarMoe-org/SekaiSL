using System;
using System.Collections;
using System.Linq;
using CP;
using Sekai;
using Sekai.Live;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

[global::System.SerializableAttribute]
public class LiveEffectBehaviour : global::UnityEngine.Playables.PlayableBehaviour
{
	public string parentNodeName;

	public global::UnityEngine.GameObject prefab;

	public global::UnityEngine.AnimationClip clip;

	private global::UnityEngine.Animator animator;

	private global::UnityEngine.GameObject go;

	private global::UnityEngine.ParticleSystem[] particleSystems = new global::UnityEngine.ParticleSystem[0];

	private global::UnityEngine.Animator[] particleSystemAnimators = new global::UnityEngine.Animator[0];

	private float[] particleSystemAnimatorInitSpeeds;

	private float liveEffectAnimatorInitSpeed;

	private global::UnityEngine.Renderer[] renderers = new global::UnityEngine.Renderer[0];

	public global::UnityEngine.Transform trackBinding;

	private bool isActiveBeforeParentObj = true;

	private global::UnityEngine.GameObject parentNodeObj;

	private global::Sekai.Live.LiveEffectTimelineManager _liveEffectTimelineManager;

	private float _particlePlayTime;

	private global::UnityEngine.Playables.PlayableGraph playableGraph;

	private global::UnityEngine.Animations.AnimationClipPlayable playableClip;

	private float playablePreTime;

	public bool IsCalledParticlePlay { get; private set; }

	public void Setup(global::UnityEngine.Transform trackBinding, global::Sekai.Live.LiveEffectTimelineManager manager)
	{
		this.trackBinding = trackBinding;
		_liveEffectTimelineManager = manager;
	}

	private void PlayParticle(float time)
	{
		global::UnityEngine.Renderer[] array;
		int num;
		long num2;
		if (trackBinding != null)
		{
			if (!(trackBinding.gameObject != null))
			{
				array = renderers;
				num = 0;
				num2 = 0L;
			}
			else if (trackBinding.gameObject.activeSelf)
			{
				array = renderers;
				num = 0;
				num2 = 0L;
			}
			else
			{
				trackBinding.gameObject.SetActive(value: true);
				array = renderers;
				num = 0;
				num2 = 0L;
			}
		}
		else
		{
			array = renderers;
			num = 0;
			num2 = 0L;
		}
		while (num < array.Length)
		{
			array[(nint)num2].enabled = true;
			array = renderers;
			num++;
			num2++;
		}
		global::UnityEngine.ParticleSystem[] array2 = particleSystems;
		int num3 = 0;
		long num4 = 0L;
		while (num3 < array2.Length)
		{
			global::UnityEngine.ParticleSystem particleSystem = array2[(nint)num4];
			if (!particleSystem.isPaused || particleSystem.main.simulationSpace != global::UnityEngine.ParticleSystemSimulationSpace.World)
			{
				particleSystem.Simulate(time, withChildren: false, restart: true);
			}
			particleSystem.Play(withChildren: false);
			array2 = particleSystems;
			num3++;
			num4++;
		}
		global::UnityEngine.Animator[] array3 = particleSystemAnimators;
		if (array3 != null && particleSystemAnimatorInitSpeeds != null)
		{
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				int num7 = array3.Length;
				if (num5 >= num7)
				{
					break;
				}
				if ((uint)num5 >= (uint)num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				float[] array4 = particleSystemAnimatorInitSpeeds;
				if ((uint)num5 >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Animator animator = array3[(nint)num6];
				if (animator is null)
				{
					throw new global::System.NullReferenceException();
				}
				animator.speed = array4[(nint)num6];
				array3 = particleSystemAnimators;
				num5++;
				num6++;
			}
		}
		if (clip == null && this.animator != null)
		{
			this.animator.speed = liveEffectAnimatorInitSpeed;
		}
	}

	private global::UnityEngine.Transform FindChild(global::UnityEngine.Transform transform, string[] parentNodeElements, int index = 0)
	{
		int num = parentNodeElements.Length;
		if (num <= index)
		{
			return transform;
		}
		if ((uint)index >= (uint)num)
		{
			throw new global::System.IndexOutOfRangeException();
		}
		if (transform is null)
		{
			throw new global::System.NullReferenceException();
		}
		string text = parentNodeElements[index];
		global::System.Collections.IEnumerator enumerator = transform.GetEnumerator();
		global::UnityEngine.Transform transform2;
		try
		{
			do
			{
				if (!enumerator.MoveNext())
				{
					transform2 = null;
					break;
				}
				global::UnityEngine.Transform transform3 = (global::UnityEngine.Transform)enumerator.Current;
				transform2 = ((transform3.name == text) ? FindChild(transform3, parentNodeElements, index + 1) : ((index == 0) ? FindChild(transform3, parentNodeElements) : null));
			}
			while (!(transform2 != null));
		}
		finally
		{
			global::System.IDisposable disposable = enumerator as global::System.IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return transform2;
	}

	public override void OnPlayableCreate(global::UnityEngine.Playables.Playable playable)
	{
		base.OnPlayableCreate(playable);
		if (prefab != null)
		{
			prefab.SetActive(value: false);
			go = UnityEngine.Object.Instantiate(prefab, (UnityEngine.Transform)null);
			global::CP.GameObjectUtility.ChangeLayer(go, global::Sekai.LayerID.LiveMV, includeChildren: true);
		}
		if (go != null)
		{
			global::UnityEngine.Animator animator = go.GetComponentInChildren<global::UnityEngine.Animator>();
			if (animator is null)
			{
				animator = go.AddComponent<global::UnityEngine.Animator>();
			}
			this.animator = animator;
			if (clip == null)
			{
				liveEffectAnimatorInitSpeed = this.animator.speed;
			}
			particleSystems = go.GetComponentsInChildren<global::UnityEngine.ParticleSystem>();
			particleSystemAnimators = null;
			particleSystemAnimatorInitSpeeds = null;
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			if (array != null)
			{
				particleSystemAnimators = (from p in array
					select p.GetComponent<global::UnityEngine.Animator>() into a
					where a != null
					select a).ToArray();
				particleSystemAnimatorInitSpeeds = new float[particleSystemAnimators.Length];
				global::UnityEngine.Animator[] array2 = particleSystemAnimators;
				int num = 0;
				long num2 = 0L;
				while (num < array2.Length)
				{
					global::UnityEngine.Animator animator2 = array2[(nint)num2];
					particleSystemAnimatorInitSpeeds[(nint)num2] = animator2.speed;
					array2 = particleSystemAnimators;
					num++;
					num2++;
				}
			}
			renderers = go.GetComponentsInChildren<global::UnityEngine.Renderer>();
			global::UnityEngine.ParticleSystem[] array3 = particleSystems;
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array3.Length)
			{
				array3[0].Play(withChildren: false);
				particleSystems[0].Stop(withChildren: false, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				particleSystems[(nint)num4].randomSeed = 0u;
				array3 = particleSystems;
				num3++;
				num4++;
			}
			global::UnityEngine.Renderer[] array4 = renderers;
			int num5 = 0;
			long num6 = 0L;
			while (num5 < array4.Length)
			{
				array4[(nint)num6].enabled = false;
				array4 = renderers;
				num5++;
				num6++;
			}
			go.SetActive(value: true);
		}
		if (this.animator != null && clip != null)
		{
			global::UnityEngine.Playables.PlayableGraph graph = global::UnityEngine.Playables.PlayableGraph.Create();
			global::UnityEngine.AnimationClip animationClip = clip;
			playableGraph = graph;
			global::UnityEngine.Animations.AnimationClipPlayable animationClipPlayable = global::UnityEngine.Animations.AnimationClipPlayable.Create(graph, animationClip);
			global::UnityEngine.Animator animator3 = this.animator;
			playableClip = animationClipPlayable;
			global::UnityEngine.Animations.AnimationPlayableOutput.Create(playableGraph, animator3.name, this.animator).SetSourcePlayable(playableClip);
			playableGraph.Play();
			playableClip.SetPlayState(global::UnityEngine.Playables.PlayState.Paused);
		}
	}

	public override void OnPlayableDestroy(global::UnityEngine.Playables.Playable playable)
	{
		base.OnPlayableDestroy(playable);
		if (playableGraph.IsValid())
		{
			playableGraph.Destroy();
		}
		UnityEngine.Object.DestroyImmediate(go);
		renderers = new global::UnityEngine.Renderer[0];
		particleSystems = new global::UnityEngine.ParticleSystem[0];
	}

	public override void OnGraphStart(global::UnityEngine.Playables.Playable playable)
	{
		base.OnGraphStart(playable);
		global::UnityEngine.Transform transform = trackBinding;
		if (transform != null && !string.IsNullOrEmpty(parentNodeName))
		{
			transform = FindChild(transform, parentNodeName.Split("/"));
			parentNodeObj = transform.gameObject;
		}
		if (go != null)
		{
			go.transform.SetParent(transform, worldPositionStays: false);
		}
	}

	public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
	{
		base.OnBehaviourPlay(playable, info);
		global::Sekai.Live.LiveEffectTimelineManager liveEffectTimelineManager = _liveEffectTimelineManager;
		IsCalledParticlePlay = true;
		if (liveEffectTimelineManager.IsNowPlaying)
		{
			double time = playable.GetTime();
			_particlePlayTime = (float)time;
			PlayParticle((float)time);
			IsCalledParticlePlay = false;
		}
	}

	public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		switch (playable.GetPlayState())
		{
		case global::UnityEngine.Playables.PlayState.Paused:
		{
			global::UnityEngine.Renderer[] array3 = renderers;
			long num4 = 4L;
			while (num4 + -4L < array3.Length)
			{
				if (array3[(nint)(num4 + -4L)] != null)
				{
					renderers[(nint)(num4 + -4L)].enabled = false;
				}
				array3 = renderers;
				num4++;
			}
			break;
		}
		case global::UnityEngine.Playables.PlayState.Playing:
		{
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			long num = 4L;
			while (num + -4L < array.Length)
			{
				if (array[(nint)(num + -4L)] != null)
				{
					particleSystems[(nint)(num + -4L)].Pause(withChildren: false);
				}
				array = particleSystems;
				num++;
			}
			global::UnityEngine.Animator[] array2 = particleSystemAnimators;
			if (array2 != null)
			{
				int num2 = 0;
				long num3 = 0L;
				while (num2 < array2.Length)
				{
					array2[(nint)num3].speed = 0f;
					array2 = particleSystemAnimators;
					num2++;
					num3++;
				}
			}
			if (clip == null && animator != null)
			{
				animator.speed = 0f;
			}
			if (playableClip.IsValid() && playableClip.GetPlayState() == global::UnityEngine.Playables.PlayState.Playing)
			{
				playableClip.Pause();
			}
			break;
		}
		}
	}

	public override void ProcessFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info, object playerData)
	{
		double time = playable.GetTime();
		global::Sekai.Live.LiveEffectTimelineManager liveEffectTimelineManager = _liveEffectTimelineManager;
		if (liveEffectTimelineManager.IsNowPlaying && liveEffectTimelineManager.IsSwitchExecutable && IsCalledParticlePlay)
		{
			PlayParticle((float)time - _particlePlayTime);
			_liveEffectTimelineManager.IsSwitchExecutable = false;
		}
		if (!isActiveBeforeParentObj && parentNodeObj != null && parentNodeObj.activeSelf)
		{
			PlayParticle((float)time);
		}
		if (playableClip.IsValid())
		{
			playableClip.SetTime((float)time);
		}
		if (parentNodeObj != null)
		{
			isActiveBeforeParentObj = parentNodeObj.activeSelf;
		}
		base.ProcessFrame(playable, info, playerData);
	}

	public void OnRetry()
	{
		global::UnityEngine.ParticleSystem[] array = particleSystems;
		if (array == null)
		{
			return;
		}
		if (array.Length >= 1)
		{
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				array[(nint)num].Simulate(0f, withChildren: false, restart: true);
				if (num2 + 1 >= array.Length)
				{
					break;
				}
				num++;
				num2++;
			}
			_liveEffectTimelineManager.OnRetry();
		}
		else
		{
			_liveEffectTimelineManager.OnRetry();
		}
	}
}
