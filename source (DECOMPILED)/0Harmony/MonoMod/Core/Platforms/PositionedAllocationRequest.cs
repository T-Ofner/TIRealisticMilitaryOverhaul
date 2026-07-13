using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004DF RID: 1247
	internal readonly struct PositionedAllocationRequest : IEquatable<PositionedAllocationRequest>
	{
		// Token: 0x06001B65 RID: 7013 RVA: 0x00057F53 File Offset: 0x00056153
		public PositionedAllocationRequest(IntPtr Target, IntPtr LowBound, IntPtr HighBound, AllocationRequest Base)
		{
			this.Target = Target;
			this.LowBound = LowBound;
			this.HighBound = HighBound;
			this.Base = Base;
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00057F72 File Offset: 0x00056172
		// (set) Token: 0x06001B67 RID: 7015 RVA: 0x00057F7A File Offset: 0x0005617A
		public IntPtr Target { get; set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001B68 RID: 7016 RVA: 0x00057F83 File Offset: 0x00056183
		// (set) Token: 0x06001B69 RID: 7017 RVA: 0x00057F8B File Offset: 0x0005618B
		public IntPtr LowBound { get; set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x00057F94 File Offset: 0x00056194
		// (set) Token: 0x06001B6B RID: 7019 RVA: 0x00057F9C File Offset: 0x0005619C
		public IntPtr HighBound { get; set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x00057FA5 File Offset: 0x000561A5
		// (set) Token: 0x06001B6D RID: 7021 RVA: 0x00057FAD File Offset: 0x000561AD
		public AllocationRequest Base { get; set; }

		// Token: 0x06001B6E RID: 7022 RVA: 0x00057FB8 File Offset: 0x000561B8
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PositionedAllocationRequest");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001B6F RID: 7023 RVA: 0x00058004 File Offset: 0x00056204
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Target = ");
			builder.Append(this.Target.ToString());
			builder.Append(", LowBound = ");
			builder.Append(this.LowBound.ToString());
			builder.Append(", HighBound = ");
			builder.Append(this.HighBound.ToString());
			builder.Append(", Base = ");
			builder.Append(this.Base.ToString());
			return true;
		}

		// Token: 0x06001B70 RID: 7024 RVA: 0x000580AE File Offset: 0x000562AE
		[CompilerGenerated]
		public static bool operator !=(PositionedAllocationRequest left, PositionedAllocationRequest right)
		{
			return !(left == right);
		}

		// Token: 0x06001B71 RID: 7025 RVA: 0x000580BA File Offset: 0x000562BA
		[CompilerGenerated]
		public static bool operator ==(PositionedAllocationRequest left, PositionedAllocationRequest right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001B72 RID: 7026 RVA: 0x000580C4 File Offset: 0x000562C4
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<IntPtr>.Default.GetHashCode(this.<Target>k__BackingField) * -1521134295 + EqualityComparer<IntPtr>.Default.GetHashCode(this.<LowBound>k__BackingField)) * -1521134295 + EqualityComparer<IntPtr>.Default.GetHashCode(this.<HighBound>k__BackingField)) * -1521134295 + EqualityComparer<AllocationRequest>.Default.GetHashCode(this.<Base>k__BackingField);
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00058126 File Offset: 0x00056326
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is PositionedAllocationRequest && this.Equals((PositionedAllocationRequest)obj);
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00058140 File Offset: 0x00056340
		[CompilerGenerated]
		public bool Equals(PositionedAllocationRequest other)
		{
			return EqualityComparer<IntPtr>.Default.Equals(this.<Target>k__BackingField, other.<Target>k__BackingField) && EqualityComparer<IntPtr>.Default.Equals(this.<LowBound>k__BackingField, other.<LowBound>k__BackingField) && EqualityComparer<IntPtr>.Default.Equals(this.<HighBound>k__BackingField, other.<HighBound>k__BackingField) && EqualityComparer<AllocationRequest>.Default.Equals(this.<Base>k__BackingField, other.<Base>k__BackingField);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x000581AD File Offset: 0x000563AD
		[CompilerGenerated]
		public void Deconstruct(out IntPtr Target, out IntPtr LowBound, out IntPtr HighBound, out AllocationRequest Base)
		{
			Target = this.Target;
			LowBound = this.LowBound;
			HighBound = this.HighBound;
			Base = this.Base;
		}
	}
}
