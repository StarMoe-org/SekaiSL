using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class ActionSetData : global::UnityEngine.ScriptableObject
	{
		public int AreaId;

		public int ActionSetId;

		public TimeHourMinute TimeFrom;

		public TimeHourMinute TimeTo;

		public global::System.Collections.Generic.List<global::Sekai.ActionSetDetail> Details;
	}
}
