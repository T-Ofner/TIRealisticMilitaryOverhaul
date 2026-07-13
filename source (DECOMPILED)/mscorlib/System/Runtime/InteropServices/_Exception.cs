using System;
using System.Reflection;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000943 RID: 2371
	[InterfaceType(ComInterfaceType.InterfaceIsDual)]
	[Guid("b36b5c63-42ef-38bc-a07e-0b34c98f164a")]
	[ComVisible(true)]
	[CLSCompliant(false)]
	public interface _Exception
	{
		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060057DE RID: 22494
		// (set) Token: 0x060057DF RID: 22495
		string HelpLink { get; set; }

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x060057E0 RID: 22496
		Exception InnerException { get; }

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x060057E1 RID: 22497
		string Message { get; }

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060057E2 RID: 22498
		// (set) Token: 0x060057E3 RID: 22499
		string Source { get; set; }

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060057E4 RID: 22500
		string StackTrace { get; }

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060057E5 RID: 22501
		MethodBase TargetSite { get; }

		// Token: 0x060057E6 RID: 22502
		bool Equals(object obj);

		// Token: 0x060057E7 RID: 22503
		Exception GetBaseException();

		// Token: 0x060057E8 RID: 22504
		int GetHashCode();

		// Token: 0x060057E9 RID: 22505
		void GetObjectData(SerializationInfo info, StreamingContext context);

		// Token: 0x060057EA RID: 22506
		Type GetType();

		// Token: 0x060057EB RID: 22507
		string ToString();
	}
}
