using System;

namespace ModestTree.Util
{
	// Token: 0x02000015 RID: 21
	public class ValuePair<T1, T2>
	{
		// Token: 0x060000C4 RID: 196 RVA: 0x000034A5 File Offset: 0x000016A5
		public ValuePair()
		{
			this.First = default(T1);
			this.Second = default(T2);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x000034C5 File Offset: 0x000016C5
		public ValuePair(T1 first, T2 second)
		{
			this.First = first;
			this.Second = second;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x000034DC File Offset: 0x000016DC
		public override bool Equals(object obj)
		{
			ValuePair<T1, T2> valuePair = obj as ValuePair<T1, T2>;
			return valuePair != null && this.Equals(valuePair);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x000034FC File Offset: 0x000016FC
		public bool Equals(ValuePair<T1, T2> that)
		{
			return that != null && object.Equals(this.First, that.First) && object.Equals(this.Second, that.Second);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003548 File Offset: 0x00001748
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
			return num3 + num4;
		}

		// Token: 0x04000008 RID: 8
		public readonly T1 First;

		// Token: 0x04000009 RID: 9
		public readonly T2 Second;
	}
}
