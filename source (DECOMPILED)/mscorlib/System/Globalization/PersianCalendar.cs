using System;

namespace System.Globalization
{
	// Token: 0x020003F7 RID: 1015
	[Serializable]
	public class PersianCalendar : Calendar
	{
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x000AB20E File Offset: 0x000A940E
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return PersianCalendar.minDate;
			}
		}

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06002FC5 RID: 12229 RVA: 0x000AB215 File Offset: 0x000A9415
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return PersianCalendar.maxDate;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x00003B29 File Offset: 0x00001D29
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x00003B29 File Offset: 0x00001D29
		internal override int BaseCalendarID
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06002FC9 RID: 12233 RVA: 0x000AB224 File Offset: 0x000A9424
		internal override int ID
		{
			get
			{
				return 22;
			}
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000AB228 File Offset: 0x000A9428
		private long GetAbsoluteDatePersian(int year, int month, int day)
		{
			if (year >= 1 && year <= 9378 && month >= 1 && month <= 12)
			{
				int num = PersianCalendar.DaysInPreviousMonths(month) + day - 1;
				int num2 = (int)(365.242189 * (double)(year - 1));
				return CalendricalCalculationsHelper.PersianNewYearOnOrBefore(PersianCalendar.PersianEpoch + (long)num2 + 180L) + (long)num;
			}
			throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Year, Month, and Day parameters describe an un-representable DateTime."));
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000AB290 File Offset: 0x000A9490
		internal static void CheckTicksRange(long ticks)
		{
			if (ticks < PersianCalendar.minDate.Ticks || ticks > PersianCalendar.maxDate.Ticks)
			{
				throw new ArgumentOutOfRangeException("time", string.Format(CultureInfo.InvariantCulture, Environment.GetResourceString("Specified time is not supported in this calendar. It should be between {0} (Gregorian date) and {1} (Gregorian date), inclusive."), PersianCalendar.minDate, PersianCalendar.maxDate));
			}
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000AB2EA File Offset: 0x000A94EA
		internal static void CheckEraRange(int era)
		{
			if (era != 0 && era != PersianCalendar.PersianEra)
			{
				throw new ArgumentOutOfRangeException("era", Environment.GetResourceString("Era value was not valid."));
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x000AB30C File Offset: 0x000A950C
		internal static void CheckYearRange(int year, int era)
		{
			PersianCalendar.CheckEraRange(era);
			if (year < 1 || year > 9378)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 9378));
			}
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000AB35C File Offset: 0x000A955C
		internal static void CheckYearMonthRange(int year, int month, int era)
		{
			PersianCalendar.CheckYearRange(year, era);
			if (year == 9378 && month > 10)
			{
				throw new ArgumentOutOfRangeException("month", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 10));
			}
			if (month < 1 || month > 12)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Month must be between one and twelve."));
			}
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x000AB3C8 File Offset: 0x000A95C8
		private static int MonthFromOrdinalDay(int ordinalDay)
		{
			int num = 0;
			while (ordinalDay > PersianCalendar.DaysToMonth[num])
			{
				num++;
			}
			return num;
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x000AB3E8 File Offset: 0x000A95E8
		private static int DaysInPreviousMonths(int month)
		{
			month--;
			return PersianCalendar.DaysToMonth[month];
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x000AB3F8 File Offset: 0x000A95F8
		internal int GetDatePart(long ticks, int part)
		{
			PersianCalendar.CheckTicksRange(ticks);
			long num = ticks / 864000000000L + 1L;
			int num2 = (int)Math.Floor((double)(CalendricalCalculationsHelper.PersianNewYearOnOrBefore(num) - PersianCalendar.PersianEpoch) / 365.242189 + 0.5) + 1;
			if (part == 0)
			{
				return num2;
			}
			int num3 = (int)(num - CalendricalCalculationsHelper.GetNumberOfDays(this.ToDateTime(num2, 1, 1, 0, 0, 0, 0, 1)));
			if (part == 1)
			{
				return num3;
			}
			int num4 = PersianCalendar.MonthFromOrdinalDay(num3);
			if (part == 2)
			{
				return num4;
			}
			int num5 = num3 - PersianCalendar.DaysInPreviousMonths(num4);
			if (part == 3)
			{
				return num5;
			}
			throw new InvalidOperationException(Environment.GetResourceString("Internal Error in DateTime and Calendar operations."));
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x000AB494 File Offset: 0x000A9694
		public override DateTime AddMonths(DateTime time, int months)
		{
			if (months < -120000 || months > 120000)
			{
				throw new ArgumentOutOfRangeException("months", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), -120000, 120000));
			}
			int num = this.GetDatePart(time.Ticks, 0);
			int num2 = this.GetDatePart(time.Ticks, 2);
			int num3 = this.GetDatePart(time.Ticks, 3);
			int num4 = num2 - 1 + months;
			if (num4 >= 0)
			{
				num2 = num4 % 12 + 1;
				num += num4 / 12;
			}
			else
			{
				num2 = 12 + (num4 + 1) % 12;
				num += (num4 - 11) / 12;
			}
			int daysInMonth = this.GetDaysInMonth(num, num2);
			if (num3 > daysInMonth)
			{
				num3 = daysInMonth;
			}
			long num5 = this.GetAbsoluteDatePersian(num, num2, num3) * 864000000000L + time.Ticks % 864000000000L;
			Calendar.CheckAddResult(num5, this.MinSupportedDateTime, this.MaxSupportedDateTime);
			return new DateTime(num5);
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x000AB58D File Offset: 0x000A978D
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.AddMonths(time, years * 12);
		}

		// Token: 0x06002FD4 RID: 12244 RVA: 0x000AB59A File Offset: 0x000A979A
		public override int GetDayOfMonth(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 3);
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x000AB5AA File Offset: 0x000A97AA
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return (DayOfWeek)(time.Ticks / 864000000000L + 1L) % (DayOfWeek)7;
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x000AB5C3 File Offset: 0x000A97C3
		public override int GetDayOfYear(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 1);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x000AB5D4 File Offset: 0x000A97D4
		public override int GetDaysInMonth(int year, int month, int era)
		{
			PersianCalendar.CheckYearMonthRange(year, month, era);
			if (month == 10 && year == 9378)
			{
				return 13;
			}
			int num = PersianCalendar.DaysToMonth[month] - PersianCalendar.DaysToMonth[month - 1];
			if (month == 12 && !this.IsLeapYear(year))
			{
				num--;
			}
			return num;
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x000AB61E File Offset: 0x000A981E
		public override int GetDaysInYear(int year, int era)
		{
			PersianCalendar.CheckYearRange(year, era);
			if (year == 9378)
			{
				return PersianCalendar.DaysToMonth[9] + 13;
			}
			if (!this.IsLeapYear(year, 0))
			{
				return 365;
			}
			return 366;
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x000AB650 File Offset: 0x000A9850
		public override int GetEra(DateTime time)
		{
			PersianCalendar.CheckTicksRange(time.Ticks);
			return PersianCalendar.PersianEra;
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002FDA RID: 12250 RVA: 0x000AB663 File Offset: 0x000A9863
		public override int[] Eras
		{
			get
			{
				return new int[] { PersianCalendar.PersianEra };
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x000AB673 File Offset: 0x000A9873
		public override int GetMonth(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 2);
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x000AB683 File Offset: 0x000A9883
		public override int GetMonthsInYear(int year, int era)
		{
			PersianCalendar.CheckYearRange(year, era);
			if (year == 9378)
			{
				return 10;
			}
			return 12;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x000AB699 File Offset: 0x000A9899
		public override int GetYear(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 0);
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x000AB6AC File Offset: 0x000A98AC
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			int daysInMonth = this.GetDaysInMonth(year, month, era);
			if (day < 1 || day > daysInMonth)
			{
				throw new ArgumentOutOfRangeException("day", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Day must be between 1 and {0} for month {1}."), daysInMonth, month));
			}
			return this.IsLeapYear(year, era) && month == 12 && day == 30;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x000AB70E File Offset: 0x000A990E
		public override int GetLeapMonth(int year, int era)
		{
			PersianCalendar.CheckYearRange(year, era);
			return 0;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x000AB718 File Offset: 0x000A9918
		public override bool IsLeapMonth(int year, int month, int era)
		{
			PersianCalendar.CheckYearMonthRange(year, month, era);
			return false;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000AB723 File Offset: 0x000A9923
		public override bool IsLeapYear(int year, int era)
		{
			PersianCalendar.CheckYearRange(year, era);
			return year != 9378 && this.GetAbsoluteDatePersian(year + 1, 1, 1) - this.GetAbsoluteDatePersian(year, 1, 1) == 366L;
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x000AB754 File Offset: 0x000A9954
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			int daysInMonth = this.GetDaysInMonth(year, month, era);
			if (day < 1 || day > daysInMonth)
			{
				throw new ArgumentOutOfRangeException("day", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Day must be between 1 and {0} for month {1}."), daysInMonth, month));
			}
			long absoluteDatePersian = this.GetAbsoluteDatePersian(year, month, day);
			if (absoluteDatePersian >= 0L)
			{
				return new DateTime(absoluteDatePersian * 864000000000L + Calendar.TimeToTicks(hour, minute, second, millisecond));
			}
			throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Year, Month, and Day parameters describe an un-representable DateTime."));
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002FE3 RID: 12259 RVA: 0x000AB7DD File Offset: 0x000A99DD
		// (set) Token: 0x06002FE4 RID: 12260 RVA: 0x000AB804 File Offset: 0x000A9A04
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 1410);
				}
				return this.twoDigitYearMax;
			}
			set
			{
				base.VerifyWritable();
				if (value < 99 || value > 9378)
				{
					throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 99, 9378));
				}
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000AB85C File Offset: 0x000A9A5C
		public override int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Non-negative number required."));
			}
			if (year < 100)
			{
				return base.ToFourDigitYear(year);
			}
			if (year > 9378)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 9378));
			}
			return year;
		}

		// Token: 0x040018A0 RID: 6304
		public static readonly int PersianEra = 1;

		// Token: 0x040018A1 RID: 6305
		internal static long PersianEpoch = new DateTime(622, 3, 22).Ticks / 864000000000L;

		// Token: 0x040018A2 RID: 6306
		private const int ApproximateHalfYear = 180;

		// Token: 0x040018A3 RID: 6307
		internal const int DatePartYear = 0;

		// Token: 0x040018A4 RID: 6308
		internal const int DatePartDayOfYear = 1;

		// Token: 0x040018A5 RID: 6309
		internal const int DatePartMonth = 2;

		// Token: 0x040018A6 RID: 6310
		internal const int DatePartDay = 3;

		// Token: 0x040018A7 RID: 6311
		internal const int MonthsPerYear = 12;

		// Token: 0x040018A8 RID: 6312
		internal static int[] DaysToMonth = new int[]
		{
			0, 31, 62, 93, 124, 155, 186, 216, 246, 276,
			306, 336, 366
		};

		// Token: 0x040018A9 RID: 6313
		internal const int MaxCalendarYear = 9378;

		// Token: 0x040018AA RID: 6314
		internal const int MaxCalendarMonth = 10;

		// Token: 0x040018AB RID: 6315
		internal const int MaxCalendarDay = 13;

		// Token: 0x040018AC RID: 6316
		internal static DateTime minDate = new DateTime(622, 3, 22);

		// Token: 0x040018AD RID: 6317
		internal static DateTime maxDate = DateTime.MaxValue;

		// Token: 0x040018AE RID: 6318
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 1410;
	}
}
