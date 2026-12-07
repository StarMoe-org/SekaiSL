using Sekai.FSM;

namespace Sekai
{
	public abstract class InsertNoticeStateBase : global::Sekai.FSM.IState
	{
		

		

		public abstract void OnEnter();

		public abstract void OnExit();

		public virtual void OnUpdate()
		{
		}
	}
}
