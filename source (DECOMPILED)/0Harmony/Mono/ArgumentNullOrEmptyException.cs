using System;

namespace Mono
{
	// Token: 0x020001BD RID: 445
	internal class ArgumentNullOrEmptyException : ArgumentException
	{
		// Token: 0x06000787 RID: 1927 RVA: 0x0001898B File Offset: 0x00016B8B
		public ArgumentNullOrEmptyException(string paramName)
			: base("Argument null or empty", paramName)
		{
		}
	}
}
