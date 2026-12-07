namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public readonly struct ListReplaceEvent<TValue>
	{
		public readonly int Index;

		public readonly TValue OldValue;

		public readonly TValue NewValue;

		public ListReplaceEvent(int index, TValue oldValue, TValue newValue)
		{
			Index = index;
			OldValue = oldValue;
			NewValue = newValue;
		}
	}
}
