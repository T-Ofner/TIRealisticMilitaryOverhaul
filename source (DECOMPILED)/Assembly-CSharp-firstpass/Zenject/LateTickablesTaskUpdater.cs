using System;

namespace Zenject
{
	// Token: 0x02000131 RID: 305
	public class LateTickablesTaskUpdater : TaskUpdater<ILateTickable>
	{
		// Token: 0x06000694 RID: 1684 RVA: 0x00011ADA File Offset: 0x0000FCDA
		protected override void UpdateItem(ILateTickable task)
		{
			task.LateTick();
		}
	}
}
