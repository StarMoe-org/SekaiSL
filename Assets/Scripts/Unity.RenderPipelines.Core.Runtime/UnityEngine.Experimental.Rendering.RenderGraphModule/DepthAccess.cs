using System;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	[global::System.FlagsAttribute]
	public enum DepthAccess
	{
		Read = 1,
		Write = 2,
		ReadWrite = Read | Write
	}
}
