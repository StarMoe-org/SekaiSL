using System;
using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public class BundleTimeLineMovieData
	{
		[global::UnityEngine.SerializeField]
		private string movieName;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Core.BundleSeekMovieData> seekMovieDatas;

		public string MovieName
		{
			get
			{
				return movieName;
			}
			set
			{
				movieName = value;
			}
		}

		public global::System.Collections.Generic.List<global::Sekai.Core.BundleSeekMovieData> SeekMovieDatas
		{
			get
			{
				return seekMovieDatas;
			}
			set
			{
				seekMovieDatas = value;
			}
		}
	}
}
