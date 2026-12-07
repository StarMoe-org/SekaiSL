using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ProfileTemplateLayoutData
	{
		[global::System.SerializableAttribute]
		[global::MessagePack.MessagePackObjectAttribute(false)]
		public class Unit
		{
			[global::MessagePack.KeyAttribute("card")]
			public ProfileCardData card;

			[global::MessagePack.KeyAttribute("thumbnail")]
			public string thumbnail = string.Empty;

			public Unit()
			{
				card = new ProfileCardData();
				thumbnail = string.Empty;
			}

			public Unit(ProfileCardData card, string thumbnail)
			{
				this.card = card;
				this.thumbnail = thumbnail;
			}
		}

		[global::MessagePack.KeyAttribute("units")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileTemplateLayoutData.Unit> units = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ProfileTemplateLayoutData.Unit>();
	}
}
