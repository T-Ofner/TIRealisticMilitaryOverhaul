using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System
{
	// Token: 0x020001DC RID: 476
	[TypeForwardedFrom("System.Core, Version=3.5.0.0, Culture=Neutral, PublicKeyToken=b77a5c561934e089")]
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	[Serializable]
	public class TimeZoneNotFoundException : Exception
	{
		// Token: 0x0600151D RID: 5405 RVA: 0x00047B84 File Offset: 0x00045D84
		public TimeZoneNotFoundException(string message)
			: base(message)
		{
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00047B8D File Offset: 0x00045D8D
		public TimeZoneNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x000325DC File Offset: 0x000307DC
		protected TimeZoneNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00047B97 File Offset: 0x00045D97
		public TimeZoneNotFoundException()
		{
		}
	}
}
