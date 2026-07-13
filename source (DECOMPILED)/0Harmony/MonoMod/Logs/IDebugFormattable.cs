using System;

namespace MonoMod.Logs
{
	// Token: 0x020007F9 RID: 2041
	internal interface IDebugFormattable
	{
		// Token: 0x060026C3 RID: 9923
		bool TryFormatInto(global::System.Span<char> span, out int wrote);
	}
}
