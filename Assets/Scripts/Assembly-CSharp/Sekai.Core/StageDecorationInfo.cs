using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct StageDecorationInfo
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private int id;

		public int Id
		{
			get
			{
				StageDecorationInfo stageDecorationInfo = this;
				return stageDecorationInfo.id;
			}
		}

		public StageDecorationInfo(int id = 1)
		{
			this.id = id;
		}
	}
}
