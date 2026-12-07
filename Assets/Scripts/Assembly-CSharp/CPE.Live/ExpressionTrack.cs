using System.Linq;
using Sekai.Core;

using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CPE.Live
{
	[global::UnityEngine.Timeline.TrackClipTypeAttribute(typeof(ExpressionClip))]
	[global::UnityEngine.Timeline.TrackColorAttribute(1f, 0f, 0f)]
	
	public class ExpressionTrack : global::UnityEngine.Timeline.TrackAsset
	{
		[global::UnityEngine.SerializeField]
		private ExpressionLipSyncExcludeShape _lipSyncExcludeShape;

		private ExpressionLipSyncExcludeShape _lipSyncExcludeShapeInstance;

		[global::UnityEngine.SerializeField]
		private bool _isResetBlendShape = true;

		[global::UnityEngine.SerializeField]
		private bool useCharacterDataId;

		[global::UnityEngine.SerializeField]
		private int characterDataId;

		public bool UseCharacterDataId => useCharacterDataId;

		public int CharacterDataId => characterDataId;

		public ExpressionLipSyncExcludeShape LipSyncExcludeShape => _lipSyncExcludeShape;

		public bool IsResetBlendShape => _isResetBlendShape;

		public override global::UnityEngine.Playables.Playable CreateTrackMixer(global::UnityEngine.Playables.PlayableGraph graph, global::UnityEngine.GameObject go, int inputCount)
		{
			global::UnityEngine.Playables.ScriptPlayable<global::CPE.Live.ExpressionMixerBehaviour> scriptPlayable = global::UnityEngine.Playables.ScriptPlayable<global::CPE.Live.ExpressionMixerBehaviour>.Create(graph, inputCount);
			global::UnityEngine.Playables.PlayableDirector component = go.GetComponent<global::UnityEngine.Playables.PlayableDirector>();
			if (!(component == null))
			{
				ExpressionMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
				behaviour.Clips = GetClips().ToArray();
				behaviour.Director = component;
				global::UnityEngine.Object genericBinding = component.GetGenericBinding(this);
				global::UnityEngine.GameObject gameObject = ((genericBinding is null) ? null : (genericBinding as global::UnityEngine.GameObject));
				if (!(gameObject == null))
				{
					
					{
						if (useCharacterDataId)
						{
							
							int num2 = characterDataId;
							
						}
						if (_lipSyncExcludeShape != null && _lipSyncExcludeShapeInstance == null)
						{
							_lipSyncExcludeShapeInstance = _lipSyncExcludeShape.CreateInstance();
						}
						
					}
				}
			}
			return scriptPlayable;
		}

		public override void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, global::UnityEngine.Timeline.IPropertyCollector driver)
		{
		}
	}
}
