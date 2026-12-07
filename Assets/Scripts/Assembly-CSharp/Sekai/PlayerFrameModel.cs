using System.Collections.Generic;
using CP;
using Cysharp.Text;
using Sekai.ApiData;

namespace Sekai
{
	public class PlayerFrameModel
	{
		public enum PlayerFrameCellType
		{
			horizontal,
			vertical,
			landscape
		}

		internal global::Sekai.ApiData.UserPlayerFrame _userPlayerFrame;

		private global::Sekai.ApiData.MasterPlayerFrame _masterPlayerFrame;

		private global::Sekai.ApiData.MasterPlayerFrameGroup _masterPlayerFrameGroup;

		private PlayerFrameType? _playerFrameType;

		public int PlayerFrameId => _userPlayerFrame?.playerFrameId ?? 0;

		public bool IsSetting
		{
			get
			{
				global::Sekai.ApiData.UserPlayerFrame userPlayerFrame = _userPlayerFrame;
				if (userPlayerFrame != null)
				{
					return userPlayerFrame.PlayerFrameAttachStatus == PlayerFrameAttachStatus.first;
				}
				return false;
			}
		}

		public PlayerFrameAttachStatus AttachStatus => _userPlayerFrame?.PlayerFrameAttachStatus ?? PlayerFrameAttachStatus.none;

		public bool ExistPlayerFrame
		{
			get
			{
				if (_userPlayerFrame != null)
				{
					if (_masterPlayerFrame == null)
					{
						return false;
					}
					return _masterPlayerFrameGroup != null;
				}
				return false;
			}
		}

		public bool IsCombination
		{
			get
			{
				PlayerFrameType? playerFrameType = _playerFrameType;
				return (long)(uint)playerFrameType.GetValueOrDefault() == 1L && playerFrameType.HasValue;
			}
		}

		public int PartsCount => _masterPlayerFrame?.partsCount ?? 0;

		public int GroupSeq => _masterPlayerFrameGroup?.seq ?? 0;

		public int PlayerFrameGroupId => _masterPlayerFrame?.playerFrameGroupId ?? 0;

		public int PlayerFrameSeq => _masterPlayerFrame?.seq ?? 0;

		public global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> PartsLayout => _userPlayerFrame?.partsLayout;

		public bool IsColorSettingCompleted
		{
			get
			{
				global::Sekai.ApiData.UserPlayerFrame userPlayerFrame = _userPlayerFrame;
				if (userPlayerFrame != null)
				{
					global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout = userPlayerFrame.partsLayout;
					if (partsLayout == null)
					{
						return false;
					}
					return partsLayout.Count > 0;
				}
				return false;
			}
		}

		public bool CanEditColor
		{
			get
			{
				if (IsCombination)
				{
					return (_userPlayerFrame?.editCount ?? 0) < (_masterPlayerFrameGroup?.editCount ?? 0);
				}
				return false;
			}
		}

		public int EditCount => _userPlayerFrame?.editCount ?? 0;

		public int MaxEditCount => _masterPlayerFrameGroup?.editCount ?? 0;

		public string FrameName
		{
			get
			{
				string text = _masterPlayerFrameGroup?.name;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public string FrameDescription
		{
			get
			{
				string text = _masterPlayerFrame?.description;
				if (text == null)
				{
					text = string.Empty;
				}
				return text;
			}
		}

		public PlayerFrameModel(global::Sekai.ApiData.UserPlayerFrame userPlayerFrame)
		{
			_userPlayerFrame = userPlayerFrame;
			InitializeMasterData();
		}

		public PlayerFrameModel(int playerFrameId, PlayerFrameAttachStatus status, global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout = null)
		{
			_userPlayerFrame = new global::Sekai.ApiData.UserPlayerFrame();
			global::Sekai.ApiData.UserPlayerFrame userPlayerFrame = _userPlayerFrame;
			userPlayerFrame.playerFrameId = playerFrameId;
			userPlayerFrame.playerFrameAttachStatus = status.ToString();
			_userPlayerFrame.partsLayout = partsLayout;
			_userPlayerFrame.InitPlayerFrameAttachStatus();
			InitializeMasterData();
		}

		private void InitializeMasterData()
		{
			if (_userPlayerFrame != null)
			{
				_masterPlayerFrame = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayerFrame(_userPlayerFrame.playerFrameId);
				if (_masterPlayerFrame != null)
				{
					_masterPlayerFrameGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPlayerFrameGroup(_masterPlayerFrame.playerFrameGroupId);
				}
				global::Sekai.ApiData.MasterPlayerFrameGroup masterPlayerFrameGroup = _masterPlayerFrameGroup;
				if (masterPlayerFrameGroup != null)
				{
					PlayerFrameType value = global::CP.TextUtility.StringToEnum(masterPlayerFrameGroup.playerFrameType, PlayerFrameType.single);
					PlayerFrameType? playerFrameType = null;
					_playerFrameType = value;
				}
			}
		}

		public string GetAssetBundleName(PlayerFrameCellType type)
		{
			return $"player_frame/{_masterPlayerFrameGroup?.assetbundleName}/{_masterPlayerFrame?.id.ToString()}/{type}";
		}

		public string GetPartAssetBundleName(PlayerFrameCellType type, int gameCharacterId)
		{
			if (_masterPlayerFrameGroup != null)
			{
				global::Sekai.ApiData.MasterPlayerFramePart targetCharacterMasterPlayerFramePart = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetTargetCharacterMasterPlayerFramePart(_masterPlayerFrameGroup.id, gameCharacterId);
				if (targetCharacterMasterPlayerFramePart == null)
				{
					return string.Empty;
				}
				return global::Cysharp.Text.ZString.Format("player_frame/{0}/{1}/{2}/{3}", _masterPlayerFrameGroup?.assetbundleName, _masterPlayerFrame?.id.ToString(), targetCharacterMasterPlayerFramePart.id.ToString(), type);
			}
			return string.Empty;
		}

		public string GetThumbnailAssetBundleName()
		{
			return "thumbnail/player_frame";
		}

		public string GetThumbnailAssetName()
		{
			return $"player_frame_{_masterPlayerFrame.id.ToString()}";
		}
	}
}
