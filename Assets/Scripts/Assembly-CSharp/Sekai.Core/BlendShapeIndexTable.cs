using System.Linq;
using Sekai.Rendering;
using UnityEngine;

namespace Sekai.Core
{
	public class BlendShapeIndexTable : global::Sekai.Rendering.IBlendShapeIndexTable
	{
		public int[] LeftEyeClose { get; private set; }

		public int[] RightEyeClose { get; private set; }

		public BlendShapeIndexTable(CharacterSettings settings, global::UnityEngine.Mesh mesh)
		{
			LeftEyeClose = (from data in settings.LeftCloseEyeBlendShapeNames
				select data.DeformerName + "." + data.TargetShapeName into name
				select mesh.GetBlendShapeIndex(name)).ToArray();
			RightEyeClose = (from data in settings.RightCloseEyeBlendShapeNames
				select data.DeformerName + "." + data.TargetShapeName into name
				select mesh.GetBlendShapeIndex(name)).ToArray();
		}
	}
}
