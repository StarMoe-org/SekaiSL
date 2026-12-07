using UnityEngine;
using uPalette.Runtime.Core.Model;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	public abstract class ColorSynchronizer : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizer<global::UnityEngine.Color>
	{
		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.ColorEntryId _entryId = new global::uPalette.Runtime.Core.ColorEntryId();

		public override global::uPalette.Runtime.Core.EntryId EntryId => _entryId;

		internal override global::uPalette.Runtime.Core.Model.Palette<global::UnityEngine.Color> GetPalette(global::uPalette.Runtime.Core.PaletteStore store)
		{
			return (global::uPalette.Runtime.Core.Model.ColorPalette)store.ColorPalette;
		}
	}
	public abstract class ColorSynchronizer<T> : ColorSynchronizer where T : global::UnityEngine.Component
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private T _component;

		protected T Component
		{
			get
			{
				if (_component == null)
				{
					_component = GetComponent<T>();
				}
				return _component;
			}
		}
	}
}
