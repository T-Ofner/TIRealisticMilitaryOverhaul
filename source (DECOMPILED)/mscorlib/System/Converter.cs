using System;

namespace System
{
	// Token: 0x0200011E RID: 286
	// (Invoke) Token: 0x06000A05 RID: 2565
	public delegate TOutput Converter<in TInput, out TOutput>(TInput input);
}
