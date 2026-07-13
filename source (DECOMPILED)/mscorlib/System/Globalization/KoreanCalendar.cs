using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x0200041F RID: 1055
	[ComVisible(true)]
	[Serializable]
	public class KoreanCalendar : Calendar
	{
		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x000AB932 File Offset: 0x000A9B32
		[ComVisible(false)]
		public override DateTime MinSupportedDateTime
		{
			get
			{
				return DateTime.MinValue;
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06003247 RID: 12871 RVA: 0x000AB939 File Offset: 0x000A9B39
		[ComVisible(false)]
		public override DateTime MaxSupportedDateTime
		{
			get
			{
				return DateTime.MaxValue;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x00003B29 File Offset: 0x00001D29
		[ComVisible(false)]
		public override CalendarAlgorithmType AlgorithmType
		{
			get
			{
				return CalendarAlgorithmType.SolarCalendar;
			}
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000B529C File Offset: 0x000B349C
		public KoreanCalendar()
		{
			try
			{
				new CultureInfo("ko-KR");
			}
			catch (ArgumentException ex)
			{
				throw new TypeInitializationException(base.GetType().FullName, ex);
			}
			this.helper = new GregorianCalendarHelper(this, KoreanCalendar.koreanEraInfo);
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x000293E5 File Offset: 0x000275E5
		internal override int ID
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000B52F0 File Offset: 0x000B34F0
		public override DateTime AddMonths(DateTime time, int months)
		{
			return this.helper.AddMonths(time, months);
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000B52FF File Offset: 0x000B34FF
		public override DateTime AddYears(DateTime time, int years)
		{
			return this.helper.AddYears(time, years);
		}

		// Token: 0x0600324D RID: 12877 RVA: 0x000B530E File Offset: 0x000B350E
		public override int GetDaysInMonth(int year, int month, int era)
		{
			return this.helper.GetDaysInMonth(year, month, era);
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x000B531E File Offset: 0x000B351E
		public override int GetDaysInYear(int year, int era)
		{
			return this.helper.GetDaysInYear(year, era);
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x000B532D File Offset: 0x000B352D
		public override int GetDayOfMonth(DateTime time)
		{
			return this.helper.GetDayOfMonth(time);
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x000B533B File Offset: 0x000B353B
		public override DayOfWeek GetDayOfWeek(DateTime time)
		{
			return this.helper.GetDayOfWeek(time);
		}

		// Token: 0x06003251 RID: 12881 RVA: 0x000B5349 File Offset: 0x000B3549
		public override int GetDayOfYear(DateTime time)
		{
			return this.helper.GetDayOfYear(time);
		}

		// Token: 0x06003252 RID: 12882 RVA: 0x000B5357 File Offset: 0x000B3557
		public override int GetMonthsInYear(int year, int era)
		{
			return this.helper.GetMonthsInYear(year, era);
		}

		// Token: 0x06003253 RID: 12883 RVA: 0x000B5366 File Offset: 0x000B3566
		[ComVisible(false)]
		public override int GetWeekOfYear(DateTime time, CalendarWeekRule rule, DayOfWeek firstDayOfWeek)
		{
			return this.helper.GetWeekOfYear(time, rule, firstDayOfWeek);
		}

		// Token: 0x06003254 RID: 12884 RVA: 0x000B5376 File Offset: 0x000B3576
		public override int GetEra(DateTime time)
		{
			return this.helper.GetEra(time);
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x000B5384 File Offset: 0x000B3584
		public override int GetMonth(DateTime time)
		{
			return this.helper.GetMonth(time);
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x000B5392 File Offset: 0x000B3592
		public override int GetYear(DateTime time)
		{
			return this.helper.GetYear(time);
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000B53A0 File Offset: 0x000B35A0
		public override bool IsLeapDay(int year, int month, int day, int era)
		{
			return this.helper.IsLeapDay(year, month, day, era);
		}

		// Token: 0x06003258 RID: 12888 RVA: 0x000B53B2 File Offset: 0x000B35B2
		public override bool IsLeapYear(int year, int era)
		{
			return this.helper.IsLeapYear(year, era);
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000B53C1 File Offset: 0x000B35C1
		[ComVisible(false)]
		public override int GetLeapMonth(int year, int era)
		{
			return this.helper.GetLeapMonth(year, era);
		}

		// Token: 0x0600325A RID: 12890 RVA: 0x000B53D0 File Offset: 0x000B35D0
		public override bool IsLeapMonth(int year, int month, int era)
		{
			return this.helper.IsLeapMonth(year, month, era);
		}

		// Token: 0x0600325B RID: 12891 RVA: 0x000B53E0 File Offset: 0x000B35E0
		public override DateTime ToDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, int era)
		{
			return this.helper.ToDateTime(year, month, day, hour, minute, second, millisecond, era);
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x000B5405 File Offset: 0x000B3605
		public override int[] Eras
		{
			get
			{
				return this.helper.Eras;
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x0600325D RID: 12893 RVA: 0x000B5412 File Offset: 0x000B3612
		// (set) Token: 0x0600325E RID: 12894 RVA: 0x000B543C File Offset: 0x000B363C
		public override int TwoDigitYearMax
		{
			get
			{
				if (this.twoDigitYearMax == -1)
				{
					this.twoDigitYearMax = Calendar.GetSystemTwoDigitYearSetting(this.ID, 4362);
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

		// Token: 0x0600325F RID: 12895 RVA: 0x000B549F File Offset: 0x000B369F
		public override int ToFourDigitYear(int year)
		{
			if (year < 0)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Non-negative number required."));
			}
			return this.helper.ToFourDigitYear(year, this.TwoDigitYearMax);
		}

		// Token: 0x04001AA9 RID: 6825
		public const int KoreanEra = 1;

		// Token: 0x04001AAA RID: 6826
		internal static EraInfo[] koreanEraInfo = new EraInfo[]
		{
			new EraInfo(1, 1, 1, 1, -2333, 2334, 12332)
		};

		// Token: 0x04001AAB RID: 6827
		internal GregorianCalendarHelper helper;

		// Token: 0x04001AAC RID: 6828
		private const int DEFAULT_TWO_DIGIT_YEAR_MAX = 4362;
	}
}
