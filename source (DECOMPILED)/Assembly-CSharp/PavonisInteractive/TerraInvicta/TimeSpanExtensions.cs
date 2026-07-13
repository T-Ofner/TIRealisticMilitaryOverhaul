using System;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F2 RID: 2034
	public static class TimeSpanExtensions
	{
		// Token: 0x060049B7 RID: 18871 RVA: 0x001EDF6C File Offset: 0x001EC16C
		public static TimeSpan Seconds(this int value)
		{
			return TimeSpan.FromSeconds((double)value);
		}

		// Token: 0x060049B8 RID: 18872 RVA: 0x001EDF75 File Offset: 0x001EC175
		public static TimeSpan Minutes(this int value)
		{
			return TimeSpan.FromMinutes((double)value);
		}

		// Token: 0x060049B9 RID: 18873 RVA: 0x001EDF7E File Offset: 0x001EC17E
		public static TimeSpan Hours(this int value)
		{
			return TimeSpan.FromHours((double)value);
		}

		// Token: 0x060049BA RID: 18874 RVA: 0x001EDF87 File Offset: 0x001EC187
		public static TimeSpan Days(this int value)
		{
			return TimeSpan.FromDays((double)value);
		}

		// Token: 0x060049BB RID: 18875 RVA: 0x001EDF90 File Offset: 0x001EC190
		public static TimeSpan Seconds(this double value)
		{
			return TimeSpan.FromSeconds(value);
		}

		// Token: 0x060049BC RID: 18876 RVA: 0x001EDF98 File Offset: 0x001EC198
		public static TimeSpan Minutes(this double value)
		{
			return TimeSpan.FromMinutes(value);
		}

		// Token: 0x060049BD RID: 18877 RVA: 0x001EDFA0 File Offset: 0x001EC1A0
		public static TimeSpan Hours(this double value)
		{
			return TimeSpan.FromHours(value);
		}

		// Token: 0x060049BE RID: 18878 RVA: 0x001EDFA8 File Offset: 0x001EC1A8
		public static TimeSpan Days(this double value)
		{
			return TimeSpan.FromDays(value);
		}
	}
}
