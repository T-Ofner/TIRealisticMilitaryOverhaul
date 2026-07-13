using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x02000478 RID: 1144
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class LockRecursionException : Exception
	{
		// Token: 0x06003618 RID: 13848 RVA: 0x00047B97 File Offset: 0x00045D97
		public LockRecursionException()
		{
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00047B84 File Offset: 0x00045D84
		public LockRecursionException(string message)
			: base(message)
		{
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000325DC File Offset: 0x000307DC
		protected LockRecursionException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x00047B8D File Offset: 0x00045D8D
		public LockRecursionException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
