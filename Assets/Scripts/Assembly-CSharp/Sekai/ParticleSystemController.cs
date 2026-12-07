using System;
using UnityEngine;

namespace Sekai
{
	public class ParticleSystemController : global::UnityEngine.MonoBehaviour
	{
		private global::UnityEngine.ParticleSystem particleSystem;

		private global::UnityEngine.ParticleSystem[] particleSystems;

		private global::UnityEngine.ParticleSystemRenderer[] renderers;

		private bool isPlayInternal;

		public bool IsPlaying
		{
			get
			{
				global::UnityEngine.ParticleSystem[] array = particleSystems;
				int num = 0;
				long num2 = 0L;
				int num3 = 0;
				while (num < array.Length)
				{
					int particleCount = array[(nint)num2].particleCount;
					array = particleSystems;
					num++;
					num2++;
					num3 = particleCount + num3;
				}
				bool isPlaying = particleSystem.isPlaying;
				return num3 > 0 || isPlaying;
			}
		}

		private void Awake()
		{
			particleSystem = GetComponentInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
			particleSystems = GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true);
			global::UnityEngine.ParticleSystemRenderer[] componentsInChildren = GetComponentsInChildren<global::UnityEngine.ParticleSystemRenderer>(includeInactive: true);
			particleSystem.Clear(withChildren: true);
			particleSystem.Stop(withChildren: true);
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			int num = 4;
			long num2 = 4L;
			while (true)
			{
				int num3 = array.Length;
				if (num + -4 >= num3)
				{
					return;
				}
				if ((uint)(num + -4) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)(num2 + -4L)].Clear(withChildren: true);
				global::UnityEngine.ParticleSystem[] array2 = particleSystems;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					break;
				}
				array2[(nint)(num2 + -4L)].Stop(withChildren: true);
				array = particleSystems;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		private void Update()
		{
			if (isPlayInternal && !IsPlaying)
			{
				Stop();
			}
		}

		public void Play()
		{
			global::UnityEngine.ParticleSystem[] array;
			if (isPlayInternal)
			{
				particleSystem?.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				array = particleSystems;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
					array = particleSystems;
					num++;
					num2++;
				}
			}
			else
			{
				array = particleSystems;
			}
			int num3 = 0;
			long num4 = 0L;
			while (num3 < array.Length)
			{
				array[(nint)num4].Play(withChildren: true);
				array = particleSystems;
				num3++;
				num4++;
			}
			particleSystem?.Play(withChildren: true);
			isPlayInternal = true;
		}

		public void Stop()
		{
			particleSystem?.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			global::UnityEngine.ParticleSystem[] array = particleSystems;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
				array = particleSystems;
				num++;
				num2++;
			}
			isPlayInternal = false;
		}
	}
}
