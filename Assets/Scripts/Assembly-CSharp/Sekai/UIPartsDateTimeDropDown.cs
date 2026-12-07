using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsDateTimeDropDown : global::UnityEngine.MonoBehaviour
	{
		private const int MIN_YEAR = 2020;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _year;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _yearText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _yearPlaceHolder;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _month;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _monthText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _monthPlaceHolder;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _day;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dayText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dayPlaceHolder;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomDropdown _dateTime;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dateTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _dateTimePlaceHolder;

		private const int MAX_HOUR = 23;

		private const int MAX_MONTH = 12;

		private const int DROPDOWN_ANCHOR_Y_OFFSET = -28;

		private int Year
		{
			get
			{
				global::Sekai.UI.CustomDropdown year = _year;
				if (year.Contains(year.value))
				{
					return global::System.Convert.ToInt32(_year.options[_year.value].text);
				}
				return 0;
			}
		}

		private int Month
		{
			get
			{
				global::Sekai.UI.CustomDropdown month = _month;
				if (month.Contains(month.value))
				{
					return global::System.Convert.ToInt32(_month.options[_month.value].text);
				}
				return 0;
			}
		}

		public string YearString
		{
			get
			{
				global::Sekai.UI.CustomDropdown year = _year;
				if (year.Contains(year.value))
				{
					if (_yearPlaceHolder.isActiveAndEnabled)
					{
						return "";
					}
					return global::System.Convert.ToInt32(_year.options[_year.value].text).ToString();
				}
				return "";
			}
		}

		public string MonthString
		{
			get
			{
				global::Sekai.UI.CustomDropdown month = _month;
				if (month.Contains(month.value))
				{
					if (_monthPlaceHolder.isActiveAndEnabled)
					{
						return "";
					}
					return global::System.Convert.ToInt32(_month.options[_month.value].text).ToString();
				}
				return "";
			}
		}

		public string DayString
		{
			get
			{
				global::Sekai.UI.CustomDropdown day = _day;
				if (day.Contains(day.value))
				{
					if (_dayPlaceHolder.isActiveAndEnabled)
					{
						return "";
					}
					return global::System.Convert.ToInt32(_day.options[_day.value].text).ToString();
				}
				return "";
			}
		}

		public string DateTime
		{
			get
			{
				global::Sekai.UI.CustomDropdown dateTime = _dateTime;
				if (dateTime.Contains(dateTime.value))
				{
					if (_dateTimePlaceHolder.isActiveAndEnabled)
					{
						return "";
					}
					return _dateTime.options[_dateTime.value].text;
				}
				return "";
			}
		}

		public void Setup(global::System.DateTime currentDateTime)
		{
			SetupYear(currentDateTime);
			SetupMonth();
			SetupDay();
			SetupDateTime();
			InitializeDayDropDown();
			_year.onValueChanged.RemoveAllListeners();
			_month.onValueChanged.RemoveAllListeners();
			_year.onValueChanged.AddListener(ValidateDateTime);
			_month.onValueChanged.AddListener(ValidateDateTime);
			_day.onValueChanged.RemoveAllListeners();
			_dateTime.onValueChanged.RemoveAllListeners();
			_day.onValueChanged.AddListener((int _) =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			});
		}

		private void SetupYear(global::System.DateTime currentDateTime)
		{
			_year.ClearOptions();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			int num = ((global::System.DateTime)currentDateTime).Year;
			if (num >= 2020)
			{
				while (true)
				{
					list.Add(num.ToString());
					if (num + -1 <= 2019)
					{
						break;
					}
					num += -1;
				}
			}
			_year.AddOptions(list);
			_year.SetOnPointerClick(() =>
			{
				_year.SetDropDownLayout(new global::UnityEngine.Vector2
				{
					y = 1f
				}, new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				}, -28, new global::UnityEngine.Vector2
				{
					x = 0.5f,
					y = 1f
				});
			});
			_yearPlaceHolder.gameObject.SetActive(value: true);
			_yearText.gameObject.SetActive(value: false);
			_year.SetOnSelectCallback(() =>
			{
				_yearPlaceHolder.gameObject.SetActive(value: false);
				_yearText.gameObject.SetActive(value: true);
			});
		}

		private void SetupMonth()
		{
			_month.ClearOptions();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(12);
			int num = 1;
			while (true)
			{
				list.Add(num.ToString());
				if (num + 1 >= 13)
				{
					break;
				}
				num++;
			}
			_month.AddOptions(list);
			_month.SetOnPointerClick(() =>
			{
				_month.SetDropDownLayout(new global::UnityEngine.Vector2
				{
					y = 1f
				}, new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				}, -28, new global::UnityEngine.Vector2
				{
					x = 0.5f,
					y = 1f
				});
			});
			_monthPlaceHolder.gameObject.SetActive(value: true);
			_monthText.gameObject.SetActive(value: false);
			_month.SetOnSelectCallback(() =>
			{
				_monthPlaceHolder.gameObject.SetActive(value: false);
				_monthText.gameObject.SetActive(value: true);
			});
		}

		private void SetupDay()
		{
			_day.ClearOptions();
			int maxDay = TimeUtility.GetMaxDay(Year, Month);
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>(maxDay);
			if (maxDay >= 1)
			{
				int num = 1;
				while (true)
				{
					list.Add(num.ToString());
					if (num + 1 > maxDay)
					{
						break;
					}
					num++;
				}
				_day.AddOptions(list);
			}
			else
			{
				_day.AddOptions(list);
			}
		}

		private void InitializeDayDropDown()
		{
			_day.SetOnPointerClick(() =>
			{
				_day.SetDropDownLayout(new global::UnityEngine.Vector2
				{
					y = 1f
				}, new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				}, -28, new global::UnityEngine.Vector2
				{
					x = 0.5f,
					y = 1f
				});
			});
			_dayPlaceHolder.gameObject.SetActive(value: true);
			_dayText.gameObject.SetActive(value: false);
			_day.SetOnSelectCallback(() =>
			{
				_dayPlaceHolder.gameObject.SetActive(value: false);
				_dayText.gameObject.SetActive(value: true);
			});
		}

		private void SetupDateTime()
		{
			_dateTime.ClearOptions();
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			int num = 0;
			while (true)
			{
				list.Add(num.ToString("D2") + ":00");
				if (num + 1 >= 24)
				{
					break;
				}
				num++;
			}
			_dateTime.AddOptions(list);
			_dateTime.SetOnPointerClick(() =>
			{
				_dateTime.SetDropDownLayout(new global::UnityEngine.Vector2
				{
					y = 1f
				}, new global::UnityEngine.Vector2
				{
					x = 1f,
					y = 1f
				}, -28, new global::UnityEngine.Vector2
				{
					x = 0.5f,
					y = 1f
				});
			});
			_dateTimePlaceHolder.gameObject.SetActive(value: true);
			_dateTimeText.gameObject.SetActive(value: false);
			_dateTime.SetOnSelectCallback(() =>
			{
				_dateTimePlaceHolder.gameObject.SetActive(value: false);
				_dateTimeText.gameObject.SetActive(value: true);
			});
		}

		private void ValidateDateTime(int _)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
			SetupDay();
		}
	}
}
