using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Movie
{
	public class MovieBundleBuildData : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private long totalbyte;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Movie.MovieBundleData> movieBundleDatas;

		public long Totalbyte
		{
			get
			{
				return totalbyte;
			}
			set
			{
				totalbyte = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Movie.MovieBundleData> MovieBundleDatas
		{
			get
			{
				return movieBundleDatas;
			}
			set
			{
				movieBundleDatas = value;
			}
		}
	}
}
