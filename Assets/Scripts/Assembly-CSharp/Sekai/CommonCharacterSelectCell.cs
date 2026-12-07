namespace Sekai
{
	public class CommonCharacterSelectCell : CharacterSelectCellBase
	{
		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			SetupCharacterInfo(master, ImageSize.M, showsLogo: true);
			unitLogoPlateLoader.gameObject.SetActive(value: true);
		}
	}
}
