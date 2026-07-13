using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace System
{
	// Token: 0x020000EB RID: 235
	[Serializable]
	public class Tuple<T1, T2> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple
	{
		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x0002EF2B File Offset: 0x0002D12B
		public T1 Item1
		{
			get
			{
				return this.m_Item1;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0002EF33 File Offset: 0x0002D133
		public T2 Item2
		{
			get
			{
				return this.m_Item2;
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0002EF3B File Offset: 0x0002D13B
		public Tuple(T1 item1, T2 item2)
		{
			this.m_Item1 = item1;
			this.m_Item2 = item2;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002EDF2 File Offset: 0x0002CFF2
		public override bool Equals(object obj)
		{
			return ((IStructuralEquatable)this).Equals(obj, ObjectEqualityComparer.Default);
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0002EF54 File Offset: 0x0002D154
		bool IStructuralEquatable.Equals(object other, IEqualityComparer comparer)
		{
			if (other == null)
			{
				return false;
			}
			Tuple<T1, T2> tuple = other as Tuple<T1, T2>;
			return tuple != null && comparer.Equals(this.m_Item1, tuple.m_Item1) && comparer.Equals(this.m_Item2, tuple.m_Item2);
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0002EE3A File Offset: 0x0002D03A
		int IComparable.CompareTo(object obj)
		{
			return ((IStructuralComparable)this).CompareTo(obj, LowLevelComparer.Default);
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002EFB0 File Offset: 0x0002D1B0
		int IStructuralComparable.CompareTo(object other, IComparer comparer)
		{
			if (other == null)
			{
				return 1;
			}
			Tuple<T1, T2> tuple = other as Tuple<T1, T2>;
			if (tuple == null)
			{
				throw new ArgumentException(SR.Format("Argument must be of type {0}.", base.GetType().ToString()), "other");
			}
			int num = comparer.Compare(this.m_Item1, tuple.m_Item1);
			if (num != 0)
			{
				return num;
			}
			return comparer.Compare(this.m_Item2, tuple.m_Item2);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0002EEA0 File Offset: 0x0002D0A0
		public override int GetHashCode()
		{
			return ((IStructuralEquatable)this).GetHashCode(ObjectEqualityComparer.Default);
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0002F02C File Offset: 0x0002D22C
		int IStructuralEquatable.GetHashCode(IEqualityComparer comparer)
		{
			return Tuple.CombineHashCodes(comparer.GetHashCode(this.m_Item1), comparer.GetHashCode(this.m_Item2));
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002EEC0 File Offset: 0x0002D0C0
		int ITupleInternal.GetHashCode(IEqualityComparer comparer)
		{
			return ((IStructuralEquatable)this).GetHashCode(comparer);
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0002F058 File Offset: 0x0002D258
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("(");
			return ((ITupleInternal)this).ToString(stringBuilder);
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0002F080 File Offset: 0x0002D280
		string ITupleInternal.ToString(StringBuilder sb)
		{
			sb.Append(this.m_Item1);
			sb.Append(", ");
			sb.Append(this.m_Item2);
			sb.Append(')');
			return sb.ToString();
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x0001EFC9 File Offset: 0x0001D1C9
		int ITuple.Length
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000153 RID: 339
		object ITuple.this[int index]
		{
			get
			{
				if (index == 0)
				{
					return this.Item1;
				}
				if (index != 1)
				{
					throw new IndexOutOfRangeException();
				}
				return this.Item2;
			}
		}

		// Token: 0x040006DA RID: 1754
		private readonly T1 m_Item1;

		// Token: 0x040006DB RID: 1755
		private readonly T2 m_Item2;
	}
}
