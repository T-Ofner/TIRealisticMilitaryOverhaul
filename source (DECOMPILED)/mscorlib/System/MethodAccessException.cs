using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200019C RID: 412
	[ComVisible(true)]
	[Serializable]
	public class MethodAccessException : MemberAccessException
	{
		// Token: 0x0600117D RID: 4477 RVA: 0x00048051 File Offset: 0x00046251
		public MethodAccessException()
			: base(Environment.GetResourceString("Attempt to access the method failed."))
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x0600117E RID: 4478 RVA: 0x0004806E File Offset: 0x0004626E
		public MethodAccessException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00048082 File Offset: 0x00046282
		public MethodAccessException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233072);
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x0003EAF7 File Offset: 0x0003CCF7
		protected MethodAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
