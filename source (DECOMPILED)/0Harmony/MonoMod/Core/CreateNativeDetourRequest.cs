using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core
{
	// Token: 0x020004C1 RID: 1217
	[CLSCompliant(true)]
	internal readonly struct CreateNativeDetourRequest : IEquatable<CreateNativeDetourRequest>
	{
		// Token: 0x06001A92 RID: 6802 RVA: 0x000559A7 File Offset: 0x00053BA7
		public CreateNativeDetourRequest(IntPtr Source, IntPtr Target)
		{
			this.Source = Source;
			this.Target = Target;
			this.ApplyByDefault = true;
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x000559BE File Offset: 0x00053BBE
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x000559C6 File Offset: 0x00053BC6
		public IntPtr Source { get; set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x000559CF File Offset: 0x00053BCF
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x000559D7 File Offset: 0x00053BD7
		public IntPtr Target { get; set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000559E0 File Offset: 0x00053BE0
		// (set) Token: 0x06001A98 RID: 6808 RVA: 0x000559E8 File Offset: 0x00053BE8
		public bool ApplyByDefault { get; set; }

		// Token: 0x06001A99 RID: 6809 RVA: 0x000559F4 File Offset: 0x00053BF4
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CreateNativeDetourRequest");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x00055A40 File Offset: 0x00053C40
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Source = ");
			builder.Append(this.Source.ToString());
			builder.Append(", Target = ");
			builder.Append(this.Target.ToString());
			builder.Append(", ApplyByDefault = ");
			builder.Append(this.ApplyByDefault.ToString());
			return true;
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x00055AC3 File Offset: 0x00053CC3
		[CompilerGenerated]
		public static bool operator !=(CreateNativeDetourRequest left, CreateNativeDetourRequest right)
		{
			return !(left == right);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00055ACF File Offset: 0x00053CCF
		[CompilerGenerated]
		public static bool operator ==(CreateNativeDetourRequest left, CreateNativeDetourRequest right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x00055AD9 File Offset: 0x00053CD9
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<IntPtr>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<IntPtr>.Default.GetHashCode(this.<Target>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<ApplyByDefault>k__BackingField);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x00055B19 File Offset: 0x00053D19
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is CreateNativeDetourRequest && this.Equals((CreateNativeDetourRequest)obj);
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x00055B34 File Offset: 0x00053D34
		[CompilerGenerated]
		public bool Equals(CreateNativeDetourRequest other)
		{
			return EqualityComparer<IntPtr>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<IntPtr>.Default.Equals(this.<Target>k__BackingField, other.<Target>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<ApplyByDefault>k__BackingField, other.<ApplyByDefault>k__BackingField);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x00055B89 File Offset: 0x00053D89
		[CompilerGenerated]
		public void Deconstruct(out IntPtr Source, out IntPtr Target)
		{
			Source = this.Source;
			Target = this.Target;
		}
	}
}
