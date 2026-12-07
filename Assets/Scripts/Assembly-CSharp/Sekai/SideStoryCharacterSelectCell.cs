namespace Sekai
{
	public class SideStoryCharacterSelectCell : CharacterSelectCellBase
	{
		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			SetupCharacterInfo(master, ImageSize.M, showsLogo: true);
			IsNew = false;
			canvasGroup.alpha = 0f;
		}
	}
}
