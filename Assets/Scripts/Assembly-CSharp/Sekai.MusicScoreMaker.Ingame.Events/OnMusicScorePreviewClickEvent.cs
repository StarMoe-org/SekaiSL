using UnityEngine.EventSystems;

namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class OnMusicScorePreviewClickEvent : MusicScoreMakerDispatcherEventBase
	{
		public global::UnityEngine.EventSystems.PointerEventData EventData { get; set; }
	}
}
