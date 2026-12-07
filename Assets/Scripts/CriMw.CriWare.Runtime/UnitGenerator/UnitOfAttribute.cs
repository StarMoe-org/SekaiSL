#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace UnitGenerator
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Struct, AllowMultiple = false)]
	internal class UnitOfAttribute : global::System.Attribute
	{
		public global::System.Type Type { get; }

		public UnitGenerateOptions Options { get; }

		public UnitArithmeticOperators ArithmeticOperators { get; set; } = UnitArithmeticOperators.All;

		public string? ToStringFormat { get; set; }

		public UnitOfAttribute(global::System.Type type, UnitGenerateOptions options = UnitGenerateOptions.None)
		{
			Type = type;
			Options = options;
		}
	}
}

#endif
