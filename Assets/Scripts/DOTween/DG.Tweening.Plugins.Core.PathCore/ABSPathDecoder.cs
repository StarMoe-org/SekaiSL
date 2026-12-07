using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
	internal abstract class ABSPathDecoder
	{
		internal abstract void FinalizePath(Path p, global::UnityEngine.Vector3[] wps, bool isClosedPath);

		internal abstract global::UnityEngine.Vector3 GetPoint(float perc, global::UnityEngine.Vector3[] wps, Path p, ControlPoint[] controlPoints);
	}
}
