using Sekai;
using UnityEngine;

public class CharacterModelInfo
{
	private global::UnityEngine.Vector3 _Position;

	public string FaceBundleName { get; private set; }

	public string BodyBundleName { get; private set; }

	public string ColorVariationBundleName { get; private set; }

	public float Height { get; private set; }

	public global::UnityEngine.Vector3 Position
	{
		get
		{
			return _Position;
		}
		private set
		{
			_Position = value;
		}
	}

	public CharacterModelInfo(global::UnityEngine.Vector3 position)
	{
		FaceBundleName = "model/character/face/miku/0001";
		BodyBundleName = "model/character/body/ladies/0001";
		ColorVariationBundleName = null;
		_Position.x = position.x;
		_Position.y = position.y;
		Height = 1.6f;
		_Position.z = position.z;
	}

	public CharacterModelInfo(string face, string body, string colorVariation, global::Sekai.MasterGameCharacter character)
	{
		FaceBundleName = face;
		BodyBundleName = body;
		ColorVariationBundleName = colorVariation;
		Height = character.height * 0.01f;
		_Position = global::UnityEngine.Vector3.zero;
	}
}
