using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000390 RID: 912
	[ComVisible(true)]
	[Serializable]
	public class DriveNotFoundException : IOException
	{
		// Token: 0x06002A81 RID: 10881 RVA: 0x00098317 File Offset: 0x00096517
		public DriveNotFoundException()
			: base(Environment.GetResourceString("Attempted to access a drive that is not available."))
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A82 RID: 10882 RVA: 0x000982E4 File Offset: 0x000964E4
		public DriveNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000982F8 File Offset: 0x000964F8
		public DriveNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024893);
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x0009830D File Offset: 0x0009650D
		protected DriveNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
