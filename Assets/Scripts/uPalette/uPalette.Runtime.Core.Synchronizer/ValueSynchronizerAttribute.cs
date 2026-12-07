using System;

namespace uPalette.Runtime.Core.Synchronizer
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	public abstract class ValueSynchronizerAttribute : global::System.Attribute
	{
		public global::System.Type ValueType { get; }

		public global::System.Type AttachTargetType { get; }

		public string TargetPropertyDisplayName { get; }

		protected ValueSynchronizerAttribute(global::System.Type valueType, global::System.Type attachTargetType, string targetPropertyDisplayName)
		{
			ValueType = valueType;
			AttachTargetType = attachTargetType;
			TargetPropertyDisplayName = targetPropertyDisplayName;
		}
	}
}
