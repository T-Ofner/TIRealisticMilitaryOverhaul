using System;

namespace Zenject
{
	// Token: 0x02000063 RID: 99
	public class NullBindingFinalizer : IBindingFinalizer
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00007754 File Offset: 0x00005954
		public bool CopyIntoAllSubContainers
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00007757 File Offset: 0x00005957
		public void FinalizeBinding(DiContainer container)
		{
		}
	}
}
