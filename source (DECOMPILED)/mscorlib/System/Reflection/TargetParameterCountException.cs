using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000302 RID: 770
	[ComVisible(true)]
	[Serializable]
	public sealed class TargetParameterCountException : ApplicationException
	{
		// Token: 0x0600211F RID: 8479 RVA: 0x0007F405 File Offset: 0x0007D605
		public TargetParameterCountException()
			: base(Environment.GetResourceString("Number of parameters specified does not match the expected number."))
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x0007F422 File Offset: 0x0007D622
		public TargetParameterCountException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x0007F436 File Offset: 0x0007D636
		public TargetParameterCountException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147352562);
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0007E37D File Offset: 0x0007C57D
		internal TargetParameterCountException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
