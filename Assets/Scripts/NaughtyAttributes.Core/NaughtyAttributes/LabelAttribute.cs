using System;
using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class LabelAttribute : MetaAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private string Label__BackingField;

		private string Label
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				Label__BackingField = value;
			}
		}

		public LabelAttribute(string label)
		{
			Label = label;
		}
	}
}
