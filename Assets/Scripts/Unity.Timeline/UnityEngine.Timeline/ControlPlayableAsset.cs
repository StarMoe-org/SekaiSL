using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[NotKeyable]
	public class ControlPlayableAsset : global::UnityEngine.Playables.PlayableAsset, IPropertyPreview, ITimelineClipAsset
	{
		private const int k_MaxRandInt = 10000;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector> k_EmptyDirectorsList = new global::System.Collections.Generic.List<global::UnityEngine.Playables.PlayableDirector>(0);

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> k_EmptyParticlesList = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>(0);

		private static readonly global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem> s_SubEmitterCollector = new global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem>();

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.ExposedReference<global::UnityEngine.GameObject> sourceGameObject;

		[global::UnityEngine.SerializeField]
		public global::UnityEngine.GameObject prefabGameObject;

		[global::UnityEngine.SerializeField]
		public bool updateParticle = true;

		[global::UnityEngine.SerializeField]
		public uint particleRandomSeed;

		[global::UnityEngine.SerializeField]
		public bool updateDirector = true;

		[global::UnityEngine.SerializeField]
		public bool updateITimeControl = true;

		[global::UnityEngine.SerializeField]
		public bool searchHierarchy;

		[global::UnityEngine.SerializeField]
		public bool active = true;

		[global::UnityEngine.SerializeField]
		public ActivationControlPlayable.PostPlaybackState postPlayback = ActivationControlPlayable.PostPlaybackState.Revert;

		private global::UnityEngine.Playables.PlayableAsset m_ControlDirectorAsset;

		private double m_Duration = global::UnityEngine.Playables.PlayableBinding.DefaultDuration;

		private bool m_SupportLoop;

		private static global::System.Collections.Generic.HashSet<global::UnityEngine.Playables.PlayableDirector> s_ProcessedDirectors = new global::System.Collections.Generic.HashSet<global::UnityEngine.Playables.PlayableDirector>();

		private static global::System.Collections.Generic.HashSet<global::UnityEngine.GameObject> s_CreatedPrefabs = new global::System.Collections.Generic.HashSet<global::UnityEngine.GameObject>();

		internal bool controllingDirectors { get; private set; }

		internal bool controllingParticles { get; private set; }

		public override double duration => m_Duration;

		public ClipCaps clipCaps => (ClipCaps)((m_SupportLoop ? 1 : 0) | 0xC);

		public void OnEnable()
		{
			if (particleRandomSeed == 0)
			{
				particleRandomSeed = (uint)global::UnityEngine.Random.Range(1, 10000);
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go)
		{
			global::UnityEngine.Playables.Playable result;
			global::UnityEngine.Playables.PlayableGraph graph2;
			if (prefabGameObject != null)
			{
				if (s_CreatedPrefabs.Contains(prefabGameObject))
				{
					object[] array = new object[1];
					string text = name;
					if (text != null)
					{
						array[0] = text;
						global::UnityEngine.Debug.LogWarningFormat("Control Track Clip ({0}) is causing a prefab to instantiate itself recursively. Aborting further instances.", array);
						graph2 = graph;
					}
					else
					{
						array[0] = text;
						global::UnityEngine.Debug.LogWarningFormat("Control Track Clip ({0}) is causing a prefab to instantiate itself recursively. Aborting further instances.", array);
						graph2 = graph;
					}
					result = global::UnityEngine.Playables.Playable.Create(graph2);
					return result;
				}
				bool flag = s_CreatedPrefabs.Add(prefabGameObject);
			}
			global::UnityEngine.Playables.Playable playable = global::UnityEngine.Playables.Playable.Null;
			global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> list = new global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable>();
			graph2 = graph;
			global::UnityEngine.IExposedPropertyTable resolver = graph2.GetResolver();
			global::UnityEngine.GameObject gameObject = sourceGameObject.Resolve(resolver);
			if (prefabGameObject != null)
			{
				global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.PrefabControlPlayable> scriptPlayable = PrefabControlPlayable.Create(parentTransform: (gameObject != null) ? gameObject.transform : null, prefabGameObject: prefabGameObject, graph: graph2);
				gameObject = scriptPlayable.GetBehaviour().prefabInstance;
				list.Add(scriptPlayable);
			}
			double defaultDuration = global::UnityEngine.Playables.PlayableBinding.DefaultDuration;
			m_SupportLoop = false;
			controllingDirectors = false;
			controllingParticles = false;
			m_Duration = defaultDuration;
			if (!(gameObject != null))
			{
				result = playable;
			}
			else
			{
				global::System.Collections.Generic.IList<global::UnityEngine.Playables.PlayableDirector> directors = ((!updateDirector) ? k_EmptyDirectorsList : GetComponent<global::UnityEngine.Playables.PlayableDirector>(gameObject));
				global::System.Collections.Generic.IList<global::UnityEngine.ParticleSystem> particleSystems = ((!updateParticle) ? k_EmptyParticlesList : GetControllableParticleSystems(gameObject));
				UpdateDurationAndLoopFlag(directors, particleSystems);
				global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
				if (component != null)
				{
					m_ControlDirectorAsset = component.playableAsset;
				}
				if (go == gameObject && prefabGameObject == null)
				{
					global::UnityEngine.Debug.LogWarningFormat("Control Playable ({0}) is referencing the same PlayableDirector component than the one in which it is playing.", name);
					bool flag2 = searchHierarchy;
					active = false;
					if (!flag2)
					{
						updateDirector = false;
					}
				}
				if (active)
				{
					CreateActivationPlayable(gameObject, graph2, list);
				}
				if (updateDirector)
				{
					SearchHierarchyAndConnectDirector(directors, graph2, list, prefabGameObject != null);
				}
				if (updateParticle)
				{
					SearchHierarchyAndConnectParticleSystem(particleSystems, graph2, list);
				}
				if (updateITimeControl)
				{
					SearchHierarchyAndConnectControlableScripts(GetControlableScripts(gameObject), graph2, list);
				}
				playable = ConnectPlayablesToMixer(graph2, list);
				result = playable;
			}
			if (prefabGameObject != null)
			{
				bool flag3 = s_CreatedPrefabs.Remove(prefabGameObject);
			}
			if (!playable.IsValid())
			{
				result = global::UnityEngine.Playables.Playable.Create(graph2);
			}
			return result;
		}

		private static global::UnityEngine.Playables.Playable ConnectPlayablesToMixer(global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> playables)
		{
			global::UnityEngine.Playables.Playable playable = global::UnityEngine.Playables.Playable.Create(graph, playables.Count);
			if (playables.Count != 0)
			{
				int num = 0;
				while (true)
				{
					ConnectMixerAndPlayable(graph, playable, playables[num], num);
					if (num + 1 == playables.Count)
					{
						break;
					}
					num++;
				}
				playable.SetPropagateSetTime(value: true);
				return playable;
			}
			playable.SetPropagateSetTime(value: true);
			return playable;
		}

		private void CreateActivationPlayable(global::UnityEngine.GameObject root, global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> outplayables)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::UnityEngine.Timeline.ActivationControlPlayable> scriptPlayable = ActivationControlPlayable.Create(graph, root, postPlayback);
			if (scriptPlayable.IsValid())
			{
				outplayables.Add(scriptPlayable);
			}
		}

		private void SearchHierarchyAndConnectParticleSystem(global::System.Collections.Generic.IEnumerable<global::UnityEngine.ParticleSystem> particleSystems, global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> outplayables)
		{
			foreach (global::UnityEngine.ParticleSystem particleSystem in particleSystems)
			{
				if (particleSystem != null)
				{
					uint randomSeed = particleRandomSeed;
					controllingParticles = true;
					outplayables.Add(ParticleControlPlayable.Create(graph, particleSystem, randomSeed));
				}
			}
		}

		private void SearchHierarchyAndConnectDirector(global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableDirector> directors, global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> outplayables, bool disableSelfReferences)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector director in directors)
			{
				if (director != null)
				{
					if (director.playableAsset != m_ControlDirectorAsset)
					{
						outplayables.Add(DirectorControlPlayable.Create(graph, director));
						controllingDirectors = true;
					}
					else if (disableSelfReferences)
					{
						director.enabled = false;
					}
				}
			}
		}

		private static void SearchHierarchyAndConnectControlableScripts(global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour> controlableScripts, global::UnityEngine.Playables.PlayableGraph graph, global::System.Collections.Generic.List<global::UnityEngine.Playables.Playable> outplayables)
		{
			foreach (global::UnityEngine.MonoBehaviour controlableScript in controlableScripts)
			{
				ITimeControl timeControl;
				if (controlableScript is not null)
				{
					timeControl = controlableScript as ITimeControl;
					if (timeControl == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					timeControl = null;
				}
				outplayables.Add(TimeControlPlayable.Create(graph, timeControl));
			}
		}

		private static void ConnectMixerAndPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable mixer, global::UnityEngine.Playables.Playable playable, int portIndex)
		{
			bool flag = ((global::UnityEngine.Playables.PlayableGraph)graph).Connect(playable, 0, mixer, portIndex);
			mixer.SetInputWeight(playable, 1f);
		}

		internal global::System.Collections.Generic.IList<T> GetComponent<T>(global::UnityEngine.GameObject gameObject)
		{
			global::System.Collections.Generic.List<T> list = new global::System.Collections.Generic.List<T>();
			if (gameObject != null)
			{
				if (searchHierarchy)
				{
					gameObject.GetComponentsInChildren(includeInactive: true, list);
				}
				else
				{
					gameObject.GetComponents(list);
				}
			}
			return list;
		}

		[global::System.Runtime.CompilerServices.IteratorStateMachineAttribute(typeof(_003CGetControlableScripts_003Ed__39))]
		internal static global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour> GetControlableScripts(global::UnityEngine.GameObject root)
		{
			_003CGetControlableScripts_003Ed__39 obj = new _003CGetControlableScripts_003Ed__39(-2);
			obj._003C_003E3__root = root;
			return obj;
		}

		internal void UpdateDurationAndLoopFlag(global::System.Collections.Generic.IList<global::UnityEngine.Playables.PlayableDirector> directors, global::System.Collections.Generic.IList<global::UnityEngine.ParticleSystem> particleSystems)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Playables.PlayableDirector> enumerator;
			double num;
			bool flag;
			if (directors.Count == 0)
			{
				if (particleSystems.Count == 0)
				{
					return;
				}
				enumerator = directors.GetEnumerator();
				num = double.NegativeInfinity;
				flag = false;
			}
			else
			{
				enumerator = directors.GetEnumerator();
				num = double.NegativeInfinity;
				flag = false;
			}
			double num2;
			bool flag2;
			try
			{
				while (true)
				{
					num2 = double.NegativeInfinity;
					flag2 = false;
					num2 = num;
					flag2 = flag;
					if (!enumerator.MoveNext())
					{
						break;
					}
					num2 = num;
					flag2 = flag;
					global::UnityEngine.Playables.PlayableDirector current = enumerator.Current;
					num2 = num;
					flag2 = flag;
					num2 = num;
					flag2 = flag;
					global::UnityEngine.Playables.PlayableAsset playableAsset = current.playableAsset;
					num2 = num;
					flag2 = flag;
					if (!(playableAsset != null))
					{
						continue;
					}
					num2 = num;
					flag2 = flag;
					global::UnityEngine.Playables.PlayableAsset playableAsset2 = current.playableAsset;
					num2 = num;
					flag2 = flag;
					num2 = num;
					flag2 = flag;
					double num3 = playableAsset2.duration;
					num2 = num;
					flag2 = flag;
					global::UnityEngine.Playables.PlayableAsset playableAsset3 = current.playableAsset;
					if (playableAsset3 is not null)
					{
						bool flag3 = playableAsset3 is TimelineAsset;
						if (flag3 && num3 > 0.0 && flag3)
						{
							DiscreteTime discreteTime = default;
							num2 = num;
							flag2 = flag;
							discreteTime = new DiscreteTime(num3);
							num2 = num;
							flag2 = flag;
							num3 = (double)new DiscreteTime(discreteTime.GetTick() + 1L);
						}
					}
					num2 = num;
					flag2 = flag;
					num2 = global::System.Math.Max(num, num3);
					int num4;
					if (!flag)
					{
						flag2 = false;
						num4 = ((current.extrapolationMode == global::UnityEngine.Playables.DirectorWrapMode.Loop) ? 1 : 0) & 1;
					}
					else
					{
						num4 = 1;
					}
					double num5 = num2;
					flag = num4 != 0;
					num = num5;
				}
				num2 = num;
				flag2 = flag;
			}
			finally
			{
				enumerator?.Dispose();
			}
			foreach (global::UnityEngine.ParticleSystem particleSystem in particleSystems)
			{
				num2 = global::System.Math.Max(num2, particleSystem.main.duration);
				int num6;
				if (flag2)
				{
					num6 = 1;
				}
				else
				{
					flag2 = false;
					global::UnityEngine.ParticleSystem.MainModule main = particleSystem.main;
					flag2 = false;
					num6 = (main.loop ? 1 : 0);
				}
				flag2 = num6 != 0;
			}
			if (num2 == double.NegativeInfinity)
			{
				num2 = global::UnityEngine.Playables.PlayableBinding.DefaultDuration;
			}
			m_Duration = num2;
			m_SupportLoop = flag2;
		}

		private global::System.Collections.Generic.IList<global::UnityEngine.ParticleSystem> GetControllableParticleSystems(global::UnityEngine.GameObject go)
		{
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();
			if (searchHierarchy || go.GetComponent<global::UnityEngine.ParticleSystem>() != null)
			{
				GetControllableParticleSystems(go.transform, list, s_SubEmitterCollector);
				s_SubEmitterCollector.Clear();
			}
			return list;
		}

		private static void GetControllableParticleSystems(global::UnityEngine.Transform t, global::System.Collections.Generic.ICollection<global::UnityEngine.ParticleSystem> roots, global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem> subEmitters)
		{
			global::UnityEngine.ParticleSystem component = t.GetComponent<global::UnityEngine.ParticleSystem>();
			if (component != null && !subEmitters.Contains(component))
			{
				roots.Add(component);
				CacheSubEmitters(component, subEmitters);
			}
			if (t.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				GetControllableParticleSystems(t.GetChild(num), roots, subEmitters);
				if (num + 1 >= t.childCount)
				{
					break;
				}
				num++;
			}
		}

		private static void CacheSubEmitters(global::UnityEngine.ParticleSystem ps, global::System.Collections.Generic.HashSet<global::UnityEngine.ParticleSystem> subEmitters)
		{
			if (ps == null || ps.subEmitters.subEmittersCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				bool flag = subEmitters.Add(ps.subEmitters.GetSubEmitterSystem(num));
				if (num + 1 >= ps.subEmitters.subEmittersCount)
				{
					break;
				}
				num++;
			}
		}

		public void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
			if (director == null || s_ProcessedDirectors.Contains(director))
			{
				return;
			}
			bool flag = s_ProcessedDirectors.Add(director);
			global::UnityEngine.GameObject gameObject = sourceGameObject.Resolve(director);
			if (gameObject != null)
			{
				if (updateParticle)
				{
					PreviewParticles(driver, gameObject.GetComponentsInChildren<global::UnityEngine.ParticleSystem>(includeInactive: true));
				}
				if (active)
				{
					PreviewActivation(driver, new global::UnityEngine.GameObject[1] { gameObject });
				}
				if (updateITimeControl)
				{
					PreviewTimeControl(driver, director, GetControlableScripts(gameObject));
				}
				if (!updateDirector)
				{
					s_ProcessedDirectors.Remove(director);
					return;
				}
				PreviewDirectors(driver, GetComponent<global::UnityEngine.Playables.PlayableDirector>(gameObject));
			}
			s_ProcessedDirectors.Remove(director);
		}

		internal static void PreviewParticles(IPropertyCollector driver, global::System.Collections.Generic.IEnumerable<global::UnityEngine.ParticleSystem> particles)
		{
			foreach (global::UnityEngine.ParticleSystem particle in particles)
			{
				driver.AddFromName<global::UnityEngine.ParticleSystem>(particle.gameObject, "randomSeed");
				driver.AddFromName<global::UnityEngine.ParticleSystem>(particle.gameObject, "autoRandomSeed");
			}
		}

		internal static void PreviewActivation(IPropertyCollector driver, global::System.Collections.Generic.IEnumerable<global::UnityEngine.GameObject> objects)
		{
			foreach (global::UnityEngine.GameObject @object in objects)
			{
				driver.AddFromName(@object, "m_IsActive");
			}
		}

		internal static void PreviewTimeControl(IPropertyCollector driver, global::UnityEngine.Playables.PlayableDirector director, global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour> scripts)
		{
			foreach (global::UnityEngine.MonoBehaviour script in scripts)
			{
				if (script is IPropertyPreview propertyPreview)
				{
					propertyPreview.GatherProperties(director, driver);
				}
				else
				{
					driver.AddFromComponent(script.gameObject, script);
				}
			}
		}

		internal static void PreviewDirectors(IPropertyCollector driver, global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableDirector> directors)
		{
			foreach (global::UnityEngine.Playables.PlayableDirector director in directors)
			{
				if (!(director == null))
				{
					global::UnityEngine.Playables.PlayableAsset playableAsset = director.playableAsset;
					TimelineAsset timelineAsset = ((playableAsset is null || !(playableAsset is TimelineAsset)) ? null : (playableAsset as TimelineAsset));
					if (!(timelineAsset == null))
					{
						timelineAsset.GatherProperties(director, driver);
					}
				}
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003CGetControlableScripts_003Ed__39 : global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour>, global::System.Collections.IEnumerable, global::System.Collections.Generic.IEnumerator<global::UnityEngine.MonoBehaviour>, global::System.Collections.IEnumerator, global::System.IDisposable
		{
			internal int _003C_003E1__state;

			internal global::UnityEngine.MonoBehaviour _003C_003E2__current;

			internal int _003C_003El__initialThreadId;

			internal global::UnityEngine.GameObject root;

			public global::UnityEngine.GameObject _003C_003E3__root;

			internal global::UnityEngine.MonoBehaviour[] _003C_003E7__wrap1;

			internal int _003C_003E7__wrap2;

			global::UnityEngine.MonoBehaviour global::System.Collections.Generic.IEnumerator<global::UnityEngine.MonoBehaviour>.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			object global::System.Collections.IEnumerator.Current
			{
				[global::System.Diagnostics.DebuggerHiddenAttribute]
				get
				{
					return _003C_003E2__current;
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public _003CGetControlableScripts_003Ed__39(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = global::System.Environment.CurrentManagedThreadId;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.IDisposable.Dispose()
			{
			}

			public bool MoveNext()
			{
				int num = _003C_003E1__state;
				int num2;
				long num3;
				if (num != 1)
				{
					if (num == 0)
					{
						_003C_003E1__state = -1;
						if (!(root == null))
						{
							_003C_003E7__wrap1 = root.GetComponentsInChildren<global::UnityEngine.MonoBehaviour>();
							_003C_003E7__wrap2 = 0;
							num2 = 0;
							num3 = 0L;
							goto IL_012f;
						}
					}
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_00e8;
				IL_012f:
				global::UnityEngine.MonoBehaviour[] array = _003C_003E7__wrap1;
				if (num2 >= array.Length)
				{
					_003C_003E7__wrap1 = null;
					return false;
				}
				global::UnityEngine.MonoBehaviour monoBehaviour = array[(nint)num3];
				if (monoBehaviour is ITimeControl)
				{
					_003C_003E2__current = monoBehaviour;
					_003C_003E1__state = 1;
					return true;
				}
				IL_00e8:
				int num4 = _003C_003E7__wrap2;
				_003C_003E7__wrap2 = num4 + 1;
				num2 = num4 + 1;
				num3 = (uint)(num4 + 1);
				goto IL_012f;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			void global::System.Collections.IEnumerator.Reset()
			{
				throw new global::System.NotSupportedException();
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.MonoBehaviour> global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour>.GetEnumerator()
			{
				_003CGetControlableScripts_003Ed__39 obj;
				if (_003C_003E1__state == -2)
				{
					if (_003C_003El__initialThreadId != global::System.Environment.CurrentManagedThreadId)
					{
						obj = new _003CGetControlableScripts_003Ed__39(0);
					}
					else
					{
						_003C_003E1__state = 0;
						obj = this;
					}
				}
				else
				{
					obj = new _003CGetControlableScripts_003Ed__39(0);
				}
				obj.root = _003C_003E3__root;
				return obj;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			global::System.Collections.IEnumerator global::System.Collections.IEnumerable.GetEnumerator()
			{
				return ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.MonoBehaviour>)this).GetEnumerator();
			}
		}
	}
}
