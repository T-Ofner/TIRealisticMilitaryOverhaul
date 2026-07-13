using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x02000187 RID: 391
	[ComVisible(true)]
	public interface ICustomFormatter
	{
		// Token: 0x060010A3 RID: 4259
		string Format(string format, object arg, IFormatProvider formatProvider);
	}
}
