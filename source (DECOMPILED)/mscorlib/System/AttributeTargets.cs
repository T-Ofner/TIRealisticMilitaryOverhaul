using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200012F RID: 303
	[Flags]
	[ComVisible(true)]
	[Serializable]
	public enum AttributeTargets
	{
		// Token: 0x040007A7 RID: 1959
		Assembly = 1,
		// Token: 0x040007A8 RID: 1960
		Module = 2,
		// Token: 0x040007A9 RID: 1961
		Class = 4,
		// Token: 0x040007AA RID: 1962
		Struct = 8,
		// Token: 0x040007AB RID: 1963
		Enum = 16,
		// Token: 0x040007AC RID: 1964
		Constructor = 32,
		// Token: 0x040007AD RID: 1965
		Method = 64,
		// Token: 0x040007AE RID: 1966
		Property = 128,
		// Token: 0x040007AF RID: 1967
		Field = 256,
		// Token: 0x040007B0 RID: 1968
		Event = 512,
		// Token: 0x040007B1 RID: 1969
		Interface = 1024,
		// Token: 0x040007B2 RID: 1970
		Parameter = 2048,
		// Token: 0x040007B3 RID: 1971
		Delegate = 4096,
		// Token: 0x040007B4 RID: 1972
		ReturnValue = 8192,
		// Token: 0x040007B5 RID: 1973
		GenericParameter = 16384,
		// Token: 0x040007B6 RID: 1974
		All = 32767
	}
}
