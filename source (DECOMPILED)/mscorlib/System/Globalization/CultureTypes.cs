using System;
using System.Runtime.InteropServices;

namespace System.Globalization
{
	// Token: 0x02000401 RID: 1025
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum CultureTypes
	{
		// Token: 0x04001941 RID: 6465
		NeutralCultures = 1,
		// Token: 0x04001942 RID: 6466
		SpecificCultures = 2,
		// Token: 0x04001943 RID: 6467
		InstalledWin32Cultures = 4,
		// Token: 0x04001944 RID: 6468
		AllCultures = 7,
		// Token: 0x04001945 RID: 6469
		UserCustomCulture = 8,
		// Token: 0x04001946 RID: 6470
		ReplacementCultures = 16,
		// Token: 0x04001947 RID: 6471
		[Obsolete("This value has been deprecated.  Please use other values in CultureTypes.")]
		WindowsOnlyCultures = 32,
		// Token: 0x04001948 RID: 6472
		[Obsolete("This value has been deprecated.  Please use other values in CultureTypes.")]
		FrameworkCultures = 64
	}
}
