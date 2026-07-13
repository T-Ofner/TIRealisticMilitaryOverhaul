using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020002C0 RID: 704
	[ComVisible(true)]
	[Serializable]
	public sealed class AmbiguousMatchException : SystemException
	{
		// Token: 0x0600201F RID: 8223 RVA: 0x0007E0BC File Offset: 0x0007C2BC
		public AmbiguousMatchException()
			: base(Environment.GetResourceString("Ambiguous match found."))
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x0007E0D9 File Offset: 0x0007C2D9
		public AmbiguousMatchException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x0007E0ED File Offset: 0x0007C2ED
		public AmbiguousMatchException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147475171);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal AmbiguousMatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
