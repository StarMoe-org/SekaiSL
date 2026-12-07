namespace Sekai.MusicScoreMaker.Ingame.Events
{
	public class UndoRedoStackChangedEvent : MusicScoreMakerDispatcherEventBase
	{
		public bool CanUndo { get; set; }

		public bool CanRedo { get; set; }
	}
}
