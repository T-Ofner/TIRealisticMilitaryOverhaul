using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000300 RID: 768
	[ComVisible(true)]
	[Serializable]
	public class TargetException : ApplicationException
	{
		// Token: 0x06002116 RID: 8470 RVA: 0x0007F365 File Offset: 0x0007D565
		public TargetException()
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x0007F378 File Offset: 0x0007D578
		public TargetException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0007F38C File Offset: 0x0007D58C
		public TargetException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146232829);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x0007E37D File Offset: 0x0007C57D
		protected TargetException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
