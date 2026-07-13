using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000151 RID: 337
	[ComVisible(true)]
	[Serializable]
	public class DllNotFoundException : TypeLoadException
	{
		// Token: 0x06000E72 RID: 3698 RVA: 0x0003CA26 File Offset: 0x0003AC26
		public DllNotFoundException()
			: base(Environment.GetResourceString("Dll was not found."))
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0003CA43 File Offset: 0x0003AC43
		public DllNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0003CA57 File Offset: 0x0003AC57
		public DllNotFoundException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233052);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0003CA6C File Offset: 0x0003AC6C
		protected DllNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
