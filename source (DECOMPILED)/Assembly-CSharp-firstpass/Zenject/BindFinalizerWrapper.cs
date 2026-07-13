using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000061 RID: 97
	public class BindFinalizerWrapper : IBindingFinalizer
	{
		// Token: 0x17000038 RID: 56
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00007718 File Offset: 0x00005918
		public IBindingFinalizer SubFinalizer
		{
			set
			{
				this._subFinalizer = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00007721 File Offset: 0x00005921
		public bool CopyIntoAllSubContainers
		{
			get
			{
				return this._subFinalizer.CopyIntoAllSubContainers;
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000772E File Offset: 0x0000592E
		public void FinalizeBinding(DiContainer container)
		{
			Assert.IsNotNull(this._subFinalizer, "Unfinished binding! Finalizer was not given.");
			this._subFinalizer.FinalizeBinding(container);
		}

		// Token: 0x0400004F RID: 79
		private IBindingFinalizer _subFinalizer;
	}
}
