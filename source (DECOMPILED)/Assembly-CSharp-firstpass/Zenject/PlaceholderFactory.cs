using System;
using System.Collections.Generic;
using System.Linq;
using ModestTree;

namespace Zenject
{
	// Token: 0x02000083 RID: 131
	public abstract class PlaceholderFactory<TValue> : IPlaceholderFactory, IValidatable
	{
		// Token: 0x06000324 RID: 804 RVA: 0x0000909F File Offset: 0x0000729F
		[Inject]
		private void Construct(IProvider provider, InjectContext injectContext)
		{
			Assert.IsNotNull(provider);
			Assert.IsNotNull(injectContext);
			this._provider = provider;
			this._injectContext = injectContext;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x000090BC File Offset: 0x000072BC
		protected TValue CreateInternal(List<TypeValuePair> extraArgs)
		{
			TValue tvalue;
			try
			{
				object instance = this._provider.GetInstance(this._injectContext, extraArgs);
				Assert.That(instance == null || instance.GetType().DerivesFromOrEqual<TValue>());
				tvalue = (TValue)((object)instance);
			}
			catch (Exception ex)
			{
				throw new ZenjectException("Error during construction of type '{0}' via {1}.Create method!".Fmt(new object[]
				{
					typeof(TValue),
					base.GetType().Name()
				}), ex);
			}
			return tvalue;
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00009140 File Offset: 0x00007340
		public virtual void Validate()
		{
			this._provider.GetInstance(this._injectContext, ValidationUtil.CreateDefaultArgs(this.ParamTypes.ToArray<Type>()));
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000327 RID: 807
		protected abstract IEnumerable<Type> ParamTypes { get; }

		// Token: 0x0400006D RID: 109
		private IProvider _provider;

		// Token: 0x0400006E RID: 110
		private InjectContext _injectContext;
	}
}
