using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091B RID: 2331
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("f1c3bf76-c3e4-11d3-88e7-00902754c43a")]
	public interface ITypeLibImporterNotifySink
	{
		// Token: 0x06005601 RID: 22017
		void ReportEvent(ImporterEventKind eventKind, int eventCode, string eventMsg);

		// Token: 0x06005602 RID: 22018
		Assembly ResolveRef([MarshalAs(UnmanagedType.Interface)] object typeLib);
	}
}
