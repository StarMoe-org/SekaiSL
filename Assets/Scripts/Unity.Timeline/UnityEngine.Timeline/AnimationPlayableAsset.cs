using System;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[NotKeyable]
	public class AnimationPlayableAsset : global::UnityEngine.Playables.PlayableAsset, ITimelineClipAsset, IPropertyPreview, global::UnityEngine.ISerializationCallbackReceiver
	{
		public enum LoopMode
		{
			[global::UnityEngine.TooltipAttribute("Use the loop time setting from the source AnimationClip.")]
			UseSourceAsset,
			[global::UnityEngine.TooltipAttribute("The source AnimationClip loops during playback.")]
			On,
			[global::UnityEngine.TooltipAttribute("The source AnimationClip does not loop during playback.")]
			Off
		}

		private enum Versions
		{
			Initial,
			RotationAsEuler
		}

		private static class AnimationPlayableAssetUpgrade
		{
			public static void ConvertRotationToEuler(AnimationPlayableAsset asset)
			{
				global::UnityEngine.Vector3 vector = asset.m_Rotation.eulerAngles;
				asset.m_EulerAngles = vector;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationClip m_Clip;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Position = global::UnityEngine.Vector3.zero;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_EulerAngles;

		[global::UnityEngine.SerializeField]
		private bool m_UseTrackMatchFields;

		[global::UnityEngine.SerializeField]
		private MatchTargetFields m_MatchTargetFields;

		[global::UnityEngine.SerializeField]
		private bool m_RemoveStartOffset;

		[global::UnityEngine.SerializeField]
		private bool m_ApplyFootIK;

		[global::UnityEngine.SerializeField]
		private LoopMode m_Loop;

		private static readonly int k_LatestVersion = 1;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int m_Version;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		[global::System.ObsoleteAttribute("Use m_RotationEuler Instead", false)]
		private global::UnityEngine.Quaternion m_Rotation;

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

		public bool useTrackMatchFields
		{
			get
			{
				return m_UseTrackMatchFields;
			}
			set
			{
				m_UseTrackMatchFields = value;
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
				m_MatchTargetFields = value;
			}
		}

		public bool removeStartOffset
		{
			get
			{
				return m_RemoveStartOffset;
			}
			set
			{
				m_RemoveStartOffset = value;
			}
		}

		public bool applyFootIK
		{
			get
			{
				return m_ApplyFootIK;
			}
			set
			{
				m_ApplyFootIK = value;
			}
		}

		public LoopMode loop
		{
			get
			{
				return m_Loop;
			}
			set
			{
				m_Loop = value;
			}
		}

		internal bool hasRootTransforms
		{
			get
			{
				if (m_Clip != null)
				{
					return HasRootTransforms(m_Clip);
				}
				return false;
			}
		}

		internal AppliedOffsetMode appliedOffsetMode { get; set; }

		public global::UnityEngine.AnimationClip clip
		{
			get
			{
				return m_Clip;
			}
			set
			{
				if (value != null)
				{
					name = "AnimationPlayableAsset of " + value.name;
				}
				m_Clip = value;
			}
		}

		public override double duration
		{
			get
			{
				double animationClipLength = TimeUtility.GetAnimationClipLength(m_Clip);
				if (animationClipLength < 1.401298464324817E-45)
				{
					return base.duration;
				}
				return animationClipLength;
			}
		}

		public override global::System.Collections.Generic.IEnumerable<global::UnityEngine.Playables.PlayableBinding> outputs
		{
			get
			{
				AnimationPlayableAsset animationPlayableAsset = this;
				yield return global::UnityEngine.Animations.AnimationPlayableBinding.Create(animationPlayableAsset.name, animationPlayableAsset);
			}
		}

		public ClipCaps clipCaps
		{
			get
			{
				int num;
				long num2;
				if (m_Clip != null)
				{
					switch (m_Loop)
					{
					case LoopMode.Off:
						num = 26;
						num2 = 26L;
						break;
					case LoopMode.UseSourceAsset:
						if (m_Clip.isLooping)
						{
							num = 27;
							num2 = 27L;
						}
						else
						{
							num = 26;
							num2 = 26L;
						}
						break;
					default:
						num = 27;
						num2 = 27L;
						break;
					}
				}
				else
				{
					num = 26;
					num2 = 26L;
				}
				if (m_Clip != null)
				{
					num = ((!m_Clip.empty) ? ((int)(num2 & 3L) | 0x1C) : num);
				}
				return (ClipCaps)num;
			}
		}

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go)
		{
			global::UnityEngine.AnimationClip animationClip = m_Clip;
			global::UnityEngine.Vector3 positionOffset = m_Position;
			global::UnityEngine.Vector3 eulerOffset = m_EulerAngles;
			bool flag = m_RemoveStartOffset;
			bool flag2 = m_ApplyFootIK;
			return CreatePlayable(loop: m_Loop, graph: graph, clip: animationClip, positionOffset: positionOffset, eulerOffset: eulerOffset, removeStartOffset: flag, mode: appliedOffsetMode, applyFootIK: flag2);
		}

		internal static global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.AnimationClip clip, global::UnityEngine.Vector3 positionOffset, global::UnityEngine.Vector3 eulerOffset, bool removeStartOffset, AppliedOffsetMode mode, bool applyFootIK, LoopMode loop)
		{
			global::UnityEngine.Playables.Playable result;
			if (!(clip == null))
			{
				if (clip.legacy)
				{
					result = global::UnityEngine.Playables.Playable.Null;
				}
				else
				{
					global::UnityEngine.Animations.AnimationClipPlayable animationClipPlayable = global::UnityEngine.Animations.AnimationClipPlayable.Create(graph, clip);
					animationClipPlayable.SetRemoveStartOffset(removeStartOffset);
					animationClipPlayable.SetApplyFootIK(applyFootIK);
					animationClipPlayable.SetOverrideLoopTime(loop != LoopMode.UseSourceAsset);
					animationClipPlayable.SetLoopTime(loop == LoopMode.On);
					global::UnityEngine.Playables.Playable playable = animationClipPlayable;
					global::UnityEngine.Playables.PlayableGraph graph2;
					if ((uint)mode > 6u)
					{
						graph2 = graph;
						result = playable;
					}
					else if ((((((uint)(1 << (int)mode) >> 3) & 3) << 3) | ((((uint)(1 << (int)mode) >> 6) & 1) << 6)) == 0)
					{
						graph2 = graph;
						result = playable;
					}
					else
					{
						global::UnityEngine.Animations.AnimationRemoveScalePlayable animationRemoveScalePlayable = global::UnityEngine.Animations.AnimationRemoveScalePlayable.Create(graph, 1);
						graph2 = graph;
						bool flag = graph2.Connect(playable, 0, animationRemoveScalePlayable, 0);
						animationRemoveScalePlayable.SetInputWeight(0, 1f);
						playable = animationRemoveScalePlayable;
						result = playable;
					}
					if (ShouldApplyOffset(mode, clip))
					{
						global::UnityEngine.Animations.AnimationOffsetPlayable animationOffsetPlayable = global::UnityEngine.Animations.AnimationOffsetPlayable.Create(rotation: global::UnityEngine.Quaternion.Euler(eulerOffset.x, eulerOffset.y, eulerOffset.z), graph: graph2, position: positionOffset, inputCount: 1);
						bool flag2 = graph2.Connect(playable, 0, animationOffsetPlayable, 0);
						animationOffsetPlayable.SetInputWeight(0, 1f);
						result = animationOffsetPlayable;
					}
				}
			}
			else
			{
				result = global::UnityEngine.Playables.Playable.Null;
			}
			return result;
		}

		private static bool ShouldApplyOffset(AppliedOffsetMode mode, global::UnityEngine.AnimationClip clip)
		{
			if ((mode | AppliedOffsetMode.SceneOffsetLegacy) == AppliedOffsetMode.SceneOffsetLegacy)
			{
				return false;
			}
			return HasRootTransforms(clip);
		}

		private static bool ShouldApplyScaleRemove(AppliedOffsetMode mode)
		{
			if ((uint)(mode + -3) <= 3u)
			{
				return ((11u >> (int)(((mode & (AppliedOffsetMode)0xF) + 13) & (AppliedOffsetMode)0xF)) & 1) != 0;
			}
			return false;
		}

		public void ResetOffsets()
		{
			m_Position = global::UnityEngine.Vector3.zero;
			m_EulerAngles = global::UnityEngine.Vector3.zero;
		}

		public void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver)
		{
			driver.AddFromClip(m_Clip);
		}

		internal static bool HasRootTransforms(global::UnityEngine.AnimationClip clip)
		{
			if (!(clip == null))
			{
				if (clip.empty)
				{
					return false;
				}
				if (!clip.hasRootMotion)
				{
					if (clip.hasGenericRootTransform)
					{
						return true;
					}
					if (clip.hasMotionCurves)
					{
						return true;
					}
					return clip.hasRootCurves;
				}
				return true;
			}
			return false;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize()
		{
			m_Version = k_LatestVersion;
		}

		void global::UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			if (m_Version < k_LatestVersion && m_Version <= 0)
			{
				AnimationPlayableAssetUpgrade.ConvertRotationToEuler(this);
			}
		}

		private void OnUpgradeFromVersion(int oldVersion)
		{
			if (oldVersion <= 0)
			{
				AnimationPlayableAssetUpgrade.ConvertRotationToEuler(this);
			}
		}

		public AnimationPlayableAsset()
		{
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			m_UseTrackMatchFields = true;
			m_EulerAngles = zero;
			MatchTargetFields all = MatchTargetFieldConstants.All;
			m_RemoveStartOffset = true;
			m_ApplyFootIK = true;
			m_MatchTargetFields = all;
			m_Rotation = global::UnityEngine.Quaternion.identity;
		}
	}
}
