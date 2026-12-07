using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public class BundleSeekMovieData
	{
		[global::UnityEngine.SerializeField]
		private int frameNo;

		public int FrameNo
		{
			get
			{
				return frameNo;
			}
			set
			{
				frameNo = value;
			}
		}
	}
}
