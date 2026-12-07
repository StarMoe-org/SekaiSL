using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CPE.Live
{
	[global::System.SerializableAttribute]
	public class ExpressionClip : global::UnityEngine.Playables.PlayableAsset, global::UnityEngine.Timeline.ITimelineClipAsset
	{
		public ExpressionBehaviour behaviour = new ExpressionBehaviour();

		public global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.SpeedMultiplier | global::UnityEngine.Timeline.ClipCaps.Blending;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::CPE.Live.ExpressionBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::CPE.Live.ExpressionBehaviour>.Create(graph, behaviour);
			scriptPlayable.GetBehaviour().CharacterExpressionPresetData = behaviour.CharacterExpressionPresetData;
			return scriptPlayable;
		}
	}
}
