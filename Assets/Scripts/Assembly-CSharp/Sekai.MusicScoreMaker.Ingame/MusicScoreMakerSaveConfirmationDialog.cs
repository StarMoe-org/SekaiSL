namespace Sekai.MusicScoreMaker.Ingame
{
	public sealed class MusicScoreMakerSaveConfirmationDialog : global::Sekai.CommonMultiButtonDialog
	{
		protected override void OnHardwareBackKeyProcess()
		{
			Close();
		}
	}
}
