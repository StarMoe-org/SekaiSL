namespace Sekai.UI
{
	public interface ICostumeSelectView<T> where T : ICostumeSelectViewData
	{
		void OnInit(T viewData);

		void OnStart();

		void OnExit();
	}
}
