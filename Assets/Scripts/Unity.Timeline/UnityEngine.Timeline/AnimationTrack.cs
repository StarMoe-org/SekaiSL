using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[TrackClipType(typeof(AnimationPlayableAsset), false)]
	[TrackBindingType(typeof(global::UnityEngine.Animator))]
	[global::UnityEngine.ExcludeFromPresetAttribute]
	public class AnimationTrack : TrackAsset, ILayerable
	{
		private static class AnimationTrackUpgrade
		{
			public static void ConvertRotationsToEuler(AnimationTrack track)
			{
				global::UnityEngine.Vector3 vector = track.m_Rotation.eulerAngles;
				global::UnityEngine.Vector3 eulerAngles = vector;
				global::UnityEngine.Quaternion openClipOffsetRotation = track.m_OpenClipOffsetRotation;
				track.m_EulerAngles = eulerAngles;
				global::UnityEngine.Vector3 vector2 = openClipOffsetRotation.eulerAngles;
				track.m_InfiniteClipOffsetEulerAngles = vector2;
			}

			public static void ConvertRootMotion(AnimationTrack track)
			{
				bool applyOffsets = track.m_ApplyOffsets;
				track.m_TrackOffset = TrackOffset.Auto;
				if (!applyOffsets)
				{
					track.m_Position = global::UnityEngine.Vector3.zero;
					track.m_EulerAngles = global::UnityEngine.Vector3.zero;
				}
			}

			public static void ConvertInfiniteTrack(AnimationTrack track)
			{
				track.m_InfiniteClip = track.m_AnimClip;
				track.m_AnimClip = null;
			}
		}

		private const string k_DefaultInfiniteClipName = "Recorded";

		private const string k_DefaultRecordableClipName = "Recorded";

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipPreExtrapolation")]
		private TimelineClip.ClipExtrapolation m_InfiniteClipPreExtrapolation;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipPostExtrapolation")]
		private TimelineClip.ClipExtrapolation m_InfiniteClipPostExtrapolation;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipOffsetPosition")]
		private global::UnityEngine.Vector3 m_InfiniteClipOffsetPosition = global::UnityEngine.Vector3.zero;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipOffsetEulerAngles")]
		private global::UnityEngine.Vector3 m_InfiniteClipOffsetEulerAngles;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipTimeOffset")]
		private double m_InfiniteClipTimeOffset;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_OpenClipRemoveOffset")]
		[global::UnityEngine.SerializeField]
		private bool m_InfiniteClipRemoveOffset;

		[global::UnityEngine.SerializeField]
		private bool m_InfiniteClipApplyFootIK;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private AnimationPlayableAsset.LoopMode mInfiniteClipLoop;

		[global::UnityEngine.SerializeField]
		private MatchTargetFields m_MatchTargetFields;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Position;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_EulerAngles;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AvatarMask m_AvatarMask;

		[global::UnityEngine.SerializeField]
		private bool m_ApplyAvatarMask;

		[global::UnityEngine.SerializeField]
		private TrackOffset m_TrackOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.AnimationClip m_InfiniteClip;

		private static readonly global::System.Collections.Generic.Queue<global::UnityEngine.Transform> s_CachedQueue = new global::System.Collections.Generic.Queue<global::UnityEngine.Transform>(100);

		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("Use m_InfiniteClipOffsetEulerAngles Instead", false)]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Quaternion m_OpenClipOffsetRotation;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("Use m_RotationEuler Instead", false)]
		private global::UnityEngine.Quaternion m_Rotation;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		[global::System.ObsoleteAttribute("Use m_RootTransformOffsetMode", false)]
		private bool m_ApplyOffsets;

		public global::UnityEngine.Vector3 position
		{
			get
			{
				return m_Position;
			}
			set
			{
				m_Position = value;
			}
		}

		public global::UnityEngine.Quaternion rotation
		{
			get
			{
				float x = m_EulerAngles.x;
				float y = m_EulerAngles.y;
				float z = m_EulerAngles.z;
				return global::UnityEngine.Quaternion.Euler(x, y, z);
			}
			set
			{
				global::UnityEngine.Vector3 vector = value.eulerAngles;
				m_EulerAngles = vector;
			}
		}

		public global::UnityEngine.Vector3 eulerAngles
		{
			get
			{
				return m_EulerAngles;
			}
			set
			{
				m_EulerAngles = value;
			}
		}

		[global::System.ObsoleteAttribute("applyOffset is deprecated. Use trackOffset instead", true)]
		public bool applyOffsets
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public TrackOffset trackOffset
		{
			get
			{
				return m_TrackOffset;
			}
			set
			{
				m_TrackOffset = value;
			}
		}

		public MatchTargetFields matchTargetFields
		{
			get
			{
				return m_MatchTargetFields;
			}
			set
			{
				m_MatchTargetFields = MatchTargetFieldConstants.All & value;
			}
		}

		public global::UnityEngine.AnimationClip infiniteClip
		{
			get
			{
				return m_InfiniteClip;
			}
			internal set
			{
				m_InfiniteClip = value;
			}
		}

		internal bool infiniteClipRemoveOffset
		{
			get
			{
				return m_InfiniteClipRemoveOffset;
			}
			set
			{
				m_InfiniteClipRemoveOffset = value;
			}
		}

		public global::UnityEngine.AvatarMask avatarMask
		{
			get
			{
				return m_AvatarMask;
			}
			set
			{
				m_AvatarMask = value;
			}
		}

		public bool applyAvatarMask
		{
			get
			{
				return m_ApplyAvatarMask;
			}
			set
			{
				m_ApplyAvatarMask = value;
			}
		}

		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			get
			{
				AnimationTrack animationTrack = this;
				yield return global::UnityEngine.Animations.AnimationPlayableBinding.Create(animationTrack.name, animationTrack);
			}
		}

		public bool inClipMode
		{
			get
			{
				if (clips == null)
				{
					return false;
				}
				return clips.Length != 0;
			}
		}

		public global::UnityEngine.Vector3 infiniteClipOffsetPosition
		{
			get
			{
				return m_InfiniteClipOffsetPosition;
			}
			set
			{
				m_InfiniteClipOffsetPosition = value;
			}
		}

		public global::UnityEngine.Quaternion infiniteClipOffsetRotation
		{
			get
			{
				float x = m_InfiniteClipOffsetEulerAngles.x;
				float y = m_InfiniteClipOffsetEulerAngles.y;
				float z = m_InfiniteClipOffsetEulerAngles.z;
				return global::UnityEngine.Quaternion.Euler(x, y, z);
			}
			set
			{
				global::UnityEngine.Vector3 vector = value.eulerAngles;
				m_InfiniteClipOffsetEulerAngles = vector;
			}
		}

		public global::UnityEngine.Vector3 infiniteClipOffsetEulerAngles
		{
			get
			{
				return m_InfiniteClipOffsetEulerAngles;
			}
			set
			{
				m_InfiniteClipOffsetEulerAngles = value;
			}
		}

		internal bool infiniteClipApplyFootIK
		{
			get
			{
				return m_InfiniteClipApplyFootIK;
			}
			set
			{
				m_InfiniteClipApplyFootIK = value;
			}
		}

		internal double infiniteClipTimeOffset
		{
			get
			{
				return m_InfiniteClipTimeOffset;
			}
			set
			{
				m_InfiniteClipTimeOffset = value;
			}
		}

		public TimelineClip.ClipExtrapolation infiniteClipPreExtrapolation
		{
			get
			{
				return m_InfiniteClipPreExtrapolation;
			}
			set
			{
				m_InfiniteClipPreExtrapolation = value;
			}
		}

		public TimelineClip.ClipExtrapolation infiniteClipPostExtrapolation
		{
			get
			{
				return m_InfiniteClipPostExtrapolation;
			}
			set
			{
				m_InfiniteClipPostExtrapolation = value;
			}
		}

		internal AnimationPlayableAsset.LoopMode infiniteClipLoop
		{
			get
			{
				return mInfiniteClipLoop;
			}
			set
			{
				mInfiniteClipLoop = value;
			}
		}

		[global::System.ObsoleteAttribute("openClipOffsetPosition has been deprecated. Use infiniteClipOffsetPosition instead. (UnityUpgradable) -> infiniteClipOffsetPosition", true)]
		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		public global::UnityEngine.Vector3 openClipOffsetPosition
		{
			get
			{
				return m_InfiniteClipOffsetPosition;
			}
			set
			{
				m_InfiniteClipOffsetPosition = value;
			}
		}

		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		[global::System.ObsoleteAttribute("openClipOffsetRotation has been deprecated. Use infiniteClipOffsetRotation instead. (UnityUpgradable) -> infiniteClipOffsetRotation", true)]
		public global::UnityEngine.Quaternion openClipOffsetRotation
		{
			get
			{
				float x = m_InfiniteClipOffsetEulerAngles.x;
				float y = m_InfiniteClipOffsetEulerAngles.y;
				float z = m_InfiniteClipOffsetEulerAngles.z;
				return global::UnityEngine.Quaternion.Euler(x, y, z);
			}
			set
			{
				infiniteClipOffsetRotation = value;
			}
		}

		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		[global::System.ObsoleteAttribute("openClipOffsetEulerAngles has been deprecated. Use infiniteClipOffsetEulerAngles instead. (UnityUpgradable) -> infiniteClipOffsetEulerAngles", true)]
		public global::UnityEngine.Vector3 openClipOffsetEulerAngles
		{
			get
			{
				return m_InfiniteClipOffsetEulerAngles;
			}
			set
			{
				m_InfiniteClipOffsetEulerAngles = value;
			}
		}

		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		[global::System.ObsoleteAttribute("openClipPreExtrapolation has been deprecated. Use infiniteClipPreExtrapolation instead. (UnityUpgradable) -> infiniteClipPreExtrapolation", true)]
		public TimelineClip.ClipExtrapolation openClipPreExtrapolation
		{
			get
			{
				return m_InfiniteClipPreExtrapolation;
			}
			set
			{
				m_InfiniteClipPreExtrapolation = value;
			}
		}

		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		[global::System.ObsoleteAttribute("openClipPostExtrapolation has been deprecated. Use infiniteClipPostExtrapolation instead. (UnityUpgradable) -> infiniteClipPostExtrapolation", true)]
		public TimelineClip.ClipExtrapolation openClipPostExtrapolation
		{
			get
			{
				return m_InfiniteClipPostExtrapolation;
			}
			set
			{
				m_InfiniteClipPostExtrapolation = value;
			}
		}

		internal override bool CanCompileClips()
		{
			if (!muted)
			{
				if (m_Clips.Count > 0)
				{
					return true;
				}
				if (!(m_InfiniteClip != null))
				{
					return false;
				}
				return !m_InfiniteClip.empty;
			}
			return false;
		}

		[global::UnityEngine.ContextMenu("Reset Offsets")]
		private void ResetOffsets()
		{
			m_Position = global::UnityEngine.Vector3.zero;
			m_EulerAngles = global::UnityEngine.Vector3.zero;
		}

		public TimelineClip CreateClip(global::UnityEngine.AnimationClip clip)
		{
			TimelineClip timelineClip;
			if (clip == null)
			{
				timelineClip = null;
			}
			else
			{
				timelineClip = CreateClip<AnimationPlayableAsset>();
				AssignAnimationClip(timelineClip, clip);
			}
			return timelineClip;
		}

		public void CreateInfiniteClip(string infiniteClipName)
		{
			if (inClipMode)
			{
				global::UnityEngine.Debug.LogWarning("CreateInfiniteClip cannot create an infinite clip for an AnimationTrack that contains one or more Timeline Clips.");
			}
			else if (!(m_InfiniteClip != null))
			{
				m_InfiniteClip = TimelineCreateUtilities.CreateAnimationClipForTrack((!string.IsNullOrEmpty(infiniteClipName)) ? infiniteClipName : "Recorded", this, isLegacy: false);
			}
		}

		public TimelineClip CreateRecordableClip(string animClipName)
		{
			TimelineClip timelineClip = CreateClip(TimelineCreateUtilities.CreateAnimationClipForTrack((!string.IsNullOrEmpty(animClipName)) ? animClipName : "Recorded", this, isLegacy: false));
			timelineClip.displayName = animClipName;
			timelineClip.recordable = true;
			timelineClip.start = 0.0;
			timelineClip.duration = 1.0;
			global::UnityEngine.Object asset = timelineClip.asset;
			AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as AnimationPlayableAsset));
			if (animationPlayableAsset != null)
			{
				animationPlayableAsset.removeStartOffset = false;
			}
			return timelineClip;
		}

		protected override void OnCreateClip(TimelineClip clip)
		{
			bool flag = isSubTrack;
			clip.preExtrapolationMode = (TimelineClip.ClipExtrapolation)(((!flag) ? 1 : 0) & 1);
			clip.postExtrapolationMode = (TimelineClip.ClipExtrapolation)(((!flag) ? 1 : 0) & 1);
		}

		protected internal override int CalculateItemsHash()
		{
			return TrackAsset.GetAnimationClipHash(m_InfiniteClip).CombineHash(base.CalculateItemsHash());
		}

		internal void UpdateClipOffsets()
		{
		}

		private global::UnityEngine.Playables.Playable CompileTrackPlayable(global::UnityEngine.Playables.PlayableGraph graph, AnimationTrack track, global::UnityEngine.GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
		{
			global::UnityEngine.Animations.AnimationMixerPlayable animationMixerPlayable = global::UnityEngine.Animations.AnimationMixerPlayable.Create(graph, track.clips.Length);
			int num = track.clips.Length;
			int num2 = 0;
			long num3 = 0L;
			global::UnityEngine.Playables.PlayableGraph graph2 = graph;
			while (num2 < num)
			{
				TimelineClip timelineClip = track.clips[(nint)num3];
				global::UnityEngine.Object asset = timelineClip.asset;
				global::UnityEngine.Playables.PlayableAsset playableAsset = ((asset is null || !(asset is global::UnityEngine.Playables.PlayableAsset)) ? null : (asset as global::UnityEngine.Playables.PlayableAsset));
				if (!(playableAsset == null))
				{
					AnimationPlayableAsset animationPlayableAsset = ((playableAsset is null || !(playableAsset is AnimationPlayableAsset)) ? null : (playableAsset as AnimationPlayableAsset));
					if (animationPlayableAsset != null)
					{
						animationPlayableAsset.appliedOffsetMode = mode;
					}
					global::UnityEngine.Playables.Playable playable = playableAsset.CreatePlayable(graph2, go);
					if (playable.IsValid())
					{
						tree.Add(new RuntimeClip(timelineClip, playable, animationMixerPlayable));
						bool flag = graph2.Connect(playable, 0, animationMixerPlayable, num2);
						animationMixerPlayable.SetInputWeight(num2, 0f);
					}
				}
				num = track.clips.Length;
				num2++;
				num3++;
			}
			if (track.AnimatesRootTransform())
			{
				return ApplyTrackOffset(graph2, animationMixerPlayable, null, mode);
			}
			return animationMixerPlayable;
		}

		global::UnityEngine.Playables.Playable ILayerable.CreateLayerMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Playables.Playable.Null;
		}

		internal override global::UnityEngine.Playables.Playable CreateMixerPlayableGraph(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, IntervalTree<RuntimeElement> tree)
		{
			if (!isSubTrack)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Timeline.AnimationTrack> list = new global::System.Collections.Generic.List<global::UnityEngine.Timeline.AnimationTrack>();
				if (CanCompileClips())
				{
					list.Add(this);
				}
				global::UnityEngine.Transform genericRootNode = GetGenericRootNode(go);
				bool flag = AnimatesRootTransform() && !IsRootTransformDisabledByMask(go, genericRootNode);
				foreach (TrackAsset childTrack in GetChildTracks())
				{
					AnimationTrack animationTrack = ((childTrack is null || !(childTrack is AnimationTrack)) ? null : (childTrack as AnimationTrack));
					if (animationTrack != null && animationTrack.CanCompileClips())
					{
						bool flag2 = animationTrack.AnimatesRootTransform();
						bool flag3 = animationTrack.AnimatesRootTransform();
						flag = ((flag2 ? (((!animationTrack.IsRootTransformDisabledByMask(go, genericRootNode)) ? 1 : 0) & 1) : 0) | (flag ? 1 : 0)) != 0;
						list.Add(animationTrack);
					}
				}
				AppliedOffsetMode offsetMode = GetOffsetMode(go, flag);
				global::UnityEngine.Animations.AnimationLayerMixerPlayable animationLayerMixerPlayable = CreateGroupMixer(graph, null, list.Count);
				global::UnityEngine.Playables.PlayableGraph graph2;
				if (list.Count < 1)
				{
					graph2 = graph;
				}
				else
				{
					int num = 0;
					graph2 = graph;
					while (true)
					{
						AppliedOffsetMode mode = ((offsetMode != AppliedOffsetMode.NoRootTransform) ? ((!list[num].IsRootTransformDisabledByMask(go, genericRootNode)) ? offsetMode : AppliedOffsetMode.NoRootTransform) : AppliedOffsetMode.NoRootTransform);
						bool flag4 = graph2.Connect((!list[num].inClipMode) ? list[num].CreateInfiniteTrackPlayable(graph2, null, tree, mode) : CompileTrackPlayable(track: list[num], graph: graph2, go: go, tree: tree, mode: mode), 0, animationLayerMixerPlayable, num);
						global::UnityEngine.Playables.PlayableExtensions.SetInputWeight(playable: animationLayerMixerPlayable, inputIndex: num, weight: (!list[num].inClipMode) ? 1f : 0f);
						if (list[num].m_ApplyAvatarMask && list[num].m_AvatarMask != null)
						{
							animationLayerMixerPlayable.SetLayerMaskFromAvatarMask((uint)num, list[num].m_AvatarMask);
						}
						if (num + 1 >= list.Count)
						{
							break;
						}
						num++;
					}
				}
				bool flag5 = RequiresMotionXPlayable(offsetMode, go);
				global::UnityEngine.Playables.Playable playable = animationLayerMixerPlayable;
				if (flag5)
				{
					global::UnityEngine.Animations.AnimationMotionXToDeltaPlayable animationMotionXToDeltaPlayable = global::UnityEngine.Animations.AnimationMotionXToDeltaPlayable.Create(graph2);
					bool flag6 = graph2.Connect(playable, 0, animationMotionXToDeltaPlayable, 0);
					animationMotionXToDeltaPlayable.SetInputWeight(0, 1f);
					animationMotionXToDeltaPlayable.SetAbsoluteMotion(offsetMode != AppliedOffsetMode.SceneOffset && offsetMode != AppliedOffsetMode.SceneOffsetLegacy);
					playable = animationMotionXToDeltaPlayable;
				}
				return playable;
			}
			throw new global::System.InvalidOperationException("Nested animation tracks should never be asked to create a graph directly");
		}

		private int GetDefaultBlendCount()
		{
			return 0;
		}

		private void AttachDefaultBlend(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Animations.AnimationLayerMixerPlayable mixer, bool requireOffset)
		{
		}

		private global::UnityEngine.Playables.Playable AttachOffsetPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable playable, global::UnityEngine.Vector3 pos, global::UnityEngine.Quaternion rot)
		{
			global::UnityEngine.Animations.AnimationOffsetPlayable animationOffsetPlayable = global::UnityEngine.Animations.AnimationOffsetPlayable.Create(graph, pos, rot, 1);
			animationOffsetPlayable.SetInputWeight(0, 1f);
			bool flag = ((global::UnityEngine.Playables.PlayableGraph)graph).Connect(playable, 0, animationOffsetPlayable, 0);
			return animationOffsetPlayable;
		}

		private bool RequiresMotionXPlayable(AppliedOffsetMode mode, global::UnityEngine.GameObject gameObject)
		{
			switch (mode)
			{
			case AppliedOffsetMode.SceneOffsetLegacy:
			{
				global::UnityEngine.Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>() : null);
				if (!(binding != null))
				{
					return false;
				}
				return binding.hasRootMotion;
			}
			default:
				return true;
			case AppliedOffsetMode.NoRootTransform:
				return false;
			}
		}

		private static bool UsesAbsoluteMotion(AppliedOffsetMode mode)
		{
			return mode != AppliedOffsetMode.SceneOffset && mode != AppliedOffsetMode.SceneOffsetLegacy;
		}

		private bool HasController(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>() : null);
			if (binding != null)
			{
				return binding.runtimeAnimatorController != null;
			}
			return false;
		}

		internal global::UnityEngine.Animator GetBinding(global::UnityEngine.Playables.PlayableDirector director)
		{
			if (director == null)
			{
				return null;
			}
			global::UnityEngine.Playables.PlayableAsset key = (isSubTrack ? parent : this);
			global::UnityEngine.Object obj = ((director != null) ? director.GetGenericBinding(key) : null);
			if (!(obj != null))
			{
				return null;
			}
			global::UnityEngine.Animator animator;
			global::UnityEngine.GameObject gameObject;
			if (obj is not null)
			{
				animator = obj as global::UnityEngine.Animator;
				gameObject = obj as global::UnityEngine.GameObject;
			}
			else
			{
				animator = null;
				gameObject = null;
			}
			if (!(animator == null))
			{
				return animator;
			}
			if (!(gameObject != null))
			{
				return animator;
			}
			return gameObject.GetComponent<global::UnityEngine.Animator>();
		}

		private static global::UnityEngine.Animations.AnimationLayerMixerPlayable CreateGroupMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			return global::UnityEngine.Animations.AnimationLayerMixerPlayable.Create(graph, inputCount, singleLayerOptimization: false);
		}

		private global::UnityEngine.Playables.Playable CreateInfiniteTrackPlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, IntervalTree<RuntimeElement> tree, AppliedOffsetMode mode)
		{
			if (m_InfiniteClip == null)
			{
				return global::UnityEngine.Playables.Playable.Null;
			}
			global::UnityEngine.Animations.AnimationMixerPlayable animationMixerPlayable = global::UnityEngine.Animations.AnimationMixerPlayable.Create(graph, 1);
			global::UnityEngine.Playables.Playable playable = AnimationPlayableAsset.CreatePlayable(graph, m_InfiniteClip, m_InfiniteClipOffsetPosition, m_InfiniteClipOffsetEulerAngles, removeStartOffset: false, mode, m_InfiniteClipApplyFootIK, AnimationPlayableAsset.LoopMode.Off);
			global::UnityEngine.Playables.PlayableGraph graph2;
			if (!playable.IsValid())
			{
				graph2 = graph;
			}
			else
			{
				tree.Add(new InfiniteRuntimeClip(playable));
				graph2 = graph;
				bool flag = graph2.Connect(playable, 0, animationMixerPlayable, 0);
				animationMixerPlayable.SetInputWeight(0, 1f);
			}
			if (AnimatesRootTransform())
			{
				if (!isSubTrack)
				{
					return ApplyTrackOffset(graph2, animationMixerPlayable, null, mode);
				}
				global::UnityEngine.Playables.PlayableAsset playableAsset = parent;
				if (playableAsset is null)
				{
					return this.ApplyTrackOffset(graph2, (global::UnityEngine.Playables.Playable)animationMixerPlayable, (global::UnityEngine.GameObject)null, mode);
				}
				bool flag2 = playableAsset is AnimationTrack;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				AnimationTrack animationTrack = playableAsset as AnimationTrack;
				if (!flag2)
				{
					throw new global::System.InvalidCastException();
				}
				return animationTrack.ApplyTrackOffset(graph2, animationMixerPlayable, null, mode);
			}
			return animationMixerPlayable;
		}

		private global::UnityEngine.Playables.Playable ApplyTrackOffset(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.Playables.Playable root, global::UnityEngine.GameObject go, AppliedOffsetMode mode)
		{
			if ((uint)mode <= 4u && (((1 << (int)mode) & 1) | (int)((((uint)(1 << (int)mode) >> 2) & 1) << 2) | (int)((((uint)(1 << (int)mode) >> 4) & 1) << 4)) != 0)
			{
				return root;
			}
			global::UnityEngine.Vector3 vector = m_Position;
			float x = m_EulerAngles.x;
			float y = m_EulerAngles.y;
			float z = m_EulerAngles.z;
			global::UnityEngine.Animations.AnimationOffsetPlayable animationOffsetPlayable = global::UnityEngine.Animations.AnimationOffsetPlayable.Create(graph, vector, global::UnityEngine.Quaternion.Euler(x, y, z), 1);
			bool flag = ((global::UnityEngine.Playables.PlayableGraph)graph).Connect(root, 0, animationOffsetPlayable, 0);
			animationOffsetPlayable.SetInputWeight(0, 1f);
			return animationOffsetPlayable;
		}

		internal override void GetEvaluationTime(out double outStart, out double outDuration)
		{
			if (inClipMode)
			{
				base.GetEvaluationTime(out outStart, out outDuration);
				return;
			}
			outStart = 0.0;
			outDuration = TimelineClip.kMaxTimeValue;
		}

		internal override void GetSequenceTime(out double outStart, out double outDuration)
		{
			if (inClipMode)
			{
				GetEvaluationTime(out outStart, out outDuration);
				return;
			}
			outStart = 0.0;
			outDuration = global::System.Math.Max(GetNotificationDuration(), TimeUtility.GetAnimationClipLength(m_InfiniteClip));
		}

		private void AssignAnimationClip(TimelineClip clip, global::UnityEngine.AnimationClip animClip)
		{
			if (clip == null || animClip == null)
			{
				return;
			}
			if (!animClip.legacy)
			{
				global::UnityEngine.Object asset = clip.asset;
				AnimationPlayableAsset animationPlayableAsset = ((asset is null) ? null : (asset as AnimationPlayableAsset));
				if (animationPlayableAsset != null)
				{
					animationPlayableAsset.clip = animClip;
					animationPlayableAsset.name = animClip.name;
					double num = animationPlayableAsset.duration;
					if ((global::System.BitConverter.DoubleToInt64Bits(num) & 0x7FFFFFFFFFFFFFFFL) == 9218868437227405312L)
					{
						clip.displayName = animClip.name;
						return;
					}
					if (!(num >= TimelineClip.kMinDuration))
					{
						clip.displayName = animClip.name;
						return;
					}
					if (!(num < TimelineClip.kMaxTimeValue))
					{
						clip.displayName = animClip.name;
						return;
					}
					clip.duration = num;
				}
				clip.displayName = animClip.name;
				return;
			}
			throw new global::System.InvalidOperationException("Legacy Animation Clips are not supported");
		}

		public override void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
		}

		private void GetAnimationClips(global::System.Collections.Generic.List<global::UnityEngine.AnimationClip> animClips)
		{
			TimelineClip[] array = clips;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.Object asset = array[(nint)num].asset;
					AnimationPlayableAsset animationPlayableAsset = ((asset is null || !(asset is AnimationPlayableAsset)) ? null : (asset as AnimationPlayableAsset));
					if (animationPlayableAsset != null && animationPlayableAsset.clip != null)
					{
						animClips.Add(animationPlayableAsset.clip);
					}
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (m_InfiniteClip != null)
			{
				animClips.Add(m_InfiniteClip);
			}
			foreach (TrackAsset childTrack in GetChildTracks())
			{
				AnimationTrack animationTrack = ((childTrack is null || !(childTrack is AnimationTrack)) ? null : (childTrack as AnimationTrack));
				if (animationTrack != null)
				{
					animationTrack.GetAnimationClips(animClips);
				}
			}
		}

		private AppliedOffsetMode GetOffsetMode(global::UnityEngine.GameObject go, bool animatesRootTransform)
		{
			if (animatesRootTransform)
			{
				switch (m_TrackOffset)
				{
				case TrackOffset.ApplySceneOffsets:
				{
					bool isPlaying = global::UnityEngine.Application.isPlaying;
					int num = 2;
					int num2 = 5;
					return (AppliedOffsetMode)((!isPlaying) ? num2 : num);
				}
				default:
					if (HasController(go))
					{
						bool isPlaying = global::UnityEngine.Application.isPlaying;
						int num = 4;
						int num2 = 6;
						return (AppliedOffsetMode)((!isPlaying) ? num2 : num);
					}
					return AppliedOffsetMode.TransformOffsetLegacy;
				case TrackOffset.ApplyTransformOffsets:
					return AppliedOffsetMode.TransformOffset;
				}
			}
			return AppliedOffsetMode.NoRootTransform;
		}

		private bool IsRootTransformDisabledByMask(global::UnityEngine.GameObject gameObject, global::UnityEngine.Transform genericRootNode)
		{
			bool flag;
			if (!(m_AvatarMask == null))
			{
				flag = m_ApplyAvatarMask;
				if (flag)
				{
					global::UnityEngine.Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>() : null);
					if (binding == null)
					{
						flag = false;
					}
					else
					{
						bool isHuman = binding.isHuman;
						global::UnityEngine.AvatarMask avatarMask = m_AvatarMask;
						if (isHuman)
						{
							flag = !avatarMask.GetHumanoidBodyPartActive(global::UnityEngine.AvatarMaskBodyPart.Root);
						}
						else if (avatarMask.transformCount == 0)
						{
							flag = false;
						}
						else
						{
							bool flag2 = genericRootNode == null;
							global::UnityEngine.AvatarMask avatarMask2 = m_AvatarMask;
							global::UnityEngine.AvatarMask avatarMask3;
							int num;
							if (flag2)
							{
								if (!string.IsNullOrEmpty(avatarMask2.GetTransformPath(0)))
								{
									return false;
								}
								avatarMask3 = m_AvatarMask;
								num = 0;
								flag = !avatarMask3.GetTransformActive(num);
								return flag;
							}
							for (num = 0; num < avatarMask2.transformCount; num++)
							{
								if (genericRootNode == binding.transform.Find(m_AvatarMask.GetTransformPath(num)))
								{
									avatarMask3 = m_AvatarMask;
									flag = !avatarMask3.GetTransformActive(num);
									return flag;
								}
								avatarMask2 = m_AvatarMask;
							}
							flag = false;
						}
					}
				}
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		private global::UnityEngine.Transform GetGenericRootNode(global::UnityEngine.GameObject gameObject)
		{
			global::UnityEngine.Animator binding = GetBinding((gameObject != null) ? gameObject.GetComponent<global::UnityEngine.Playables.PlayableDirector>() : null);
			if (binding == null)
			{
				return null;
			}
			if (binding.isHuman)
			{
				return null;
			}
			if (binding.avatar == null)
			{
				return null;
			}
			global::UnityEngine.HumanDescription humanDescription = binding.avatar.humanDescription;
			string text = binding.name;
			if (humanDescription.m_RootMotionBoneName == text)
			{
				return null;
			}
			if (string.IsNullOrEmpty(humanDescription.m_RootMotionBoneName))
			{
				return null;
			}
			return FindInHierarchyBreadthFirst(binding.transform, humanDescription.m_RootMotionBoneName);
		}

		internal bool AnimatesRootTransform()
		{
			if (AnimationPlayableAsset.HasRootTransforms(m_InfiniteClip))
			{
				return true;
			}
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Timeline.TimelineClip> enumerator = ((global::System.Collections.Generic.IEnumerable<global::UnityEngine.Timeline.TimelineClip>)clips).GetEnumerator();
			bool flag;
			global::System.Exception ex2;
			try
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						break;
					}
					global::UnityEngine.Object asset = enumerator.Current.asset;
					AnimationPlayableAsset animationPlayableAsset = ((asset is null || !(asset is AnimationPlayableAsset)) ? null : (asset as AnimationPlayableAsset));
					if (animationPlayableAsset != null && animationPlayableAsset.hasRootTransforms)
					{
						goto IL_0167;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_019d;
			}
			ex2 = null;
			IL_019d:
			if (enumerator != null)
			{
				flag = false;
			}
			else
			{
				flag = false;
				goto IL_01d6;
			}
			IL_01c7:
			enumerator.Dispose();
			goto IL_01d6;
			IL_0167:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_01c7;
			}
			ex2 = null;
			IL_01d6:
			if (ex2 == null)
			{
				return flag;
			}
			throw ex2;
		}

		private static global::UnityEngine.Transform FindInHierarchyBreadthFirst(global::UnityEngine.Transform t, string name)
		{
			s_CachedQueue.Clear();
			s_CachedQueue.Enqueue(t);
			global::UnityEngine.Transform transform;
			while (true)
			{
				if (s_CachedQueue.Count > 0)
				{
					transform = s_CachedQueue.Dequeue();
					if (transform.name == name)
					{
						break;
					}
					if (transform.childCount < 1)
					{
						continue;
					}
					int num = 0;
					while (true)
					{
						s_CachedQueue.Enqueue(transform.GetChild(num));
						if (num + 1 >= transform.childCount)
						{
							break;
						}
						num++;
					}
					continue;
				}
				transform = null;
				break;
			}
			return transform;
		}

		internal override void OnUpgradeFromVersion(int oldVersion)
		{
			if (oldVersion > 0)
			{
				if (oldVersion != 1)
				{
					if (oldVersion <= 2)
					{
						AnimationTrackUpgrade.ConvertInfiniteTrack(this);
					}
					return;
				}
				AnimationTrackUpgrade.ConvertRootMotion(this);
			}
			else
			{
				AnimationTrackUpgrade.ConvertRotationsToEuler(this);
				AnimationTrackUpgrade.ConvertRootMotion(this);
			}
			AnimationTrackUpgrade.ConvertInfiniteTrack(this);
		}

		public AnimationTrack()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			m_InfiniteClipApplyFootIK = true;
			m_InfiniteClipOffsetEulerAngles = zero;
			m_MatchTargetFields = MatchTargetFieldConstants.All;
			m_Position = global::UnityEngine.Vector3.zero;
			global::UnityEngine.Vector3 zero2 = global::UnityEngine.Vector3.zero;
			m_ApplyAvatarMask = true;
			m_EulerAngles = zero2;
			m_OpenClipOffsetRotation = global::UnityEngine.Quaternion.identity;
			m_Rotation = global::UnityEngine.Quaternion.identity;
		}
	}
}
