using System;
using System.Collections.Generic;
using UnityEngine;

namespace SRF.UI
{
	[global::System.SerializableAttribute]
	public class StyleSheet : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<string> _keys = new global::System.Collections.Generic.List<string>();

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::SRF.UI.Style> _styles = new global::System.Collections.Generic.List<global::SRF.UI.Style>();

		[global::UnityEngine.SerializeField]
		public StyleSheet Parent;

		public Style GetStyle(string key, bool searchParent = true)
		{
			StyleSheet styleSheet = this;
			bool flag = searchParent;
			int num;
			while (true)
			{
				num = styleSheet._keys.IndexOf(key);
				if ((uint)num >> 31 << 31 == 0)
				{
					break;
				}
				if (flag)
				{
					if (!(styleSheet.Parent != null))
					{
						return null;
					}
					styleSheet = styleSheet.Parent;
					flag = true;
					continue;
				}
				return null;
			}
			return styleSheet._styles[num];
		}
	}
}
