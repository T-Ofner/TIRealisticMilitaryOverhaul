using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core
{
	// Token: 0x020004C0 RID: 1216
	[NullableContext(1)]
	[Nullable(0)]
	[CLSCompliant(true)]
	internal readonly struct CreateDetourRequest : IEquatable<CreateDetourRequest>
	{
		// Token: 0x06001A81 RID: 6785 RVA: 0x0005575A File Offset: 0x0005395A
		public CreateDetourRequest(MethodBase Source, MethodBase Target)
		{
			this.CreateSourceCloneIfNotILClone = false;
			this.Source = Source;
			this.Target = Target;
			this.ApplyByDefault = true;
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x00055778 File Offset: 0x00053978
		// (set) Token: 0x06001A83 RID: 6787 RVA: 0x00055780 File Offset: 0x00053980
		public MethodBase Source { get; set; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001A84 RID: 6788 RVA: 0x00055789 File Offset: 0x00053989
		// (set) Token: 0x06001A85 RID: 6789 RVA: 0x00055791 File Offset: 0x00053991
		public MethodBase Target { get; set; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x0005579A File Offset: 0x0005399A
		// (set) Token: 0x06001A87 RID: 6791 RVA: 0x000557A2 File Offset: 0x000539A2
		public bool ApplyByDefault { get; set; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x000557AB File Offset: 0x000539AB
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x000557B3 File Offset: 0x000539B3
		public bool CreateSourceCloneIfNotILClone { get; set; }

		// Token: 0x06001A8A RID: 6794 RVA: 0x000557BC File Offset: 0x000539BC
		[NullableContext(0)]
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CreateDetourRequest");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00055808 File Offset: 0x00053A08
		[NullableContext(0)]
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Source = ");
			builder.Append(this.Source);
			builder.Append(", Target = ");
			builder.Append(this.Target);
			builder.Append(", ApplyByDefault = ");
			builder.Append(this.ApplyByDefault.ToString());
			builder.Append(", CreateSourceCloneIfNotILClone = ");
			builder.Append(this.CreateSourceCloneIfNotILClone.ToString());
			return true;
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00055896 File Offset: 0x00053A96
		[CompilerGenerated]
		public static bool operator !=(CreateDetourRequest left, CreateDetourRequest right)
		{
			return !(left == right);
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x000558A2 File Offset: 0x00053AA2
		[CompilerGenerated]
		public static bool operator ==(CreateDetourRequest left, CreateDetourRequest right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x000558AC File Offset: 0x00053AAC
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<MethodBase>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<MethodBase>.Default.GetHashCode(this.<Target>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<ApplyByDefault>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<CreateSourceCloneIfNotILClone>k__BackingField);
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0005590E File Offset: 0x00053B0E
		[NullableContext(0)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is CreateDetourRequest && this.Equals((CreateDetourRequest)obj);
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00055928 File Offset: 0x00053B28
		[CompilerGenerated]
		public bool Equals(CreateDetourRequest other)
		{
			return EqualityComparer<MethodBase>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<MethodBase>.Default.Equals(this.<Target>k__BackingField, other.<Target>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<ApplyByDefault>k__BackingField, other.<ApplyByDefault>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<CreateSourceCloneIfNotILClone>k__BackingField, other.<CreateSourceCloneIfNotILClone>k__BackingField);
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00055995 File Offset: 0x00053B95
		[CompilerGenerated]
		public void Deconstruct(out MethodBase Source, out MethodBase Target)
		{
			Source = this.Source;
			Target = this.Target;
		}
	}
}
