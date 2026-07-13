using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MonoMod.Core.Platforms;
using MonoMod.Utils;

namespace MonoMod.Core
{
	// Token: 0x020004C2 RID: 1218
	[NullableContext(1)]
	[Nullable(0)]
	[CLSCompliant(true)]
	internal static class DetourFactory
	{
		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00055B9B File Offset: 0x00053D9B
		public static IDetourFactory Current
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return Helpers.GetOrInit<PlatformTripleDetourFactory>(ref DetourFactory.lazyCurrent, DetourFactory.createDefaultFactoryFunc);
			}
		}

		// Token: 0x06001AA2 RID: 6818 RVA: 0x00055BAC File Offset: 0x00053DAC
		private static PlatformTripleDetourFactory CreateDefaultFactory()
		{
			return new PlatformTripleDetourFactory(PlatformTriple.Current);
		}

		// Token: 0x06001AA3 RID: 6819 RVA: 0x00055BB8 File Offset: 0x00053DB8
		public static ICoreDetour CreateDetour(this IDetourFactory factory, MethodBase source, MethodBase target, bool applyByDefault = true)
		{
			Helpers.ThrowIfArgumentNull<IDetourFactory>(factory, "factory");
			return factory.CreateDetour(new CreateDetourRequest(source, target)
			{
				ApplyByDefault = applyByDefault
			});
		}

		// Token: 0x06001AA4 RID: 6820 RVA: 0x00055BE8 File Offset: 0x00053DE8
		public static ICoreNativeDetour CreateNativeDetour(this IDetourFactory factory, IntPtr source, IntPtr target, bool applyByDefault = true)
		{
			Helpers.ThrowIfArgumentNull<IDetourFactory>(factory, "factory");
			return factory.CreateNativeDetour(new CreateNativeDetourRequest(source, target)
			{
				ApplyByDefault = applyByDefault
			});
		}

		// Token: 0x040010C5 RID: 4293
		[Nullable(2)]
		private static PlatformTripleDetourFactory lazyCurrent;

		// Token: 0x040010C6 RID: 4294
		private static readonly Func<PlatformTripleDetourFactory> createDefaultFactoryFunc = new Func<PlatformTripleDetourFactory>(DetourFactory.CreateDefaultFactory);
	}
}
