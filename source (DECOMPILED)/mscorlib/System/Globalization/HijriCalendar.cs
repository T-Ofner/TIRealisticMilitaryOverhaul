using System;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Globalization
{
	// Token: 0x0200041B RID: 1051
	[ComVisible(true)]
	[Serializable]
	public class HijriCalendar : Calendar
	{
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x000B3EB0 File Offset: 0x000B20B0
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return HijriCalendar.calendarMinValue;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x000B3EB7 File Offset: 0x000B20B7
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return HijriCalendar.calendarMaxValue;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x0001EFC9 File Offset: 0x0001D1C9
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.LunarCalendar;
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x00029D4E File Offset: 0x00027F4E
		internal override int ID
		{
			get
			{
				return 6;
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x060031D0 RID: 12752 RVA: 0x000B3ED1 File Offset: 0x000B20D1
		protected override int DaysInYearBeforeMinSupportedYear
		{
			get
			{
				return 354;
			}
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000B3ED8 File Offset: 0x000B20D8
		private long GetAbsoluteDateHijri(int y, int m, int d)
		{
			return this.DaysUpToHijriYear(y) + (long)HijriCalendar.HijriMonthDays[m - 1] + (long)d - 1L - (long)this.HijriAdjustment;
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000B3EFC File Offset: 0x000B20FC
		private long DaysUpToHijriYear(int HijriYear)
		{
			int num = (HijriYear - 1) / 30 * 30;
			int i = HijriYear - num - 1;
			long num2 = (long)num * 10631L / 30L + 227013L;
			while (i > 0)
			{
				num2 += (long)(354 + (this.IsLeapYear(i, 0) ? 1 : 0));
				i--;
			}
			return num2;
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x000B3F51 File Offset: 0x000B2151
		// (set) Token: 0x060031D4 RID: 12756 RVA: 0x000B3F74 File Offset: 0x000B2174
		public int HijriAdjustment
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_HijriAdvance == -2147483648)
				{
					this.m_HijriAdvance = HijriCalendar.GetAdvanceHijriDate();
				}
				return this.m_HijriAdvance;
			}
			set
			{
				if (value < -2 || value > 2)
				{
					throw new ArgumentOutOfRangeException("HijriAdjustment", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Argument must be between {0} and {1}."), -2, 2));
				}
				base.VerifyWritable();
				this.m_HijriAdvance = value;
			}
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x00015ED5 File Offset: 0x000140D5
		[SecurityCritical]
		private static int GetAdvanceHijriDate()
		{
			return 0;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x000B3FC4 File Offset: 0x000B21C4
		internal static void CheckTicksRange(long ticks)
		{
			if (ticks < HijriCalendar.calendarMinValue.Ticks || ticks > HijriCalendar.calendarMaxValue.Ticks)
			{
				throw new ArgumentOutOfRangeException("time", string.Format(CultureInfo.InvariantCulture, Environment.GetResourceString("Specified time is not supported in this calendar. It should be between {0} (Gregorian date) and {1} (Gregorian date), inclusive."), HijriCalendar.calendarMinValue, HijriCalendar.calendarMaxValue));
			}
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x000B4024 File Offset: 0x000B2224
		internal static void CheckEraRange(int era)
		{
			if (era != 0 && era != HijriCalendar.HijriEra)
			{
				throw new ArgumentOutOfRangeException("era", Environment.GetResourceString("Era value was not valid."));
			}
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x000B4048 File Offset: 0x000B2248
		internal static void CheckYearRange(int year, int era)
		{
			HijriCalendar.CheckEraRange(era);
			if (year < 1 || year > 9666)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 9666));
			}
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x000B4098 File Offset: 0x000B2298
		internal static void CheckYearMonthRange(int year, int month, int era)
		{
			HijriCalendar.CheckYearRange(year, era);
			if (year == 9666 && month > 4)
			{
				throw new ArgumentOutOfRangeException("month", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 4));
			}
			if (month < 1 || month > 12)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Month must be between one and twelve."));
			}
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x000B4104 File Offset: 0x000B2304
		internal virtual int GetDatePart(long ticks, int part)
		{
			HijriCalendar.CheckTicksRange(ticks);
			long num = ticks / 864000000000L + 1L;
			num += (long)this.HijriAdjustment;
			int num2 = (int)((num - 227013L) * 30L / 10631L) + 1;
			long num3 = this.DaysUpToHijriYear(num2);
			long num4 = (long)this.GetDaysInYear(num2, 0);
			if (num < num3)
			{
				num3 -= num4;
				num2--;
			}
			else if (num == num3)
			{
				num2--;
				num3 -= (long)this.GetDaysInYear(num2, 0);
			}
			else if (num > num3 + num4)
			{
				num3 += num4;
				num2++;
			}
			if (part == 0)
			{
				return num2;
			}
			int num5 = 1;
			num -= num3;
			if (part == 1)
			{
				return (int)num;
			}
			while (num5 <= 12 && num > (long)HijriCalendar.HijriMonthDays[num5 - 1])
			{
				num5++;
			}
			num5--;
			if (part == 2)
			{
				return num5;
			}
			int num6 = (int)(num - (long)HijriCalendar.HijriMonthDays[num5 - 1]);
			if (part == 3)
			{
				return num6;
			}
			throw new InvalidOperationException(Environment.GetResourceString("Internal Error in DateTime and Calendar operations."));
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000B41F0 File Offset: 0x000B23F0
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
			long num5 = this.GetAbsoluteDateHijri(num, num2, num3) * 864000000000L + time.Ticks % 864000000000L;
			Calendar.CheckAddResult(num5, this.MinSupportedDateTime, this.MaxSupportedDateTime);
			return new DateTime(num5);
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x000AB58D File Offset: 0x000A978D
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.AddMonths(time, years * 12);
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000B42E9 File Offset: 0x000B24E9
		public override int GetDayOfMonth(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 3);
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x000AB5AA File Offset: 0x000A97AA
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return (DayOfWeek)(time.Ticks / 864000000000L + 1L) % (DayOfWeek)7;
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x000B42F9 File Offset: 0x000B24F9
		public override int GetDayOfYear(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 1);
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x000B4309 File Offset: 0x000B2509
		public override int GetDaysInMonth(int year, int month, int era)
		{
			HijriCalendar.CheckYearMonthRange(year, month, era);
			if (month == 12)
			{
				if (!this.IsLeapYear(year, 0))
				{
					return 29;
				}
				return 30;
			}
			else
			{
				if (month % 2 != 1)
				{
					return 29;
				}
				return 30;
			}
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x000B4333 File Offset: 0x000B2533
		public override int GetDaysInYear(int year, int era)
		{
			HijriCalendar.CheckYearRange(year, era);
			if (!this.IsLeapYear(year, 0))
			{
				return 354;
			}
			return 355;
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x000B4351 File Offset: 0x000B2551
		public override int GetEra(DateTime time)
		{
			HijriCalendar.CheckTicksRange(time.Ticks);
			return HijriCalendar.HijriEra;
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x000B4364 File Offset: 0x000B2564
		public override int[] Eras
		{
			get
			{
				return new int[] { HijriCalendar.HijriEra };
			}
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x000B4374 File Offset: 0x000B2574
		public override int GetMonth(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 2);
		}

		// Token: 0x060031E5 RID: 12773 RVA: 0x000B4384 File Offset: 0x000B2584
		public override int GetMonthsInYear(int year, int era)
		{
			HijriCalendar.CheckYearRange(year, era);
			return 12;
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x000B438F File Offset: 0x000B258F
		public override int GetYear(DateTime time)
		{
			return this.GetDatePart(time.Ticks, 0);
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x000B43A0 File Offset: 0x000B25A0
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			int daysInMonth = this.GetDaysInMonth(year, month, era);
			if (day < 1 || day > daysInMonth)
			{
				throw new ArgumentOutOfRangeException("day", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Day must be between 1 and {0} for month {1}."), daysInMonth, month));
			}
			return this.IsLeapYear(year, era) && month == 12 && day == 30;
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x000B4402 File Offset: 0x000B2602
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			HijriCalendar.CheckYearRange(year, era);
			return 0;
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x000B440C File Offset: 0x000B260C
		public override bool IsLeapMonth(int year, int month, int era)
		{
			HijriCalendar.CheckYearMonthRange(year, month, era);
			return false;
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x000B4417 File Offset: 0x000B2617
		public override bool IsLeapYear(int year, int era)
		{
			HijriCalendar.CheckYearRange(year, era);
			return (year * 11 + 14) % 30 < 11;
		}

		// Token: 0x060031EB RID: 12779 RVA: 0x000B4430 File Offset: 0x000B2630
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			int daysInMonth = this.GetDaysInMonth(year, month, era);
			if (day < 1 || day > daysInMonth)
			{
				throw new ArgumentOutOfRangeException("day", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Day must be between 1 and {0} for month {1}."), daysInMonth, month));
			}
			long absoluteDateHijri = this.GetAbsoluteDateHijri(year, month, day);
			if (absoluteDateHijri >= 0L)
			{
				return new DateTime(absoluteDateHijri * 864000000000L + Calendar.TimeToTicks(hour, minute, second, millisecond));
			}
			throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Year, Month, and Day parameters describe an un-representable DateTime."));
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000B44B9 File Offset: 0x000B26B9
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000B44E0 File Offset: 0x000B26E0
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 1451);
				}
				return this.twoDigitYearMax;
			}
			set
			{
				base.VerifyWritable();
				if (value < 99 || value > 9666)
				{
					throw new ArgumentOutOfRangeException("value", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 99, 9666));
				}
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x000B4538 File Offset: 0x000B2738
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
			if (year > 9666)
			{
				throw new ArgumentOutOfRangeException("year", string.Format(CultureInfo.CurrentCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 1, 9666));
			}
			return year;
		}

		// Token: 0x04001A7B RID: 6779
		public static readonly int HijriEra = 1;

		// Token: 0x04001A7C RID: 6780
		internal const int DatePartYear = 0;

		// Token: 0x04001A7D RID: 6781
		internal const int DatePartDayOfYear = 1;

		// Token: 0x04001A7E RID: 6782
		internal const int DatePartMonth = 2;

		// Token: 0x04001A7F RID: 6783
		internal const int DatePartDay = 3;

		// Token: 0x04001A80 RID: 6784
		internal const int MinAdvancedHijri = -2;

		// Token: 0x04001A81 RID: 6785
		internal const int MaxAdvancedHijri = 2;

		// Token: 0x04001A82 RID: 6786
		internal static readonly int[] HijriMonthDays = new int[]
		{
			0, 30, 59, 89, 118, 148, 177, 207, 236, 266,
			295, 325, 355
		};

		// Token: 0x04001A83 RID: 6787
		private const string HijriAdvanceRegKeyEntry = "AddHijriDate";

		// Token: 0x04001A84 RID: 6788
		private int m_HijriAdvance = int.MinValue;

		// Token: 0x04001A85 RID: 6789
		internal const int MaxCalendarYear = 9666;

		// Token: 0x04001A86 RID: 6790
		internal const int MaxCalendarMonth = 4;

		// Token: 0x04001A87 RID: 6791
		internal const int MaxCalendarDay = 3;

		// Token: 0x04001A88 RID: 6792
		internal static readonly DateTime calendarMinValue = new DateTime(622, 7, 18);

		// Token: 0x04001A89 RID: 6793
		internal static readonly DateTime calendarMaxValue = DateTime.MaxValue;

		// Token: 0x04001A8A RID: 6794
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 1451;
	}
}
