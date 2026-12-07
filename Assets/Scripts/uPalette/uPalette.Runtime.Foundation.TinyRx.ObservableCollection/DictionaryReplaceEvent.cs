namespace uPalette.Runtime.Foundation.TinyRx.ObservableCollection
{
	public struct DictionaryReplaceEvent<TKey, TValue>
	{
		public TKey Key;

		public TValue OldValue;

		public TValue NewValue;

		public DictionaryReplaceEvent(TKey key, TValue oldValue, TValue newValue)
		{
			this.Key = key;
			this.OldValue = oldValue;
			this.NewValue = newValue;
		}
	}
}
