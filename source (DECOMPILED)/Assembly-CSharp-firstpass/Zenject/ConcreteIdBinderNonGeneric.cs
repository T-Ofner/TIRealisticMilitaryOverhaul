using System;

namespace Zenject
{
	// Token: 0x02000027 RID: 39
	public class ConcreteIdBinderNonGeneric : ConcreteBinderNonGeneric
	{
		// Token: 0x06000145 RID: 325 RVA: 0x000042B8 File Offset: 0x000024B8
		public ConcreteIdBinderNonGeneric(BindInfo bindInfo, BindFinalizerWrapper finalizerWrapper)
			: base(bindInfo, finalizerWrapper)
		{
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000042C2 File Offset: 0x000024C2
		public ConcreteBinderNonGeneric WithId(object identifier)
		{
			base.BindInfo.Identifier = identifier;
			return this;
		}
	}
}
