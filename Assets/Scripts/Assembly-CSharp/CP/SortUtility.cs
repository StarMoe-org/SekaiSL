using System.Globalization;

namespace CP
{
	public static class SortUtility
	{
		public static int CompareNatural(string a, string b)
		{
			return CompareNatural(a, b, global::System.Globalization.CultureInfo.CurrentCulture, global::System.Globalization.CompareOptions.IgnoreWidth);
		}

		public static int CompareNatural(string strA, string strB, global::System.Globalization.CultureInfo culture, global::System.Globalization.CompareOptions options)
		{
			global::System.Globalization.CompareInfo compareInfo = culture.CompareInfo;
			int num15;
			if (strA.Length >= 1)
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				while (true)
				{
					char c;
					double numericValue;
					char c2;
					double numericValue2;
					int num5;
					int num10;
					int num16;
					ushort num24;
					ushort num31;
					char c3;
					char c4;
					if (num < strB.Length)
					{
						bool flag = char.IsDigit(strA[num2]);
						bool flag2 = char.IsDigit(strB[num]);
						if (flag == flag2)
						{
							if (flag || flag2)
							{
								c = strA[num2];
								numericValue = char.GetNumericValue(strA[num2]);
								c2 = strB[num];
								numericValue2 = char.GetNumericValue(strB[num]);
								if (num2 < strA.Length)
								{
									num5 = num2;
									while (true)
									{
										char num6 = strA[num5];
										char num7 = c;
										int num8;
										if (numericValue == double.PositiveInfinity)
										{
											num8 = int.MinValue;
										}
										else
										{
											double num9 = numericValue;
											num8 = ((num9 == num9) ? ((!(num9 < 2147483648.0)) ? int.MaxValue : ((num9 > -2147483648.0) ? ((int)num9) : int.MinValue)) : 0);
										}
										if (num6 != (ushort)(num7 - (ushort)(num8 & 0xFFFF)))
										{
											break;
										}
										if (num5 + 1 >= strA.Length)
										{
											num5++;
											break;
										}
										num5++;
									}
								}
								else
								{
									num5 = num2;
								}
								if (num < strB.Length)
								{
									num10 = num;
									while (true)
									{
										char num11 = strB[num10];
										char num12 = c2;
										int num13;
										if (numericValue2 == double.PositiveInfinity)
										{
											num13 = int.MinValue;
										}
										else
										{
											double num14 = numericValue2;
											num13 = ((num14 == num14) ? ((!(num14 < 2147483648.0)) ? int.MaxValue : ((num14 > -2147483648.0) ? ((int)num14) : int.MinValue)) : 0);
										}
										if (num11 != (ushort)(num12 - (ushort)(num13 & 0xFFFF)))
										{
											break;
										}
										if (num10 + 1 >= strB.Length)
										{
											num10++;
											break;
										}
										num10++;
									}
								}
								else
								{
									num10 = num;
								}
								num15 = 0;
								while (true)
								{
									num16 = ((num5 < strA.Length && char.IsDigit(strA[num5])) ? 1 : 0);
									int num17;
									if (num10 < strB.Length)
									{
										bool flag3 = char.IsDigit(strB[num10]);
										if (num16 == 0)
										{
											num17 = (flag3 ? 1 : 0);
											goto IL_0541;
										}
										num17 = (flag3 ? 1 : 0);
									}
									else
									{
										if (num16 == 0)
										{
											num17 = 0;
											goto IL_0541;
										}
										num17 = 0;
									}
									double numericValue3 = char.GetNumericValue(strA[num5]);
									int num23;
									if (num17 != 0)
									{
										int num18;
										if (numericValue3 == double.PositiveInfinity)
										{
											num18 = int.MinValue;
										}
										else
										{
											double num19 = numericValue3;
											num18 = ((num19 == num19) ? ((!(num19 < 2147483648.0)) ? int.MaxValue : ((num19 > -2147483648.0) ? ((int)num19) : int.MinValue)) : 0);
										}
										ushort num20 = (ushort)(num18 & 0xFFFF);
										int num21;
										if (numericValue3 == double.PositiveInfinity)
										{
											num21 = int.MinValue;
										}
										else
										{
											double num22 = numericValue3;
											num21 = ((num22 == num22) ? ((!(num22 < 2147483648.0)) ? int.MaxValue : ((num22 > -2147483648.0) ? ((int)num22) : int.MinValue)) : 0);
										}
										num23 = num21;
										num24 = num20;
										goto IL_0808;
									}
									int num25;
									if (numericValue3 == double.PositiveInfinity)
									{
										num25 = int.MinValue;
									}
									else
									{
										double num26 = numericValue3;
										num25 = ((num26 == num26) ? ((!(num26 < 2147483648.0)) ? int.MaxValue : ((num26 > -2147483648.0) ? ((int)num26) : int.MinValue)) : 0);
									}
									ushort num27 = (ushort)(num25 & 0xFFFF);
									int num28;
									if (numericValue3 == double.PositiveInfinity)
									{
										num28 = int.MinValue;
									}
									else
									{
										double num29 = numericValue3;
										num28 = ((num29 == num29) ? ((!(num29 < 2147483648.0)) ? int.MaxValue : ((num29 > -2147483648.0) ? ((int)num29) : int.MinValue)) : 0);
									}
									int num30 = 0;
									num23 = num28;
									num31 = 0;
									num24 = num27;
									goto IL_0a80;
									IL_0c2b:
									c3 = strB[num10];
									if (num16 != 0)
									{
										ushort num32 = (ushort)(c3 - num31);
										char num33 = c2;
										int num34;
										if (numericValue2 == double.PositiveInfinity)
										{
											num34 = int.MinValue;
										}
										else
										{
											double num35 = numericValue2;
											num34 = ((num35 == num35) ? ((!(num35 < 2147483648.0)) ? int.MaxValue : ((num35 > -2147483648.0) ? ((int)num35) : int.MinValue)) : 0);
										}
										if (num32 == (ushort)(num33 - (ushort)(num34 & 0xFFFF)))
										{
											int num36 = num5 + 1;
											int num37 = num10 + 1;
											num15 = ((num23 == num30 || num15 != 0) ? num15 : ((num23 >= num30) ? 1 : (-1)));
											num10 = num37;
											num5 = num36;
											continue;
										}
									}
									goto IL_0d9c;
									IL_0808:
									double numericValue4 = char.GetNumericValue(strB[num10]);
									if (num16 != 0)
									{
										int num38;
										if (numericValue4 == double.PositiveInfinity)
										{
											num38 = int.MinValue;
										}
										else
										{
											double num39 = numericValue4;
											num38 = ((num39 == num39) ? ((!(num39 < 2147483648.0)) ? int.MaxValue : ((num39 > -2147483648.0) ? ((int)num39) : int.MinValue)) : 0);
										}
										ushort num40 = (ushort)(num38 & 0xFFFF);
										int num41;
										if (numericValue4 == double.PositiveInfinity)
										{
											num41 = int.MinValue;
										}
										else
										{
											double num42 = numericValue4;
											num41 = ((num42 == num42) ? ((!(num42 < 2147483648.0)) ? int.MaxValue : ((num42 > -2147483648.0) ? ((int)num42) : int.MinValue)) : 0);
										}
										num30 = num41;
										num31 = num40;
									}
									else
									{
										int num43;
										if (numericValue4 == double.PositiveInfinity)
										{
											num43 = int.MinValue;
										}
										else
										{
											double num44 = numericValue4;
											num43 = ((num44 == num44) ? ((!(num44 < 2147483648.0)) ? int.MaxValue : ((num44 > -2147483648.0) ? ((int)num44) : int.MinValue)) : 0);
										}
										ushort num45 = (ushort)(num43 & 0xFFFF);
										int num46;
										if (numericValue4 == double.PositiveInfinity)
										{
											num46 = int.MinValue;
										}
										else
										{
											double num47 = numericValue4;
											num46 = ((num47 == num47) ? ((!(num47 < 2147483648.0)) ? int.MaxValue : ((num47 > -2147483648.0) ? ((int)num47) : int.MinValue)) : 0);
										}
										num30 = num46;
										num31 = num45;
										goto IL_0c2b;
									}
									IL_0a80:
									c4 = strA[num5];
									if (num17 != 0)
									{
										ushort num48 = (ushort)(c4 - num24);
										char num49 = c;
										int num50;
										if (numericValue == double.PositiveInfinity)
										{
											num50 = int.MinValue;
										}
										else
										{
											double num51 = numericValue;
											num50 = ((num51 == num51) ? ((!(num51 < 2147483648.0)) ? int.MaxValue : ((num51 > -2147483648.0) ? ((int)num51) : int.MinValue)) : 0);
										}
										num16 = ((num48 == (ushort)(num49 - (ushort)(num50 & 0xFFFF))) ? 1 : 0) & 1;
										goto IL_0c2b;
									}
									goto IL_0b60;
									IL_0541:
									if (num17 == 0)
									{
										break;
									}
									num24 = 0;
									num23 = 0;
									goto IL_0808;
								}
								goto IL_0ec4;
							}
							int num52 = 1;
							while (num2 + num52 < strA.Length && !char.IsDigit(strA[num2 + num52]))
							{
								num52++;
							}
							int num53 = 1;
							while (num + num53 < strB.Length && !char.IsDigit(strB[num + num53]))
							{
								num53++;
							}
							int num54 = compareInfo.Compare(strA, num2, num52, strB, num, num53, options);
							if (num54 == 0)
							{
								num5 = num2 + num52;
								num10 = num + num53;
							}
							else
							{
								string text = strA.Substring(num2, num52);
								string text2 = strB.Substring(num, num53);
								if (compareInfo.Compare(text + "1", text2 + "2", options) == compareInfo.Compare(text + "2", text2 + "1", options))
								{
									return compareInfo.Compare(strA, num2, strB, num, options);
								}
								int num55 = num2 + num52;
								int num56 = num + num53;
								int num57 = ((num3 <= 0) ? 1 : num3);
								num4 = ((num3 <= 0) ? num54 : num4);
								num3 = num57;
								num10 = num56;
								num5 = num55;
							}
							goto IL_13ca;
						}
						return compareInfo.Compare(strA, num2, strB, num, options);
					}
					num15 = 1;
					break;
					IL_13ca:
					if (num5 < strA.Length)
					{
						num = num10;
						num2 = num5;
						continue;
					}
					num15 = ((num10 < strB.Length) ? (-1) : num4);
					break;
					IL_0d9c:
					int num58 = num16;
					ushort num59 = (ushort)(c3 - num31);
					char num60 = c2;
					int num61;
					if (numericValue2 == double.PositiveInfinity)
					{
						num61 = int.MinValue;
					}
					else
					{
						double num62 = numericValue2;
						num61 = ((num62 == num62) ? ((!(num62 < 2147483648.0)) ? int.MaxValue : ((num62 > -2147483648.0) ? ((int)num62) : int.MinValue)) : 0);
					}
					if (num58 != (((num59 == (ushort)(num60 - (ushort)(num61 & 0xFFFF))) ? 1 : 0) & 1))
					{
						num15 = ((num16 != 0) ? 1 : (-1));
						break;
					}
					IL_0ec4:
					if (num15 != 0)
					{
						break;
					}
					if (num5 - num2 == num10 - num)
					{
						if (num3 <= 1)
						{
							char num63 = c;
							int num64;
							if (numericValue == double.PositiveInfinity)
							{
								num64 = int.MinValue;
							}
							else
							{
								double num65 = numericValue;
								num64 = ((num65 == num65) ? ((!(num65 < 2147483648.0)) ? int.MaxValue : ((num65 > -2147483648.0) ? ((int)num65) : int.MinValue)) : 0);
							}
							ushort num66 = (ushort)(num63 - (ushort)(num64 & 0xFFFF));
							char num67 = c2;
							int num68;
							if (numericValue2 == double.PositiveInfinity)
							{
								num68 = int.MinValue;
							}
							else
							{
								double num69 = numericValue2;
								num68 = ((num69 == num69) ? ((!(num69 < 2147483648.0)) ? int.MaxValue : ((num69 > -2147483648.0) ? ((int)num69) : int.MinValue)) : 0);
							}
							if (num66 != (ushort)(num67 - (ushort)(num68 & 0xFFFF)))
							{
								num4 = compareInfo.Compare(strA, num2, 1, strB, num, 1, options);
								num3 = 2;
							}
						}
						goto IL_13ca;
					}
					num15 = ((num5 - num2 <= num10 - num) ? 1 : (-1));
					break;
					IL_0b60:
					ushort num70 = (ushort)(c4 - num24);
					char num71 = c;
					int num72;
					if (numericValue == double.PositiveInfinity)
					{
						num72 = int.MinValue;
					}
					else
					{
						double num73 = numericValue;
						num72 = ((num73 == num73) ? ((!(num73 < 2147483648.0)) ? int.MaxValue : ((num73 > -2147483648.0) ? ((int)num73) : int.MinValue)) : 0);
					}
					if (num70 != (ushort)(num71 - (ushort)(num72 & 0xFFFF)))
					{
						goto IL_0ec4;
					}
					num15 = (true ? 1 : (-1));
					break;
				}
			}
			else
			{
				int num10 = 0;
				int num4 = 0;
				num15 = ((num10 < strB.Length) ? (-1) : num4);
			}
			return num15;
		}
	}
}
