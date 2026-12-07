using System;

namespace Beebyte.Obfuscator
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class | global::System.AttributeTargets.Struct | global::System.AttributeTargets.Enum | global::System.AttributeTargets.Method | global::System.AttributeTargets.Property | global::System.AttributeTargets.Field | global::System.AttributeTargets.Interface | global::System.AttributeTargets.Delegate)]
	public class RenameAttribute : global::System.Attribute
	{
		private readonly string target;

		private RenameAttribute()
		{
		}

		public RenameAttribute(string target)
		{
			this.target = target;
		}

		public string GetTarget()
		{
			return target;
		}
	}
}
