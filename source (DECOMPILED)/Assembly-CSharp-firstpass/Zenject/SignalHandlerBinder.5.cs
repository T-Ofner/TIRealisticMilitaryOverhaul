using System;
using ModestTree.Util;

namespace Zenject
{
	// Token: 0x02000155 RID: 341
	public abstract class SignalHandlerBinder<TParam1, TParam2, TParam3, TParam4>
	{
		// Token: 0x06000740 RID: 1856 RVA: 0x00013783 File Offset: 0x00011983
		public SignalHandlerBinder(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
		{
			this._container = container;
			this._signalType = signalType;
			this._finalizerWrapper = finalizerWrapper;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x000137A0 File Offset: 0x000119A0
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x000137A8 File Offset: 0x000119A8
		protected object Identifier { get; set; }

		// Token: 0x06000743 RID: 1859 RVA: 0x000137B4 File Offset: 0x000119B4
		public SignalFromBinder<THandler> To<THandler>(ModestTree.Util.Action<THandler, TParam1, TParam2, TParam3, TParam4> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodWithInstanceSignalHandler<TParam1, TParam2, TParam3, TParam4, THandler>>().AsCached()
				.WithArguments<ModestTree.Util.Action<THandler, TParam1, TParam2, TParam3, TParam4>, InjectContext, BindingId>(method, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x00013874 File Offset: 0x00011A74
		public SignalFromBinder<THandler> To<THandler>(Func<THandler, Action<TParam1, TParam2, TParam3, TParam4>> methodGetter)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<InstanceMethodSignalHandler<TParam1, TParam2, TParam3, TParam4, THandler>>().AsCached()
				.WithArguments<Func<THandler, Action<TParam1, TParam2, TParam3, TParam4>>, InjectContext, BindingId>(methodGetter, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00013934 File Offset: 0x00011B34
		public void To(Action<TParam1, TParam2, TParam3, TParam4> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodSignalHandler<TParam1, TParam2, TParam3, TParam4>>().AsCached()
				.WithArguments<Action<TParam1, TParam2, TParam3, TParam4>, BindingId>(method, new BindingId(this._signalType, this.Identifier));
		}

		// Token: 0x040001D1 RID: 465
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x040001D2 RID: 466
		private readonly Type _signalType;

		// Token: 0x040001D3 RID: 467
		private readonly DiContainer _container;
	}
}
