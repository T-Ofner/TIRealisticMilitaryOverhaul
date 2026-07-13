using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020001FE RID: 510
	[UsedByNativeCode]
	[StructLayout(LayoutKind.Sequential)]
	public class TrackedReference
	{
		// Token: 0x060015DF RID: 5599 RVA: 0x00018CE2 File Offset: 0x00016EE2
		protected TrackedReference()
		{
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x00023674 File Offset: 0x00021874
		public static bool operator ==(TrackedReference x, TrackedReference y)
		{
			bool flag = y == null && x == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = y == null;
				if (flag3)
				{
					flag2 = x.m_Ptr == IntPtr.Zero;
				}
				else
				{
					bool flag4 = x == null;
					if (flag4)
					{
						flag2 = y.m_Ptr == IntPtr.Zero;
					}
					else
					{
						flag2 = x.m_Ptr == y.m_Ptr;
					}
				}
			}
			return flag2;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000236E8 File Offset: 0x000218E8
		public static bool operator !=(TrackedReference x, TrackedReference y)
		{
			return !(x == y);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x00023704 File Offset: 0x00021904
		public override bool Equals(object o)
		{
			return o as TrackedReference == this;
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00023724 File Offset: 0x00021924
		public override int GetHashCode()
		{
			return (int)this.m_Ptr;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x00023744 File Offset: 0x00021944
		public static implicit operator bool(TrackedReference exists)
		{
			return exists != null;
		}

		// Token: 0x04000773 RID: 1907
		internal IntPtr m_Ptr;
	}
}
