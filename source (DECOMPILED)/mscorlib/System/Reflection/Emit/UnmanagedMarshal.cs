using System;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	// Token: 0x02000383 RID: 899
	[Obsolete("An alternate API is available: Emit the MarshalAs custom attribute instead.")]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class UnmanagedMarshal
	{
		// Token: 0x060029B1 RID: 10673 RVA: 0x000941EE File Offset: 0x000923EE
		private UnmanagedMarshal(UnmanagedType maint, int cnt)
		{
			this.count = cnt;
			this.t = maint;
			this.tbase = maint;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x0009420B File Offset: 0x0009240B
		private UnmanagedMarshal(UnmanagedType maint, UnmanagedType elemt)
		{
			this.count = 0;
			this.t = maint;
			this.tbase = elemt;
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060029B3 RID: 10675 RVA: 0x00094228 File Offset: 0x00092428
		public UnmanagedType BaseType
		{
			get
			{
				if (this.t == UnmanagedType.LPArray)
				{
					throw new ArgumentException();
				}
				if (this.t == UnmanagedType.SafeArray)
				{
					throw new ArgumentException();
				}
				return this.tbase;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060029B4 RID: 10676 RVA: 0x00094250 File Offset: 0x00092450
		public int ElementCount
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x00094258 File Offset: 0x00092458
		public UnmanagedType GetUnmanagedType
		{
			get
			{
				return this.t;
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060029B6 RID: 10678 RVA: 0x00094260 File Offset: 0x00092460
		public Guid IIDGuid
		{
			get
			{
				return new Guid(this.guid);
			}
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x0009426D File Offset: 0x0009246D
		public static UnmanagedMarshal DefineByValArray(int elemCount)
		{
			return new UnmanagedMarshal(UnmanagedType.ByValArray, elemCount);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x00094277 File Offset: 0x00092477
		public static UnmanagedMarshal DefineByValTStr(int elemCount)
		{
			return new UnmanagedMarshal(UnmanagedType.ByValTStr, elemCount);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00094281 File Offset: 0x00092481
		public static UnmanagedMarshal DefineLPArray(UnmanagedType elemType)
		{
			return new UnmanagedMarshal(UnmanagedType.LPArray, elemType);
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x0009428B File Offset: 0x0009248B
		public static UnmanagedMarshal DefineSafeArray(UnmanagedType elemType)
		{
			return new UnmanagedMarshal(UnmanagedType.SafeArray, elemType);
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x00094295 File Offset: 0x00092495
		public static UnmanagedMarshal DefineUnmanagedMarshal(UnmanagedType unmanagedType)
		{
			return new UnmanagedMarshal(unmanagedType, unmanagedType);
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x000942A0 File Offset: 0x000924A0
		internal static UnmanagedMarshal DefineCustom(Type typeref, string cookie, string mtype, Guid id)
		{
			UnmanagedMarshal unmanagedMarshal = new UnmanagedMarshal(UnmanagedType.CustomMarshaler, UnmanagedType.CustomMarshaler);
			unmanagedMarshal.mcookie = cookie;
			unmanagedMarshal.marshaltype = mtype;
			unmanagedMarshal.marshaltyperef = typeref;
			if (id == Guid.Empty)
			{
				unmanagedMarshal.guid = string.Empty;
			}
			else
			{
				unmanagedMarshal.guid = id.ToString();
			}
			return unmanagedMarshal;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x000942FA File Offset: 0x000924FA
		internal static UnmanagedMarshal DefineLPArrayInternal(UnmanagedType elemType, int sizeConst, int sizeParamIndex)
		{
			return new UnmanagedMarshal(UnmanagedType.LPArray, elemType)
			{
				count = sizeConst,
				param_num = sizeParamIndex,
				has_size = true
			};
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal UnmanagedMarshal()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001628 RID: 5672
		private int count;

		// Token: 0x04001629 RID: 5673
		private UnmanagedType t;

		// Token: 0x0400162A RID: 5674
		private UnmanagedType tbase;

		// Token: 0x0400162B RID: 5675
		private string guid;

		// Token: 0x0400162C RID: 5676
		private string mcookie;

		// Token: 0x0400162D RID: 5677
		private string marshaltype;

		// Token: 0x0400162E RID: 5678
		internal Type marshaltyperef;

		// Token: 0x0400162F RID: 5679
		private int param_num;

		// Token: 0x04001630 RID: 5680
		private bool has_size;
	}
}
