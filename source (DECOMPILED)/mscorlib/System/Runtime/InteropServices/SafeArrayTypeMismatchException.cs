using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EE RID: 2286
	[ComVisible(true)]
	[Serializable]
	public class SafeArrayTypeMismatchException : SystemException
	{
		// Token: 0x0600559F RID: 21919 RVA: 0x0012931E File Offset: 0x0012751E
		public SafeArrayTypeMismatchException()
			: base(Environment.GetResourceString("Specified array was not of the expected type."))
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x060055A0 RID: 21920 RVA: 0x0012933B File Offset: 0x0012753B
		public SafeArrayTypeMismatchException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x060055A1 RID: 21921 RVA: 0x0012934F File Offset: 0x0012754F
		public SafeArrayTypeMismatchException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233037);
		}

		// Token: 0x060055A2 RID: 21922 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected SafeArrayTypeMismatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
