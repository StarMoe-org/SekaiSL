using UnityEngine;
using uPalette.Runtime.Core.Model;

namespace uPalette.Runtime.Core.Synchronizer.Gradient
{
	public abstract class GradientSynchronizer : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizer<global::UnityEngine.Gradient>
	{
		[global::UnityEngine.SerializeField]
		private global::uPalette.Runtime.Core.GradientEntryId _entryId = new global::uPalette.Runtime.Core.GradientEntryId();

		public override global::uPalette.Runtime.Core.EntryId EntryId => _entryId;

		internal override global::uPalette.Runtime.Core.Model.Palette<global::UnityEngine.Gradient> GetPalette(global::uPalette.Runtime.Core.PaletteStore store)
		{
			return (global::uPalette.Runtime.Core.Model.GradientPalette)store.GradientPalette;
		}
	}
	public abstract class GradientSynchronizer<T> : GradientSynchronizer where T : global::UnityEngine.Component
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
