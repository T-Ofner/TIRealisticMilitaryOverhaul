using System;
using System.Diagnostics;

namespace Zenject
{
	// Token: 0x02000175 RID: 373
	[DebuggerStepThrough]
	public class ZenjectException : Exception
	{
		// Token: 0x06000796 RID: 1942 RVA: 0x0001460B File Offset: 0x0001280B
		public ZenjectException(string message)
			: base(message)
		{
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00014614 File Offset: 0x00012814
		public ZenjectException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
