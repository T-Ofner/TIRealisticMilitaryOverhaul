using System;
using System.Diagnostics;

namespace System
{
	// Token: 0x02000224 RID: 548
	[DebuggerStepThrough]
	[Serializable]
	public struct Nullable<T> where T : struct
	{
		// Token: 0x060019E5 RID: 6629 RVA: 0x00060802 File Offset: 0x0005EA02
		public Nullable(T value)
		{
			this.has_value = true;
			this.value = value;
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060019E6 RID: 6630 RVA: 0x00060812 File Offset: 0x0005EA12
		public bool HasValue
		{
			get
			{
				return this.has_value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0006081A File Offset: 0x0005EA1A
		public T Value
		{
			get
			{
				if (!this.has_value)
				{
					throw new InvalidOperationException("Nullable object must have a value.");
				}
				return this.value;
			}
		}

		// Token: 0x060019E8 RID: 6632 RVA: 0x00060835 File Offset: 0x0005EA35
		public override bool Equals(object other)
		{
			if (other == null)
			{
				return !this.has_value;
			}
			return other is T? && this.Equals((T?)other);
		}

		// Token: 0x060019E9 RID: 6633 RVA: 0x0006085A File Offset: 0x0005EA5A
		private bool Equals(T? other)
		{
			return other.has_value == this.has_value && (!this.has_value || other.value.Equals(this.value));
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00060893 File Offset: 0x0005EA93
		public override int GetHashCode()
		{
			if (!this.has_value)
			{
				return 0;
			}
			return this.value.GetHashCode();
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x000608B0 File Offset: 0x0005EAB0
		public T GetValueOrDefault()
		{
			return this.value;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000608B8 File Offset: 0x0005EAB8
		public T GetValueOrDefault(T defaultValue)
		{
			if (!this.has_value)
			{
				return defaultValue;
			}
			return this.value;
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x000608CA File Offset: 0x0005EACA
		public override string ToString()
		{
			if (this.has_value)
			{
				return this.value.ToString();
			}
			return string.Empty;
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x000608EB File Offset: 0x0005EAEB
		public static implicit operator T?(T value)
		{
			return new T?(value);
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x000608F3 File Offset: 0x0005EAF3
		public static explicit operator T(T? value)
		{
			return value.Value;
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x000608FC File Offset: 0x0005EAFC
		private static object Box(T? o)
		{
			if (!o.has_value)
			{
				return null;
			}
			return o.value;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00060914 File Offset: 0x0005EB14
		private static T? Unbox(object o)
		{
			if (o == null)
			{
				return null;
			}
			return new T?((T)((object)o));
		}

		// Token: 0x04000CD4 RID: 3284
		internal T value;

		// Token: 0x04000CD5 RID: 3285
		internal bool has_value;
	}
}
