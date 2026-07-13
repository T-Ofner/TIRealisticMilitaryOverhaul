using System;

namespace ModestTree.Util
{
	// Token: 0x02000016 RID: 22
	public class ValuePair<T1, T2, T3>
	{
		// Token: 0x060000C9 RID: 201 RVA: 0x000035A7 File Offset: 0x000017A7
		public ValuePair()
		{
			this.First = default(T1);
			this.Second = default(T2);
			this.Third = default(T3);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x000035D3 File Offset: 0x000017D3
		public ValuePair(T1 first, T2 second, T3 third)
		{
			this.First = first;
			this.Second = second;
			this.Third = third;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000035F0 File Offset: 0x000017F0
		public override bool Equals(object obj)
		{
			ValuePair<T1, T2, T3> valuePair = obj as ValuePair<T1, T2, T3>;
			return valuePair != null && this.Equals(valuePair);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003610 File Offset: 0x00001810
		public bool Equals(ValuePair<T1, T2, T3> that)
		{
			return that != null && (object.Equals(this.First, that.First) && object.Equals(this.Second, that.Second)) && object.Equals(this.Third, that.Third);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000367C File Offset: 0x0000187C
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
			return num5 + num6;
		}

		// Token: 0x0400000A RID: 10
		public readonly T1 First;

		// Token: 0x0400000B RID: 11
		public readonly T2 Second;

		// Token: 0x0400000C RID: 12
		public readonly T3 Third;
	}
}
