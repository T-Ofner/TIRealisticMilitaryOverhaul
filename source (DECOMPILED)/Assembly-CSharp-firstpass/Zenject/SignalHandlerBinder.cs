using System;

namespace Zenject
{
	// Token: 0x0200014D RID: 333
	public abstract class SignalHandlerBinder
	{
		// Token: 0x06000720 RID: 1824 RVA: 0x00012EC4 File Offset: 0x000110C4
		public SignalHandlerBinder(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
		{
			this._container = container;
			this._signalType = signalType;
			this._finalizerWrapper = finalizerWrapper;
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x00012EE1 File Offset: 0x000110E1
		// (set) Token: 0x06000722 RID: 1826 RVA: 0x00012EE9 File Offset: 0x000110E9
		protected object Identifier { get; set; }

		// Token: 0x06000723 RID: 1827 RVA: 0x00012EF4 File Offset: 0x000110F4
		public SignalFromBinder<THandler> To<THandler>(Action<THandler> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodWithInstanceSignalHandler<THandler>>().AsCached()
				.WithArguments<Action<THandler>, InjectContext, BindingId>(method, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x00012FB4 File Offset: 0x000111B4
		public SignalFromBinder<THandler> To<THandler>(Func<THandler, Action> methodGetter)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<InstanceMethodSignalHandler<THandler>>().AsCached()
				.WithArguments<Func<THandler, Action>, InjectContext, BindingId>(methodGetter, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x00013074 File Offset: 0x00011274
		public void To(Action method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodSignalHandler>().AsCached()
				.WithArguments<Action, BindingId>(method, new BindingId(this._signalType, this.Identifier));
		}

		// Token: 0x040001C1 RID: 449
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x040001C2 RID: 450
		private readonly Type _signalType;

		// Token: 0x040001C3 RID: 451
		private readonly DiContainer _container;
	}
}
