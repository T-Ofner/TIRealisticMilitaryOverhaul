using System;
using System.Collections.Generic;

namespace Zenject
{
	// Token: 0x0200016F RID: 367
	public class ExecutionOrderInstaller : Installer<List<Type>, ExecutionOrderInstaller>
	{
		// Token: 0x06000777 RID: 1911 RVA: 0x00013E94 File Offset: 0x00012094
		public ExecutionOrderInstaller(List<Type> typeOrder)
		{
			this._typeOrder = typeOrder;
		}

		// Token: 0x06000778 RID: 1912 RVA: 0x00013EA4 File Offset: 0x000120A4
		public override void InstallBindings()
		{
			int num = -1 * this._typeOrder.Count;
			foreach (Type type in this._typeOrder)
			{
				base.Container.BindExecutionOrder(type, num);
				num++;
			}
		}

		// Token: 0x040001E9 RID: 489
		private List<Type> _typeOrder;
	}
}
