using System;

namespace Zenject
{
	// Token: 0x02000132 RID: 306
	public class FixedTickablesTaskUpdater : TaskUpdater<IFixedTickable>
	{
		// Token: 0x06000696 RID: 1686 RVA: 0x00011AEA File Offset: 0x0000FCEA
		protected override void UpdateItem(IFixedTickable task)
		{
			task.FixedTick();
		}
	}
}
