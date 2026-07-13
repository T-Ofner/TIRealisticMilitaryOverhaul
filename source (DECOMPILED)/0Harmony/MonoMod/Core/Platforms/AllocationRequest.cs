using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004DE RID: 1246
	internal readonly struct AllocationRequest : IEquatable<AllocationRequest>
	{
		// Token: 0x06001B56 RID: 6998 RVA: 0x00057D68 File Offset: 0x00055F68
		public AllocationRequest(int Size)
		{
			this.Executable = false;
			this.Size = Size;
			this.Alignment = 8;
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001B57 RID: 6999 RVA: 0x00057D7F File Offset: 0x00055F7F
		// (set) Token: 0x06001B58 RID: 7000 RVA: 0x00057D87 File Offset: 0x00055F87
		public int Size { get; set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001B59 RID: 7001 RVA: 0x00057D90 File Offset: 0x00055F90
		// (set) Token: 0x06001B5A RID: 7002 RVA: 0x00057D98 File Offset: 0x00055F98
		public int Alignment { get; set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001B5B RID: 7003 RVA: 0x00057DA1 File Offset: 0x00055FA1
		// (set) Token: 0x06001B5C RID: 7004 RVA: 0x00057DA9 File Offset: 0x00055FA9
		public bool Executable { get; set; }

		// Token: 0x06001B5D RID: 7005 RVA: 0x00057DB4 File Offset: 0x00055FB4
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("AllocationRequest");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x00057E00 File Offset: 0x00056000
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Size = ");
			builder.Append(this.Size.ToString());
			builder.Append(", Alignment = ");
			builder.Append(this.Alignment.ToString());
			builder.Append(", Executable = ");
			builder.Append(this.Executable.ToString());
			return true;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x00057E83 File Offset: 0x00056083
		[CompilerGenerated]
		public static bool operator !=(AllocationRequest left, AllocationRequest right)
		{
			return !(left == right);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x00057E8F File Offset: 0x0005608F
		[CompilerGenerated]
		public static bool operator ==(AllocationRequest left, AllocationRequest right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x00057E99 File Offset: 0x00056099
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<int>.Default.GetHashCode(this.<Size>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Alignment>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<Executable>k__BackingField);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x00057ED9 File Offset: 0x000560D9
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is AllocationRequest && this.Equals((AllocationRequest)obj);
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x00057EF4 File Offset: 0x000560F4
		[CompilerGenerated]
		public bool Equals(AllocationRequest other)
		{
			return EqualityComparer<int>.Default.Equals(this.<Size>k__BackingField, other.<Size>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Alignment>k__BackingField, other.<Alignment>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<Executable>k__BackingField, other.<Executable>k__BackingField);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x00057F49 File Offset: 0x00056149
		[CompilerGenerated]
		public void Deconstruct(out int Size)
		{
			Size = this.Size;
		}
	}
}
