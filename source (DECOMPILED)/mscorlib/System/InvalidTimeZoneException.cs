using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System
{
	// Token: 0x02000195 RID: 405
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class InvalidTimeZoneException : Exception
	{
		// Token: 0x06001121 RID: 4385 RVA: 0x00047B84 File Offset: 0x00045D84
		public InvalidTimeZoneException(string message)
			: base(message)
		{
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00047B8D File Offset: 0x00045D8D
		public InvalidTimeZoneException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x000325DC File Offset: 0x000307DC
		protected InvalidTimeZoneException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00047B97 File Offset: 0x00045D97
		public InvalidTimeZoneException()
		{
		}
	}
}
