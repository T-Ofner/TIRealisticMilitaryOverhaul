using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x020004A0 RID: 1184
	[ComVisible(false)]
	[Serializable]
	public class WaitHandleCannotBeOpenedException : ApplicationException
	{
		// Token: 0x060037A2 RID: 14242 RVA: 0x000CAF0E File Offset: 0x000C910E
		public WaitHandleCannotBeOpenedException()
			: base(Environment.GetResourceString("No handle of the given name exists."))
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x000CAF2B File Offset: 0x000C912B
		public WaitHandleCannotBeOpenedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x000CAF3F File Offset: 0x000C913F
		public WaitHandleCannotBeOpenedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233044);
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x0007E37D File Offset: 0x0007C57D
		protected WaitHandleCannotBeOpenedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
