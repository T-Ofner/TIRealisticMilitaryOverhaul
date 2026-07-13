using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004D7 RID: 1239
	internal readonly struct FeatureFlags : IEquatable<FeatureFlags>
	{
		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x0005797F File Offset: 0x00055B7F
		public ArchitectureFeature Architecture { get; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x00057987 File Offset: 0x00055B87
		public SystemFeature System { get; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x0005798F File Offset: 0x00055B8F
		public RuntimeFeature Runtime { get; }

		// Token: 0x06001B28 RID: 6952 RVA: 0x00057997 File Offset: 0x00055B97
		public FeatureFlags(ArchitectureFeature archFlags, SystemFeature sysFlags, RuntimeFeature runtimeFlags)
		{
			this.Runtime = runtimeFlags;
			this.Architecture = archFlags;
			this.System = sysFlags;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000579AE File Offset: 0x00055BAE
		public bool Has(RuntimeFeature feature)
		{
			return (this.Runtime & feature) == feature;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000579BB File Offset: 0x00055BBB
		public bool Has(ArchitectureFeature feature)
		{
			return (this.Architecture & feature) == feature;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000579C8 File Offset: 0x00055BC8
		public bool Has(SystemFeature feature)
		{
			return (this.System & feature) == feature;
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000579D8 File Offset: 0x00055BD8
		[NullableContext(2)]
		public override bool Equals(object obj)
		{
			if (obj is FeatureFlags)
			{
				FeatureFlags featureFlags = (FeatureFlags)obj;
				return this.Equals(featureFlags);
			}
			return false;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000579FD File Offset: 0x00055BFD
		public bool Equals(FeatureFlags other)
		{
			return this.Runtime == other.Runtime && this.Architecture == other.Architecture && this.System == other.System;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x00057A2E File Offset: 0x00055C2E
		public override int GetHashCode()
		{
			return HashCode.Combine<RuntimeFeature, ArchitectureFeature, SystemFeature>(this.Runtime, this.Architecture, this.System);
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x00057A48 File Offset: 0x00055C48
		[NullableContext(1)]
		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
			defaultInterpolatedStringHandler.AppendLiteral("(");
			defaultInterpolatedStringHandler.AppendFormatted<ArchitectureFeature>(this.Architecture);
			defaultInterpolatedStringHandler.AppendLiteral(")(");
			defaultInterpolatedStringHandler.AppendFormatted<SystemFeature>(this.System);
			defaultInterpolatedStringHandler.AppendLiteral(")(");
			defaultInterpolatedStringHandler.AppendFormatted<RuntimeFeature>(this.Runtime);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00057ABC File Offset: 0x00055CBC
		public static bool operator ==(FeatureFlags left, FeatureFlags right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x00057AC6 File Offset: 0x00055CC6
		public static bool operator !=(FeatureFlags left, FeatureFlags right)
		{
			return !(left == right);
		}
	}
}
