#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace UnitGenerator
{
	[global::System.FlagsAttribute]
	internal enum UnitArithmeticOperators
	{
		All = 0x3F,
		Addition = 1,
		Subtraction = 2,
		Multiply = 4,
		Division = 8,
		Increment = 0x10,
		Decrement = 0x20
	}
}

#endif
