using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Security
{
	// Token: 0x0200053A RID: 1338
	public sealed class SecurityContext : IDisposable
	{
		// Token: 0x06003C4B RID: 15435 RVA: 0x00002111 File Offset: 0x00000311
		private SecurityContext()
		{
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x00002119 File Offset: 0x00000319
		public SecurityContext CreateCopy()
		{
			return this;
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x000D9830 File Offset: 0x000D7A30
		public static SecurityContext Capture()
		{
			return new SecurityContext();
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x00002194 File Offset: 0x00000394
		public void Dispose()
		{
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x00015ED5 File Offset: 0x000140D5
		public static bool IsFlowSuppressed()
		{
			return false;
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x00015ED5 File Offset: 0x000140D5
		public static bool IsWindowsIdentityFlowSuppressed()
		{
			return false;
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x00002194 File Offset: 0x00000394
		public static void RestoreFlow()
		{
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x000D9837 File Offset: 0x000D7A37
		[SecurityPermission(SecurityAction.LinkDemand, Infrastructure = true)]
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		public static void Run(SecurityContext securityContext, ContextCallback callback, object state)
		{
			callback(state);
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x00014B5A File Offset: 0x00012D5A
		[SecurityPermission(SecurityAction.LinkDemand, Infrastructure = true)]
		public static AsyncFlowControl SuppressFlow()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x00014B5A File Offset: 0x00012D5A
		public static AsyncFlowControl SuppressFlowWindowsIdentity()
		{
			throw new NotSupportedException();
		}
	}
}
