using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MonoMod.Logs
{
	// Token: 0x020007EC RID: 2028
	internal readonly struct MessageHole : IEquatable<MessageHole>
	{
		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x0600263D RID: 9789 RVA: 0x000849D0 File Offset: 0x00082BD0
		public int Start { get; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x0600263E RID: 9790 RVA: 0x000849D8 File Offset: 0x00082BD8
		public int End { get; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x0600263F RID: 9791 RVA: 0x000849E0 File Offset: 0x00082BE0
		[Nullable(2)]
		public object Value
		{
			[NullableContext(2)]
			get;
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06002640 RID: 9792 RVA: 0x000849E8 File Offset: 0x00082BE8
		public bool IsValueUnrepresentable { get; }

		// Token: 0x06002641 RID: 9793 RVA: 0x000849F0 File Offset: 0x00082BF0
		public MessageHole(int start, int end)
		{
			this.Value = null;
			this.IsValueUnrepresentable = true;
			this.Start = start;
			this.End = end;
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x00084A0E File Offset: 0x00082C0E
		[NullableContext(2)]
		public MessageHole(int start, int end, object value)
		{
			this.Value = value;
			this.IsValueUnrepresentable = false;
			this.Start = start;
			this.End = end;
		}

		// Token: 0x06002643 RID: 9795 RVA: 0x00084A2C File Offset: 0x00082C2C
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MessageHole");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06002644 RID: 9796 RVA: 0x00084A78 File Offset: 0x00082C78
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Start = ");
			builder.Append(this.Start.ToString());
			builder.Append(", End = ");
			builder.Append(this.End.ToString());
			builder.Append(", Value = ");
			builder.Append(this.Value);
			builder.Append(", IsValueUnrepresentable = ");
			builder.Append(this.IsValueUnrepresentable.ToString());
			return true;
		}

		// Token: 0x06002645 RID: 9797 RVA: 0x00084B14 File Offset: 0x00082D14
		[CompilerGenerated]
		public static bool operator !=(MessageHole left, MessageHole right)
		{
			return !(left == right);
		}

		// Token: 0x06002646 RID: 9798 RVA: 0x00084B20 File Offset: 0x00082D20
		[CompilerGenerated]
		public static bool operator ==(MessageHole left, MessageHole right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x00084B2C File Offset: 0x00082D2C
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<int>.Default.GetHashCode(this.<Start>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<End>k__BackingField)) * -1521134295 + EqualityComparer<object>.Default.GetHashCode(this.<Value>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsValueUnrepresentable>k__BackingField);
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x00084B8E File Offset: 0x00082D8E
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is MessageHole && this.Equals((MessageHole)obj);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00084BA8 File Offset: 0x00082DA8
		[CompilerGenerated]
		public bool Equals(MessageHole other)
		{
			return EqualityComparer<int>.Default.Equals(this.<Start>k__BackingField, other.<Start>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<End>k__BackingField, other.<End>k__BackingField) && EqualityComparer<object>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsValueUnrepresentable>k__BackingField, other.<IsValueUnrepresentable>k__BackingField);
		}
	}
}
