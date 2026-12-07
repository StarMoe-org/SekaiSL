using System;
using System.Text.RegularExpressions;
using UnityEngine;
using uPalette.Runtime.Foundation.TinyRx;
using uPalette.Runtime.Foundation.TinyRx.ObservableCollection;
using uPalette.Runtime.Foundation.TinyRx.ObservableProperty;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public class Entry<T> : global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private string _id;

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> _name = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string>();

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>> _values = new global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.ObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>>();

		private readonly global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable _disposables = new global::uPalette.Runtime.Foundation.TinyRx.CompositeDisposable();

		public string Id => _id;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> Name => _name;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableCollection.IReadOnlyObservableDictionary<string, global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>> Values => _values;

		internal Entry()
			: this(global::System.Guid.NewGuid().ToString())
		{
		}

		internal Entry(string entryId)
		{
			_id = entryId;
			_name.Value = GetDefaultName();
			_name.DisposeWith(_disposables);
		}

		public void Dispose()
		{
			_disposables.Dispose();
		}

		internal global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> AddValue(string themeId, T value)
		{
			global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T> observableProperty = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<T>(value);
			observableProperty.DisposeWith(_disposables);
			_values.Add(themeId, observableProperty);
			return observableProperty;
		}

		internal bool RemoveValue(string themeId)
		{
			_values[themeId].Dispose();
			return _values.Remove(themeId);
		}

		public bool TryGetValue(string themeId, out global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.IObservableProperty<T> value)
		{
			bool flag = _values.TryGetValue(themeId, out var value2);
			if (flag)
			{
				value = value2;
			}
			else
			{
				value = null;
			}
			return flag;
		}

		private string GetDefaultName()
		{
			return global::System.Text.RegularExpressions.Regex.Replace("New" + typeof(T).Name, "([^A-Z])([A-Z])", "$1 $2");
		}
	}
}
