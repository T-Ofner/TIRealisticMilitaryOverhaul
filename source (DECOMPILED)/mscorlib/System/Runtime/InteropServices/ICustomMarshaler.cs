using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E2 RID: 2274
	[ComVisible(true)]
	public interface ICustomMarshaler
	{
		// Token: 0x06005574 RID: 21876
		object MarshalNativeToManaged(IntPtr pNativeData);

		// Token: 0x06005575 RID: 21877
		IntPtr MarshalManagedToNative(object ManagedObj);

		// Token: 0x06005576 RID: 21878
		void CleanUpNativeData(IntPtr pNativeData);

		// Token: 0x06005577 RID: 21879
		void CleanUpManagedData(object ManagedObj);

		// Token: 0x06005578 RID: 21880
		int GetNativeDataSize();
	}
}
