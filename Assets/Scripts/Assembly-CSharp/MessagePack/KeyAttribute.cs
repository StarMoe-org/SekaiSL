using System;

namespace MessagePack
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Property | global::System.AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
	public class KeyAttribute : global::System.Attribute
	{
		public int? IntKey { get; private set; }

		public string StringKey { get; private set; }

		public KeyAttribute(int x)
		{
			int? num = null;
			IntKey = x;
		}

		public KeyAttribute(string x)
		{
			StringKey = x;
		}
	}
}
