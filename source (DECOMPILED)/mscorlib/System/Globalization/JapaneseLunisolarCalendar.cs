using System;

namespace System.Globalization
{
	// Token: 0x0200041D RID: 1053
	[Serializable]
	public class JapaneseLunisolarCalendar : EastAsianLunisolarCalendar
	{
		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06003214 RID: 12820 RVA: 0x000B4B0B File Offset: 0x000B2D0B
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return JapaneseLunisolarCalendar.minDate;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x000B4B12 File Offset: 0x000B2D12
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return JapaneseLunisolarCalendar.maxDate;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06003216 RID: 12822 RVA: 0x000B3ED1 File Offset: 0x000B20D1
		protected override int DaysInYearBeforeMinSupportedYear
		{
			get
			{
				return 354;
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x000B4B19 File Offset: 0x000B2D19
		internal override int MinCalendarYear
		{
			get
			{
				return 1960;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000B4B20 File Offset: 0x000B2D20
		internal override int MaxCalendarYear
		{
			get
			{
				return 2049;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06003219 RID: 12825 RVA: 0x000B4B0B File Offset: 0x000B2D0B
		internal override DateTime MinDate
		{
			get
			{
				return JapaneseLunisolarCalendar.minDate;
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x0600321A RID: 12826 RVA: 0x000B4B12 File Offset: 0x000B2D12
		internal override DateTime MaxDate
		{
			get
			{
				return JapaneseLunisolarCalendar.maxDate;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x000B4B27 File Offset: 0x000B2D27
		internal override EraInfo[] CalEraInfo
		{
			get
			{
				return JapaneseCalendar.GetEraInfo();
			}
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000B4B30 File Offset: 0x000B2D30
		internal override int GetYearInfo(int LunarYear, int Index)
		{
			if (LunarYear < 1960 || LunarYear > 2049)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1960, 2049));
			}
			return JapaneseLunisolarCalendar.yinfo[LunarYear - 1960, Index];
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000B4B92 File Offset: 0x000B2D92
		internal override int GetYear(int year, DateTime time)
		{
			return this.helper.GetYear(year, time);
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x000B4BA1 File Offset: 0x000B2DA1
		internal override int GetGregorianYear(int year, int era)
		{
			return this.helper.GetGregorianYear(year, era);
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x000B4BB0 File Offset: 0x000B2DB0
		private static EraInfo[] TrimEras(EraInfo[] baseEras)
		{
			EraInfo[] array = new EraInfo[baseEras.Length];
			int num = 0;
			for (int i = 0; i < baseEras.Length; i++)
			{
				if (baseEras[i].yearOffset + baseEras[i].minEraYear < 2049)
				{
					if (baseEras[i].yearOffset + baseEras[i].maxEraYear < 1960)
					{
						break;
					}
					array[num] = baseEras[i];
					num++;
				}
			}
			if (num == 0)
			{
				return baseEras;
			}
			Array.Resize<EraInfo>(ref array, num);
			return array;
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x000B4C1E File Offset: 0x000B2E1E
		public JapaneseLunisolarCalendar()
		{
			this.helper = new GregorianCalendarHelper(this, JapaneseLunisolarCalendar.TrimEras(JapaneseCalendar.GetEraInfo()));
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000B4C3C File Offset: 0x000B2E3C
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06003222 RID: 12834 RVA: 0x00028538 File Offset: 0x00026738
		internal override int BaseCalendarID
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06003223 RID: 12835 RVA: 0x0003CD83 File Offset: 0x0003AF83
		internal override int ID
		{
			get
			{
				return 14;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06003224 RID: 12836 RVA: 0x000B4C4A File Offset: 0x000B2E4A
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x04001A92 RID: 6802
		public const int JapaneseEra = 1;

		// Token: 0x04001A93 RID: 6803
		internal GregorianCalendarHelper helper;

		// Token: 0x04001A94 RID: 6804
		internal const int MIN_LUNISOLAR_YEAR = 1960;

		// Token: 0x04001A95 RID: 6805
		internal const int MAX_LUNISOLAR_YEAR = 2049;

		// Token: 0x04001A96 RID: 6806
		internal const int MIN_GREGORIAN_YEAR = 1960;

		// Token: 0x04001A97 RID: 6807
		internal const int MIN_GREGORIAN_MONTH = 1;

		// Token: 0x04001A98 RID: 6808
		internal const int MIN_GREGORIAN_DAY = 28;

		// Token: 0x04001A99 RID: 6809
		internal const int MAX_GREGORIAN_YEAR = 2050;

		// Token: 0x04001A9A RID: 6810
		internal const int MAX_GREGORIAN_MONTH = 1;

		// Token: 0x04001A9B RID: 6811
		internal const int MAX_GREGORIAN_DAY = 22;

		// Token: 0x04001A9C RID: 6812
		internal static DateTime minDate = new DateTime(1960, 1, 28);

		// Token: 0x04001A9D RID: 6813
		internal static DateTime maxDate = new DateTime(new DateTime(2050, 1, 22, 23, 59, 59, 999).Ticks + 9999L);

		// Token: 0x04001A9E RID: 6814
		private static readonly int[,] yinfo = new int[,]
		{
			{ 6, 1, 28, 44368 },
			{ 0, 2, 15, 43856 },
			{ 0, 2, 5, 19808 },
			{ 4, 1, 25, 42352 },
			{ 0, 2, 13, 42352 },
			{ 0, 2, 2, 21104 },
			{ 3, 1, 22, 26928 },
			{ 0, 2, 9, 55632 },
			{ 7, 1, 30, 27304 },
			{ 0, 2, 17, 22176 },
			{ 0, 2, 6, 39632 },
			{ 5, 1, 27, 19176 },
			{ 0, 2, 15, 19168 },
			{ 0, 2, 3, 42208 },
			{ 4, 1, 23, 53864 },
			{ 0, 2, 11, 53840 },
			{ 8, 1, 31, 54600 },
			{ 0, 2, 18, 46400 },
			{ 0, 2, 7, 54944 },
			{ 6, 1, 28, 38608 },
			{ 0, 2, 16, 38320 },
			{ 0, 2, 5, 18864 },
			{ 4, 1, 25, 42200 },
			{ 0, 2, 13, 42160 },
			{ 10, 2, 2, 45656 },
			{ 0, 2, 20, 27216 },
			{ 0, 2, 9, 27968 },
			{ 6, 1, 29, 46504 },
			{ 0, 2, 18, 11104 },
			{ 0, 2, 6, 38320 },
			{ 5, 1, 27, 18872 },
			{ 0, 2, 15, 18800 },
			{ 0, 2, 4, 25776 },
			{ 3, 1, 23, 27216 },
			{ 0, 2, 10, 59984 },
			{ 8, 1, 31, 27976 },
			{ 0, 2, 19, 23248 },
			{ 0, 2, 8, 11104 },
			{ 5, 1, 28, 37744 },
			{ 0, 2, 16, 37600 },
			{ 0, 2, 5, 51552 },
			{ 4, 1, 24, 58536 },
			{ 0, 2, 12, 54432 },
			{ 0, 2, 1, 55888 },
			{ 2, 1, 22, 23208 },
			{ 0, 2, 9, 22208 },
			{ 7, 1, 29, 43736 },
			{ 0, 2, 18, 9680 },
			{ 0, 2, 7, 37584 },
			{ 5, 1, 26, 51544 },
			{ 0, 2, 14, 43344 },
			{ 0, 2, 3, 46240 },
			{ 3, 1, 23, 47696 },
			{ 0, 2, 10, 46416 },
			{ 9, 1, 31, 21928 },
			{ 0, 2, 19, 19360 },
			{ 0, 2, 8, 42416 },
			{ 5, 1, 28, 21176 },
			{ 0, 2, 16, 21168 },
			{ 0, 2, 5, 43344 },
			{ 4, 1, 25, 46248 },
			{ 0, 2, 12, 27296 },
			{ 0, 2, 1, 44368 },
			{ 2, 1, 22, 21928 },
			{ 0, 2, 10, 19296 },
			{ 6, 1, 29, 42352 },
			{ 0, 2, 17, 42352 },
			{ 0, 2, 7, 21104 },
			{ 5, 1, 27, 26928 },
			{ 0, 2, 13, 55600 },
			{ 0, 2, 3, 23200 },
			{ 3, 1, 23, 43856 },
			{ 0, 2, 11, 38608 },
			{ 11, 1, 31, 19176 },
			{ 0, 2, 19, 19168 },
			{ 0, 2, 8, 42192 },
			{ 6, 1, 28, 53864 },
			{ 0, 2, 15, 53840 },
			{ 0, 2, 4, 54560 },
			{ 5, 1, 24, 55968 },
			{ 0, 2, 12, 46752 },
			{ 0, 2, 1, 38608 },
			{ 2, 1, 22, 19160 },
			{ 0, 2, 10, 18864 },
			{ 7, 1, 30, 42168 },
			{ 0, 2, 17, 42160 },
			{ 0, 2, 6, 45648 },
			{ 5, 1, 26, 46376 },
			{ 0, 2, 14, 27968 },
			{ 0, 2, 2, 44448 }
		};
	}
}
