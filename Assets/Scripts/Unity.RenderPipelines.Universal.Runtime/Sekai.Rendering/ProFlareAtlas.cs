using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Rendering
{
	public class ProFlareAtlas : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class Element
		{
			public string name = "Flare Element";

			public global::UnityEngine.Rect UV = new global::UnityEngine.Rect(0f, 0f, 1f, 1f);

			public bool Imported;
		}

		public global::UnityEngine.Texture2D texture;

		public int elementNumber;

		public bool editElements;

		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareAtlas.Element> elementsList = new global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareAtlas.Element>();

		public string[] elementNameList;

		public void UpdateElementNameList()
		{
			elementNameList = new string[elementsList.Count];
			string[] array = elementNameList;
			long num = 0L;
			int num2 = 0;
			while (num < array.Length)
			{
				array[(nint)num] = elementsList[num2].name;
				array = elementNameList;
				num++;
				num2++;
			}
		}
	}
}
