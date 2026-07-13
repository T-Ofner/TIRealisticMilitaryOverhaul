using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Core.Platforms
{
	// Token: 0x020004DB RID: 1243
	[NullableContext(1)]
	[Nullable(0)]
	internal readonly struct NativeDetourInfo : IEquatable<NativeDetourInfo>
	{
		// Token: 0x06001B3E RID: 6974 RVA: 0x00057AD2 File Offset: 0x00055CD2
		public NativeDetourInfo(IntPtr From, IntPtr To, INativeDetourKind InternalKind, [Nullable(2)] IDisposable InternalData)
		{
			this.From = From;
			this.To = To;
			this.InternalKind = InternalKind;
			this.InternalData = InternalData;
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x00057AF1 File Offset: 0x00055CF1
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x00057AF9 File Offset: 0x00055CF9
		public IntPtr From { get; set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001B41 RID: 6977 RVA: 0x00057B02 File Offset: 0x00055D02
		// (set) Token: 0x06001B42 RID: 6978 RVA: 0x00057B0A File Offset: 0x00055D0A
		public IntPtr To { get; set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001B43 RID: 6979 RVA: 0x00057B13 File Offset: 0x00055D13
		// (set) Token: 0x06001B44 RID: 6980 RVA: 0x00057B1B File Offset: 0x00055D1B
		public INativeDetourKind InternalKind { get; set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001B45 RID: 6981 RVA: 0x00057B24 File Offset: 0x00055D24
		// (set) Token: 0x06001B46 RID: 6982 RVA: 0x00057B2C File Offset: 0x00055D2C
		[Nullable(2)]
		public IDisposable InternalData
		{
			[NullableContext(2)]
			get;
			[NullableContext(2)]
			set;
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x00057B35 File Offset: 0x00055D35
		public int Size
		{
			get
			{
				return this.InternalKind.Size;
			}
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x00057B44 File Offset: 0x00055D44
		[NullableContext(0)]
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("NativeDetourInfo");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00057B90 File Offset: 0x00055D90
		[NullableContext(0)]
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("From = ");
			builder.Append(this.From.ToString());
			builder.Append(", To = ");
			builder.Append(this.To.ToString());
			builder.Append(", InternalKind = ");
			builder.Append(this.InternalKind);
			builder.Append(", InternalData = ");
			builder.Append(this.InternalData);
			builder.Append(", Size = ");
			builder.Append(this.Size.ToString());
			return true;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00057C45 File Offset: 0x00055E45
		[CompilerGenerated]
		public static bool operator !=(NativeDetourInfo left, NativeDetourInfo right)
		{
			return !(left == right);
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00057C51 File Offset: 0x00055E51
		[CompilerGenerated]
		public static bool operator ==(NativeDetourInfo left, NativeDetourInfo right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x00057C5C File Offset: 0x00055E5C
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<IntPtr>.Default.GetHashCode(this.<From>k__BackingField) * -1521134295 + EqualityComparer<IntPtr>.Default.GetHashCode(this.<To>k__BackingField)) * -1521134295 + EqualityComparer<INativeDetourKind>.Default.GetHashCode(this.<InternalKind>k__BackingField)) * -1521134295 + EqualityComparer<IDisposable>.Default.GetHashCode(this.<InternalData>k__BackingField);
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x00057CBE File Offset: 0x00055EBE
		[NullableContext(0)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is NativeDetourInfo && this.Equals((NativeDetourInfo)obj);
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x00057CD8 File Offset: 0x00055ED8
		[CompilerGenerated]
		public bool Equals(NativeDetourInfo other)
		{
			return EqualityComparer<IntPtr>.Default.Equals(this.<From>k__BackingField, other.<From>k__BackingField) && EqualityComparer<IntPtr>.Default.Equals(this.<To>k__BackingField, other.<To>k__BackingField) && EqualityComparer<INativeDetourKind>.Default.Equals(this.<InternalKind>k__BackingField, other.<InternalKind>k__BackingField) && EqualityComparer<IDisposable>.Default.Equals(this.<InternalData>k__BackingField, other.<InternalData>k__BackingField);
		}

		// Token: 0x06001B4F RID: 6991 RVA: 0x00057D45 File Offset: 0x00055F45
		[CompilerGenerated]
		public void Deconstruct(out IntPtr From, out IntPtr To, out INativeDetourKind InternalKind, [Nullable(2)] out IDisposable InternalData)
		{
			From = this.From;
			To = this.To;
			InternalKind = this.InternalKind;
			InternalData = this.InternalData;
		}
	}
}
