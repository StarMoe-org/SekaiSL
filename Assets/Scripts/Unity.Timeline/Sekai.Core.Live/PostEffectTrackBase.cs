using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Core.Live
{
	public abstract class PostEffectTrackBase<TMixerBehaviour, TClip, TParamType> : PostEffectTrackAsset, IPostEffectTrack<TParamType>, ICustomizableTrackDisplayLabel, ISupportableCameraCutAddClipAction where TMixerBehaviour : global::UnityEngine.Playables.PlayableBehaviour, IPostEffectMixerBehaviour<IPostEffectTrack<TParamType>, TParamType>, new() where TClip : IPostEffectClip<TParamType> where TParamType : global::System.Enum
	{
		[global::UnityEngine.SerializeField]
		private TParamType m_ParamType;

		public TParamType ParamType => m_ParamType;

		public string GetDisplayLabel()
		{
			TParamType val = default;
			return ParamType.ToString();
		}

		public global::System.Type SupportClipType()
		{
			return typeof(TClip);
		}

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			SetParamTypeForClip();
			global::UnityEngine.Playables.ScriptPlayable<TMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<TMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			IPostEffect target = component.GetGenericBinding(this) as IPostEffect;
			TMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			global::UnityEngine.Timeline.TimelineClip[] array = clips;
			behaviour.Setup(component, array, target, this);
			return scriptPlayable;
		}

		private void OnValidate()
		{
			SetParamTypeForClip();
		}

		protected override void OnCreateClip(global::UnityEngine.Timeline.TimelineClip clip)
		{
			SetParamTypeForClip(clip);
		}

		public void SetParamType(TParamType paramType)
		{
			m_ParamType = paramType;
			SetParamTypeForClip();
		}

		private void SetParamTypeForClip()
		{
			global::UnityEngine.Timeline.TimelineClip[] array = clips;
			if (array.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				SetParamTypeForClip(array[(nint)num]);
				if (num + 1L >= array.Length)
				{
					break;
				}
				num++;
			}
		}

		private void SetParamTypeForClip(global::UnityEngine.Timeline.TimelineClip clip)
		{
			TClip val = default;
			if (clip != null)
			{
				clip.displayName = m_ParamType.ToString();
				UnityEngine.Object asset = clip.asset;
				if (asset is TClip)
				{
					val = (TClip)(object)((asset is TClip) ? asset : null);
					TParamType paramType = m_ParamType;
					val.SetParamType(paramType);
				}
			}
		}
	}
}
