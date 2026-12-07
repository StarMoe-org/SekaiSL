using System;

namespace UnityEngine.Rendering.Universal
{
	public class UniversalRenderPipelineEditorResources : global::UnityEngine.ScriptableObject
	{
		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class ShaderResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/AutodeskInteractive/AutodeskInteractive.shadergraph", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader autodeskInteractivePS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/AutodeskInteractive/AutodeskInteractiveTransparent.shadergraph", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader autodeskInteractiveTransparentPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/AutodeskInteractive/AutodeskInteractiveMasked.shadergraph", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader autodeskInteractiveMaskedPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Terrain/TerrainDetailLit.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader terrainDetailLitPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Terrain/WavingGrass.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader terrainDetailGrassPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Terrain/WavingGrassBillboard.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader terrainDetailGrassBillboardPS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Nature/SpeedTree7.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader defaultSpeedTree7PS;

			[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Nature/SpeedTree8_PBRLit.shadergraph", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Shader defaultSpeedTree8PS;
		}

		[global::System.SerializableAttribute]
		[global::UnityEngine.Rendering.ReloadGroupAttribute]
		public sealed class MaterialResources
		{
			[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Materials/Lit.mat", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Material lit;

			[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Materials/ParticlesUnlit.mat", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Material particleLit;

			[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Materials/TerrainLit.mat", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Material terrainLit;

			[global::UnityEngine.Rendering.ReloadAttribute("Runtime/Materials/Decal.mat", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
			public global::UnityEngine.Material decal;
		}

		public ShaderResources shaders;

		public MaterialResources materials;
	}
}
