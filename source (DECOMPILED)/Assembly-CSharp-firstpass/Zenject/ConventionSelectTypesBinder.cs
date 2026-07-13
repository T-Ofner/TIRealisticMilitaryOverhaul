using System;

namespace Zenject
{
	// Token: 0x0200002C RID: 44
	public class ConventionSelectTypesBinder
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00004888 File Offset: 0x00002A88
		public ConventionSelectTypesBinder(ConventionBindInfo bindInfo)
		{
			this._bindInfo = bindInfo;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00004897 File Offset: 0x00002A97
		private ConventionFilterTypesBinder CreateNextBinder()
		{
			return new ConventionFilterTypesBinder(this._bindInfo);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000048A4 File Offset: 0x00002AA4
		public ConventionFilterTypesBinder AllTypes()
		{
			return this.CreateNextBinder();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000048AC File Offset: 0x00002AAC
		public ConventionFilterTypesBinder AllClasses()
		{
			this._bindInfo.AddTypeFilter((Type t) => t.IsClass);
			return this.CreateNextBinder();
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000048DE File Offset: 0x00002ADE
		public ConventionFilterTypesBinder AllNonAbstractClasses()
		{
			this._bindInfo.AddTypeFilter((Type t) => t.IsClass && !t.IsAbstract);
			return this.CreateNextBinder();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00004910 File Offset: 0x00002B10
		public ConventionFilterTypesBinder AllAbstractClasses()
		{
			this._bindInfo.AddTypeFilter((Type t) => t.IsClass && t.IsAbstract);
			return this.CreateNextBinder();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00004942 File Offset: 0x00002B42
		public ConventionFilterTypesBinder AllInterfaces()
		{
			this._bindInfo.AddTypeFilter((Type t) => t.IsInterface);
			return this.CreateNextBinder();
		}

		// Token: 0x0400003C RID: 60
		private readonly ConventionBindInfo _bindInfo;
	}
}
