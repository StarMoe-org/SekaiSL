using System;
using System.Collections.Generic;
using MessagePack;

namespace Sekai.CustomProfile
{
	[global::System.SerializableAttribute]
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class ProfileCardData
	{
		[global::MessagePack.IgnoreMemberAttribute]
		public const int DATA_VERSION = 4;

		[global::MessagePack.IgnoreMemberAttribute]
		public const int INITIAL_VERSION = 1;

		[global::MessagePack.IgnoreMemberAttribute]
		public const int ADD_SHAPE_VERSION = 2;

		[global::MessagePack.IgnoreMemberAttribute]
		public const int ADD_BONDS_HONOR_AND_COLLECTION_VERSION = 3;

		[global::MessagePack.IgnoreMemberAttribute]
		public const int ADD_ICON_VERSION = 4;

		[global::MessagePack.KeyAttribute("version")]
		public int version;

		[global::MessagePack.KeyAttribute("generals")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals;

		[global::MessagePack.KeyAttribute("generalBackgrounds")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds;

		[global::MessagePack.KeyAttribute("storyBackgrounds")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds;

		[global::MessagePack.KeyAttribute("standMembers")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers;

		[global::MessagePack.KeyAttribute("cardMembers")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers;

		[global::MessagePack.KeyAttribute("honors")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors;

		[global::MessagePack.KeyAttribute("bondsHonors")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors;

		[global::MessagePack.KeyAttribute("texts")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts;

		[global::MessagePack.KeyAttribute("collections")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections;

		[global::MessagePack.KeyAttribute("others")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> others;

		[global::MessagePack.KeyAttribute("shapes")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes;

		[global::MessagePack.KeyAttribute("stamps")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps;

		[global::MessagePack.KeyAttribute("characterIcons")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> characterIcons;

		[global::MessagePack.KeyAttribute("materials")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> materials;

		[global::MessagePack.KeyAttribute("userInterfaceIcons")]
		public global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> userInterfaceIcons;

		[global::MessagePack.IgnoreMemberAttribute]
		public int ContentCount
		{
			get
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> list = generals;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list2 = generalBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list3 = storyBackgrounds;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list4 = standMembers;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> list5 = cardMembers;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> list6 = honors;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> list7 = texts;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> list8 = collections;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list9 = others;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> list10 = shapes;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> list11 = bondsHonors;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list12 = stamps;
				int num = characterIcons?.Count ?? 0;
				int num2 = materials?.Count ?? 0;
				int count = list.Count;
				int count2 = list2.Count;
				int count3 = list3.Count;
				int count4 = list4.Count;
				int count5 = list5.Count;
				int count6 = list6.Count;
				int count7 = list7.Count;
				int count8 = list8.Count;
				int count9 = list9.Count;
				int count10 = list10.Count;
				int count11 = list11.Count;
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> list13 = userInterfaceIcons;
				return count2 + count + count3 + count4 + count5 + count6 + count7 + count8 + count9 + count10 + count11 + list12.Count + num + num2 + (list13?.Count ?? 0);
			}
		}

		public ProfileCardData()
		{
			version = 4;
			generals = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>();
			generalBackgrounds = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			storyBackgrounds = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			standMembers = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			cardMembers = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>();
			honors = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>();
			bondsHonors = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>();
			texts = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>();
			collections = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>();
			others = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			shapes = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>();
			stamps = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			characterIcons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			materials = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
			userInterfaceIcons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>();
		}

		public ProfileCardData(global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData> generals, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> generalBackgrounds, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> storyBackgrounds, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> standMembers, global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData> cardMembers, global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData> honors, global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> bondsHonors, global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData> texts, global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData> collections, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> others, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> shapes, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> stamps, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> characterIcons, global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> materials, global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> userInterfaceIcons)
		{
			version = 4;
			this.generals = generals;
			this.generalBackgrounds = generalBackgrounds;
			this.storyBackgrounds = storyBackgrounds;
			this.standMembers = standMembers;
			this.cardMembers = cardMembers;
			this.honors = honors;
			this.bondsHonors = bondsHonors;
			this.texts = texts;
			this.collections = collections;
			this.others = others;
			this.stamps = stamps;
			if (version < 2)
			{
				this.shapes = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>();
			}
			else
			{
				this.shapes = shapes;
			}
			this.bondsHonors = ((version < 3) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>() : bondsHonors);
			if (version < 4)
			{
				this.characterIcons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
				this.materials = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>();
				this.userInterfaceIcons = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>();
			}
			else
			{
				this.characterIcons = characterIcons;
				this.materials = materials;
				this.userInterfaceIcons = userInterfaceIcons;
			}
		}

		public ProfileCardData(ProfileCardData source)
		{
			version = 4;
			generals = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.GeneralData>(source.generals);
			generalBackgrounds = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(source.generalBackgrounds);
			storyBackgrounds = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(source.storyBackgrounds);
			standMembers = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(source.standMembers);
			cardMembers = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CardData>(source.cardMembers);
			honors = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.HonorData>(source.honors);
			texts = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.TextData>(source.texts);
			collections = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.CollectionData>(source.collections);
			others = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(source.others);
			stamps = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(source.stamps);
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> list;
			if (source.version >= 2)
			{
				list = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>(source.shapes);
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData> list2 = source.shapes;
				list = ((list2 == null) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>() : ((list2.Count < 1) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>() : new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ShapeData>(list2)));
			}
			shapes = list;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> list3;
			if (source.version >= 3)
			{
				list3 = new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>(source.bondsHonors);
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData> list4 = source.bondsHonors;
				list3 = ((list4 == null) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>() : ((list4.Count < 1) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>() : new global::System.Collections.Generic.List<global::Sekai.CustomProfile.BondsHonorData>(list4)));
			}
			bondsHonors = list3;
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list5 = source.characterIcons;
			characterIcons = ((list5 == null) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>() : new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(list5));
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData> list6 = source.materials;
			materials = ((list6 == null) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>() : new global::System.Collections.Generic.List<global::Sekai.CustomProfile.ImageData>(list6));
			global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData> list7 = source.userInterfaceIcons;
			userInterfaceIcons = ((list7 == null) ? new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>() : new global::System.Collections.Generic.List<global::Sekai.CustomProfile.IconShapeData>(list7));
		}
	}
}
