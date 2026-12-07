using System;
using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	public abstract class EnableIfAttributeBase : MetaAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private string[] Conditions__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private EConditionOperator ConditionOperator__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool Inverted__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private global::System.Enum EnumValue__BackingField;

		private string[] Conditions
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				Conditions__BackingField = value;
			}
		}

		private EConditionOperator ConditionOperator
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				ConditionOperator__BackingField = value;
			}
		}

		protected bool Inverted
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				Inverted__BackingField = value;
			}
		}

		private global::System.Enum EnumValue
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			get
			{
				throw null;
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			set
			{
				EnumValue__BackingField = value;
			}
		}

		public EnableIfAttributeBase(string condition)
		{
			ConditionOperator = EConditionOperator.And;
			Conditions = new string[1] { condition };
		}

		public EnableIfAttributeBase(string enumName, global::System.Enum enumValue)
			: this(enumName)
		{
			if (enumValue != null)
			{
				EnumValue = enumValue;
				return;
			}
			throw new global::System.ArgumentNullException("enumValue", "This parameter must be an enum value.");
		}
	}
}
