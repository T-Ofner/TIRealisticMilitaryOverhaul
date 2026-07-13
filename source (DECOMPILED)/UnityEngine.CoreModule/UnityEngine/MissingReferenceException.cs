using System;
using System.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020001FA RID: 506
	[Serializable]
	public class MissingReferenceException : SystemException
	{
		// Token: 0x060015D0 RID: 5584 RVA: 0x000233C9 File Offset: 0x000215C9
		public MissingReferenceException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000233E4 File Offset: 0x000215E4
		public MissingReferenceException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x000233FB File Offset: 0x000215FB
		public MissingReferenceException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x00023413 File Offset: 0x00021613
		protected MissingReferenceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0400076C RID: 1900
		private const int Result = -2147467261;

		// Token: 0x0400076D RID: 1901
		private string unityStackTrace;
	}
}
