using System;
using System.Runtime.ConstrainedExecution;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x020004A3 RID: 1187
	public class HostExecutionContextManager
	{
		// Token: 0x060037B9 RID: 14265 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public virtual HostExecutionContext Capture()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public virtual void Revert(object previousState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[SecurityPermission(SecurityAction.LinkDemand, Infrastructure = true)]
		public virtual object SetHostExecutionContext(HostExecutionContext hostExecutionContext)
		{
			throw new NotImplementedException();
		}
	}
}
