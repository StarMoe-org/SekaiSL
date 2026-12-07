using System;
using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class MinMaxSliderAttribute : DrawerAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private float MinValue__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private float MaxValue__BackingField;

		private float MinValue
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				MinValue__BackingField = value;
			}
		}

		private float MaxValue
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				MaxValue__BackingField = value;
			}
		}

		public MinMaxSliderAttribute(float minValue, float maxValue)
		{
			MinValue = minValue;
			MaxValue = maxValue;
		}
	}
}
