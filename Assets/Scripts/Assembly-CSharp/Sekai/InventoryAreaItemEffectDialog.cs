using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class InventoryAreaItemEffectDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform unitContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform attributeContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform characterContentRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject unitObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject attributeObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject characterObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject multiUnitObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform multiUnitContentRoot;

		private global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, double> units = new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, double>();

		private global::System.Collections.Generic.Dictionary<global::Sekai.CardAttributeType, double> attributes = new global::System.Collections.Generic.Dictionary<global::Sekai.CardAttributeType, double>();

		private global::System.Collections.Generic.Dictionary<int, double> characters = new global::System.Collections.Generic.Dictionary<int, double>();

		private double multiUnitEffectValue;

		private global::System.Collections.Generic.List<global::Sekai.UnitType> searchUnits = new global::System.Collections.Generic.List<global::Sekai.UnitType>
		{
			UnitType.piapro,
			UnitType.light_sound,
			UnitType.idol,
			UnitType.street,
			UnitType.theme_park,
			UnitType.school_refusal
		};

		private global::System.Collections.Generic.List<global::Sekai.CardAttributeType> searchAttributes = new global::System.Collections.Generic.List<global::Sekai.CardAttributeType>
		{
			CardAttributeType.cool,
			CardAttributeType.pure,
			CardAttributeType.mysterious,
			CardAttributeType.happy,
			CardAttributeType.cute
		};

		private global::System.Collections.Generic.List<global::Sekai.MasterGameCharacter> searchCharacters;

		protected override void Awake()
		{
			base.Awake();
			searchCharacters = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList();
		}

		public async global::Cysharp.Threading.Tasks.UniTask Initialize(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			await DataInitialize();
			await DataAsync(data);
		}

		public async global::Cysharp.Threading.Tasks.UniTask Setup()
		{
			global::Cysharp.Threading.Tasks.UniTask uniTask = SetUnitCell();
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = SetAttributeCell();
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = SetCharacterCell();
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = SetMultiUnitCell();
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DataInitialize()
		{
			units.Clear();
			attributes.Clear();
			characters.Clear();
			multiUnitEffectValue = 0.0;
			global::Cysharp.Threading.Tasks.UniTask uniTask = UnitInitialize();
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = AttributeInitialize();
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = CharacterInitialize();
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3);
		}

		private async global::Cysharp.Threading.Tasks.UniTask DataAsync(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			global::Cysharp.Threading.Tasks.UniTask uniTask = UnitEffectSearch(data);
			global::Cysharp.Threading.Tasks.UniTask uniTask2 = AttributeEffectSearch(data);
			global::Cysharp.Threading.Tasks.UniTask uniTask3 = CharacterEffectSearch(data);
			global::Cysharp.Threading.Tasks.UniTask uniTask4 = MultiUnitEffectSearch(data);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAll(uniTask, uniTask2, uniTask3, uniTask4);
		}

		private async global::Cysharp.Threading.Tasks.UniTask UnitInitialize()
		{
			searchUnits.ForEach((UnitType x) =>
			{
				units.Add(x, 0.0);
			});
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask AttributeInitialize()
		{
			searchAttributes.ForEach((CardAttributeType x) =>
			{
				attributes.Add(x, 0.0);
			});
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask CharacterInitialize()
		{
			searchCharacters.ForEach((MasterGameCharacter x) =>
			{
				characters.Add(x.id, 0.0);
			});
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask UnitEffectSearch(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.UnitType, double> item in new global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, double>(units))
			{
				global::System.Collections.Generic.KeyValuePair<global::Sekai.UnitType, double> unit = item;
				global::System.Collections.Generic.Dictionary<global::Sekai.UnitType, double> dictionary = units;
				double num = dictionary[item.Key];
				double num2 = global::System.Linq.Enumerable.Select(data.Where((MasterAreaItemLevel x) => x.Type == ((global::System.Collections.Generic.KeyValuePair<global::Sekai.UnitType, double>)unit).Key && x.targetGameCharacterId == 0), CardUtility.GetAreaItemRate).Sum();
				dictionary[item.Key] = num + num2;
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask AttributeEffectSearch(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardAttributeType, double> item in new global::System.Collections.Generic.Dictionary<global::Sekai.CardAttributeType, double>(attributes))
			{
				global::System.Collections.Generic.KeyValuePair<global::Sekai.CardAttributeType, double> attribute = item;
				global::System.Collections.Generic.Dictionary<global::Sekai.CardAttributeType, double> dictionary = attributes;
				double num = dictionary[item.Key];
				double num2 = global::System.Linq.Enumerable.Select(data.Where((MasterAreaItemLevel x) => x.AttributeType == ((global::System.Collections.Generic.KeyValuePair<global::Sekai.CardAttributeType, double>)attribute).Key && x.targetGameCharacterId == 0), CardUtility.GetAreaItemRate).Sum();
				dictionary[item.Key] = num + num2;
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask CharacterEffectSearch(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			double num = global::System.Linq.Enumerable.Select(data.Where((MasterAreaItemLevel x) => x.targetGameCharacterId == 0 && x.targetUnit == "any" && x.targetCardAttr == "any"), CardUtility.GetAreaItemRate).Sum();
			foreach (global::System.Collections.Generic.KeyValuePair<int, double> item in new global::System.Collections.Generic.Dictionary<int, double>(characters))
			{
				global::System.Collections.Generic.KeyValuePair<int, double> character = item;
				global::System.Collections.Generic.Dictionary<int, double> dictionary = characters;
				double num2 = dictionary[item.Key];
				double num3 = global::System.Linq.Enumerable.Select(data.Where((MasterAreaItemLevel x) => ((global::System.Collections.Generic.KeyValuePair<int, double>)character).Key == x.targetGameCharacterId), CardUtility.GetAreaItemRate).Sum();
				dictionary[item.Key] = num2 + (num + num3);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask MultiUnitEffectSearch(global::System.Collections.Generic.List<global::Sekai.MasterAreaItemLevel> data)
		{
			multiUnitEffectValue = global::System.Linq.Enumerable.Select(data.Where((MasterAreaItemLevel x) => x.targetUnit == "multi_unit"), CardUtility.GetAreaItemRate).Sum();
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetUnitCell()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.UnitType, double> unit in units)
			{
				global::CP.GameObjectUtility.Instantiate<UIPartsUnitEffectCell>(unitObject, unitContentRoot).Setup(unit.Key, unit.Value);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetAttributeCell()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<global::Sekai.CardAttributeType, double> attribute in attributes)
			{
				global::CP.GameObjectUtility.Instantiate<UIPartsAttributeEffectCell>(attributeObject, attributeContentRoot).Setup(attribute.Key, attribute.Value);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetCharacterCell()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, double> character in characters)
			{
				global::CP.GameObjectUtility.Instantiate<UIPartsCharacterEffectCell>(characterObject, characterContentRoot).Setup(character.Key, character.Value);
			}
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetMultiUnitCell()
		{
			global::CP.GameObjectUtility.Instantiate<UIPartsUnitEffectCell>(multiUnitObject, multiUnitContentRoot).Setup(multiUnitEffectValue);
			await global::Cysharp.Threading.Tasks.UniTask.CompletedTask;
		}
	}
}
