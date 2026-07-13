using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x02000425 RID: 1061
	[ComVisible(true)]
	[Serializable]
	public class TaiwanCalendar : Calendar
	{
		// Token: 0x060032D7 RID: 13015 RVA: 0x000B673F File Offset: 0x000B493F
		internal static Calendar GetDefaultInstance()
		{
			if (TaiwanCalendar.s_defaultInstance == null)
			{
				TaiwanCalendar.s_defaultInstance = new TaiwanCalendar();
			}
			return TaiwanCalendar.s_defaultInstance;
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x060032D8 RID: 13016 RVA: 0x000B675D File Offset: 0x000B495D
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return TaiwanCalendar.calendarMinValue;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x060032D9 RID: 13017 RVA: 0x000AB939 File Offset: 0x000A9B39
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x060032DA RID: 13018 RVA: 0x00003B29 File Offset: 0x00001D29
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x060032DB RID: 13019 RVA: 0x000B6764 File Offset: 0x000B4964
		public TaiwanCalendar()
		{
			try
			{
				new CultureInfo("zh-TW");
			}
			catch (ArgumentException ex)
			{
				throw new TypeInitializationException(base.GetType().FullName, ex);
			}
			this.helper = new GregorianCalendarHelper(this, TaiwanCalendar.taiwanEraInfo);
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x060032DC RID: 13020 RVA: 0x00028BDC File Offset: 0x00026DDC
		internal override int ID
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x060032DD RID: 13021 RVA: 0x000B67B8 File Offset: 0x000B49B8
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x060032DE RID: 13022 RVA: 0x000B67C7 File Offset: 0x000B49C7
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x060032DF RID: 13023 RVA: 0x000B67D6 File Offset: 0x000B49D6
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x060032E0 RID: 13024 RVA: 0x000B67E6 File Offset: 0x000B49E6
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x060032E1 RID: 13025 RVA: 0x000B67F5 File Offset: 0x000B49F5
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x000B6803 File Offset: 0x000B4A03
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x000B6811 File Offset: 0x000B4A11
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x000B681F File Offset: 0x000B4A1F
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x000B682E File Offset: 0x000B4A2E
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x000B683E File Offset: 0x000B4A3E
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x000B684C File Offset: 0x000B4A4C
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x000B685A File Offset: 0x000B4A5A
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x000B6868 File Offset: 0x000B4A68
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x000B687A File Offset: 0x000B4A7A
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x000B6889 File Offset: 0x000B4A89
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x060032EC RID: 13036 RVA: 0x000B6898 File Offset: 0x000B4A98
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x060032ED RID: 13037 RVA: 0x000B68A8 File Offset: 0x000B4AA8
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x060032EE RID: 13038 RVA: 0x000B68CD File Offset: 0x000B4ACD
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x060032EF RID: 13039 RVA: 0x000B4A6F File Offset: 0x000B2C6F
		// (set) Token: 0x060032F0 RID: 13040 RVA: 0x000B68DC File Offset: 0x000B4ADC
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

		// Token: 0x060032F1 RID: 13041 RVA: 0x000B6940 File Offset: 0x000B4B40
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

		// Token: 0x04001AF3 RID: 6899
		internal static EraInfo[] taiwanEraInfo = new EraInfo[]
		{
			new EraInfo(1, 1912, 1, 1, 1911, 1, 8088)
		};

		// Token: 0x04001AF4 RID: 6900
		internal static volatile Calendar s_defaultInstance;

		// Token: 0x04001AF5 RID: 6901
		internal GregorianCalendarHelper helper;

		// Token: 0x04001AF6 RID: 6902
		internal static readonly DateTime calendarMinValue = new DateTime(1912, 1, 1);

		// Token: 0x04001AF7 RID: 6903
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 99;
	}
}
