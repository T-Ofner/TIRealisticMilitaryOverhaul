using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B1D RID: 2845
	[Flags]
	public enum EventKeywords : long
	{
		// Token: 0x040032F7 RID: 13047
		None = 0L,
		// Token: 0x040032F8 RID: 13048
		All = -1L,
		// Token: 0x040032F9 RID: 13049
		MicrosoftTelemetry = 562949953421312L,
		// Token: 0x040032FA RID: 13050
		WdiContext = 562949953421312L,
		// Token: 0x040032FB RID: 13051
		WdiDiagnostic = 1125899906842624L,
		// Token: 0x040032FC RID: 13052
		Sqm = 2251799813685248L,
		// Token: 0x040032FD RID: 13053
		AuditFailure = 4503599627370496L,
		// Token: 0x040032FE RID: 13054
		AuditSuccess = 9007199254740992L,
		// Token: 0x040032FF RID: 13055
		CorrelationHint = 4503599627370496L,
		// Token: 0x04003300 RID: 13056
		EventLogClassic = 36028797018963968L
	}
}
