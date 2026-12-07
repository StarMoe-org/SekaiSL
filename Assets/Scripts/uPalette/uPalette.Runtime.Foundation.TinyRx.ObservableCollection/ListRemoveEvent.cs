namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public readonly struct ListRemoveEvent<TValue>
	{
		public readonly int Index;

		public readonly TValue Value;

		public ListRemoveEvent(int index, TValue value)
		{
			Index = index;
			Value = value;
		}
	}
}
