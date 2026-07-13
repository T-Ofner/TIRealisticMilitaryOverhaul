using System;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x0200018A RID: 394
	[ComVisible(true)]
	public interface IFormatProvider
	{
		// Token: 0x060010A6 RID: 4262
		object GetFormat(Type formatType);
	}
}
