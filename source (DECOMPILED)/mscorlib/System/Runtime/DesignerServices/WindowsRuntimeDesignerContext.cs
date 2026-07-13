using System;
using System.Collections.Generic;
using System.Reflection;
using System.Security;
using Unity;

namespace System.Runtime.DesignerServices
{
	// Token: 0x02000B5E RID: 2910
	public sealed class WindowsRuntimeDesignerContext
	{
		// Token: 0x06006600 RID: 26112 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public WindowsRuntimeDesignerContext(IEnumerable<string> paths, string name)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x06006601 RID: 26113 RVA: 0x00032521 File Offset: 0x00030721
		public string Name
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06006602 RID: 26114 RVA: 0x00032521 File Offset: 0x00030721
		[SecurityCritical]
		public Assembly GetAssembly(string assemblyName)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06006603 RID: 26115 RVA: 0x00032521 File Offset: 0x00030721
		[SecurityCritical]
		public Type GetType(string typeName)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06006604 RID: 26116 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public static void InitializeSharedContext(IEnumerable<string> paths)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x06006605 RID: 26117 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public static void SetIterationContext(WindowsRuntimeDesignerContext context)
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
