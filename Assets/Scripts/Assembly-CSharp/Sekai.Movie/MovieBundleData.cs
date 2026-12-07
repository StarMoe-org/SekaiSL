using System;
using UnityEngine;

namespace Sekai.Movie
{
	[global::System.SerializableAttribute]
	public class MovieBundleData
	{
		[global::UnityEngine.SerializeField]
		private int index;

		[global::UnityEngine.SerializeField]
		private string usmFileName;

		public int Index
		{
			get
			{
				return index;
			}
			set
			{
				index = value;
			}
		}

		public string UsmFileName
		{
			get
			{
				return usmFileName;
			}
			set
			{
				usmFileName = value;
			}
		}
	}
}
