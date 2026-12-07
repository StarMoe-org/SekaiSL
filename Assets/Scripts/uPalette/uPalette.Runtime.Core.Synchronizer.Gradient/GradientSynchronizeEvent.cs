using UnityEngine;
using uPalette.Runtime.Core.Model;

namespace uPalette.Runtime.Core.Synchronizer.Gradient
{
	public sealed class GradientSynchronizeEvent : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizeEvent<global::UnityEngine.Gradient>
	{
		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.GradientEntryId _entryId = new global::uPalette.Runtime.Core.GradientEntryId();

		public override global::uPalette.Runtime.Core.EntryId EntryId => _entryId;

		internal override global::uPalette.Runtime.Core.Model.Palette<global::UnityEngine.Gradient> GetPalette(global::uPalette.Runtime.Core.PaletteStore store)
		{
			return (global::uPalette.Runtime.Core.Model.GradientPalette)store.GradientPalette;
		}
	}
}
