using System;

namespace Zenject
{
	// Token: 0x02000026 RID: 38
	public class ConcreteIdBinderGeneric<TContract> : ConcreteBinderGeneric<TContract>
	{
		// Token: 0x06000143 RID: 323 RVA: 0x0000429F File Offset: 0x0000249F
		public ConcreteIdBinderGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000042A9 File Offset: 0x000024A9
		public ConcreteBinderGeneric<TContract> WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
