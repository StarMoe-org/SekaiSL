using UnityEngine;

namespace Sekai
{
	public class AreaObjectDynamic : AreaObjectBase
	{
		protected override void Awake()
		{
			base.Awake();
			global::UnityEngine.Vector3 zero = global::UnityEngine.Vector3.zero;
			calcCellPos = default;
			calcPosition = zero;
		}

		protected override void Start()
		{
			base.Start();
		}

		protected virtual void Update()
		{
		}

		protected virtual void LateUpdate()
		{
			UpdateViewPosition();
		}
	}
}
