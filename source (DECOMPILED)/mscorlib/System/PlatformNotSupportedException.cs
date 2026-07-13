using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001B0 RID: 432
	[ComVisible(true)]
	[Serializable]
	public class PlatformNotSupportedException : NotSupportedException
	{
		// Token: 0x06001208 RID: 4616 RVA: 0x00049A1C File Offset: 0x00047C1C
		public PlatformNotSupportedException()
			: base(Environment.GetResourceString("Operation is not supported on this platform."))
		{
			base.SetErrorCode(-2146233031);
		}

		// Token: 0x06001209 RID: 4617 RVA: 0x00049A39 File Offset: 0x00047C39
		public PlatformNotSupportedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233031);
		}

		// Token: 0x0600120A RID: 4618 RVA: 0x00049A4D File Offset: 0x00047C4D
		public PlatformNotSupportedException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233031);
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00049A62 File Offset: 0x00047C62
		protected PlatformNotSupportedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
