using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D3 RID: 2259
	[AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
	[ComVisible(true)]
	[Obsolete("This attribute has been deprecated.  Application Domains no longer respect Activation Context boundaries in IDispatch calls.", false)]
	public sealed class SetWin32ContextInIDispatchAttribute : Attribute
	{
	}
}
