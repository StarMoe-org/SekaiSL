namespace CP.Updatable
{
	public interface IUpdatable
	{
		UpdateType UpdateType { get; }

		bool IsUpdate();

		void OnUpdate();
	}
}
