using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.Universal.UTess
{
	internal struct TessEventCompare : global::System.Collections.Generic.IComparer<global::UnityEngine.Rendering.Universal.UTess.UEvent>
	{
		public int Compare(UEvent a, UEvent b)
		{
			bool flag;
			if (a.a.x - b.a.x != 0f)
			{
				flag = !(a.a.x - b.a.x > 0f);
			}
			else if (a.a.y - b.a.y != 0f)
			{
				flag = !(a.a.y - b.a.y > 0f);
			}
			else
			{
				if (a.type != b.type)
				{
					return a.type - b.type;
				}
				if (a.type == 0 || ((global::System.Math.Abs((a.b.y - a.a.y) * (b.b.x - a.b.x) - (a.b.x - a.a.x) * (b.b.y - a.b.y)) < 1.110223E-16f) ? 0f : ((a.b.y - a.a.y) * (b.b.x - a.b.x) - (a.b.x - a.a.x) * (b.b.y - a.b.y))) == 0f)
				{
					return a.idx - b.idx;
				}
				flag = !(((global::System.Math.Abs((a.b.y - a.a.y) * (b.b.x - a.b.x) - (a.b.x - a.a.x) * (b.b.y - a.b.y)) < 1.110223E-16f) ? 0f : ((a.b.y - a.a.y) * (b.b.x - a.b.x) - (a.b.x - a.a.x) * (b.b.y - a.b.y))) > 0f);
			}
			return (!flag) ? 1 : (-1);
		}
	}
}
