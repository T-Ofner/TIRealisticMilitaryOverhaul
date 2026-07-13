using System;

namespace Zenject
{
	// Token: 0x02000151 RID: 337
	public abstract class SignalHandlerBinder<TParam1, TParam2>
	{
		// Token: 0x06000730 RID: 1840 RVA: 0x00013323 File Offset: 0x00011523
		public SignalHandlerBinder(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
		{
			this._container = container;
			this._signalType = signalType;
			this._finalizerWrapper = finalizerWrapper;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x00013340 File Offset: 0x00011540
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x00013348 File Offset: 0x00011548
		protected object Identifier { get; set; }

		// Token: 0x06000733 RID: 1843 RVA: 0x00013354 File Offset: 0x00011554
		public SignalFromBinder<THandler> To<THandler>(Action<THandler, TParam1, TParam2> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodWithInstanceSignalHandler<TParam1, TParam2, THandler>>().AsCached()
				.WithArguments<Action<THandler, TParam1, TParam2>, InjectContext, BindingId>(method, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x00013414 File Offset: 0x00011614
		public SignalFromBinder<THandler> To<THandler>(Func<THandler, Action<TParam1, TParam2>> methodGetter)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<InstanceMethodSignalHandler<TParam1, TParam2, THandler>>().AsCached()
				.WithArguments<Func<THandler, Action<TParam1, TParam2>>, InjectContext, BindingId>(methodGetter, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x000134D4 File Offset: 0x000116D4
		public void To(Action<TParam1, TParam2> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodSignalHandler<TParam1, TParam2>>().AsCached()
				.WithArguments<Action<TParam1, TParam2>, BindingId>(method, new BindingId(this._signalType, this.Identifier));
		}

		// Token: 0x040001C9 RID: 457
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x040001CA RID: 458
		private readonly Type _signalType;

		// Token: 0x040001CB RID: 459
		private readonly DiContainer _container;
	}
}
