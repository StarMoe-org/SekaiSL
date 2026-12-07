using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core
{
	public class MusicVideo2DModeData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private int id;

		[global::UnityEngine.SerializeField]
		private new string name;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Core.BundleTimeLineMovieData> movieDatas;

		public int Id
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Core.BundleTimeLineMovieData> MovieDatas
		{
			get
			{
				return movieDatas;
			}
			set
			{
				movieDatas = value;
			}
		}
	}
}
