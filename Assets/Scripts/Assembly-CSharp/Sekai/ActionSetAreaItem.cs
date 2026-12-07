using System;

namespace Sekai
{
	[global::System.SerializableAttribute]
	public class ActionSetAreaItem
	{
		public int CategoryId;

		public string AnimatonName;

		public bool IsLoop;

		public bool IsSame(int categoryId, string animatonName, bool isLoop)
		{
			if (CategoryId == categoryId)
			{
				if (AnimatonName != animatonName)
				{
					return false;
				}
				return IsLoop == isLoop;
			}
			return false;
		}

		public bool IsSame(ActionSetAreaItem item)
		{
			if (CategoryId == item.CategoryId)
			{
				if (AnimatonName != item.AnimatonName)
				{
					return false;
				}
				return IsLoop == item.IsLoop;
			}
			return false;
		}
	}
}
