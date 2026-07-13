using System;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B12 RID: 2834
	[Flags]
	public enum EventManifestOptions
	{
		// Token: 0x040032B9 RID: 12985
		None = 0,
		// Token: 0x040032BA RID: 12986
		Strict = 1,
		// Token: 0x040032BB RID: 12987
		AllCultures = 2,
		// Token: 0x040032BC RID: 12988
		OnlyIfNeededForRegistration = 4,
		// Token: 0x040032BD RID: 12989
		AllowEventSourceOverride = 8
	}
}
