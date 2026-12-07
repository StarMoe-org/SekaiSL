namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public readonly struct ListAddEvent<TValue>
	{
		public readonly int Index;

		public readonly TValue Value;

		public ListAddEvent(int index, TValue value)
		{
			Index = index;
			Value = value;
		}
	}
}
