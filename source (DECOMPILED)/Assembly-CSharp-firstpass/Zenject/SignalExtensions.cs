using System;

namespace Zenject
{
	// Token: 0x0200014A RID: 330
	public static class SignalExtensions
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x00012AD4 File Offset: 0x00010CD4
		public static SignalBinderWithId DeclareSignal<T>(this DiContainer container) where T : ISignalBase
		{
			BindInfo bindInfo = new BindInfo(typeof(T));
			SignalSettings signalSettings = new SignalSettings();
			container.Bind<T>(bindInfo).AsCached().WithArguments<SignalSettings, BindInfo>(signalSettings, bindInfo);
			return new SignalBinderWithId(bindInfo, signalSettings);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00012B14 File Offset: 0x00010D14
		public static SignalBinderWithId DeclareSignal(this DiContainer container, Type type)
		{
			BindInfo bindInfo = new BindInfo(type);
			SignalSettings signalSettings = new SignalSettings();
			container.Bind(new Type[] { type }).AsCached().WithArguments<SignalSettings, BindInfo>(signalSettings, bindInfo);
			return new SignalBinderWithId(bindInfo, signalSettings);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00012B54 File Offset: 0x00010D54
		public static SignalHandlerBinderWithId BindSignal<TSignal>(this DiContainer container) where TSignal : ISignal
		{
			BindFinalizerWrapper bindFinalizerWrapper = container.StartBinding();
			return new SignalHandlerBinderWithId(container, typeof(TSignal), bindFinalizerWrapper);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00012B7C File Offset: 0x00010D7C
		public static SignalHandlerBinderWithId<TParam1> BindSignal<TParam1, TSignal>(this DiContainer container) where TSignal : ISignal<TParam1>
		{
			BindFinalizerWrapper bindFinalizerWrapper = container.StartBinding();
			return new SignalHandlerBinderWithId<TParam1>(container, typeof(TSignal), bindFinalizerWrapper);
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00012BA4 File Offset: 0x00010DA4
		public static SignalHandlerBinderWithId<TParam1, TParam2> BindSignal<TParam1, TParam2, TSignal>(this DiContainer container) where TSignal : ISignal<TParam1, TParam2>
		{
			BindFinalizerWrapper bindFinalizerWrapper = container.StartBinding();
			return new SignalHandlerBinderWithId<TParam1, TParam2>(container, typeof(TSignal), bindFinalizerWrapper);
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00012BCC File Offset: 0x00010DCC
		public static SignalHandlerBinderWithId<TParam1, TParam2, TParam3> BindSignal<TParam1, TParam2, TParam3, TSignal>(this DiContainer container) where TSignal : ISignal<TParam1, TParam2, TParam3>
		{
			BindFinalizerWrapper bindFinalizerWrapper = container.StartBinding();
			return new SignalHandlerBinderWithId<TParam1, TParam2, TParam3>(container, typeof(TSignal), bindFinalizerWrapper);
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00012BF4 File Offset: 0x00010DF4
		public static SignalHandlerBinderWithId<TParam1, TParam2, TParam3, TParam4> BindSignal<TParam1, TParam2, TParam3, TParam4, TSignal>(this DiContainer container) where TSignal : ISignal<TParam1, TParam2, TParam3, TParam4>
		{
			BindFinalizerWrapper bindFinalizerWrapper = container.StartBinding();
			return new SignalHandlerBinderWithId<TParam1, TParam2, TParam3, TParam4>(container, typeof(TSignal), bindFinalizerWrapper);
		}
	}
}
