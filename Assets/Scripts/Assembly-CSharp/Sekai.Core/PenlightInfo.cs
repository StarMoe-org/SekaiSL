using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct PenlightInfo
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int id;

		public int Id
		{
			get
			{
				PenlightInfo penlightInfo = this;
				return penlightInfo.id;
			}
		}

		public PenlightInfo(int id = 1)
		{
			this.id = id;
		}
	}
}
