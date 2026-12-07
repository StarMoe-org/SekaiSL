using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	internal class AnimationPreviewUpdateCallback : ITimelineEvaluateCallback
	{
		private global::UnityEngine.Animations.AnimationPlayableOutput m_Output;

		private global::UnityEngine.Playables.PlayableGraph m_Graph;

		private global::System.Collections.Generic.List<global::UnityEngine.Animations.IAnimationWindowPreview> m_PreviewComponents;

		public AnimationPreviewUpdateCallback(global::UnityEngine.Animations.AnimationPlayableOutput output)
		{
			m_Output = output;
			global::UnityEngine.Playables.Playable sourcePlayable = output.GetSourcePlayable();
			if (sourcePlayable.IsValid())
			{
				m_Graph = sourcePlayable.GetGraph();
			}
		}

		public void Evaluate()
		{
			if (!m_Graph.IsValid())
			{
				return;
			}
			global::System.Collections.Generic.List<global::UnityEngine.Animations.IAnimationWindowPreview> previewComponents = m_PreviewComponents;
			if (previewComponents == null)
			{
				FetchPreviewComponents();
				previewComponents = m_PreviewComponents;
			}
			foreach (global::UnityEngine.Animations.IAnimationWindowPreview item in previewComponents)
			{
				item?.UpdatePreviewGraph(m_Graph);
			}
		}

		private void FetchPreviewComponents()
		{
			m_PreviewComponents = new global::System.Collections.Generic.List<global::UnityEngine.Animations.IAnimationWindowPreview>();
			global::UnityEngine.Animator target = m_Output.GetTarget();
			if (!(target == null))
			{
				global::UnityEngine.GameObject gameObject = target.gameObject;
				m_PreviewComponents.AddRange(gameObject.GetComponents<global::UnityEngine.Animations.IAnimationWindowPreview>());
			}
		}
	}
}
