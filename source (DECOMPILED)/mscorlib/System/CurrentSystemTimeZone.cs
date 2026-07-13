using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x0200023B RID: 571
	[Serializable]
	internal class CurrentSystemTimeZone : TimeZone
	{
		// Token: 0x06001B28 RID: 6952 RVA: 0x000671C3 File Offset: 0x000653C3
		internal CurrentSystemTimeZone()
		{
			this.LocalTimeZone = TimeZoneInfo.Local;
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001B29 RID: 6953 RVA: 0x000671D6 File Offset: 0x000653D6
		public override string DaylightName
		{
			get
			{
				return this.LocalTimeZone.DaylightName;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x000671E3 File Offset: 0x000653E3
		public override string StandardName
		{
			get
			{
				return this.LocalTimeZone.StandardName;
			}
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000671F0 File Offset: 0x000653F0
		public override DaylightTime GetDaylightChanges(int year)
		{
			return this.LocalTimeZone.GetDaylightChanges(year);
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000671FE File Offset: 0x000653FE
		public override TimeSpan GetUtcOffset(DateTime dateTime)
		{
			if (dateTime.Kind == DateTimeKind.Utc)
			{
				return TimeSpan.Zero;
			}
			return this.LocalTimeZone.GetUtcOffset(dateTime);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x0006721C File Offset: 0x0006541C
		public override bool IsDaylightSavingTime(DateTime dateTime)
		{
			return dateTime.Kind != DateTimeKind.Utc && this.LocalTimeZone.IsDaylightSavingTime(dateTime);
		}

		// Token: 0x06001B2E RID: 6958
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern bool GetTimeZoneData(int year, out long[] data, out string[] names, out bool daylight_inverted);

		// Token: 0x04000F3E RID: 3902
		private readonly TimeZoneInfo LocalTimeZone;
	}
}
