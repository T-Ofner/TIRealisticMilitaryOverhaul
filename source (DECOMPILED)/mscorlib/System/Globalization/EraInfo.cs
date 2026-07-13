using System;
using System.Runtime.Serialization;

namespace System.Globalization
{
	// Token: 0x02000410 RID: 1040
	[Serializable]
	internal class EraInfo
	{
		// Token: 0x0600317E RID: 12670 RVA: 0x000B2450 File Offset: 0x000B0650
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear)
		{
			this.era = era;
			this.yearOffset = yearOffset;
			this.minEraYear = minEraYear;
			this.maxEraYear = maxEraYear;
			this.ticks = new DateTime(startYear, startMonth, startDay).Ticks;
		}

		// Token: 0x0600317F RID: 12671 RVA: 0x000B249C File Offset: 0x000B069C
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName)
		{
			this.era = era;
			this.yearOffset = yearOffset;
			this.minEraYear = minEraYear;
			this.maxEraYear = maxEraYear;
			this.ticks = new DateTime(startYear, startMonth, startDay).Ticks;
			this.eraName = eraName;
			this.abbrevEraName = abbrevEraName;
			this.englishEraName = englishEraName;
		}

		// Token: 0x04001A10 RID: 6672
		internal int era;

		// Token: 0x04001A11 RID: 6673
		internal long ticks;

		// Token: 0x04001A12 RID: 6674
		internal int yearOffset;

		// Token: 0x04001A13 RID: 6675
		internal int minEraYear;

		// Token: 0x04001A14 RID: 6676
		internal int maxEraYear;

		// Token: 0x04001A15 RID: 6677
		[OptionalField(VersionAdded = 4)]
		internal string eraName;

		// Token: 0x04001A16 RID: 6678
		[OptionalField(VersionAdded = 4)]
		internal string abbrevEraName;

		// Token: 0x04001A17 RID: 6679
		[OptionalField(VersionAdded = 4)]
		internal string englishEraName;
	}
}
