using System;

namespace Zenject
{
	// Token: 0x02000091 RID: 145
	public class PoolExceededFixedSizeException : Exception
	{
		// Token: 0x0600034B RID: 843 RVA: 0x00009269 File Offset: 0x00007469
		public PoolExceededFixedSizeException(string errorMessage)
			: base(errorMessage)
		{
		}
	}
}
