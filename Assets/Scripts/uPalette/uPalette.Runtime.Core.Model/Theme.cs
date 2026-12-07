using System;
using UnityEngine;
using uPalette.Runtime.Foundation.TinyRx.ObservableProperty;

namespace uPalette.Runtime.Core.Model
{
	[global::System.SerializableAttribute]
	public sealed class Theme : global::System.IDisposable
	{
		private const string DefaultName = "New Theme";

		[global::UnityEngine.SerializeField]
		private string _id;

		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> _name;

		public string Id => _id;

		public global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string> Name => _name;

		internal Theme()
			: this(global::System.Guid.NewGuid().ToString())
		{
		}

		internal Theme(string id)
		{
			_id = id;
			_name = new global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.ObservableProperty<string>("New Theme");
		}

		public void Dispose()
		{
			_name?.Dispose();
		}
	}
}
