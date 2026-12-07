using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct CutinInfo
	{
		[global::UnityEngine.SerializeField]
		public int[] ChildIds;

		[global::UnityEngine.SerializeField]
		public int ParentId;
	}
}
