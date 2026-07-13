using System;

namespace Zenject
{
	// Token: 0x0200002D RID: 45
	public class CopyNonLazyBinder : NonLazyBinder
	{
		// Token: 0x0600017E RID: 382 RVA: 0x00004974 File Offset: 0x00002B74
		public CopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0000497D File Offset: 0x00002B7D
		public NonLazyBinder CopyIntoAllSubContainers()
		{
			base.BindInfo.CopyIntoAllSubContainers = true;
			return this;
		}
	}
}
