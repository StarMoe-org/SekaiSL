namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class PasteFromClipboardCacheEvent : MusicScoreMakerDispatcherEventBase
	{
		public string CacheId { get; set; }

		public bool IsFlipHorizontal { get; set; }
	}
}
