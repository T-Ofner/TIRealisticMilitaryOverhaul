using System;

namespace System.Collections
{
	// Token: 0x020009BF RID: 2495
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x06005C41 RID: 23617 RVA: 0x00131548 File Offset: 0x0012F748
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
			this._comparer = comparer;
			this._hcp = hashCodeProvider;
		}

		// Token: 0x06005C42 RID: 23618 RVA: 0x00131560 File Offset: 0x0012F760
		public int Compare(object a, object b)
		{
			if (a == b)
			{
				return 0;
			}
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			if (this._comparer != null)
			{
				return this._comparer.Compare(a, b);
			}
			IComparable comparable = a as IComparable;
			if (comparable != null)
			{
				return comparable.CompareTo(b);
			}
			throw new ArgumentException(Environment.GetResourceString("At least one object must implement IComparable."));
		}

		// Token: 0x06005C43 RID: 23619 RVA: 0x001315B4 File Offset: 0x0012F7B4
		public bool Equals(object a, object b)
		{
			return this.Compare(a, b) == 0;
		}

		// Token: 0x06005C44 RID: 23620 RVA: 0x001315C1 File Offset: 0x0012F7C1
		public int GetHashCode(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (this._hcp != null)
			{
				return this._hcp.GetHashCode(obj);
			}
			return obj.GetHashCode();
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06005C45 RID: 23621 RVA: 0x001315EC File Offset: 0x0012F7EC
		internal IComparer Comparer
		{
			get
			{
				return this._comparer;
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06005C46 RID: 23622 RVA: 0x001315F4 File Offset: 0x0012F7F4
		internal IHashCodeProvider HashCodeProvider
		{
			get
			{
				return this._hcp;
			}
		}

		// Token: 0x04002F3C RID: 12092
		private IComparer _comparer;

		// Token: 0x04002F3D RID: 12093
		private IHashCodeProvider _hcp;
	}
}
