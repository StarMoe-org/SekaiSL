using UnityEngine;
using UnityEngine.Rendering;

namespace Sekai.Rendering.Mysekai
{
	public sealed class Grayscale
	{
		private static class KeywordStrings
		{
			public const string GRAYSCALE = "_GRAYSCALE";
		}

		private static class PropertyId
		{
			public static readonly int GrayscaleColorBalance = global::UnityEngine.Shader.PropertyToID("_GrayscaleColorBalance");
		}

		private readonly global::UnityEngine.Material _uberMaterial;

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.DepthOfField");

		public Grayscale(global::UnityEngine.Material uberMaterial)
		{
			_uberMaterial = uberMaterial;
		}

		public void Render(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingSampler))
			{
				if (MysekaiCameraCaptureBridge.FilterType != MysekaCameraCaptureFilterType.None)
				{
					_uberMaterial.EnableKeyword("_GRAYSCALE");
				}
				MysekaCameraCaptureFilterData filterData = MysekaiCameraCaptureBridge.FilterData;
				if (filterData != null)
				{
					global::UnityEngine.Vector3 vector = filterData.ColorBalance.ToVector();
					_uberMaterial.SetVector(PropertyId.GrayscaleColorBalance, new global::UnityEngine.Vector4
					{
						x = vector.x,
						y = vector.y,
						z = vector.z
					});
				}
				else
				{
					_uberMaterial.SetVector(PropertyId.GrayscaleColorBalance, new global::UnityEngine.Vector4
					{
						x = 0.57735026f,
						y = 0.57735026f,
						z = 0.57735026f
					});
				}
			}
		}
	}
}
