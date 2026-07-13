using System;

namespace System.Threading
{
	// Token: 0x0200044D RID: 1101
	internal class AtomicBoolean
	{
		// Token: 0x060034B5 RID: 13493 RVA: 0x000C35F8 File Offset: 0x000C17F8
		public bool CompareAndExchange(bool expected, bool newVal)
		{
			int num = (newVal ? 1 : 0);
			int num2 = (expected ? 1 : 0);
			return Interlocked.CompareExchange(ref this.flag, num, num2) == num2;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x000C3625 File Offset: 0x000C1825
		public static AtomicBoolean FromValue(bool value)
		{
			return new AtomicBoolean
			{
				Value = value
			};
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x000C3633 File Offset: 0x000C1833
		public bool TrySet()
		{
			return !this.Exchange(true);
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x000C363F File Offset: 0x000C183F
		public bool TryRelaxedSet()
		{
			return this.flag == 0 && !this.Exchange(true);
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x000C3658 File Offset: 0x000C1858
		public bool Exchange(bool newVal)
		{
			int num = (newVal ? 1 : 0);
			return Interlocked.Exchange(ref this.flag, num) == 1;
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x000C367C File Offset: 0x000C187C
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x000C3687 File Offset: 0x000C1887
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

		// Token: 0x060034BC RID: 13500 RVA: 0x000C3691 File Offset: 0x000C1891
		public bool Equals(AtomicBoolean rhs)
		{
			return this.flag == rhs.flag;
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x000C36A1 File Offset: 0x000C18A1
		public override bool Equals(object rhs)
		{
			return rhs is AtomicBoolean && this.Equals((AtomicBoolean)rhs);
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x000C36B9 File Offset: 0x000C18B9
		public override int GetHashCode()
		{
			return this.flag.GetHashCode();
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x000C36C6 File Offset: 0x000C18C6
		public static explicit operator bool(AtomicBoolean rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x000C36CE File Offset: 0x000C18CE
		public static implicit operator AtomicBoolean(bool rhs)
		{
			return AtomicBoolean.FromValue(rhs);
		}

		// Token: 0x04001C28 RID: 7208
		private int flag;

		// Token: 0x04001C29 RID: 7209
		private const int UnSet = 0;

		// Token: 0x04001C2A RID: 7210
		private const int Set = 1;
	}
}
