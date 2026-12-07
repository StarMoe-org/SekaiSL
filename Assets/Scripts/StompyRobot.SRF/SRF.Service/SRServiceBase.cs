using System;

namespace SRF.Service
{
	public abstract class SRServiceBase<T> : global::SRF.SRMonoBehaviourEx where T : class
	{
		protected override void Awake()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.Awake();
			SRServiceManager.RegisterService<T>(this);
		}

		protected override void OnDestroy()
		{
			if (this is null)
			{
				throw new global::System.NullReferenceException();
			}
			base.OnDestroy();
			SRServiceManager.UnRegisterService<T>();
		}
	}
}
