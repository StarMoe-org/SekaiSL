using System;
using UnityEngine;

namespace Sekai
{
	public interface IAreaObject
	{
		global::UnityEngine.Vector2 Size { get; }

		AreaObjectRoleType RoleType { get; }

		global::System.Action<global::Sekai.IAreaObject> OnClick { get; set; }

		EventSystemGestureHandler EventGestureHandler { get; }

		void AddTapEvent();

		void SetTapEvent(bool enable);
	}
}
