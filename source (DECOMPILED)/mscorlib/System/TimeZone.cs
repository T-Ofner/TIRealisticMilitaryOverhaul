using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200023A RID: 570
	[ComVisible(true)]
	[Serializable]
	public abstract class TimeZone
	{
		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00066F08 File Offset: 0x00065108
		public static TimeZone CurrentTimeZone
		{
			get
			{
				long ticks = DateTime.UtcNow.Ticks;
				TimeZone timeZone = TimeZone.currentTimeZone;
				object obj = TimeZone.tz_lock;
				lock (obj)
				{
					if (timeZone == null || Math.Abs(ticks - TimeZone.timezone_check) > 600000000L)
					{
						timeZone = new CurrentSystemTimeZone();
						TimeZone.timezone_check = ticks;
						TimeZone.currentTimeZone = timeZone;
					}
				}
				return timeZone;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001B1E RID: 6942
		public abstract string DaylightName { get; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001B1F RID: 6943
		public abstract string StandardName { get; }

		// Token: 0x06001B20 RID: 6944
		public abstract DaylightTime GetDaylightChanges(int year);

		// Token: 0x06001B21 RID: 6945
		public abstract TimeSpan GetUtcOffset(DateTime time);

		// Token: 0x06001B22 RID: 6946 RVA: 0x00066F84 File Offset: 0x00065184
		public virtual bool IsDaylightSavingTime(DateTime time)
		{
			return TimeZone.IsDaylightSavingTime(time, this.GetDaylightChanges(time.Year));
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00066F9C File Offset: 0x0006519C
		public static bool IsDaylightSavingTime(DateTime time, DaylightTime daylightTimes)
		{
			if (daylightTimes == null)
			{
				throw new ArgumentNullException("daylightTimes");
			}
			if (daylightTimes.Start.Ticks == daylightTimes.End.Ticks)
			{
				return false;
			}
			if (daylightTimes.Start.Ticks < daylightTimes.End.Ticks)
			{
				if (daylightTimes.Start.Ticks < time.Ticks && daylightTimes.End.Ticks > time.Ticks)
				{
					return true;
				}
			}
			else if (time.Year == daylightTimes.Start.Year && time.Year == daylightTimes.End.Year && (time.Ticks < daylightTimes.End.Ticks || time.Ticks > daylightTimes.Start.Ticks))
			{
				return true;
			}
			return false;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00067084 File Offset: 0x00065284
		public virtual DateTime ToLocalTime(DateTime time)
		{
			if (time.Kind == DateTimeKind.Local)
			{
				return time;
			}
			TimeSpan utcOffset = this.GetUtcOffset(new DateTime(time.Ticks));
			if (utcOffset.Ticks > 0L)
			{
				if (DateTime.MaxValue - utcOffset < time)
				{
					return DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Local);
				}
			}
			else if (utcOffset.Ticks < 0L && time.Ticks + utcOffset.Ticks < DateTime.MinValue.Ticks)
			{
				return DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Local);
			}
			return DateTime.SpecifyKind(time.Add(utcOffset), DateTimeKind.Local);
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x00067120 File Offset: 0x00065320
		public virtual DateTime ToUniversalTime(DateTime time)
		{
			if (time.Kind == DateTimeKind.Utc)
			{
				return time;
			}
			TimeSpan utcOffset = this.GetUtcOffset(time);
			if (utcOffset.Ticks < 0L)
			{
				if (DateTime.MaxValue + utcOffset < time)
				{
					return DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc);
				}
			}
			else if (utcOffset.Ticks > 0L && DateTime.MinValue + utcOffset > time)
			{
				return DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
			}
			return DateTime.SpecifyKind(new DateTime(time.Ticks - utcOffset.Ticks), DateTimeKind.Utc);
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x000671AF File Offset: 0x000653AF
		internal static void ClearCachedData()
		{
			TimeZone.currentTimeZone = null;
		}

		// Token: 0x04000F3B RID: 3899
		private static TimeZone currentTimeZone;

		// Token: 0x04000F3C RID: 3900
		[NonSerialized]
		private static object tz_lock = new object();

		// Token: 0x04000F3D RID: 3901
		[NonSerialized]
		private static long timezone_check;
	}
}
