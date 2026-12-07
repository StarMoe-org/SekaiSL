using UnityEngine;
using uPalette.Runtime.Core.Model;
using uPalette.Runtime.Foundation.CharacterStyles;

namespace uPalette.Runtime.Core.Synchronizer.CharacterStyleTMP
{
	public abstract class CharacterStyleTMPSynchronizer : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizer<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP>
	{
		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.CharacterStyleTMPEntryId _entryId = new global::uPalette.Runtime.Core.CharacterStyleTMPEntryId();

		public override global::uPalette.Runtime.Core.EntryId EntryId => _entryId;

		internal override global::uPalette.Runtime.Core.Model.Palette<global::uPalette.Runtime.Foundation.CharacterStyles.CharacterStyleTMP> GetPalette(global::uPalette.Runtime.Core.PaletteStore store)
		{
			return (global::uPalette.Runtime.Core.Model.CharacterStyleTMPPalette)store.CharacterStyleTMPPalette;
		}
	}
	public abstract class CharacterStyleTMPSynchronizer<T> : CharacterStyleTMPSynchronizer where T : global::UnityEngine.Component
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
