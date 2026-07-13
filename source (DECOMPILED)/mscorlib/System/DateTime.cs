using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000147 RID: 327
	[Serializable]
	[StructLayout(LayoutKind.Auto)]
	public struct DateTime : IComparable, IFormattable, IConvertible, ISerializable, IComparable<DateTime>, IEquatable<DateTime>
	{
		// Token: 0x06000CEF RID: 3311 RVA: 0x00037F08 File Offset: 0x00036108
		public DateTime(long ticks)
		{
			if (ticks < 0L || ticks > 3155378975999999999L)
			{
				throw new ArgumentOutOfRangeException("ticks", Environment.GetResourceString("Ticks must be between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."));
			}
			this.dateData = (ulong)ticks;
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00037F37 File Offset: 0x00036137
		private DateTime(ulong dateData)
		{
			this.dateData = dateData;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00037F40 File Offset: 0x00036140
		public DateTime(long ticks, DateTimeKind kind)
		{
			if (ticks < 0L || ticks > 3155378975999999999L)
			{
				throw new ArgumentOutOfRangeException("ticks", Environment.GetResourceString("Ticks must be between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."));
			}
			if (kind < DateTimeKind.Unspecified || kind > DateTimeKind.Local)
			{
				throw new ArgumentException(Environment.GetResourceString("Invalid DateTimeKind value."), "kind");
			}
			this.dateData = (ulong)(ticks | ((long)kind << 62));
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00037FA0 File Offset: 0x000361A0
		internal DateTime(long ticks, DateTimeKind kind, bool isAmbiguousDst)
		{
			if (ticks < 0L || ticks > 3155378975999999999L)
			{
				throw new ArgumentOutOfRangeException("ticks", Environment.GetResourceString("Ticks must be between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."));
			}
			this.dateData = (ulong)(ticks | (isAmbiguousDst ? (-4611686018427387904L) : long.MinValue));
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x00037FF2 File Offset: 0x000361F2
		public DateTime(int year, int month, int day)
		{
			this.dateData = (ulong)DateTime.DateToTicks(year, month, day);
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x00038002 File Offset: 0x00036202
		public DateTime(int year, int month, int day, Calendar calendar)
		{
			this = new DateTime(year, month, day, 0, 0, 0, calendar);
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00038012 File Offset: 0x00036212
		public DateTime(int year, int month, int day, int hour, int minute, int second)
		{
			this.dateData = (ulong)(DateTime.DateToTicks(year, month, day) + DateTime.TimeToTicks(hour, minute, second));
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x00038030 File Offset: 0x00036230
		public DateTime(int year, int month, int day, int hour, int minute, int second, DateTimeKind kind)
		{
			if (kind < DateTimeKind.Unspecified || kind > DateTimeKind.Local)
			{
				throw new ArgumentException(Environment.GetResourceString("Invalid DateTimeKind value."), "kind");
			}
			long num = DateTime.DateToTicks(year, month, day) + DateTime.TimeToTicks(hour, minute, second);
			this.dateData = (ulong)(num | ((long)kind << 62));
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x00038080 File Offset: 0x00036280
		public DateTime(int year, int month, int day, int hour, int minute, int second, Calendar calendar)
		{
			if (calendar == null)
			{
				throw new ArgumentNullException("calendar");
			}
			this.dateData = (ulong)calendar.ToDateTime(year, month, day, hour, minute, second, 0).Ticks;
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000380BC File Offset: 0x000362BC
		public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
		{
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 0, 999 }));
			}
			long num = DateTime.DateToTicks(year, month, day) + DateTime.TimeToTicks(hour, minute, second);
			num += (long)millisecond * 10000L;
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("Combination of arguments to the DateTime constructor is out of the legal range."));
			}
			this.dateData = (ulong)num;
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x00038154 File Offset: 0x00036354
		public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, DateTimeKind kind)
		{
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 0, 999 }));
			}
			if (kind < DateTimeKind.Unspecified || kind > DateTimeKind.Local)
			{
				throw new ArgumentException(Environment.GetResourceString("Invalid DateTimeKind value."), "kind");
			}
			long num = DateTime.DateToTicks(year, month, day) + DateTime.TimeToTicks(hour, minute, second);
			num += (long)millisecond * 10000L;
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("Combination of arguments to the DateTime constructor is out of the legal range."));
			}
			this.dateData = (ulong)(num | ((long)kind << 62));
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00038210 File Offset: 0x00036410
		public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar)
		{
			if (calendar == null)
			{
				throw new ArgumentNullException("calendar");
			}
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 0, 999 }));
			}
			long num = calendar.ToDateTime(year, month, day, hour, minute, second, 0).Ticks;
			num += (long)millisecond * 10000L;
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("Combination of arguments to the DateTime constructor is out of the legal range."));
			}
			this.dateData = (ulong)num;
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000382BC File Offset: 0x000364BC
		public DateTime(int year, int month, int day, int hour, int minute, int second, int millisecond, Calendar calendar, DateTimeKind kind)
		{
			if (calendar == null)
			{
				throw new ArgumentNullException("calendar");
			}
			if (millisecond < 0 || millisecond >= 1000)
			{
				throw new ArgumentOutOfRangeException("millisecond", Environment.GetResourceString("Valid values are between {0} and {1}, inclusive.", new object[] { 0, 999 }));
			}
			if (kind < DateTimeKind.Unspecified || kind > DateTimeKind.Local)
			{
				throw new ArgumentException(Environment.GetResourceString("Invalid DateTimeKind value."), "kind");
			}
			long num = calendar.ToDateTime(year, month, day, hour, minute, second, 0).Ticks;
			num += (long)millisecond * 10000L;
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("Combination of arguments to the DateTime constructor is out of the legal range."));
			}
			this.dateData = (ulong)(num | ((long)kind << 62));
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0003838C File Offset: 0x0003658C
		private DateTime(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			bool flag = false;
			bool flag2 = false;
			long num = 0L;
			ulong num2 = 0UL;
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string name = enumerator.Name;
				if (!(name == "ticks"))
				{
					if (name == "dateData")
					{
						num2 = Convert.ToUInt64(enumerator.Value, CultureInfo.InvariantCulture);
						flag2 = true;
					}
				}
				else
				{
					num = Convert.ToInt64(enumerator.Value, CultureInfo.InvariantCulture);
					flag = true;
				}
			}
			if (flag2)
			{
				this.dateData = num2;
			}
			else
			{
				if (!flag)
				{
					throw new SerializationException(Environment.GetResourceString("Invalid serialized DateTime data. Unable to find 'ticks' or 'dateData'."));
				}
				this.dateData = (ulong)num;
			}
			long internalTicks = this.InternalTicks;
			if (internalTicks < 0L || internalTicks > 3155378975999999999L)
			{
				throw new SerializationException(Environment.GetResourceString("Invalid serialized DateTime data. Ticks must be between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000CFD RID: 3325 RVA: 0x00038468 File Offset: 0x00036668
		internal long InternalTicks
		{
			get
			{
				return (long)(this.dateData & 4611686018427387903UL);
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0003847A File Offset: 0x0003667A
		private ulong InternalKind
		{
			get
			{
				return this.dateData & 13835058055282163712UL;
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003848C File Offset: 0x0003668C
		public DateTime Add(TimeSpan value)
		{
			return this.AddTicks(value._ticks);
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0003849C File Offset: 0x0003669C
		private DateTime Add(double value, int scale)
		{
			long num;
			checked
			{
				try
				{
					num = (long)(unchecked(value * (double)scale + ((value >= 0.0) ? 0.5 : (-0.5))));
				}
				catch (OverflowException)
				{
					throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Value to add was out of range."));
				}
				if (num <= -315537897600000L || num >= 315537897600000L)
				{
					throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("Value to add was out of range."));
				}
			}
			return this.AddTicks(num * 10000L);
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x00038534 File Offset: 0x00036734
		public DateTime AddDays(double value)
		{
			return this.Add(value, 86400000);
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00038542 File Offset: 0x00036742
		public DateTime AddHours(double value)
		{
			return this.Add(value, 3600000);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00038550 File Offset: 0x00036750
		public DateTime AddMilliseconds(double value)
		{
			return this.Add(value, 1);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003855A File Offset: 0x0003675A
		public DateTime AddMinutes(double value)
		{
			return this.Add(value, 60000);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00038568 File Offset: 0x00036768
		public DateTime AddMonths(int months)
		{
			if (months < -120000 || months > 120000)
			{
				throw new ArgumentOutOfRangeException("months", Environment.GetResourceString("Months value must be between +/-120000."));
			}
			int num = this.GetDatePart(0);
			int num2 = this.GetDatePart(2);
			int num3 = this.GetDatePart(3);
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
			if (num < 1 || num > 9999)
			{
				throw new ArgumentOutOfRangeException("months", Environment.GetResourceString("The added or subtracted value results in an un-representable DateTime."));
			}
			int num5 = DateTime.DaysInMonth(num, num2);
			if (num3 > num5)
			{
				num3 = num5;
			}
			return new DateTime((ulong)((DateTime.DateToTicks(num, num2, num3) + this.InternalTicks % 864000000000L) | (long)this.InternalKind));
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00038637 File Offset: 0x00036837
		public DateTime AddSeconds(double value)
		{
			return this.Add(value, 1000);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00038648 File Offset: 0x00036848
		public DateTime AddTicks(long value)
		{
			long internalTicks = this.InternalTicks;
			if (value > 3155378975999999999L - internalTicks || value < 0L - internalTicks)
			{
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("The added or subtracted value results in an un-representable DateTime."));
			}
			return new DateTime((ulong)((internalTicks + value) | (long)this.InternalKind));
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00038695 File Offset: 0x00036895
		public DateTime AddYears(int value)
		{
			if (value < -10000 || value > 10000)
			{
				throw new ArgumentOutOfRangeException("years", Environment.GetResourceString("Years value must be between +/-10000."));
			}
			return this.AddMonths(value * 12);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x000386C8 File Offset: 0x000368C8
		public static int Compare(DateTime t1, DateTime t2)
		{
			long internalTicks = t1.InternalTicks;
			long internalTicks2 = t2.InternalTicks;
			if (internalTicks > internalTicks2)
			{
				return 1;
			}
			if (internalTicks < internalTicks2)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x000386F4 File Offset: 0x000368F4
		public int CompareTo(object value)
		{
			if (value == null)
			{
				return 1;
			}
			if (!(value is DateTime))
			{
				throw new ArgumentException(Environment.GetResourceString("Object must be of type DateTime."));
			}
			long internalTicks = ((DateTime)value).InternalTicks;
			long internalTicks2 = this.InternalTicks;
			if (internalTicks2 > internalTicks)
			{
				return 1;
			}
			if (internalTicks2 < internalTicks)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00038744 File Offset: 0x00036944
		public int CompareTo(DateTime value)
		{
			long internalTicks = value.InternalTicks;
			long internalTicks2 = this.InternalTicks;
			if (internalTicks2 > internalTicks)
			{
				return 1;
			}
			if (internalTicks2 < internalTicks)
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00038770 File Offset: 0x00036970
		private static long DateToTicks(int year, int month, int day)
		{
			if (year >= 1 && year <= 9999 && month >= 1 && month <= 12)
			{
				int[] array = (DateTime.IsLeapYear(year) ? DateTime.DaysToMonth366 : DateTime.DaysToMonth365);
				if (day >= 1 && day <= array[month] - array[month - 1])
				{
					int num = year - 1;
					return (long)(num * 365 + num / 4 - num / 100 + num / 400 + array[month - 1] + day - 1) * 864000000000L;
				}
			}
			throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Year, Month, and Day parameters describe an un-representable DateTime."));
		}

		// Token: 0x06000D0D RID: 3341 RVA: 0x000387F9 File Offset: 0x000369F9
		private static long TimeToTicks(int hour, int minute, int second)
		{
			if (hour >= 0 && hour < 24 && minute >= 0 && minute < 60 && second >= 0 && second < 60)
			{
				return TimeSpan.TimeToTicks(hour, minute, second);
			}
			throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Hour, Minute, and Second parameters describe an un-representable DateTime."));
		}

		// Token: 0x06000D0E RID: 3342 RVA: 0x00038830 File Offset: 0x00036A30
		public static int DaysInMonth(int year, int month)
		{
			if (month < 1 || month > 12)
			{
				throw new ArgumentOutOfRangeException("month", Environment.GetResourceString("Month must be between one and twelve."));
			}
			int[] array = (DateTime.IsLeapYear(year) ? DateTime.DaysToMonth366 : DateTime.DaysToMonth365);
			return array[month] - array[month - 1];
		}

		// Token: 0x06000D0F RID: 3343 RVA: 0x0003887C File Offset: 0x00036A7C
		internal static long DoubleDateToTicks(double value)
		{
			if (value >= 2958466.0 || value <= -657435.0)
			{
				throw new ArgumentException(Environment.GetResourceString("Not a legal OleAut date."));
			}
			long num = (long)(value * 86400000.0 + ((value >= 0.0) ? 0.5 : (-0.5)));
			if (num < 0L)
			{
				num -= num % 86400000L * 2L;
			}
			num += 59926435200000L;
			if (num < 0L || num >= 315537897600000L)
			{
				throw new ArgumentException(Environment.GetResourceString("OleAut date did not convert to a DateTime correctly."));
			}
			return num * 10000L;
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00038928 File Offset: 0x00036B28
		public override bool Equals(object value)
		{
			return value is DateTime && this.InternalTicks == ((DateTime)value).InternalTicks;
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00038955 File Offset: 0x00036B55
		public bool Equals(DateTime value)
		{
			return this.InternalTicks == value.InternalTicks;
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00038966 File Offset: 0x00036B66
		public static bool Equals(DateTime t1, DateTime t2)
		{
			return t1.InternalTicks == t2.InternalTicks;
		}

		// Token: 0x06000D13 RID: 3347 RVA: 0x00038978 File Offset: 0x00036B78
		public static DateTime FromBinary(long dateData)
		{
			if ((dateData & -9223372036854775808L) == 0L)
			{
				return DateTime.FromBinaryRaw(dateData);
			}
			long num = dateData & 4611686018427387903L;
			if (num > 4611685154427387904L)
			{
				num -= 4611686018427387904L;
			}
			bool flag = false;
			long num2;
			if (num < 0L)
			{
				num2 = TimeZoneInfo.GetLocalUtcOffset(DateTime.MinValue, TimeZoneInfoOptions.NoThrowOnInvalidTime).Ticks;
			}
			else if (num > 3155378975999999999L)
			{
				num2 = TimeZoneInfo.GetLocalUtcOffset(DateTime.MaxValue, TimeZoneInfoOptions.NoThrowOnInvalidTime).Ticks;
			}
			else
			{
				DateTime dateTime = new DateTime(num, DateTimeKind.Utc);
				bool flag2 = false;
				num2 = TimeZoneInfo.GetUtcOffsetFromUtc(dateTime, TimeZoneInfo.Local, out flag2, out flag).Ticks;
			}
			num += num2;
			if (num < 0L)
			{
				num += 864000000000L;
			}
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("The binary data must result in a DateTime with ticks between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."), "dateData");
			}
			return new DateTime(num, DateTimeKind.Local, flag);
		}

		// Token: 0x06000D14 RID: 3348 RVA: 0x00038A64 File Offset: 0x00036C64
		internal static DateTime FromBinaryRaw(long dateData)
		{
			long num = dateData & 4611686018427387903L;
			if (num < 0L || num > 3155378975999999999L)
			{
				throw new ArgumentException(Environment.GetResourceString("The binary data must result in a DateTime with ticks between DateTime.MinValue.Ticks and DateTime.MaxValue.Ticks."), "dateData");
			}
			return new DateTime((ulong)dateData);
		}

		// Token: 0x06000D15 RID: 3349 RVA: 0x00038AAC File Offset: 0x00036CAC
		public static DateTime FromFileTime(long fileTime)
		{
			return DateTime.FromFileTimeUtc(fileTime).ToLocalTime();
		}

		// Token: 0x06000D16 RID: 3350 RVA: 0x00038AC7 File Offset: 0x00036CC7
		public static DateTime FromFileTimeUtc(long fileTime)
		{
			if (fileTime < 0L || fileTime > 2650467743999999999L)
			{
				throw new ArgumentOutOfRangeException("fileTime", Environment.GetResourceString("Not a valid Win32 FileTime."));
			}
			return new DateTime(fileTime + 504911232000000000L, DateTimeKind.Utc);
		}

		// Token: 0x06000D17 RID: 3351 RVA: 0x00038B00 File Offset: 0x00036D00
		public static DateTime FromOADate(double d)
		{
			return new DateTime(DateTime.DoubleDateToTicks(d), DateTimeKind.Unspecified);
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x00038B0E File Offset: 0x00036D0E
		[SecurityCritical]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("ticks", this.InternalTicks);
			info.AddValue("dateData", this.dateData);
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x00038B40 File Offset: 0x00036D40
		public bool IsDaylightSavingTime()
		{
			return this.Kind != DateTimeKind.Utc && TimeZoneInfo.Local.IsDaylightSavingTime(this, TimeZoneInfoOptions.NoThrowOnInvalidTime);
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00038B5E File Offset: 0x00036D5E
		public static DateTime SpecifyKind(DateTime value, DateTimeKind kind)
		{
			return new DateTime(value.InternalTicks, kind);
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00038B70 File Offset: 0x00036D70
		public long ToBinary()
		{
			if (this.Kind == DateTimeKind.Local)
			{
				TimeSpan localUtcOffset = TimeZoneInfo.GetLocalUtcOffset(this, TimeZoneInfoOptions.NoThrowOnInvalidTime);
				long num = this.Ticks - localUtcOffset.Ticks;
				if (num < 0L)
				{
					num = 4611686018427387904L + num;
				}
				return num | long.MinValue;
			}
			return (long)this.dateData;
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00038BC5 File Offset: 0x00036DC5
		internal long ToBinaryRaw()
		{
			return (long)this.dateData;
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000D1D RID: 3357 RVA: 0x00038BCD File Offset: 0x00036DCD
		public DateTime Date
		{
			get
			{
				long internalTicks = this.InternalTicks;
				return new DateTime((ulong)((internalTicks - internalTicks % 864000000000L) | (long)this.InternalKind));
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00038BF0 File Offset: 0x00036DF0
		private int GetDatePart(int part)
		{
			int i = (int)(this.InternalTicks / 864000000000L);
			int num = i / 146097;
			i -= num * 146097;
			int num2 = i / 36524;
			if (num2 == 4)
			{
				num2 = 3;
			}
			i -= num2 * 36524;
			int num3 = i / 1461;
			i -= num3 * 1461;
			int num4 = i / 365;
			if (num4 == 4)
			{
				num4 = 3;
			}
			if (part == 0)
			{
				return num * 400 + num2 * 100 + num3 * 4 + num4 + 1;
			}
			i -= num4 * 365;
			if (part == 1)
			{
				return i + 1;
			}
			int[] array = ((num4 == 3 && (num3 != 24 || num2 == 3)) ? DateTime.DaysToMonth366 : DateTime.DaysToMonth365);
			int num5 = i >> 6;
			while (i >= array[num5])
			{
				num5++;
			}
			if (part == 2)
			{
				return num5;
			}
			return i - array[num5 - 1] + 1;
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000D1F RID: 3359 RVA: 0x00038CD3 File Offset: 0x00036ED3
		public int Day
		{
			get
			{
				return this.GetDatePart(3);
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00038CDC File Offset: 0x00036EDC
		public DayOfWeek DayOfWeek
		{
			get
			{
				return (DayOfWeek)((this.InternalTicks / 864000000000L + 1L) % 7L);
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000D21 RID: 3361 RVA: 0x00038CF5 File Offset: 0x00036EF5
		public int DayOfYear
		{
			get
			{
				return this.GetDatePart(1);
			}
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00038D00 File Offset: 0x00036F00
		public override int GetHashCode()
		{
			long internalTicks = this.InternalTicks;
			return (int)internalTicks ^ (int)(internalTicks >> 32);
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000D23 RID: 3363 RVA: 0x00038D1C File Offset: 0x00036F1C
		public int Hour
		{
			get
			{
				return (int)(this.InternalTicks / 36000000000L % 24L);
			}
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00038D33 File Offset: 0x00036F33
		internal bool IsAmbiguousDaylightSavingTime()
		{
			return this.InternalKind == 13835058055282163712UL;
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000D25 RID: 3365 RVA: 0x00038D48 File Offset: 0x00036F48
		public DateTimeKind Kind
		{
			get
			{
				ulong internalKind = this.InternalKind;
				if (internalKind == 0UL)
				{
					return DateTimeKind.Unspecified;
				}
				if (internalKind != 4611686018427387904UL)
				{
					return DateTimeKind.Local;
				}
				return DateTimeKind.Utc;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00038D72 File Offset: 0x00036F72
		public int Millisecond
		{
			get
			{
				return (int)(this.InternalTicks / 10000L % 1000L);
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00038D89 File Offset: 0x00036F89
		public int Minute
		{
			get
			{
				return (int)(this.InternalTicks / 600000000L % 60L);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00038D9D File Offset: 0x00036F9D
		public int Month
		{
			get
			{
				return this.GetDatePart(2);
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00038DA8 File Offset: 0x00036FA8
		public static DateTime Now
		{
			get
			{
				DateTime utcNow = DateTime.UtcNow;
				bool flag = false;
				long ticks = TimeZoneInfo.GetDateTimeNowUtcOffsetFromUtc(utcNow, out flag).Ticks;
				long num = utcNow.Ticks + ticks;
				if (num > 3155378975999999999L)
				{
					return new DateTime(3155378975999999999L, DateTimeKind.Local);
				}
				if (num < 0L)
				{
					return new DateTime(0L, DateTimeKind.Local);
				}
				return new DateTime(num, DateTimeKind.Local, flag);
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00038E0B File Offset: 0x0003700B
		public static DateTime UtcNow
		{
			[SecuritySafeCritical]
			get
			{
				return new DateTime((ulong)((DateTime.GetSystemTimeAsFileTime() + 504911232000000000L) | 4611686018427387904L));
			}
		}

		// Token: 0x06000D2B RID: 3371
		[SecurityCritical]
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern long GetSystemTimeAsFileTime();

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00038E2B File Offset: 0x0003702B
		public int Second
		{
			get
			{
				return (int)(this.InternalTicks / 10000000L % 60L);
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00038E3F File Offset: 0x0003703F
		public long Ticks
		{
			get
			{
				return this.InternalTicks;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00038E47 File Offset: 0x00037047
		public TimeSpan TimeOfDay
		{
			get
			{
				return new TimeSpan(this.InternalTicks % 864000000000L);
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00038E60 File Offset: 0x00037060
		public static DateTime Today
		{
			get
			{
				return DateTime.Now.Date;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00038E7A File Offset: 0x0003707A
		public int Year
		{
			get
			{
				return this.GetDatePart(0);
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00038E83 File Offset: 0x00037083
		public static bool IsLeapYear(int year)
		{
			if (year < 1 || year > 9999)
			{
				throw new ArgumentOutOfRangeException("year", Environment.GetResourceString("Year must be between 1 and 9999."));
			}
			return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00038EBF File Offset: 0x000370BF
		public static DateTime Parse(string s)
		{
			return DateTimeParse.Parse(s, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None);
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00038ECD File Offset: 0x000370CD
		public static DateTime Parse(string s, IFormatProvider provider)
		{
			return DateTimeParse.Parse(s, DateTimeFormatInfo.GetInstance(provider), DateTimeStyles.None);
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00038EDC File Offset: 0x000370DC
		public static DateTime Parse(string s, IFormatProvider provider, DateTimeStyles styles)
		{
			DateTimeFormatInfo.ValidateStyles(styles, "styles");
			return DateTimeParse.Parse(s, DateTimeFormatInfo.GetInstance(provider), styles);
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00038EF6 File Offset: 0x000370F6
		public static DateTime ParseExact(string s, string format, IFormatProvider provider)
		{
			return DateTimeParse.ParseExact(s, format, DateTimeFormatInfo.GetInstance(provider), DateTimeStyles.None);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00038F06 File Offset: 0x00037106
		public static DateTime ParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style)
		{
			DateTimeFormatInfo.ValidateStyles(style, "style");
			return DateTimeParse.ParseExact(s, format, DateTimeFormatInfo.GetInstance(provider), style);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00038F21 File Offset: 0x00037121
		public static DateTime ParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style)
		{
			DateTimeFormatInfo.ValidateStyles(style, "style");
			return DateTimeParse.ParseExactMultiple(s, formats, DateTimeFormatInfo.GetInstance(provider), style);
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00038F3C File Offset: 0x0003713C
		public TimeSpan Subtract(DateTime value)
		{
			return new TimeSpan(this.InternalTicks - value.InternalTicks);
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00038F54 File Offset: 0x00037154
		public DateTime Subtract(TimeSpan value)
		{
			long internalTicks = this.InternalTicks;
			long ticks = value._ticks;
			if (internalTicks < ticks || internalTicks - 3155378975999999999L > ticks)
			{
				throw new ArgumentOutOfRangeException("value", Environment.GetResourceString("The added or subtracted value results in an un-representable DateTime."));
			}
			return new DateTime((ulong)((internalTicks - ticks) | (long)this.InternalKind));
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00038FA8 File Offset: 0x000371A8
		private static double TicksToOADate(long value)
		{
			if (value == 0L)
			{
				return 0.0;
			}
			if (value < 864000000000L)
			{
				value += 599264352000000000L;
			}
			if (value < 31241376000000000L)
			{
				throw new OverflowException(Environment.GetResourceString("Not a legal OleAut date."));
			}
			long num = (value - 599264352000000000L) / 10000L;
			if (num < 0L)
			{
				long num2 = num % 86400000L;
				if (num2 != 0L)
				{
					num -= (86400000L + num2) * 2L;
				}
			}
			return (double)num / 86400000.0;
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00039035 File Offset: 0x00037235
		public double ToOADate()
		{
			return DateTime.TicksToOADate(this.InternalTicks);
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00039044 File Offset: 0x00037244
		public long ToFileTime()
		{
			return this.ToUniversalTime().ToFileTimeUtc();
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x00039060 File Offset: 0x00037260
		public long ToFileTimeUtc()
		{
			long num = (((this.InternalKind & 9223372036854775808UL) != 0UL) ? this.ToUniversalTime().InternalTicks : this.InternalTicks) - 504911232000000000L;
			if (num < 0L)
			{
				throw new ArgumentOutOfRangeException(null, Environment.GetResourceString("Not a valid Win32 FileTime."));
			}
			return num;
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x000390B5 File Offset: 0x000372B5
		public DateTime ToLocalTime()
		{
			return this.ToLocalTime(false);
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x000390C0 File Offset: 0x000372C0
		internal DateTime ToLocalTime(bool throwOnOverflow)
		{
			if (this.Kind == DateTimeKind.Local)
			{
				return this;
			}
			bool flag = false;
			bool flag2 = false;
			long ticks = TimeZoneInfo.GetUtcOffsetFromUtc(this, TimeZoneInfo.Local, out flag, out flag2).Ticks;
			long num = this.Ticks + ticks;
			if (num > 3155378975999999999L)
			{
				if (throwOnOverflow)
				{
					throw new ArgumentException(Environment.GetResourceString("Specified argument was out of the range of valid values."));
				}
				return new DateTime(3155378975999999999L, DateTimeKind.Local);
			}
			else
			{
				if (num >= 0L)
				{
					return new DateTime(num, DateTimeKind.Local, flag2);
				}
				if (throwOnOverflow)
				{
					throw new ArgumentException(Environment.GetResourceString("Specified argument was out of the range of valid values."));
				}
				return new DateTime(0L, DateTimeKind.Local);
			}
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00039160 File Offset: 0x00037360
		public string ToLongDateString()
		{
			return DateTimeFormat.Format(this, "D", DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00039177 File Offset: 0x00037377
		public string ToLongTimeString()
		{
			return DateTimeFormat.Format(this, "T", DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0003918E File Offset: 0x0003738E
		public string ToShortDateString()
		{
			return DateTimeFormat.Format(this, "d", DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x000391A5 File Offset: 0x000373A5
		public string ToShortTimeString()
		{
			return DateTimeFormat.Format(this, "t", DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x000391BC File Offset: 0x000373BC
		public override string ToString()
		{
			return DateTimeFormat.Format(this, null, DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x000391CF File Offset: 0x000373CF
		public string ToString(string format)
		{
			return DateTimeFormat.Format(this, format, DateTimeFormatInfo.CurrentInfo);
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x000391E2 File Offset: 0x000373E2
		public string ToString(IFormatProvider provider)
		{
			return DateTimeFormat.Format(this, null, DateTimeFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x000391F6 File Offset: 0x000373F6
		public string ToString(string format, IFormatProvider provider)
		{
			return DateTimeFormat.Format(this, format, DateTimeFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0003920A File Offset: 0x0003740A
		public DateTime ToUniversalTime()
		{
			return TimeZoneInfo.ConvertTimeToUtc(this, TimeZoneInfoOptions.NoThrowOnInvalidTime);
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00039218 File Offset: 0x00037418
		public static bool TryParse(string s, out DateTime result)
		{
			return DateTimeParse.TryParse(s, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out result);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00039227 File Offset: 0x00037427
		public static bool TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
		{
			DateTimeFormatInfo.ValidateStyles(styles, "styles");
			return DateTimeParse.TryParse(s, DateTimeFormatInfo.GetInstance(provider), styles, out result);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00039242 File Offset: 0x00037442
		public static bool TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles style, out DateTime result)
		{
			DateTimeFormatInfo.ValidateStyles(style, "style");
			return DateTimeParse.TryParseExact(s, format, DateTimeFormatInfo.GetInstance(provider), style, out result);
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0003925F File Offset: 0x0003745F
		public static bool TryParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles style, out DateTime result)
		{
			DateTimeFormatInfo.ValidateStyles(style, "style");
			return DateTimeParse.TryParseExactMultiple(s, formats, DateTimeFormatInfo.GetInstance(provider), style, out result);
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0003927C File Offset: 0x0003747C
		public static DateTime operator +(DateTime d, TimeSpan t)
		{
			long internalTicks = d.InternalTicks;
			long ticks = t._ticks;
			if (ticks > 3155378975999999999L - internalTicks || ticks < 0L - internalTicks)
			{
				throw new ArgumentOutOfRangeException("t", Environment.GetResourceString("The added or subtracted value results in an un-representable DateTime."));
			}
			return new DateTime((ulong)((internalTicks + ticks) | (long)d.InternalKind));
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000392D4 File Offset: 0x000374D4
		public static DateTime operator -(DateTime d, TimeSpan t)
		{
			long internalTicks = d.InternalTicks;
			long ticks = t._ticks;
			if (internalTicks < ticks || internalTicks - 3155378975999999999L > ticks)
			{
				throw new ArgumentOutOfRangeException("t", Environment.GetResourceString("The added or subtracted value results in an un-representable DateTime."));
			}
			return new DateTime((ulong)((internalTicks - ticks) | (long)d.InternalKind));
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x00039327 File Offset: 0x00037527
		public static TimeSpan operator -(DateTime d1, DateTime d2)
		{
			return new TimeSpan(d1.InternalTicks - d2.InternalTicks);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00038966 File Offset: 0x00036B66
		public static bool operator ==(DateTime d1, DateTime d2)
		{
			return d1.InternalTicks == d2.InternalTicks;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0003933D File Offset: 0x0003753D
		public static bool operator !=(DateTime d1, DateTime d2)
		{
			return d1.InternalTicks != d2.InternalTicks;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00039352 File Offset: 0x00037552
		public static bool operator <(DateTime t1, DateTime t2)
		{
			return t1.InternalTicks < t2.InternalTicks;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00039364 File Offset: 0x00037564
		public static bool operator <=(DateTime t1, DateTime t2)
		{
			return t1.InternalTicks <= t2.InternalTicks;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00039379 File Offset: 0x00037579
		public static bool operator >(DateTime t1, DateTime t2)
		{
			return t1.InternalTicks > t2.InternalTicks;
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0003938B File Offset: 0x0003758B
		public static bool operator >=(DateTime t1, DateTime t2)
		{
			return t1.InternalTicks >= t2.InternalTicks;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x000393A0 File Offset: 0x000375A0
		public string[] GetDateTimeFormats()
		{
			return this.GetDateTimeFormats(CultureInfo.CurrentCulture);
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x000393AD File Offset: 0x000375AD
		public string[] GetDateTimeFormats(IFormatProvider provider)
		{
			return DateTimeFormat.GetAllDateTimes(this, DateTimeFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x000393C0 File Offset: 0x000375C0
		public string[] GetDateTimeFormats(char format)
		{
			return this.GetDateTimeFormats(format, CultureInfo.CurrentCulture);
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000393CE File Offset: 0x000375CE
		public string[] GetDateTimeFormats(char format, IFormatProvider provider)
		{
			return DateTimeFormat.GetAllDateTimes(this, format, DateTimeFormatInfo.GetInstance(provider));
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000393E2 File Offset: 0x000375E2
		public TypeCode GetTypeCode()
		{
			return TypeCode.DateTime;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x000393E6 File Offset: 0x000375E6
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Boolean" }));
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0003940D File Offset: 0x0003760D
		char IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Char" }));
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00039434 File Offset: 0x00037634
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "SByte" }));
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0003945B File Offset: 0x0003765B
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Byte" }));
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00039482 File Offset: 0x00037682
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Int16" }));
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x000394A9 File Offset: 0x000376A9
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "UInt16" }));
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x000394D0 File Offset: 0x000376D0
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Int32" }));
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x000394F7 File Offset: 0x000376F7
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "UInt32" }));
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0003951E File Offset: 0x0003771E
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Int64" }));
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00039545 File Offset: 0x00037745
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "UInt64" }));
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0003956C File Offset: 0x0003776C
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Single" }));
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00039593 File Offset: 0x00037793
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Double" }));
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000395BA File Offset: 0x000377BA
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			throw new InvalidCastException(Environment.GetResourceString("Invalid cast from '{0}' to '{1}'.", new object[] { "DateTime", "Decimal" }));
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x000395E1 File Offset: 0x000377E1
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x000395E9 File Offset: 0x000377E9
		object IConvertible.ToType(Type type, IFormatProvider provider)
		{
			return Convert.DefaultToType(this, type, provider);
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00039600 File Offset: 0x00037800
		internal static bool TryCreate(int year, int month, int day, int hour, int minute, int second, int millisecond, out DateTime result)
		{
			result = DateTime.MinValue;
			if (year < 1 || year > 9999 || month < 1 || month > 12)
			{
				return false;
			}
			int[] array = (DateTime.IsLeapYear(year) ? DateTime.DaysToMonth366 : DateTime.DaysToMonth365);
			if (day < 1 || day > array[month] - array[month - 1])
			{
				return false;
			}
			if (hour < 0 || hour >= 24 || minute < 0 || minute >= 60 || second < 0 || second >= 60)
			{
				return false;
			}
			if (millisecond < 0 || millisecond >= 1000)
			{
				return false;
			}
			long num = DateTime.DateToTicks(year, month, day) + DateTime.TimeToTicks(hour, minute, second);
			num += (long)millisecond * 10000L;
			if (num < 0L || num > 3155378975999999999L)
			{
				return false;
			}
			result = new DateTime(num, DateTimeKind.Unspecified);
			return true;
		}

		// Token: 0x0400088B RID: 2187
		private const long TicksPerMillisecond = 10000L;

		// Token: 0x0400088C RID: 2188
		private const long TicksPerSecond = 10000000L;

		// Token: 0x0400088D RID: 2189
		private const long TicksPerMinute = 600000000L;

		// Token: 0x0400088E RID: 2190
		private const long TicksPerHour = 36000000000L;

		// Token: 0x0400088F RID: 2191
		private const long TicksPerDay = 864000000000L;

		// Token: 0x04000890 RID: 2192
		private const int MillisPerSecond = 1000;

		// Token: 0x04000891 RID: 2193
		private const int MillisPerMinute = 60000;

		// Token: 0x04000892 RID: 2194
		private const int MillisPerHour = 3600000;

		// Token: 0x04000893 RID: 2195
		private const int MillisPerDay = 86400000;

		// Token: 0x04000894 RID: 2196
		private const int DaysPerYear = 365;

		// Token: 0x04000895 RID: 2197
		private const int DaysPer4Years = 1461;

		// Token: 0x04000896 RID: 2198
		private const int DaysPer100Years = 36524;

		// Token: 0x04000897 RID: 2199
		private const int DaysPer400Years = 146097;

		// Token: 0x04000898 RID: 2200
		private const int DaysTo1601 = 584388;

		// Token: 0x04000899 RID: 2201
		private const int DaysTo1899 = 693593;

		// Token: 0x0400089A RID: 2202
		internal const int DaysTo1970 = 719162;

		// Token: 0x0400089B RID: 2203
		private const int DaysTo10000 = 3652059;

		// Token: 0x0400089C RID: 2204
		internal const long MinTicks = 0L;

		// Token: 0x0400089D RID: 2205
		internal const long MaxTicks = 3155378975999999999L;

		// Token: 0x0400089E RID: 2206
		private const long MaxMillis = 315537897600000L;

		// Token: 0x0400089F RID: 2207
		private const long FileTimeOffset = 504911232000000000L;

		// Token: 0x040008A0 RID: 2208
		private const long DoubleDateOffset = 599264352000000000L;

		// Token: 0x040008A1 RID: 2209
		private const long OADateMinAsTicks = 31241376000000000L;

		// Token: 0x040008A2 RID: 2210
		private const double OADateMinAsDouble = -657435.0;

		// Token: 0x040008A3 RID: 2211
		private const double OADateMaxAsDouble = 2958466.0;

		// Token: 0x040008A4 RID: 2212
		private const int DatePartYear = 0;

		// Token: 0x040008A5 RID: 2213
		private const int DatePartDayOfYear = 1;

		// Token: 0x040008A6 RID: 2214
		private const int DatePartMonth = 2;

		// Token: 0x040008A7 RID: 2215
		private const int DatePartDay = 3;

		// Token: 0x040008A8 RID: 2216
		private static readonly int[] DaysToMonth365 = new int[]
		{
			0, 31, 59, 90, 120, 151, 181, 212, 243, 273,
			304, 334, 365
		};

		// Token: 0x040008A9 RID: 2217
		private static readonly int[] DaysToMonth366 = new int[]
		{
			0, 31, 60, 91, 121, 152, 182, 213, 244, 274,
			305, 335, 366
		};

		// Token: 0x040008AA RID: 2218
		public static readonly DateTime MinValue = new DateTime(0L, DateTimeKind.Unspecified);

		// Token: 0x040008AB RID: 2219
		public static readonly DateTime MaxValue = new DateTime(3155378975999999999L, DateTimeKind.Unspecified);

		// Token: 0x040008AC RID: 2220
		private const ulong TicksMask = 4611686018427387903UL;

		// Token: 0x040008AD RID: 2221
		private const ulong FlagsMask = 13835058055282163712UL;

		// Token: 0x040008AE RID: 2222
		private const ulong LocalMask = 9223372036854775808UL;

		// Token: 0x040008AF RID: 2223
		private const long TicksCeiling = 4611686018427387904L;

		// Token: 0x040008B0 RID: 2224
		private const ulong KindUnspecified = 0UL;

		// Token: 0x040008B1 RID: 2225
		private const ulong KindUtc = 4611686018427387904UL;

		// Token: 0x040008B2 RID: 2226
		private const ulong KindLocal = 9223372036854775808UL;

		// Token: 0x040008B3 RID: 2227
		private const ulong KindLocalAmbiguousDst = 13835058055282163712UL;

		// Token: 0x040008B4 RID: 2228
		private const int KindShift = 62;

		// Token: 0x040008B5 RID: 2229
		private const string TicksField = "ticks";

		// Token: 0x040008B6 RID: 2230
		private const string DateDataField = "dateData";

		// Token: 0x040008B7 RID: 2231
		private ulong dateData;
	}
}
