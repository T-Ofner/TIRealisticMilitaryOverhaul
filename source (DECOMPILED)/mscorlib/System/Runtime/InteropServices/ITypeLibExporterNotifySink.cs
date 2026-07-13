using System;
using System.Reflection;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200091A RID: 2330
	[Guid("f1c3bf77-c3e4-11d3-88e7-00902754c43a")]
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	public interface ITypeLibExporterNotifySink
	{
		// Token: 0x060055FF RID: 22015
		void ReportEvent(ExporterEventKind eventKind, int eventCode, string eventMsg);

		// Token: 0x06005600 RID: 22016
		[return: MarshalAs(UnmanagedType.Interface)]
		object ResolveRef(Assembly assembly);
	}
}
