using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200018B RID: 395
	[ComVisible(true)]
	public interface IFormattable
	{
		// Token: 0x060010A7 RID: 4263
		string ToString(string format, IFormatProvider formatProvider);
	}
}
