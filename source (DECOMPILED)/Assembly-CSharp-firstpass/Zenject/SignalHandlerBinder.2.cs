using System;

namespace Zenject
{
	// Token: 0x0200014F RID: 335
	public abstract class SignalHandlerBinder<TParam1>
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x000130F3 File Offset: 0x000112F3
		public SignalHandlerBinder(DiContainer container, Type signalType, BindFinalizerWrapper finalizerWrapper)
		{
			this._container = container;
			this._signalType = signalType;
			this._finalizerWrapper = finalizerWrapper;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x00013110 File Offset: 0x00011310
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x00013118 File Offset: 0x00011318
		protected object Identifier { get; set; }

		// Token: 0x0600072B RID: 1835 RVA: 0x00013124 File Offset: 0x00011324
		public SignalFromBinder<THandler> To<THandler>(Action<THandler, TParam1> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodWithInstanceSignalHandler<TParam1, THandler>>().AsCached()
				.WithArguments<Action<THandler, TParam1>, InjectContext, BindingId>(method, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x000131E4 File Offset: 0x000113E4
		public SignalFromBinder<THandler> To<THandler>(Func<THandler, Action<TParam1>> methodGetter)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			Guid guid = Guid.NewGuid();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<InstanceMethodSignalHandler<TParam1, THandler>>().AsCached()
				.WithArguments<Func<THandler, Action<TParam1>>, InjectContext, BindingId>(methodGetter, new InjectContext(this._container, typeof(THandler), guid), new BindingId(this._signalType, this.Identifier));
			BindInfo bindInfo = new BindInfo(typeof(THandler));
			return new SignalFromBinder<THandler>(bindInfo, this._container.Bind<THandler>(bindInfo).WithId(guid).To<THandler>());
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x000132A4 File Offset: 0x000114A4
		public void To(Action<TParam1> method)
		{
			this._finalizerWrapper.SubFinalizer = new NullBindingFinalizer();
			this._container.Bind(new Type[]
			{
				typeof(IInitializable),
				typeof(IDisposable)
			}).To<StaticMethodSignalHandler<TParam1>>().AsCached()
				.WithArguments<Action<TParam1>, BindingId>(method, new BindingId(this._signalType, this.Identifier));
		}

		// Token: 0x040001C5 RID: 453
		private readonly BindFinalizerWrapper _finalizerWrapper;

		// Token: 0x040001C6 RID: 454
		private readonly Type _signalType;

		// Token: 0x040001C7 RID: 455
		private readonly DiContainer _container;
	}
}
