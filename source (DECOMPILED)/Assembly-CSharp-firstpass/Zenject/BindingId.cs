using System;
using System.Diagnostics;

namespace Zenject
{
	// Token: 0x020000C7 RID: 199
	[DebuggerStepThrough]
	public class BindingId : IEquatable<BindingId>
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x0000BA1F File Offset: 0x00009C1F
		public BindingId(Type type, object identifier)
		{
			this.Type = type;
			this.Identifier = identifier;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x0000BA35 File Offset: 0x00009C35
		public override int GetHashCode()
		{
			return (17 * 29 + this.Type.GetHashCode()) * 29 + ((this.Identifier == null) ? 0 : this.Identifier.GetHashCode());
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x0000BA62 File Offset: 0x00009C62
		public override bool Equals(object other)
		{
			return other is BindingId && (BindingId)other == this;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x0000BA7A File Offset: 0x00009C7A
		public bool Equals(BindingId that)
		{
			return this == that;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000BA83 File Offset: 0x00009C83
		public static bool operator ==(BindingId left, BindingId right)
		{
			return left.Type == right.Type && object.Equals(left.Identifier, right.Identifier);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000BAAB File Offset: 0x00009CAB
		public static bool operator !=(BindingId left, BindingId right)
		{
			return !left.Equals(right);
		}

		// Token: 0x040000BA RID: 186
		public readonly Type Type;

		// Token: 0x040000BB RID: 187
		public readonly object Identifier;
	}
}
