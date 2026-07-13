using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000153 RID: 339
	[ComVisible(true)]
	[Serializable]
	public class DuplicateWaitObjectException : ArgumentException
	{
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x0003CE61 File Offset: 0x0003B061
		private static string DuplicateWaitObjectMessage
		{
			get
			{
				if (DuplicateWaitObjectException._duplicateWaitObjectMessage == null)
				{
					DuplicateWaitObjectException._duplicateWaitObjectMessage = Environment.GetResourceString("Duplicate objects in argument.");
				}
				return DuplicateWaitObjectException._duplicateWaitObjectMessage;
			}
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x0003CE84 File Offset: 0x0003B084
		public DuplicateWaitObjectException()
			: base(DuplicateWaitObjectException.DuplicateWaitObjectMessage)
		{
			base.SetErrorCode(-2146233047);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003CE9C File Offset: 0x0003B09C
		public DuplicateWaitObjectException(string parameterName)
			: base(DuplicateWaitObjectException.DuplicateWaitObjectMessage, parameterName)
		{
			base.SetErrorCode(-2146233047);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x0003CEB5 File Offset: 0x0003B0B5
		public DuplicateWaitObjectException(string parameterName, string message)
			: base(message, parameterName)
		{
			base.SetErrorCode(-2146233047);
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x0003CECA File Offset: 0x0003B0CA
		public DuplicateWaitObjectException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233047);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00032A15 File Offset: 0x00030C15
		protected DuplicateWaitObjectException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x040008ED RID: 2285
		private static volatile string _duplicateWaitObjectMessage;
	}
}
