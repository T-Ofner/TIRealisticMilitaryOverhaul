using System;

namespace System.Threading
{
	// Token: 0x0200044C RID: 1100
	internal struct AtomicBooleanValue
	{
		// Token: 0x060034A9 RID: 13481 RVA: 0x000C3508 File Offset: 0x000C1708
		public bool CompareAndExchange(bool expected, bool newVal)
		{
			int num = (newVal ? 1 : 0);
			int num2 = (expected ? 1 : 0);
			return Interlocked.CompareExchange(ref this.flag, num, num2) == num2;
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x000C3538 File Offset: 0x000C1738
		public static AtomicBooleanValue FromValue(bool value)
		{
			return new AtomicBooleanValue
			{
				Value = value
			};
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x000C3556 File Offset: 0x000C1756
		public bool TrySet()
		{
			return !this.Exchange(true);
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x000C3562 File Offset: 0x000C1762
		public bool TryRelaxedSet()
		{
			return this.flag == 0 && !this.Exchange(true);
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x000C3578 File Offset: 0x000C1778
		public bool Exchange(bool newVal)
		{
			int num = (newVal ? 1 : 0);
			return Interlocked.Exchange(ref this.flag, num) == 1;
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x060034AE RID: 13486 RVA: 0x000C359C File Offset: 0x000C179C
		// (set) Token: 0x060034AF RID: 13487 RVA: 0x000C35A7 File Offset: 0x000C17A7
		public bool Value
		{
			get
			{
				return this.flag == 1;
			}
			set
			{
				this.Exchange(value);
			}
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x000C35B1 File Offset: 0x000C17B1
		public bool Equals(AtomicBooleanValue rhs)
		{
			return this.flag == rhs.flag;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x000C35C1 File Offset: 0x000C17C1
		public override bool Equals(object rhs)
		{
			return rhs is AtomicBooleanValue && this.Equals((AtomicBooleanValue)rhs);
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x000C35D9 File Offset: 0x000C17D9
		public override int GetHashCode()
		{
			return this.flag.GetHashCode();
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000C35E6 File Offset: 0x000C17E6
		public static explicit operator bool(AtomicBooleanValue rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000C35EF File Offset: 0x000C17EF
		public static implicit operator AtomicBooleanValue(bool rhs)
		{
			return AtomicBooleanValue.FromValue(rhs);
		}

		// Token: 0x04001C25 RID: 7205
		private int flag;

		// Token: 0x04001C26 RID: 7206
		private const int UnSet = 0;

		// Token: 0x04001C27 RID: 7207
		private const int Set = 1;
	}
}
