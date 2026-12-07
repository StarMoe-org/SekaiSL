using System;
using UnityEngine;

namespace uPalette.Runtime.Core
{
	[global::System.SerializableAttribute]
	public abstract class EntryId
	{
		[global::UnityEngine.SerializeField]
		private string _value;

		public string Value
		{
			get
			{
				return _value;
			}
			set
			{
				_value = value;
			}
		}
	}
}
