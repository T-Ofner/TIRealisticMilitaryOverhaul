using System;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000028 RID: 40
	public class ConditionCopyNonLazyBinder : CopyNonLazyBinder
	{
		// Token: 0x06000147 RID: 327 RVA: 0x000042D1 File Offset: 0x000024D1
		public ConditionCopyNonLazyBinder(BindInfo bindInfo)
			: base(bindInfo)
		{
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000042DA File Offset: 0x000024DA
		public CopyNonLazyBinder When(BindingCondition condition)
		{
			base.BindInfo.Condition = condition;
			return this;
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000042EC File Offset: 0x000024EC
		public CopyNonLazyBinder WhenInjectedIntoInstance(object instance)
		{
			return this.When((InjectContext r) => r.ObjectInstance == instance);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004318 File Offset: 0x00002518
		public CopyNonLazyBinder WhenInjectedInto(params Type[] targets)
		{
			return this.When((InjectContext r) => targets.Where<Type>((Type x) => r.ObjectType != null && r.ObjectType.DerivesFromOrEqual(x)).Any<Type>());
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00004344 File Offset: 0x00002544
		public CopyNonLazyBinder WhenInjectedInto<T>()
		{
			return this.When((InjectContext r) => r.ObjectType != null && r.ObjectType.DerivesFromOrEqual(typeof(T)));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000436B File Offset: 0x0000256B
		public CopyNonLazyBinder WhenNotInjectedInto<T>()
		{
			return this.When((InjectContext r) => r.ObjectType == null || !r.ObjectType.DerivesFromOrEqual(typeof(T)));
		}
	}
}
