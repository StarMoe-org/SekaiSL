using System;
using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class BoxGroupAttribute : MetaAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private string Name__BackingField;

		private string Name
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				Name__BackingField = value;
			}
		}

		public BoxGroupAttribute(string name = "")
		{
			Name = name;
		}
	}
}
