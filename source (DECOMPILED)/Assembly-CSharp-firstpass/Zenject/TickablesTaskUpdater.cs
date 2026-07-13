using System;

namespace Zenject
{
	// Token: 0x02000130 RID: 304
	public class TickablesTaskUpdater : TaskUpdater<ITickable>
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00011ACA File Offset: 0x0000FCCA
		protected override void UpdateItem(ITickable task)
		{
			task.Tick();
		}
	}
}
