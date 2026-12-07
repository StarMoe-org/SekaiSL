using System;

namespace MessagePack
{
	public struct Nil : global::System.IEquatable<global::MessagePack.Nil>
	{
		public static readonly Nil Default;

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				return obj is Nil;
			}
			return false;
		}

		public bool Equals(Nil other)
		{
			return true;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override string ToString()
		{
			return "()";
		}
	}
}
