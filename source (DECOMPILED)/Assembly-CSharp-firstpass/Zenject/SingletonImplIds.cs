using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000FF RID: 255
	public static class SingletonImplIds
	{
		// Token: 0x02000263 RID: 611
		public class ToMethod
		{
			// Token: 0x06000B44 RID: 2884 RVA: 0x0001D20F File Offset: 0x0001B40F
			public ToMethod(Delegate method)
			{
				this._method = method;
			}

			// Token: 0x06000B45 RID: 2885 RVA: 0x0001D21E File Offset: 0x0001B41E
			public override int GetHashCode()
			{
				return 17 * 29 + this._method.GetHashCode();
			}

			// Token: 0x06000B46 RID: 2886 RVA: 0x0001D234 File Offset: 0x0001B434
			public override bool Equals(object otherObj)
			{
				SingletonImplIds.ToMethod toMethod = otherObj as SingletonImplIds.ToMethod;
				return toMethod != null && this._method.Target == toMethod._method.Target && this._method.Method() == toMethod._method.Method();
			}

			// Token: 0x040004DA RID: 1242
			private readonly Delegate _method;
		}

		// Token: 0x02000264 RID: 612
		public class ToGetter
		{
			// Token: 0x06000B47 RID: 2887 RVA: 0x0001D282 File Offset: 0x0001B482
			public ToGetter(object identifier, Delegate method)
			{
				this._method = method;
				this._identifier = identifier;
			}

			// Token: 0x06000B48 RID: 2888 RVA: 0x0001D298 File Offset: 0x0001B498
			public override int GetHashCode()
			{
				return (17 * 29 + this._method.GetHashCode()) * 29 + ((this._identifier == null) ? 0 : this._identifier.GetHashCode());
			}

			// Token: 0x06000B49 RID: 2889 RVA: 0x0001D2C8 File Offset: 0x0001B4C8
			public override bool Equals(object otherObj)
			{
				SingletonImplIds.ToGetter toGetter = otherObj as SingletonImplIds.ToGetter;
				return toGetter != null && (object.Equals(this._identifier, toGetter._identifier) && this._method.Target == toGetter._method.Target) && this._method.Method() == toGetter._method.Method();
			}

			// Token: 0x040004DB RID: 1243
			private readonly Delegate _method;

			// Token: 0x040004DC RID: 1244
			private readonly object _identifier;
		}
	}
}
