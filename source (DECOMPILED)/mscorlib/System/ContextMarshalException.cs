using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000142 RID: 322
	[ComVisible(true)]
	[Serializable]
	public class ContextMarshalException : SystemException
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x00035C27 File Offset: 0x00033E27
		public ContextMarshalException()
			: base(Environment.GetResourceString("Attempted to marshal an object across a context boundary."))
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00035C44 File Offset: 0x00033E44
		public ContextMarshalException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x00035C58 File Offset: 0x00033E58
		public ContextMarshalException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233084);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ContextMarshalException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
