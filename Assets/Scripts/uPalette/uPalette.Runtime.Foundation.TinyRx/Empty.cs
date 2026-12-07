using System;

namespace uPalette.Runtime.Foundation.TinyRx
{
	[global::System.SerializableAttribute]
	public struct Empty : global::System.IEquatable<global::uPalette.Runtime.Foundation.TinyRx.Empty>
	{
		public static Empty Default { get; }

		public static bool operator ==(Empty first, Empty second)
		{
			return true;
		}

		public static bool operator !=(Empty first, Empty second)
		{
			return false;
		}

		public bool Equals(Empty other)
		{
			return true;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				return obj is Empty;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
