using System;
using System.Security;

namespace System.Diagnostics
{
	// Token: 0x02000A5D RID: 2653
	internal class DefaultFilter : AssertFilter
	{
		// Token: 0x06006167 RID: 24935 RVA: 0x00140217 File Offset: 0x0013E417
		internal DefaultFilter()
		{
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x0014021F File Offset: 0x0013E41F
		[SecuritySafeCritical]
		public override AssertFilters AssertFailure(string condition, string message, StackTrace location, StackTrace.TraceFormat stackTraceFormat, string windowTitle)
		{
			return (AssertFilters)Assert.ShowDefaultAssertDialog(condition, message, location.ToString(stackTraceFormat), windowTitle);
		}
	}
}
