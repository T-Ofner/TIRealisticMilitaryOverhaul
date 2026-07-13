using System;
using ModestTree;

namespace Zenject
{
	// Token: 0x020000A4 RID: 164
	[ZenjectAllowDuringValidation]
	public class Lazy<T> : ILazy
	{
		// Token: 0x060003B3 RID: 947 RVA: 0x00009F87 File Offset: 0x00008187
		public Lazy(DiContainer container, InjectContext context)
		{
			Assert.IsEqual(typeof(T), context.MemberType);
			this._container = container;
			this._context = context;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00009FB2 File Offset: 0x000081B2
		void ILazy.Validate()
		{
			this._container.Resolve(this._context);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00009FC6 File Offset: 0x000081C6
		public T Value
		{
			get
			{
				if (!this._hasValue)
				{
					this._value = (T)((object)this._container.Resolve(this._context));
					this._hasValue = true;
				}
				return this._value;
			}
		}

		// Token: 0x0400008F RID: 143
		private readonly DiContainer _container;

		// Token: 0x04000090 RID: 144
		private readonly InjectContext _context;

		// Token: 0x04000091 RID: 145
		private bool _hasValue;

		// Token: 0x04000092 RID: 146
		private T _value;
	}
}
