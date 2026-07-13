using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x0200012C RID: 300
	[ComVisible(true)]
	[Serializable]
	public class ArrayTypeMismatchException : SystemException
	{
		// Token: 0x06000A7F RID: 2687 RVA: 0x00032FAF File Offset: 0x000311AF
		public ArrayTypeMismatchException()
			: base(Environment.GetResourceString("Attempted to access an element as a type incompatible with the array."))
		{
			base.SetErrorCode(-2146233085);
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x00032FCC File Offset: 0x000311CC
		public ArrayTypeMismatchException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233085);
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x00032FE0 File Offset: 0x000311E0
		public ArrayTypeMismatchException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233085);
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ArrayTypeMismatchException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
