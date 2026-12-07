using UnityEngine;
using uPalette.Runtime.Core.Model;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyle
{
	public abstract class CharacterStyleSynchronizer : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizer<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle>
	{
		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.CharacterStyleEntryId _entryId = new global::uPalette.Runtime.Core.CharacterStyleEntryId();

		public override global::uPalette.Runtime.Core.EntryId EntryId => _entryId;

		internal override global::uPalette.Runtime.Core.Model.Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyle> GetPalette(global::uPalette.Runtime.Core.PaletteStore store)
		{
			return (global::uPalette.Runtime.Core.Model.CharacterStylePalette)store.CharacterStylePalette;
		}
	}
	public abstract class CharacterStyleSynchronizer<T> : CharacterStyleSynchronizer where T : global::UnityEngine.Component
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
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
