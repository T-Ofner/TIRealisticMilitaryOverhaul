using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Globalization
{
	// Token: 0x020003F9 RID: 1017
	[ComVisible(true)]
	[Serializable]
	public abstract class Calendar : ICloneable
	{
		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002FE7 RID: 12263 RVA: 0x000AB932 File Offset: 0x000A9B32
		[ComVisible(false)]
		public virtual DateTime MinSupportedDateTime
		{
			get
			{
				return DateTime.MinValue;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002FE8 RID: 12264 RVA: 0x000AB939 File Offset: 0x000A9B39
		[ComVisible(false)]
		public virtual DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x0009B483 File Offset: 0x00099683
		internal virtual int ID
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x000AB956 File Offset: 0x000A9B56
		internal virtual int BaseCalendarID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002FEC RID: 12268 RVA: 0x00015ED5 File Offset: 0x000140D5
		[ComVisible(false)]
		public virtual CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.Unknown;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002FED RID: 12269 RVA: 0x000AB95E File Offset: 0x000A9B5E
		[ComVisible(false)]
		public bool IsReadOnly
		{
			get
			{
				return this.m_isReadOnly;
			}
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x000AB966 File Offset: 0x000A9B66
		[ComVisible(false)]
		public virtual object Clone()
		{
			object obj = base.MemberwiseClone();
			((Calendar)obj).SetReadOnlyState(false);
			return obj;
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x000AB97A File Offset: 0x000A9B7A
		[ComVisible(false)]
		public static Calendar ReadOnly(Calendar calendar)
		{
			if (calendar == null)
			{
				throw new ArgumentNullException("calendar");
			}
			if (calendar.IsReadOnly)
			{
				return calendar;
			}
			Calendar calendar2 = (Calendar)calendar.MemberwiseClone();
			calendar2.SetReadOnlyState(true);
			return calendar2;
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x000AB9A6 File Offset: 0x000A9BA6
		internal void VerifyWritable()
		{
			if (this.m_isReadOnly)
			{
				throw new InvalidOperationException(Environment.GetResourceString("Instance is read-only."));
			}
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x000AB9C0 File Offset: 0x000A9BC0
		internal void SetReadOnlyState(bool readOnly)
		{
			this.m_isReadOnly = readOnly;
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x000AB9C9 File Offset: 0x000A9BC9
		internal virtual int CurrentEraValue
		{
			get
			{
				if (this.m_currentEraValue == -1)
				{
					this.m_currentEraValue = CalendarData.GetCalendarData(this.BaseCalendarID).iCurrentEra;
				}
				return this.m_currentEraValue;
			}
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x000AB9F0 File Offset: 0x000A9BF0
		internal static void CheckAddResult(long ticks, DateTime minValue, DateTime maxValue)
		{
			if (ticks < minValue.Ticks || ticks > maxValue.Ticks)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, Environment.GetResourceString("The result is out of the supported range for this calendar. The result should be between {0} (Gregorian date) and {1} (Gregorian date), inclusive."), minValue, maxValue));
			}
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x000ABA2C File Offset: 0x000A9C2C
		internal DateTime Add(DateTime time, double value, int scale)
		{
			double num = value * (double)scale + ((value >= 0.0) ? 0.5 : (-0.5));
			if (num <= -315537897600000.0 || num >= 315537897600000.0)
			{
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Value to add was out of range."));
			}
			long num2 = (long)num;
			long num3 = time.Ticks + num2 * 10000L;
			Calendar.CheckAddResult(num3, this.MinSupportedDateTime, this.MaxSupportedDateTime);
			return new DateTime(num3);
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x000ABAB6 File Offset: 0x000A9CB6
		public virtual DateTime AddMilliseconds(DateTime time, double milliseconds)
		{
			return this.Add(time, milliseconds, 1);
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x000ABAC1 File Offset: 0x000A9CC1
		public virtual DateTime AddDays(DateTime time, int days)
		{
			return this.Add(time, (double)days, 86400000);
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x000ABAD1 File Offset: 0x000A9CD1
		public virtual DateTime AddHours(DateTime time, int hours)
		{
			return this.Add(time, (double)hours, 3600000);
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x000ABAE1 File Offset: 0x000A9CE1
		public virtual DateTime AddMinutes(DateTime time, int minutes)
		{
			return this.Add(time, (double)minutes, 60000);
		}

		// Token: 0x06002FF9 RID: 12281
		public abstract DateTime AddMonths(DateTime time, int months);

		// Token: 0x06002FFA RID: 12282 RVA: 0x000ABAF1 File Offset: 0x000A9CF1
		public virtual DateTime AddSeconds(DateTime time, int seconds)
		{
			return this.Add(time, (double)seconds, 1000);
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x000ABB01 File Offset: 0x000A9D01
		public virtual DateTime AddWeeks(DateTime time, int weeks)
		{
			return this.AddDays(time, weeks * 7);
		}

		// Token: 0x06002FFC RID: 12284
		public abstract DateTime AddYears(DateTime time, int years);

		// Token: 0x06002FFD RID: 12285
		public abstract int GetDayOfMonth(DateTime time);

		// Token: 0x06002FFE RID: 12286
		public abstract DayOfWeek GetDayOfWeek(DateTime time);

		// Token: 0x06002FFF RID: 12287
		public abstract int GetDayOfYear(DateTime time);

		// Token: 0x06003000 RID: 12288 RVA: 0x000ABB0D File Offset: 0x000A9D0D
		public virtual int GetDaysInMonth(int year, int month)
		{
			return this.GetDaysInMonth(year, month, 0);
		}

		// Token: 0x06003001 RID: 12289
		public abstract int GetDaysInMonth(int year, int month, int era);

		// Token: 0x06003002 RID: 12290 RVA: 0x000ABB18 File Offset: 0x000A9D18
		public virtual int GetDaysInYear(int year)
		{
			return this.GetDaysInYear(year, 0);
		}

		// Token: 0x06003003 RID: 12291
		public abstract int GetDaysInYear(int year, int era);

		// Token: 0x06003004 RID: 12292
		public abstract int GetEra(DateTime time);

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06003005 RID: 12293
		public abstract int[] Eras { get; }

		// Token: 0x06003006 RID: 12294 RVA: 0x000ABB22 File Offset: 0x000A9D22
		public virtual int GetHour(DateTime time)
		{
			return (int)(time.Ticks / 36000000000L % 24L);
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x000ABB3A File Offset: 0x000A9D3A
		public virtual double GetMilliseconds(DateTime time)
		{
			return (double)(time.Ticks / 10000L % 1000L);
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000ABB52 File Offset: 0x000A9D52
		public virtual int GetMinute(DateTime time)
		{
			return (int)(time.Ticks / 600000000L % 60L);
		}

		// Token: 0x06003009 RID: 12297
		public abstract int GetMonth(DateTime time);

		// Token: 0x0600300A RID: 12298 RVA: 0x000ABB67 File Offset: 0x000A9D67
		public virtual int GetMonthsInYear(int year)
		{
			return this.GetMonthsInYear(year, 0);
		}

		// Token: 0x0600300B RID: 12299
		public abstract int GetMonthsInYear(int year, int era);

		// Token: 0x0600300C RID: 12300 RVA: 0x000ABB71 File Offset: 0x000A9D71
		public virtual int GetSecond(DateTime time)
		{
			return (int)(time.Ticks / 10000000L % 60L);
		}

		// Token: 0x0600300D RID: 12301 RVA: 0x000ABB88 File Offset: 0x000A9D88
		internal int GetFirstDayWeekOfYear(DateTime time, int firstDayOfWeek)
		{
			int num = this.GetDayOfYear(time) - 1;
			int num2 = (this.GetDayOfWeek(time) - (DayOfWeek)(num % 7) - firstDayOfWeek + 14) % 7;
			return (num + num2) / 7 + 1;
		}

		// Token: 0x0600300E RID: 12302 RVA: 0x000ABBBC File Offset: 0x000A9DBC
		private int GetWeekOfYearFullDays(DateTime time, int firstDayOfWeek, int fullDays)
		{
			int num = this.GetDayOfYear(time) - 1;
			int num2 = this.GetDayOfWeek(time) - (DayOfWeek)(num % 7);
			int num3 = (firstDayOfWeek - num2 + 14) % 7;
			if (num3 != 0 && num3 >= fullDays)
			{
				num3 -= 7;
			}
			int num4 = num - num3;
			if (num4 >= 0)
			{
				return num4 / 7 + 1;
			}
			if (time <= this.MinSupportedDateTime.AddDays((double)num))
			{
				return this.GetWeekOfYearOfMinSupportedDateTime(firstDayOfWeek, fullDays);
			}
			return this.GetWeekOfYearFullDays(time.AddDays((double)(-(double)(num + 1))), firstDayOfWeek, fullDays);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000ABC38 File Offset: 0x000A9E38
		private int GetWeekOfYearOfMinSupportedDateTime(int firstDayOfWeek, int minimumDaysInFirstWeek)
		{
			int num = this.GetDayOfYear(this.MinSupportedDateTime) - 1;
			int num2 = this.GetDayOfWeek(this.MinSupportedDateTime) - (DayOfWeek)(num % 7);
			int num3 = (firstDayOfWeek + 7 - num2) % 7;
			if (num3 == 0 || num3 >= minimumDaysInFirstWeek)
			{
				return 1;
			}
			int num4 = this.DaysInYearBeforeMinSupportedYear - 1;
			int num5 = num2 - 1 - num4 % 7;
			int num6 = (firstDayOfWeek - num5 + 14) % 7;
			int num7 = num4 - num6;
			if (num6 >= minimumDaysInFirstWeek)
			{
				num7 += 7;
			}
			return num7 / 7 + 1;
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x000ABCAA File Offset: 0x000A9EAA
		protected virtual int DaysInYearBeforeMinSupportedYear
		{
			get
			{
				return 365;
			}
		}

		// Token: 0x06003011 RID: 12305 RVA: 0x000ABCB4 File Offset: 0x000A9EB4
		public virtual int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			if (firstDayOfWeek < DayOfWeek.Sunday || firstDayOfWeek > DayOfWeek.Saturday)
			{
				throw new ArgumentOutOfRangeException("firstDayOfWeek", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					DayOfWeek.Sunday,
					DayOfWeek.Saturday
				}));
			}
			switch (rule)
			{
			case CalendarWeekRule.FirstDay:
				return this.GetFirstDayWeekOfYear(time, (int)firstDayOfWeek);
			case CalendarWeekRule.FirstFullWeek:
				return this.GetWeekOfYearFullDays(time, (int)firstDayOfWeek, 7);
			case CalendarWeekRule.FirstFourDayWeek:
				return this.GetWeekOfYearFullDays(time, (int)firstDayOfWeek, 4);
			default:
				throw new ArgumentOutOfRangeException("rule", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[]
				{
					CalendarWeekRule.FirstDay,
					CalendarWeekRule.FirstFourDayWeek
				}));
			}
		}

		// Token: 0x06003012 RID: 12306
		public abstract int GetYear(DateTime time);

		// Token: 0x06003013 RID: 12307 RVA: 0x000ABD53 File Offset: 0x000A9F53
		public virtual bool IsLeapDay(int year, int month, int day)
		{
			return this.IsLeapDay(year, month, day, 0);
		}

		// Token: 0x06003014 RID: 12308
		public abstract bool IsLeapDay(int year, int month, int day, int era);

		// Token: 0x06003015 RID: 12309 RVA: 0x000ABD5F File Offset: 0x000A9F5F
		public virtual bool IsLeapMonth(int year, int month)
		{
			return this.IsLeapMonth(year, month, 0);
		}

		// Token: 0x06003016 RID: 12310
		public abstract bool IsLeapMonth(int year, int month, int era);

		// Token: 0x06003017 RID: 12311 RVA: 0x000ABD6A File Offset: 0x000A9F6A
		[ComVisible(false)]
		public virtual int GetLeapMonth(int year)
		{
			return this.GetLeapMonth(year, 0);
		}

		// Token: 0x06003018 RID: 12312 RVA: 0x000ABD74 File Offset: 0x000A9F74
		[ComVisible(false)]
		public virtual int GetLeapMonth(int year, int era)
		{
			if (!this.IsLeapYear(year, era))
			{
				return 0;
			}
			int monthsInYear = this.GetMonthsInYear(year, era);
			for (int i = 1; i <= monthsInYear; i++)
			{
				if (this.IsLeapMonth(year, i, era))
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x06003019 RID: 12313 RVA: 0x000ABDB0 File Offset: 0x000A9FB0
		public virtual bool IsLeapYear(int year)
		{
			return this.IsLeapYear(year, 0);
		}

		// Token: 0x0600301A RID: 12314
		public abstract bool IsLeapYear(int year, int era);

		// Token: 0x0600301B RID: 12315 RVA: 0x000ABDBC File Offset: 0x000A9FBC
		public virtual DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			return this.ToDateTime(year, month, day, hour, minute, second, millisecond, 0);
		}

		// Token: 0x0600301C RID: 12316
		public abstract DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era);

		// Token: 0x0600301D RID: 12317 RVA: 0x000ABDDC File Offset: 0x000A9FDC
		internal virtual bool TryToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era, out DateTime result)
		{
			result = DateTime.MinValue;
			bool flag;
			try
			{
				result = this.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
				flag = true;
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000ABE2C File Offset: 0x000AA02C
		internal virtual bool IsValidYear(int year, int era)
		{
			return year >= this.GetYear(this.MinSupportedDateTime) && year <= this.GetYear(this.MaxSupportedDateTime);
		}

		// Token: 0x0600301F RID: 12319 RVA: 0x000ABE51 File Offset: 0x000AA051
		internal virtual bool IsValidMonth(int year, int month, int era)
		{
			return this.IsValidYear(year, era) && month >= 1 && month <= this.GetMonthsInYear(year, era);
		}

		// Token: 0x06003020 RID: 12320 RVA: 0x000ABE71 File Offset: 0x000AA071
		internal virtual bool IsValidDay(int year, int month, int day, int era)
		{
			return this.IsValidMonth(year, month, era) && day >= 1 && day <= this.GetDaysInMonth(year, month, era);
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x000ABE95 File Offset: 0x000AA095
		// (set) Token: 0x06003022 RID: 12322 RVA: 0x000ABE9D File Offset: 0x000AA09D
		public virtual int TwoDigitYearMax
		{
			get
			{
				return this.twoDigitYearMax;
			}
			set
			{
				this.VerifyWritable();
				this.twoDigitYearMax = value;
			}
		}

		// Token: 0x06003023 RID: 12323 RVA: 0x000ABEAC File Offset: 0x000AA0AC
		public virtual int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Non-negative number required."));
			}
			if (year < 100)
			{
				return (this.TwoDigitYearMax / 100 - ((year > this.TwoDigitYearMax % 100) ? 1 : 0)) * 100 + year;
			}
			return year;
		}

		// Token: 0x06003024 RID: 12324 RVA: 0x000ABEF8 File Offset: 0x000AA0F8
		internal static long TimeToTicks(int hour, int minute, int second, int millisecond)
		{
			if (hour < 0 || hour >= 24 || minute < 0 || minute >= 60 || second < 0 || second >= 60)
			{
				throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Hour, Minute, and Second parameters describe an un-representable DateTime."));
			}
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", string.Format(CultureInfo.InvariantCulture, Environment.GetResourceString("Valid values are between {0} and {1}, inclusive."), 0, 999));
			}
			return TimeSpan.TimeToTicks(hour, minute, second) + (long)millisecond * 10000L;
		}

		// Token: 0x06003025 RID: 12325 RVA: 0x000ABF80 File Offset: 0x000AA180
		[SecuritySafeCritical]
		internal static int GetSystemTwoDigitYearSetting(int CalID, int defaultYearValue)
		{
			int num = CalendarData.nativeGetTwoDigitYearMax(CalID);
			if (num < 0)
			{
				num = defaultYearValue;
			}
			return num;
		}

		// Token: 0x040018C7 RID: 6343
		internal const long TicksPerMillisecond = 10000L;

		// Token: 0x040018C8 RID: 6344
		internal const long TicksPerSecond = 10000000L;

		// Token: 0x040018C9 RID: 6345
		internal const long TicksPerMinute = 600000000L;

		// Token: 0x040018CA RID: 6346
		internal const long TicksPerHour = 36000000000L;

		// Token: 0x040018CB RID: 6347
		internal const long TicksPerDay = 864000000000L;

		// Token: 0x040018CC RID: 6348
		internal const int MillisPerSecond = 1000;

		// Token: 0x040018CD RID: 6349
		internal const int MillisPerMinute = 60000;

		// Token: 0x040018CE RID: 6350
		internal const int MillisPerHour = 3600000;

		// Token: 0x040018CF RID: 6351
		internal const int MillisPerDay = 86400000;

		// Token: 0x040018D0 RID: 6352
		internal const int DaysPerYear = 365;

		// Token: 0x040018D1 RID: 6353
		internal const int DaysPer4Years = 1461;

		// Token: 0x040018D2 RID: 6354
		internal const int DaysPer100Years = 36524;

		// Token: 0x040018D3 RID: 6355
		internal const int DaysPer400Years = 146097;

		// Token: 0x040018D4 RID: 6356
		internal const int DaysTo10000 = 3652059;

		// Token: 0x040018D5 RID: 6357
		internal const long MaxMillis = 315537897600000L;

		// Token: 0x040018D6 RID: 6358
		internal const int CAL_GREGORIAN = 1;

		// Token: 0x040018D7 RID: 6359
		internal const int CAL_GREGORIAN_US = 2;

		// Token: 0x040018D8 RID: 6360
		internal const int CAL_JAPAN = 3;

		// Token: 0x040018D9 RID: 6361
		internal const int CAL_TAIWAN = 4;

		// Token: 0x040018DA RID: 6362
		internal const int CAL_KOREA = 5;

		// Token: 0x040018DB RID: 6363
		internal const int CAL_HIJRI = 6;

		// Token: 0x040018DC RID: 6364
		internal const int CAL_THAI = 7;

		// Token: 0x040018DD RID: 6365
		internal const int CAL_HEBREW = 8;

		// Token: 0x040018DE RID: 6366
		internal const int CAL_GREGORIAN_ME_FRENCH = 9;

		// Token: 0x040018DF RID: 6367
		internal const int CAL_GREGORIAN_ARABIC = 10;

		// Token: 0x040018E0 RID: 6368
		internal const int CAL_GREGORIAN_XLIT_ENGLISH = 11;

		// Token: 0x040018E1 RID: 6369
		internal const int CAL_GREGORIAN_XLIT_FRENCH = 12;

		// Token: 0x040018E2 RID: 6370
		internal const int CAL_JULIAN = 13;

		// Token: 0x040018E3 RID: 6371
		internal const int CAL_JAPANESELUNISOLAR = 14;

		// Token: 0x040018E4 RID: 6372
		internal const int CAL_CHINESELUNISOLAR = 15;

		// Token: 0x040018E5 RID: 6373
		internal const int CAL_SAKA = 16;

		// Token: 0x040018E6 RID: 6374
		internal const int CAL_LUNAR_ETO_CHN = 17;

		// Token: 0x040018E7 RID: 6375
		internal const int CAL_LUNAR_ETO_KOR = 18;

		// Token: 0x040018E8 RID: 6376
		internal const int CAL_LUNAR_ETO_ROKUYOU = 19;

		// Token: 0x040018E9 RID: 6377
		internal const int CAL_KOREANLUNISOLAR = 20;

		// Token: 0x040018EA RID: 6378
		internal const int CAL_TAIWANLUNISOLAR = 21;

		// Token: 0x040018EB RID: 6379
		internal const int CAL_PERSIAN = 22;

		// Token: 0x040018EC RID: 6380
		internal const int CAL_UMALQURA = 23;

		// Token: 0x040018ED RID: 6381
		internal int m_currentEraValue = -1;

		// Token: 0x040018EE RID: 6382
		[OptionalField(VersionAdded = 2)]
		private bool m_isReadOnly;

		// Token: 0x040018EF RID: 6383
		public const int CurrentEra = 0;

		// Token: 0x040018F0 RID: 6384
		internal int twoDigitYearMax = -1;
	}
}
