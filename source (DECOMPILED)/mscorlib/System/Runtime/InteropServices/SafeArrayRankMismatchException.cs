using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008ED RID: 2285
	[ComVisible(true)]
	[Serializable]
	public class SafeArrayRankMismatchException : SystemException
	{
		// Token: 0x0600559B RID: 21915 RVA: 0x001292D8 File Offset: 0x001274D8
		public SafeArrayRankMismatchException()
			: base(Environment.GetResourceString("Specified array was not of the expected rank."))
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x0600559C RID: 21916 RVA: 0x001292F5 File Offset: 0x001274F5
		public SafeArrayRankMismatchException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x0600559D RID: 21917 RVA: 0x00129309 File Offset: 0x00127509
		public SafeArrayRankMismatchException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233032);
		}

		// Token: 0x0600559E RID: 21918 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected SafeArrayRankMismatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
