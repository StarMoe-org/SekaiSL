using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	public class XRSystemData : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class ShaderResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/XR/XROcclusionMesh.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader xrOcclusionMeshPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/XR/XRMirrorView.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader xrMirrorViewPS;
		}

		public ShaderResources shaders;
	}
}
