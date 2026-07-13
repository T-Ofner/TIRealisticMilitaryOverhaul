using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x02000429 RID: 1065
	[ComVisible(true)]
	[Serializable]
	public class ThaiBuddhistCalendar : Calendar
	{
		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06003342 RID: 13122 RVA: 0x000AB932 File Offset: 0x000A9B32
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return DateTime.MinValue;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06003343 RID: 13123 RVA: 0x000AB939 File Offset: 0x000A9B39
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06003344 RID: 13124 RVA: 0x00003B29 File Offset: 0x00001D29
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x06003345 RID: 13125 RVA: 0x000B7BB4 File Offset: 0x000B5DB4
		public ThaiBuddhistCalendar()
		{
			this.helper = new GregorianCalendarHelper(this, ThaiBuddhistCalendar.thaiBuddhistEraInfo);
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06003346 RID: 13126 RVA: 0x0002A81F File Offset: 0x00028A1F
		internal override int ID
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x000B7BCD File Offset: 0x000B5DCD
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x000B7BDC File Offset: 0x000B5DDC
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x000B7BEB File Offset: 0x000B5DEB
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x000B7BFB File Offset: 0x000B5DFB
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x000B7C0A File Offset: 0x000B5E0A
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x000B7C18 File Offset: 0x000B5E18
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x000B7C26 File Offset: 0x000B5E26
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x000B7C34 File Offset: 0x000B5E34
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x000B7C43 File Offset: 0x000B5E43
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x000B7C53 File Offset: 0x000B5E53
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x000B7C61 File Offset: 0x000B5E61
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x000B7C6F File Offset: 0x000B5E6F
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x000B7C7D File Offset: 0x000B5E7D
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x000B7C8F File Offset: 0x000B5E8F
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x000B7C9E File Offset: 0x000B5E9E
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x000B7CAD File Offset: 0x000B5EAD
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x000B7CC0 File Offset: 0x000B5EC0
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06003358 RID: 13144 RVA: 0x000B7CE5 File Offset: 0x000B5EE5
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06003359 RID: 13145 RVA: 0x000B7CF2 File Offset: 0x000B5EF2
		// (set) Token: 0x0600335A RID: 13146 RVA: 0x000B7D1C File Offset: 0x000B5F1C
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 2572);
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

		// Token: 0x0600335B RID: 13147 RVA: 0x000B7D7F File Offset: 0x000B5F7F
		public override int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Non-negative number required."));
			}
			return this.helper.ToFourDigitYear(year, this.TwoDigitYearMax);
		}

		// Token: 0x04001B1A RID: 6938
		internal static EraInfo[] thaiBuddhistEraInfo = new EraInfo[]
		{
			new EraInfo(1, 1, 1, 1, -543, 544, 10542)
		};

		// Token: 0x04001B1B RID: 6939
		public const int ThaiBuddhistEra = 1;

		// Token: 0x04001B1C RID: 6940
		internal GregorianCalendarHelper helper;

		// Token: 0x04001B1D RID: 6941
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 2572;
	}
}
