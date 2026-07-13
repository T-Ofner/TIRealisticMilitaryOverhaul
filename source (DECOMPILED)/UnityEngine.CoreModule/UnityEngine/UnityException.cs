using System;
using System.Runtime.Serialization;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001F7 RID: 503
	[RequiredByNativeCode]
	[Serializable]
	public class UnityException : SystemException
	{
		// Token: 0x060015C4 RID: 5572 RVA: 0x000233C9 File Offset: 0x000215C9
		public UnityException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x000233E4 File Offset: 0x000215E4
		public UnityException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x000233FB File Offset: 0x000215FB
		public UnityException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x00023413 File Offset: 0x00021613
		protected UnityException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x04000766 RID: 1894
		private const int Result = -2147467261;

		// Token: 0x04000767 RID: 1895
		private string unityStackTrace;
	}
}
