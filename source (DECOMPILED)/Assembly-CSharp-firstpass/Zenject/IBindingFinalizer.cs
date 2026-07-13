using System;

namespace Zenject
{
	// Token: 0x02000062 RID: 98
	public interface IBindingFinalizer
	{
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060002BC RID: 700
		bool CopyIntoAllSubContainers { get; }

		// Token: 0x060002BD RID: 701
		void FinalizeBinding(DiContainer container);
	}
}
