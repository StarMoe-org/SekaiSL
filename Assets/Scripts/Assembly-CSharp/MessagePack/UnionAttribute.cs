using System;

namespace MessagePack
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class | global::System.AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
	public class UnionAttribute : global::System.Attribute
	{
		public int Key { get; private set; }

		public global::System.Type SubType { get; private set; }

		public UnionAttribute(int key, global::System.Type subType)
		{
			SubType = subType;
			Key = key;
		}
	}
}
