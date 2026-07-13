using System;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000358 RID: 856
	[ComVisible(true)]
	[Serializable]
	public struct EventToken
	{
		// Token: 0x06002662 RID: 9826 RVA: 0x00089047 File Offset: 0x00087247
		internal EventToken(int val)
		{
			this.tokValue = val;
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x00089050 File Offset: 0x00087250
		public override bool Equals(object obj)
		{
			bool flag = obj is EventToken;
			if (flag)
			{
				EventToken eventToken = (EventToken)obj;
				flag = this.tokValue == eventToken.tokValue;
			}
			return flag;
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x00089081 File Offset: 0x00087281
		public bool Equals(EventToken obj)
		{
			return this.tokValue == obj.tokValue;
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x00089091 File Offset: 0x00087291
		public static bool operator ==(EventToken a, EventToken b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x06002666 RID: 9830 RVA: 0x000890A4 File Offset: 0x000872A4
		public static bool operator !=(EventToken a, EventToken b)
		{
			return !object.Equals(a, b);
		}

		// Token: 0x06002667 RID: 9831 RVA: 0x000890BA File Offset: 0x000872BA
		public override int GetHashCode()
		{
			return this.tokValue;
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x000890BA File Offset: 0x000872BA
		public int Token
		{
			get
			{
				return this.tokValue;
			}
		}

		// Token: 0x04001408 RID: 5128
		internal int tokValue;

		// Token: 0x04001409 RID: 5129
		public static readonly EventToken Empty;
	}
}
