using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200041C RID: 1052
	[ComVisible(true)]
	[Serializable]
	public class JapaneseCalendar : Calendar
	{
		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x060031F0 RID: 12784 RVA: 0x000B45DE File Offset: 0x000B27DE
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return JapaneseCalendar.calendarMinValue;
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x000AB939 File Offset: 0x000A9B39
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060031F2 RID: 12786 RVA: 0x00003B29 File Offset: 0x00001D29
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000B45E8 File Offset: 0x000B27E8
		internal static EraInfo[] GetEraInfo()
		{
			if (JapaneseCalendar.japaneseEraInfo == null)
			{
				JapaneseCalendar.japaneseEraInfo = JapaneseCalendar.GetErasFromRegistry();
				if (JapaneseCalendar.japaneseEraInfo == null)
				{
					JapaneseCalendar.japaneseEraInfo = new EraInfo[]
					{
						new EraInfo(4, 1989, 1, 8, 1988, 1, 8011, "平成", "平", "H"),
						new EraInfo(3, 1926, 12, 25, 1925, 1, 64, "昭和", "昭", "S"),
						new EraInfo(2, 1912, 7, 30, 1911, 1, 15, "大正", "大", "T"),
						new EraInfo(1, 1868, 1, 1, 1867, 1, 45, "明治", "明", "M")
					};
				}
			}
			return JapaneseCalendar.japaneseEraInfo;
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x0000A42E File Offset: 0x0000862E
		[SecuritySafeCritical]
		private static EraInfo[] GetErasFromRegistry()
		{
			return null;
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x000B46CF File Offset: 0x000B28CF
		private static int CompareEraRanges(EraInfo a, EraInfo b)
		{
			return b.ticks.CompareTo(a.ticks);
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000B46E4 File Offset: 0x000B28E4
		private static EraInfo GetEraFromValue(string value, string data)
		{
			if (value == null || data == null)
			{
				return null;
			}
			if (value.Length != 10)
			{
				return null;
			}
			int num;
			int num2;
			int num3;
			if (!Number.TryParseInt32(value.Substring(0, 4), NumberStyles.None, NumberFormatInfo.InvariantInfo, out num) || !Number.TryParseInt32(value.Substring(5, 2), NumberStyles.None, NumberFormatInfo.InvariantInfo, out num2) || !Number.TryParseInt32(value.Substring(8, 2), NumberStyles.None, NumberFormatInfo.InvariantInfo, out num3))
			{
				return null;
			}
			string[] array = data.Split(new char[] { '_' });
			if (array.Length != 4)
			{
				return null;
			}
			if (array[0].Length == 0 || array[1].Length == 0 || array[2].Length == 0 || array[3].Length == 0)
			{
				return null;
			}
			return new EraInfo(0, num, num2, num3, num - 1, 1, 0, array[0], array[1], array[3]);
		}

		// Token: 0x060031F7 RID: 12791 RVA: 0x000B47A7 File Offset: 0x000B29A7
		internal static Calendar GetDefaultInstance()
		{
			if (JapaneseCalendar.s_defaultInstance == null)
			{
				JapaneseCalendar.s_defaultInstance = new JapaneseCalendar();
			}
			return JapaneseCalendar.s_defaultInstance;
		}

		// Token: 0x060031F8 RID: 12792 RVA: 0x000B47C8 File Offset: 0x000B29C8
		public JapaneseCalendar()
		{
			try
			{
				new CultureInfo("ja-JP");
			}
			catch (ArgumentException ex)
			{
				throw new TypeInitializationException(base.GetType().FullName, ex);
			}
			this.helper = new GregorianCalendarHelper(this, JapaneseCalendar.GetEraInfo());
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060031F9 RID: 12793 RVA: 0x00028538 File Offset: 0x00026738
		internal override int ID
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x000B481C File Offset: 0x000B2A1C
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x000B482B File Offset: 0x000B2A2B
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x000B483A File Offset: 0x000B2A3A
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x000B484A File Offset: 0x000B2A4A
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x000B4859 File Offset: 0x000B2A59
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x000B4867 File Offset: 0x000B2A67
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000B4875 File Offset: 0x000B2A75
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000B4883 File Offset: 0x000B2A83
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000B4892 File Offset: 0x000B2A92
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000B48A2 File Offset: 0x000B2AA2
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x000B48B0 File Offset: 0x000B2AB0
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000B48BE File Offset: 0x000B2ABE
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x06003206 RID: 12806 RVA: 0x000B48CC File Offset: 0x000B2ACC
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000B48DE File Offset: 0x000B2ADE
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x06003208 RID: 12808 RVA: 0x000B48ED File Offset: 0x000B2AED
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x06003209 RID: 12809 RVA: 0x000B48FC File Offset: 0x000B2AFC
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x0600320A RID: 12810 RVA: 0x000B490C File Offset: 0x000B2B0C
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x0600320B RID: 12811 RVA: 0x000B4934 File Offset: 0x000B2B34
		public override int ToFourDigitYear(int year)
		{
			if (year <= 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Positive number required."));
			}
			if (year > this.helper.MaxYear)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, this.helper.MaxYear));
			}
			return year;
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x0600320C RID: 12812 RVA: 0x000B499E File Offset: 0x000B2B9E
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x0600320D RID: 12813 RVA: 0x000B49AC File Offset: 0x000B2BAC
		internal static string[] EraNames()
		{
			EraInfo[] eraInfo = JapaneseCalendar.GetEraInfo();
			string[] array = new string[eraInfo.Length];
			for (int i = 0; i < eraInfo.Length; i++)
			{
				array[i] = eraInfo[eraInfo.Length - i - 1].eraName;
			}
			return array;
		}

		// Token: 0x0600320E RID: 12814 RVA: 0x000B49E8 File Offset: 0x000B2BE8
		internal static string[] AbbrevEraNames()
		{
			EraInfo[] eraInfo = JapaneseCalendar.GetEraInfo();
			string[] array = new string[eraInfo.Length];
			for (int i = 0; i < eraInfo.Length; i++)
			{
				array[i] = eraInfo[eraInfo.Length - i - 1].abbrevEraName;
			}
			return array;
		}

		// Token: 0x0600320F RID: 12815 RVA: 0x000B4A24 File Offset: 0x000B2C24
		internal static string[] EnglishEraNames()
		{
			EraInfo[] eraInfo = JapaneseCalendar.GetEraInfo();
			string[] array = new string[eraInfo.Length];
			for (int i = 0; i < eraInfo.Length; i++)
			{
				array[i] = eraInfo[eraInfo.Length - i - 1].englishEraName;
			}
			return array;
		}

		// Token: 0x06003210 RID: 12816 RVA: 0x000B4A60 File Offset: 0x000B2C60
		internal override bool IsValidYear(int year, int era)
		{
			return this.helper.IsValidYear(year, era);
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x000B4A6F File Offset: 0x000B2C6F
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x000B4A94 File Offset: 0x000B2C94
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 99);
				}
				return this.twoDigitYearMax;
			}
			set
			{
				base.VerifyWritable();
				if (value < 99 || value > this.helper.MaxYear)
				{
					throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 99, this.helper.MaxYear));
				}
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x04001A8B RID: 6795
		internal static readonly DateTime calendarMinValue = new DateTime(1868, 9, 8);

		// Token: 0x04001A8C RID: 6796
		internal static volatile EraInfo[] japaneseEraInfo;

		// Token: 0x04001A8D RID: 6797
		private const string c_japaneseErasHive = "System\\CurrentControlSet\\Control\\Nls\\Calendars\\Japanese\\Eras";

		// Token: 0x04001A8E RID: 6798
		private const string c_japaneseErasHivePermissionList = "HKEY_LOCAL_MACHINE\\System\\CurrentControlSet\\Control\\Nls\\Calendars\\Japanese\\Eras";

		// Token: 0x04001A8F RID: 6799
		internal static volatile Calendar s_defaultInstance;

		// Token: 0x04001A90 RID: 6800
		internal GregorianCalendarHelper helper;

		// Token: 0x04001A91 RID: 6801
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 99;
	}
}
