using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x020003A2 RID: 930
	[ComVisible(true)]
	[Serializable]
	public class PathTooLongException : IOException
	{
		// Token: 0x06002B3C RID: 11068 RVA: 0x0009A909 File Offset: 0x00098B09
		public PathTooLongException()
			: base(Environment.GetResourceString("The specified path, file name, or both are too long. The fully qualified file name must be less than 260 characters, and the directory name must be less than 248 characters."))
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x0009A926 File Offset: 0x00098B26
		public PathTooLongException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x0009A93A File Offset: 0x00098B3A
		public PathTooLongException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024690);
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x0009830D File Offset: 0x0009650D
		protected PathTooLongException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
