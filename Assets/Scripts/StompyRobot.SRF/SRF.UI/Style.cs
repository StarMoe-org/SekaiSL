using System;
using UnityEngine;

namespace SRF.UI
{
	[global::System.SerializableAttribute]
	public class Style
	{
		public global::UnityEngine.Color ActiveColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::UnityEngine.Color DisabledColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::UnityEngine.Color HoverColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public global::UnityEngine.Sprite Image;

		public global::UnityEngine.Color NormalColor = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		public Style Copy()
		{
			Style style = new Style();
			style.CopyFrom(this);
			return style;
		}

		public void CopyFrom(Style style)
		{
			Image = style.Image;
			NormalColor = style.NormalColor;
			HoverColor = style.HoverColor;
			ActiveColor = style.ActiveColor;
			DisabledColor = style.DisabledColor;
		}
	}
}
