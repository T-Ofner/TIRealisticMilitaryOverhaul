using System;

namespace ModestTree.Util
{
	// Token: 0x02000017 RID: 23
	public class ValuePair<T1, T2, T3, T4>
	{
		// Token: 0x060000CE RID: 206 RVA: 0x00003703 File Offset: 0x00001903
		public ValuePair()
		{
			this.First = default(T1);
			this.Second = default(T2);
			this.Third = default(T3);
			this.Fourth = default(T4);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0000373B File Offset: 0x0000193B
		public ValuePair(T1 first, T2 second, T3 third, T4 fourth)
		{
			this.First = first;
			this.Second = second;
			this.Third = third;
			this.Fourth = fourth;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00003760 File Offset: 0x00001960
		public override bool Equals(object obj)
		{
			ValuePair<T1, T2, T3, T4> valuePair = obj as ValuePair<T1, T2, T3, T4>;
			return valuePair != null && this.Equals(valuePair);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00003780 File Offset: 0x00001980
		public bool Equals(ValuePair<T1, T2, T3, T4> that)
		{
			return that != null && (object.Equals(this.First, that.First) && object.Equals(this.Second, that.Second) && object.Equals(this.Third, that.Third)) && object.Equals(this.Fourth, that.Fourth);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00003808 File Offset: 0x00001A08
		public override int GetHashCode()
		{
			int num = 17 * 29;
			int num2;
			if (this.First != null)
			{
				T1 first = this.First;
				num2 = first.GetHashCode();
			}
			else
			{
				num2 = 0;
			}
			int num3 = (num + num2) * 29;
			int num4;
			if (this.Second != null)
			{
				T2 second = this.Second;
				num4 = second.GetHashCode();
			}
			else
			{
				num4 = 0;
			}
			int num5 = (num3 + num4) * 29;
			int num6;
			if (this.Third != null)
			{
				T3 third = this.Third;
				num6 = third.GetHashCode();
			}
			else
			{
				num6 = 0;
			}
			int num7 = (num5 + num6) * 29;
			int num8;
			if (this.Fourth != null)
			{
				T4 fourth = this.Fourth;
				num8 = fourth.GetHashCode();
			}
			else
			{
				num8 = 0;
			}
			return num7 + num8;
		}

		// Token: 0x0400000D RID: 13
		public readonly T1 First;

		// Token: 0x0400000E RID: 14
		public readonly T2 Second;

		// Token: 0x0400000F RID: 15
		public readonly T3 Third;

		// Token: 0x04000010 RID: 16
		public readonly T4 Fourth;
	}
}
