using System;
using UnityEngine;

namespace uPalette.Runtime.Core.Synchronizer.Gradient
{
	public sealed class GradientSynchronizerAttribute : global::uPalette.Runtime.Core.Synchronizer.ValueSynchronizerAttribute
	{
		public GradientSynchronizerAttribute(global::System.Type attachTargetType, string targetPropertyDisplayName)
			: base(typeof(UnityEngine.Gradient), attachTargetType, targetPropertyDisplayName)
		{
		}
	}
}
