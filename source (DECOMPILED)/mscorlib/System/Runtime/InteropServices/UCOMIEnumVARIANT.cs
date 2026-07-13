using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000931 RID: 2353
	[Guid("00020404-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Obsolete]
	[ComImport]
	public interface UCOMIEnumVARIANT
	{
		// Token: 0x06005716 RID: 22294
		[PreserveSig]
		int Next(int celt, int rgvar, int pceltFetched);

		// Token: 0x06005717 RID: 22295
		[PreserveSig]
		int Skip(int celt);

		// Token: 0x06005718 RID: 22296
		[PreserveSig]
		int Reset();

		// Token: 0x06005719 RID: 22297
		void Clone(int ppenum);
	}
}
