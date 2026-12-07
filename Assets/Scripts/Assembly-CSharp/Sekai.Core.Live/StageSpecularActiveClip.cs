using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class StageSpecularActiveClip : global::UnityEngine.Playables.PlayableAsset
	{
		public override global::UnityEngine.Playables.Playable CreatePlayable(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject owner)
		{
			return global::UnityEngine.Playables.ScriptPlayable<global::Sekai.Core.Live.StageSpecularActiveBehaviour>.Create(graph);
		}
	}
}
