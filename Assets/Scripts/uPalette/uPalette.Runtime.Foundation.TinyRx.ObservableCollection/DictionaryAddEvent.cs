namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public struct DictionaryAddEvent<TKey, TValue>
	{
		public TKey Key;

		public TValue Value;

		public DictionaryAddEvent(TKey key, TValue value)
		{
			this.Key = key;
			this.Value = value;
		}
	}
}
