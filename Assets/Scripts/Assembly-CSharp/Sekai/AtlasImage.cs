using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Sekai
{
	public class AtlasImage : global::UnityEngine.UI.Image
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.U2D.SpriteAtlas atlas;

		[global::UnityEngine.SerializeField]
		protected string spriteName;

		[global::UnityEngine.SerializeField]
		protected bool useSharedSprite = true;

		public bool UseSharedSprite
		{
			get
			{
				return useSharedSprite;
			}
			set
			{
				useSharedSprite = value;
			}
		}

		public global::UnityEngine.U2D.SpriteAtlas Atlas
		{
			get
			{
				return atlas;
			}
			set
			{
				atlas = value;
			}
		}

		public string SpriteName
		{
			get
			{
				return spriteName;
			}
			set
			{
				spriteName = value;
				if (atlas != null)
				{
					bool flag = useSharedSprite;
					global::UnityEngine.U2D.SpriteAtlas spriteAtlas = atlas;
					string text = spriteName;
					sprite = ((!flag) ? spriteAtlas.GetSprite(text) : UIUtility.GetSharedSprite(spriteAtlas, text));
				}
			}
		}

		public static void UnloadSharedSprites()
		{
			UIUtility.UnloadSharedSprites();
		}

		public static void UnloadSharedSprites(string atlasName)
		{
			UIUtility.UnloadSharedSprites(atlasName);
		}

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			base.OnEnable();
		}
	}
}
