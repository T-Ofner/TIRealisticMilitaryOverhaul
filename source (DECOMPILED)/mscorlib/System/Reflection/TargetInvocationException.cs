using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000301 RID: 769
	[ComVisible(true)]
	[Serializable]
	public sealed class TargetInvocationException : ApplicationException
	{
		// Token: 0x0600211A RID: 8474 RVA: 0x0007F3A1 File Offset: 0x0007D5A1
		private TargetInvocationException()
			: base(Environment.GetResourceString("Exception has been thrown by the target of an invocation."))
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x0007F3BE File Offset: 0x0007D5BE
		private TargetInvocationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0007F3D2 File Offset: 0x0007D5D2
		public TargetInvocationException(Exception inner)
			: base(Environment.GetResourceString("Exception has been thrown by the target of an invocation."), inner)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x0007F3F0 File Offset: 0x0007D5F0
		public TargetInvocationException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146232828);
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x0007E37D File Offset: 0x0007C57D
		internal TargetInvocationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
