using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x0200038F RID: 911
	[ComVisible(true)]
	[Serializable]
	public class DirectoryNotFoundException : IOException
	{
		// Token: 0x06002A7D RID: 10877 RVA: 0x000982C7 File Offset: 0x000964C7
		public DirectoryNotFoundException()
			: base(Environment.GetResourceString("Attempted to access a path that is not on the disk."))
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000982E4 File Offset: 0x000964E4
		public DirectoryNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000982F8 File Offset: 0x000964F8
		public DirectoryNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x0009830D File Offset: 0x0009650D
		protected DirectoryNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
