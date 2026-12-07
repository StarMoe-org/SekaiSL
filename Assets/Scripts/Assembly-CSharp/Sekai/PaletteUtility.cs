using UnityEngine;
using uPalette.Generated;
using uPalette.Runtime.Core;
using uPalette.Runtime.Core.Model;
using uPalette.Runtime.Foundation.TinyRx.ObservableProperty;

namespace Sekai
{
	public static class PaletteUtility
	{
		public static global::UnityEngine.Color GetColor(global::uPalette.Generated.ColorEntry entry)
		{
			global::uPalette.Runtime.Foundation.TinyRx.ObservableProperty.IReadOnlyObservableProperty<global::UnityEngine.Color> activeValue = ((global::uPalette.Runtime.Core.Model.ColorPalette)global::uPalette.Runtime.Core.PaletteStore.Instance.ColorPalette).GetActiveValue(entry.ToEntryId());
			float a;
			float b2;
			float g2;
			float r2;
			if (activeValue != null)
			{
				global::UnityEngine.Color value = activeValue.Value;
				float r = value.r;
				float g = value.g;
				float b = value.b;
				a = value.a;
				b2 = b;
				g2 = g;
				r2 = r;
			}
			else
			{
				r2 = 1f;
				g2 = 0f;
				b2 = 1f;
				a = 1f;
			}
			return new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a
			};
		}

		public static string GetColorCode(global::uPalette.Generated.ColorEntry entry)
		{
			return "#" + UnityEngine.ColorUtility.ToHtmlStringRGBA(GetColor(entry));
		}
	}
}
