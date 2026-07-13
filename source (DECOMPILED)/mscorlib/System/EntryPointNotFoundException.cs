using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000155 RID: 341
	[ComVisible(true)]
	[Serializable]
	public class EntryPointNotFoundException : TypeLoadException
	{
		// Token: 0x06000EAF RID: 3759 RVA: 0x0003CF04 File Offset: 0x0003B104
		public EntryPointNotFoundException()
			: base(Environment.GetResourceString("Entry point was not found."))
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x0003CF21 File Offset: 0x0003B121
		public EntryPointNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x0003CF35 File Offset: 0x0003B135
		public EntryPointNotFoundException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233053);
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x0003CA6C File Offset: 0x0003AC6C
		protected EntryPointNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
