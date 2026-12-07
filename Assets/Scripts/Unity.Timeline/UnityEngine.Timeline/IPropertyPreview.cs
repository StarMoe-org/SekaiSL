using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	public interface IPropertyPreview
	{
		void GatherProperties(global::UnityEngine.Playables.PlayableDirector director, IPropertyCollector driver);
	}
}
