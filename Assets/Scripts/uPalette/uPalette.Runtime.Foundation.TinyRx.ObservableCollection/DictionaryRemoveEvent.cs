namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public struct DictionaryRemoveEvent<TKey, TValue>
	{
		public TKey Key;

		public TValue Value;

		public DictionaryRemoveEvent(TKey key, TValue value)
		{
			this.Key = key;
			this.Value = value;
		}
	}
}
