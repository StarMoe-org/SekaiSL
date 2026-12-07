using System;
using System.Collections.Generic;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsDayNumber : global::UnityEngine.MonoBehaviour
	{
		public enum LetterColor
		{
			White,
			Black
		}

		private const int SIZE = 44;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> startYear;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineStartYear;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject yearsDot;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> startMonths;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineStartMonths;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage startMonthDot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineStartMonthDot;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> startDays;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineStartDays;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage startWeekly;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineStartWeekly;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> startHours;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineStartHours;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage startTimeColon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineStartTimeColon;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> startMinutes;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineStartMinutes;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> endMonths;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineEndMonths;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage endMonthDot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineEndMonthDot;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> endDays;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineEndDays;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage endWeekly;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineEndWeekly;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> endHours;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineEndHours;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage endTimeColon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage outlineEndTimeColon;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> endMinutes;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineEndMinutes;

		private readonly string checkSprite = "text_outline_0_" + 44 + "wh";

		private (global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) GetColor(LetterColor color)
		{
			float g;
			float r;
			float b;
			float a;
			float r2;
			float g2;
			float a2;
			float b2;
			if (color != LetterColor.White && color == LetterColor.Black)
			{
				g = ColorUtility.FONT_COLOR_BLACK.g;
				r = ColorUtility.FONT_COLOR_BLACK.r;
				b = ColorUtility.FONT_COLOR_BLACK.b;
				a = ColorUtility.FONT_COLOR_BLACK.a;
				r2 = ColorUtility.FONT_COLOR_WHITE.r;
				g2 = ColorUtility.FONT_COLOR_WHITE.g;
				a2 = ColorUtility.FONT_COLOR_WHITE.a;
				b2 = ColorUtility.FONT_COLOR_WHITE.b;
			}
			else
			{
				g = ColorUtility.FONT_COLOR_WHITE.g;
				r = ColorUtility.FONT_COLOR_WHITE.r;
				b = ColorUtility.FONT_COLOR_WHITE.b;
				a = ColorUtility.FONT_COLOR_WHITE.a;
				r2 = ColorUtility.FONT_COLOR_BLACK.r;
				g2 = ColorUtility.FONT_COLOR_BLACK.g;
				a2 = ColorUtility.FONT_COLOR_BLACK.a;
				b2 = ColorUtility.FONT_COLOR_BLACK.b;
			}
			(global::UnityEngine.Color, global::UnityEngine.Color) result = default;
			result = (new global::UnityEngine.Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			}, new global::UnityEngine.Color
			{
				r = r2,
				g = g2,
				b = b2,
				a = a2
			});
			return result;
		}

		public void Setup(global::System.DateTime startTime, global::System.DateTime endTime, bool isUseYear = false)
		{
			if (isUseYear)
			{
				SetYear(startTime.ToYearString(), startYear, outlineStartYear);
			}
			SetMonth(startTime.ToMonthString(), startMonths, outlineStartMonths);
			SetDay(startTime.ToDayString(), startDays, outlineStartDays);
			SetWeekly(startTime, startWeekly, outlineStartWeekly, null);
			SetHour(startTime.ToHourString(), startHours, outlineStartHours);
			SetMinute(startTime.ToMinuteString(), startMinutes, outlineStartMinutes);
			SetMonth(endTime.ToMonthString(), endMonths, outlineEndMonths);
			SetDay(endTime.ToDayString(), endDays, outlineEndDays);
			SetWeekly(endTime, endWeekly, outlineEndWeekly, null);
			SetHour(endTime.ToHourString(), endHours, outlineEndHours);
			SetMinute(endTime.ToMinuteString(), endMinutes, outlineEndMinutes);
		}

		public void Setup(global::System.DateTime startTime, global::System.DateTime endTime, LetterColor color, bool isUseYear = false)
		{
			if (isUseYear)
			{
				SetYear(startTime.ToYearString(), startYear, outlineStartYear, color);
			}
			SetMonth(startTime.ToMonthString(), startMonths, outlineStartMonths, color);
			SetDay(startTime.ToDayString(), startDays, outlineStartDays, color);
			SetWeekly(startTime, startWeekly, outlineStartWeekly, color, null);
			SetHour(startTime.ToHourString(), startHours, outlineStartHours, color);
			SetMinute(startTime.ToMinuteString(), startMinutes, outlineStartMinutes, color);
			SetMonth(endTime.ToMonthString(), endMonths, outlineEndMonths, color);
			SetDay(endTime.ToDayString(), endDays, outlineEndDays, color);
			SetWeekly(endTime, endWeekly, outlineEndWeekly, color, null);
			SetHour(endTime.ToHourString(), endHours, outlineEndHours, color);
			SetMinute(endTime.ToMinuteString(), endMinutes, outlineEndMinutes, color);
			(global::UnityEngine.Color, global::UnityEngine.Color) color2 = GetColor(color);
			(startMonthDot.color, _) = color2;
			(startTimeColon.color, _) = color2;
			(endMonthDot.color, _) = color2;
			(endTimeColon.color, _) = color2;
			outlineStartMonthDot.color = color2.Item2;
			outlineStartTimeColon.color = color2.Item2;
			outlineEndMonthDot.color = color2.Item2;
			outlineEndTimeColon.color = color2.Item2;
		}

		public void Setup(global::System.DateTime startTime, LetterColor color, bool isUseYear = false)
		{
			if (isUseYear)
			{
				SetYear(startTime.ToYearString(), startYear, outlineStartYear, color);
			}
			SetMonth(startTime.ToMonthString(), startMonths, outlineStartMonths, color);
			SetDay(startTime.ToDayString(), startDays, outlineStartDays, color);
			SetWeekly(startTime, startWeekly, outlineStartWeekly, color, null);
			SetHour(startTime.ToHourString(), startHours, outlineStartHours, color);
			SetMinute(startTime.ToMinuteString(), startMinutes, outlineStartMinutes, color);
			(global::UnityEngine.Color, global::UnityEngine.Color) color2 = GetColor(color);
			(startMonthDot.color, _) = color2;
			(startTimeColon.color, _) = color2;
			(endMonthDot.color, _) = color2;
			(endTimeColon.color, _) = color2;
			outlineStartMonthDot.color = color2.Item2;
			outlineStartTimeColon.color = color2.Item2;
			outlineEndMonthDot.color = color2.Item2;
			outlineEndTimeColon.color = color2.Item2;
		}

		public void Setup(global::System.DateTime startTime, bool isUseYear = false)
		{
			if (isUseYear)
			{
				SetYear(startTime.ToYearString(), startYear, outlineStartYear);
			}
			SetMonth(startTime.ToMonthString(), startMonths, outlineStartMonths);
			SetDay(startTime.ToDayString(), startDays, outlineStartDays);
			SetWeekly(startTime, startWeekly, outlineStartWeekly, null);
			SetHour(startTime.ToHourString(), startHours, outlineStartHours);
			SetMinute(startTime.ToMinuteString(), startMinutes, outlineStartMinutes);
		}

		public void Setup(long startTime, long endTime)
		{
			Setup(TimeUtility.TimestampToDateTime(startTime), TimeUtility.TimestampToDateTime(endTime));
		}

		public void Setup(ulong startTime, ulong endTime)
		{
			Setup(TimeUtility.TimestampToDateTime(startTime), TimeUtility.TimestampToDateTime(endTime));
		}

		private void SetYear(string year, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> years, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineYears)
		{
			var (images, outlineImages) = GetSpriteNames(year);
			years.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineYears[index];
				x.SpriteName = images[index];
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.SetNativeSize();
			});
			yearsDot.SetActive(value: true);
		}

		private void SetYear(string year, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> years, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineYears, LetterColor color)
		{
			(global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) colors = GetColor(color);
			var (images, outlineImages) = GetSpriteNames(year);
			years.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineYears[index];
				x.SpriteName = images[index];
				x.color = colors.letterColor;
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.color = colors.bgColor;
				customImage.SetNativeSize();
			});
			yearsDot.SetActive(value: true);
		}

		private void SetMonth(string month, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> months, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineMonths)
		{
			var (images, outlineImages) = GetSpriteNames(month);
			months.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineMonths[index];
				x.SpriteName = images[index];
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.SetNativeSize();
			});
		}

		private void SetMonth(string month, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> months, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineMonths, LetterColor color)
		{
			(global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) colors = GetColor(color);
			var (images, outlineImages) = GetSpriteNames(month);
			months.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineMonths[index];
				x.SpriteName = images[index];
				x.color = colors.letterColor;
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.color = colors.bgColor;
				customImage.SetNativeSize();
			});
		}

		private void SetDay(string day, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> days, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineDays)
		{
			var (images, outlineImages) = GetSpriteNames(day);
			days.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineDays[index];
				x.SpriteName = images[index];
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.SetNativeSize();
			});
		}

		private void SetDay(string day, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> days, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineDays, LetterColor color)
		{
			(global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) colors = GetColor(color);
			var (images, outlineImages) = GetSpriteNames(day);
			days.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineDays[index];
				x.SpriteName = images[index];
				x.color = colors.letterColor;
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.color = colors.bgColor;
				customImage.SetNativeSize();
			});
		}

		private void SetHour(string hour, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> hours, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineHours)
		{
			var (images, outlineImages) = GetSpriteNames(hour);
			hours.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineHours[index];
				x.SpriteName = images[index];
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.SetNativeSize();
			});
		}

		private void SetHour(string hour, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> hours, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineHours, LetterColor color)
		{
			(global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) colors = GetColor(color);
			var (images, outlineImages) = GetSpriteNames(hour);
			hours.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineHours[index];
				x.SpriteName = images[index];
				x.color = colors.letterColor;
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.color = colors.bgColor;
				customImage.SetNativeSize();
			});
		}

		private void SetMinute(string minute, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> minutes, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineMinutes)
		{
			var (images, outlineImages) = GetSpriteNames(minute);
			minutes.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineMinutes[index];
				x.SpriteName = images[index];
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.SetNativeSize();
			});
		}

		private void SetMinute(string minute, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> minutes, global::System.Collections.Generic.List<global::Sekai.UI.CustomImage> outlineMinutes, LetterColor color)
		{
			(global::UnityEngine.Color letterColor, global::UnityEngine.Color bgColor) colors = GetColor(color);
			var (images, outlineImages) = GetSpriteNames(minute);
			minutes.ForEach((global::Sekai.UI.CustomImage x, int index) =>
			{
				global::Sekai.UI.CustomImage customImage = outlineMinutes[index];
				x.SpriteName = images[index];
				x.color = colors.letterColor;
				x.SetNativeSize();
				customImage.SpriteName = outlineImages[index];
				customImage.gameObject.SetActive(value: true);
				customImage.color = colors.bgColor;
				customImage.SetNativeSize();
			});
		}

		private void SetWeekly(global::System.DateTime startTime, global::Sekai.UI.CustomImage weekly, global::Sekai.UI.CustomImage outlineWeekly, string weekColorPostFix = "")
		{
			global::System.DateTime dateTime = startTime;
			weekly.SpriteName = "text_week_" + dateTime.DayOfWeek.ToString() + "_wh";
			outlineWeekly.SpriteName = "text_outline_week_" + dateTime.DayOfWeek;
		}

		private void SetWeekly(global::System.DateTime startTime, global::Sekai.UI.CustomImage weekly, global::Sekai.UI.CustomImage outlineWeekly, LetterColor color, string weekColorPostFix = "")
		{
			(global::UnityEngine.Color, global::UnityEngine.Color) color2 = GetColor(color);
			global::System.DateTime dateTime = startTime;
			weekly.SpriteName = "text_week_" + dateTime.DayOfWeek.ToString() + "_wh";
			weekly.color = color2.Item1;
			outlineWeekly.SpriteName = "text_outline_week_" + dateTime.DayOfWeek;
			outlineWeekly.color = color2.Item2;
		}

		private (global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<string>) GetSpriteNames(string number)
		{
			global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
			global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
			(global::System.Collections.Generic.List<string>, global::System.Collections.Generic.List<string>) tuple;
			if (number.Length >= 1)
			{
				int num = 0;
				while (true)
				{
					int num2 = int.Parse(number[num].ToString());
					string item = "text_" + num2 + "_" + 44 + "wh";
					string item2 = "text_outline_" + num2 + "_" + 44 + "wh";
					list.Add(item);
					list2.Add(item2);
					if (num + 1 >= number.Length)
					{
						break;
					}
					num++;
				}
				tuple = default;
				return (list, list2);
			}
			tuple = default;
			return (list, list2);
		}
	}
}
