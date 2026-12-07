using Beebyte.Obfuscator;

namespace Sekai
{
	public class StartAppWaitingDialog : SubWindowDialog
	{
		public void SetText(string key)
		{
			messageBodyText.SetWordingText(key);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
		}

		public new void Show()
		{
			base.Open();
		}
	}
}
