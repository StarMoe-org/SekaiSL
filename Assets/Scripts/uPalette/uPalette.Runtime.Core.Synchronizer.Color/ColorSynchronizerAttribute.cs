using System;
using UnityEngine;

namespace uPalette.Runtime.Core.Synchronizer.Color
{
	public sealed class ColorSynchronizerAttribute : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizerAttribute
	{
		public ColorSynchronizerAttribute(global::System.Type attachTargetType, string targetPropertyDisplayName)
			: base(typeof(UnityEngine.Color), attachTargetType, targetPropertyDisplayName)
		{
		}
	}
}
