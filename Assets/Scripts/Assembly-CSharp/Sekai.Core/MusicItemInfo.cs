using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct MusicItemInfo
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int id;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private bool useNonDefaultShader;

		public int Id => id;

		public bool UseNonDefaultShader => useNonDefaultShader;

		public MusicItemInfo(int id = 1)
		{
			this.id = id;
			useNonDefaultShader = false;
		}
	}
}
