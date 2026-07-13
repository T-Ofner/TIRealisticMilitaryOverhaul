using System;
using System.Runtime.CompilerServices;
using MonoMod.Utils;

namespace MonoMod.Core.Platforms.Runtimes
{
	// Token: 0x0200051C RID: 1308
	internal abstract class FxBaseRuntime : FxCoreBaseRuntime
	{
		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x000196B5 File Offset: 0x000178B5
		public override RuntimeKind Target
		{
			get
			{
				return RuntimeKind.Framework;
			}
		}

		// Token: 0x06001CD0 RID: 7376 RVA: 0x0005DE00 File Offset: 0x0005C000
		[NullableContext(1)]
		public static FxBaseRuntime CreateForVersion(Version version, ISystem system)
		{
			if (version.Major == 4)
			{
				return new FxCLR4Runtime(system);
			}
			if (version.Major == 2)
			{
				return new FxCLR2Runtime(system);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 1);
			defaultInterpolatedStringHandler.AppendLiteral("CLR version ");
			defaultInterpolatedStringHandler.AppendFormatted<Version>(version);
			defaultInterpolatedStringHandler.AppendLiteral(" is not suppoted.");
			throw new PlatformNotSupportedException(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}
}
