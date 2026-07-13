using System;

namespace Zenject
{
	// Token: 0x02000153 RID: 339
	public abstract class SignalHandlerBinder<TParam1, TParam2, TParam3>
	{
		// Token: 0x06000738 RID: 1848 RVA: 0x00013553 File Offset: 0x00011753
		public SignalHandlerBinder(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
		{
			this._container = container;
			this._signalType = signalType;
			this._finalizerWrapper = finalizerWrapper;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x00013570 File Offset: 0x00011770
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x00013578 File Offset: 0x00011778
		protected object Identifier { get; set; }

		// Token: 0x0600073B RID: 1851 RVA: 0x00013584 File Offset: 0x00011784
		public SignalFromBinder<THandler> To<THandler>(Action<THandler, TParam1, TParam2, TParam3> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodWithInstanceSignalHandler<TParam1, TParam2, TParam3, THandler>>().AsCached()
				.WithArguments<Action<THandler, TParam1, TParam2, TParam3>, InjectContext, BindingId>(method, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x00013644 File Offset: 0x00011844
		public SignalFromBinder<THandler> To<THandler>(Func<THandler, Action<TParam1, TParam2, TParam3>> methodGetter)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<InstanceMethodSignalHandler<TParam1, TParam2, TParam3, THandler>>().AsCached()
				.WithArguments<Func<THandler, Action<TParam1, TParam2, TParam3>>, InjectContext, BindingId>(methodGetter, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x00013704 File Offset: 0x00011904
		public void To(Action<TParam1, TParam2, TParam3> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodSignalHandler<TParam1, TParam2, TParam3>>().AsCached()
				.WithArguments<Action<TParam1, TParam2, TParam3>, BindingId>(method, new BindingId(this._signalType, this.Identifier));
		}

		// Token: 0x040001CD RID: 461
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x040001CE RID: 462
		private readonly Type _signalType;

		// Token: 0x040001CF RID: 463
		private readonly DiContainer _container;
	}
}
