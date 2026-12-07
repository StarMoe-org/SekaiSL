using UnityEngine;

namespace Sekai.Rendering.Mysekai
{
	public static class MysekaCameraCaptureFilterDataLoader
	{
		public static MysekaCameraCaptureFilterData LoadFromResource(MysekaCameraCaptureFilterType type)
		{
			return global::UnityEngine.Resources.Load<MysekaCameraCaptureFilterData>(GetPath(type));
		}

		private static string GetPath(MysekaCameraCaptureFilterType type)
		{
			return "PhotoShot/Filter/" + type;
		}
	}
}
