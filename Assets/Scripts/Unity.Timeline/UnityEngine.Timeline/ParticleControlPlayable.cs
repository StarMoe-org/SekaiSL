using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public class ParticleControlPlayable : global::UnityEngine.Playables.PlayableBehaviour
	{
		private const float kUnsetTime = float.MaxValue;

		private float m_LastPlayableTime = float.MaxValue;

		private float m_LastParticleTime = float.MaxValue;

		private uint m_RandomSeed = 1u;

		public global::UnityEngine.ParticleSystem particleSystem { get; private set; }

		public static global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ParticleControlPlayable> Create(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.ParticleSystem component, uint randomSeed)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ParticleControlPlayable> result;
			if (!(component == null))
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ParticleControlPlayable>.Create(graph);
				result.GetBehaviour().Initialize(component, randomSeed);
			}
			else
			{
				result = global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ParticleControlPlayable>.Null;
			}
			return result;
		}

		public void Initialize(global::UnityEngine.ParticleSystem ps, uint randomSeed)
		{
			uint randomSeed2 = global::System.Math.Max(1u, randomSeed);
			particleSystem = ps;
			m_RandomSeed = randomSeed2;
			SetRandomSeed(particleSystem, m_RandomSeed);
		}

		private static void SetRandomSeed(global::UnityEngine.ParticleSystem particleSystem, uint randomSeed)
		{
			if (particleSystem == null)
			{
				return;
			}
			particleSystem.Stop(withChildren: true, global::UnityEngine.ParticleSystemStopBehavior.StopEmittingAndClear);
			if (particleSystem.useAutoRandomSeed)
			{
				particleSystem.useAutoRandomSeed = false;
				particleSystem.randomSeed = randomSeed;
			}
			if (particleSystem.subEmitters.subEmittersCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				SetRandomSeed(particleSystem.subEmitters.GetSubEmitterSystem(num), randomSeed + 1 + (uint)num);
				if (num + 1 >= particleSystem.subEmitters.subEmittersCount)
				{
					break;
				}
				num++;
			}
		}

		public override void PrepareFrame(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData data)
		{
			if (!(this.particleSystem == null))
			{
				if (!this.particleSystem.gameObject.activeInHierarchy)
				{
					m_LastPlayableTime = float.MaxValue;
					return;
				}
				double time = playable.GetTime();
				float time2 = this.particleSystem.time;
				if (!(m_LastPlayableTime > (float)time))
				{
					float lastParticleTime = m_LastParticleTime;
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					if (global::System.Math.Abs(lastParticleTime - time2) < ((!(((!(global::System.Math.Abs(time2) > global::System.Math.Abs(lastParticleTime))) ? global::System.Math.Abs(lastParticleTime) : global::System.Math.Abs(time2)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(time2) > global::System.Math.Abs(lastParticleTime))) ? global::System.Math.Abs(lastParticleTime) : global::System.Math.Abs(time2)) * 1E-06f)))
					{
						float lastPlayableTime = m_LastPlayableTime;
						if (lastPlayableTime < (float)time)
						{
							Simulate((float)time - lastPlayableTime, restart: false);
						}
					}
					else
					{
						Simulate((float)time, restart: true);
					}
				}
				else
				{
					Simulate((float)time, restart: true);
				}
				global::UnityEngine.ParticleSystem particleSystem = this.particleSystem;
				m_LastPlayableTime = (float)time;
				m_LastParticleTime = particleSystem.time;
			}
			else
			{
				m_LastPlayableTime = float.MaxValue;
			}
		}

		public override void OnBehaviourPlay(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			m_LastPlayableTime = float.MaxValue;
		}

		public override void OnBehaviourPause(global::UnityEngine.Playables.Playable playable, global::UnityEngine.Playables.FrameData info)
		{
			m_LastPlayableTime = float.MaxValue;
		}

		private void Simulate(float time, bool restart)
		{
			float maximumDeltaTime = global::UnityEngine.Time.maximumDeltaTime;
			if (restart)
			{
				particleSystem.Simulate(0f, withChildren: false, restart: true, fixedTimeStep: false);
			}
			float num2;
			if (maximumDeltaTime < time)
			{
				float num = time;
				while (true)
				{
					particleSystem.Simulate(maximumDeltaTime, withChildren: false, restart: false, fixedTimeStep: false);
					if (!(num - maximumDeltaTime > maximumDeltaTime))
					{
						break;
					}
					num -= maximumDeltaTime;
				}
				num2 = num - maximumDeltaTime;
			}
			else
			{
				num2 = time;
			}
			if (num2 > 0f)
			{
				particleSystem.Simulate(num2, withChildren: false, restart: false, fixedTimeStep: false);
			}
		}
	}
}
