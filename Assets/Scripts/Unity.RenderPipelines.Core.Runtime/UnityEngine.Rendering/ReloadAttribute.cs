using System;

namespace UnityEngine.Rendering
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Field)]
	public sealed class ReloadAttribute : global::System.Attribute
	{
		public enum Package
		{
			Builtin,
			Root,
			BuiltinExtra
		}

		public ReloadAttribute(string[] paths, Package package = Package.Root)
		{
		}

		public ReloadAttribute(string path, Package package = Package.Root)
		{
			(new string[1])[0] = path;
		}

		public ReloadAttribute(string pathFormat, int rangeMin, int rangeMax, Package package = Package.Root)
		{
		}
	}
}
