using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common.ShaderProperty
{
	public abstract class ShaderPropertyControlGroupClipBase<TValue> : global::Sekai.Timeline.Common.ReferenceClipBase, global::Sekai.Timeline.Common.IControlGroupApplyDefault<TValue>
	{
		[global::UnityEngine.TooltipAttribute("処理の適用範囲外だったオブジェクトに対してデフォルト値を適用するかどうか")]
		[global::UnityEngine.SerializeField]
		private bool isApplyDefault;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("処理の適用範囲外だったオブジェクトに対して適用するデフォルト値")]
		private TValue defaultValue;

		public bool IsApplyDefault => isApplyDefault;

		public TValue Default => defaultValue;

		public override global::UnityEngine.Timeline.ClipCaps clipCaps => global::UnityEngine.Timeline.ClipCaps.None;

		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Timeline.Common.EmptyPlayableBehaviour>.Create(graph, null);
		}
	}
}
