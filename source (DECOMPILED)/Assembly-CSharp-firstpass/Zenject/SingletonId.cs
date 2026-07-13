using System;
using System.Diagnostics;

namespace Zenject
{
	// Token: 0x020000FE RID: 254
	[DebuggerStepThrough]
	public class SingletonId : IEquatable<SingletonId>
	{
		// Token: 0x060005F3 RID: 1523 RVA: 0x0000F7F3 File Offset: 0x0000D9F3
		public SingletonId(Type concreteType, object concreteIdentifier)
		{
			this.ConcreteType = concreteType;
			this.ConcreteIdentifier = concreteIdentifier;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0000F809 File Offset: 0x0000DA09
		public override int GetHashCode()
		{
			return (17 * 29 + this.ConcreteType.GetHashCode()) * 29 + ((this.ConcreteIdentifier == null) ? 0 : this.ConcreteIdentifier.GetHashCode());
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000F836 File Offset: 0x0000DA36
		public override bool Equals(object other)
		{
			return other is SingletonId && (SingletonId)other == this;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0000F84E File Offset: 0x0000DA4E
		public bool Equals(SingletonId that)
		{
			return this == that;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0000F857 File Offset: 0x0000DA57
		public static bool operator ==(SingletonId left, SingletonId right)
		{
			return left.ConcreteType == right.ConcreteType && object.Equals(left.ConcreteIdentifier, right.ConcreteIdentifier);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0000F87F File Offset: 0x0000DA7F
		public static bool operator !=(SingletonId left, SingletonId right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04000126 RID: 294
		public readonly Type ConcreteType;

		// Token: 0x04000127 RID: 295
		public readonly object ConcreteIdentifier;
	}
}
