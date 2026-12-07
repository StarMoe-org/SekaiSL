using System.Runtime.CompilerServices;

namespace NaughtyAttributes
{
	public class ShowIfAttributeBase : MetaAttribute
	{
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private string[] Conditions__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private EConditionOperator ConditionOperator__BackingField;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private bool Inverted__BackingField;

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

		public ShowIfAttributeBase(string condition)
		{
			ConditionOperator = EConditionOperator.And;
			Conditions = new string[1] { condition };
		}

		public ShowIfAttributeBase(EConditionOperator conditionOperator, params string[] conditions)
		{
			Conditions = conditions;
			ConditionOperator = conditionOperator;
		}
	}
}
