using System;
using System.Collections;

namespace System.Security.AccessControl
{
	// Token: 0x020005F0 RID: 1520
	public abstract class GenericAcl : ICollection, IEnumerable
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x060042B0 RID: 17072
		public abstract int BinaryLength { get; }

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x060042B1 RID: 17073
		public abstract int Count { get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x060042B2 RID: 17074 RVA: 0x00015ED5 File Offset: 0x000140D5
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000B15 RID: 2837
		public abstract GenericAce this[int index] { get; set; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060042B5 RID: 17077
		public abstract byte Revision { get; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060042B6 RID: 17078 RVA: 0x00002119 File Offset: 0x00000319
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060042B7 RID: 17079 RVA: 0x000EBC50 File Offset: 0x000E9E50
		public void CopyTo(GenericAce[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || array.Length - index < this.Count)
			{
				throw new ArgumentOutOfRangeException("index", "Index must be non-negative integer and must not exceed array length - count");
			}
			for (int i = 0; i < this.Count; i++)
			{
				array[i + index] = this[i];
			}
		}

		// Token: 0x060042B8 RID: 17080 RVA: 0x000EBCA9 File Offset: 0x000E9EA9
		void ICollection.CopyTo(Array array, int index)
		{
			this.CopyTo((GenericAce[])array, index);
		}

		// Token: 0x060042B9 RID: 17081
		public abstract void GetBinaryForm(byte[] binaryForm, int offset);

		// Token: 0x060042BA RID: 17082 RVA: 0x000EBCB8 File Offset: 0x000E9EB8
		public AceEnumerator GetEnumerator()
		{
			return new AceEnumerator(this);
		}

		// Token: 0x060042BB RID: 17083 RVA: 0x000EBCC0 File Offset: 0x000E9EC0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060042BC RID: 17084
		internal abstract string GetSddlForm(ControlFlags sdFlags, bool isDacl);

		// Token: 0x040021BE RID: 8638
		public static readonly byte AclRevision = 2;

		// Token: 0x040021BF RID: 8639
		public static readonly byte AclRevisionDS = 4;

		// Token: 0x040021C0 RID: 8640
		public static readonly int MaxBinaryLength = 65536;
	}
}
