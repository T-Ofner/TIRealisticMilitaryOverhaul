using System;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001DE RID: 478
	[Serializable]
	public class TypeAccessException : TypeLoadException
	{
		// Token: 0x060015EC RID: 5612 RVA: 0x00058812 File Offset: 0x00056A12
		public TypeAccessException()
			: base(Environment.GetResourceString("Attempt to access the type failed."))
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x0005882F File Offset: 0x00056A2F
		public TypeAccessException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x00058843 File Offset: 0x00056A43
		public TypeAccessException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233021);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00058858 File Offset: 0x00056A58
		protected TypeAccessException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
			base.SetErrorCode(-2146233021);
		}
	}
}
