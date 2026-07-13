using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000161 RID: 353
	[ComVisible(true)]
	[Serializable]
	public class FieldAccessException : MemberAccessException
	{
		// Token: 0x06000F35 RID: 3893 RVA: 0x0003EAB1 File Offset: 0x0003CCB1
		public FieldAccessException()
			: base(Environment.GetResourceString("Attempted to access a field that is not accessible by the caller."))
		{
			base.SetErrorCode(-2146233081);
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x0003EACE File Offset: 0x0003CCCE
		public FieldAccessException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233081);
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x0003EAE2 File Offset: 0x0003CCE2
		public FieldAccessException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233081);
		}

		// Token: 0x06000F38 RID: 3896 RVA: 0x0003EAF7 File Offset: 0x0003CCF7
		protected FieldAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
