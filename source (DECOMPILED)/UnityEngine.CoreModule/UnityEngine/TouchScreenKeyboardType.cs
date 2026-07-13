using System;

namespace UnityEngine
{
	// Token: 0x02000232 RID: 562
	public enum TouchScreenKeyboardType
	{
		// Token: 0x040007E4 RID: 2020
		Default,
		// Token: 0x040007E5 RID: 2021
		ASCIICapable,
		// Token: 0x040007E6 RID: 2022
		NumbersAndPunctuation,
		// Token: 0x040007E7 RID: 2023
		URL,
		// Token: 0x040007E8 RID: 2024
		NumberPad,
		// Token: 0x040007E9 RID: 2025
		PhonePad,
		// Token: 0x040007EA RID: 2026
		NamePhonePad,
		// Token: 0x040007EB RID: 2027
		EmailAddress,
		// Token: 0x040007EC RID: 2028
		[Obsolete("Wii U is no longer supported as of Unity 2018.1.")]
		NintendoNetworkAccount,
		// Token: 0x040007ED RID: 2029
		Social,
		// Token: 0x040007EE RID: 2030
		Search,
		// Token: 0x040007EF RID: 2031
		DecimalPad,
		// Token: 0x040007F0 RID: 2032
		OneTimeCode
	}
}
