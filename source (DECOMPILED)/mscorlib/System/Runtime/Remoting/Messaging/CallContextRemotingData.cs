using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020007F6 RID: 2038
	[Serializable]
	internal class CallContextRemotingData : ICloneable
	{
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060051CE RID: 20942 RVA: 0x001219A3 File Offset: 0x0011FBA3
		// (set) Token: 0x060051CF RID: 20943 RVA: 0x001219AB File Offset: 0x0011FBAB
		internal string LogicalCallID
		{
			get
			{
				return this._logicalCallID;
			}
			set
			{
				this._logicalCallID = value;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060051D0 RID: 20944 RVA: 0x001219B4 File Offset: 0x0011FBB4
		internal bool HasInfo
		{
			get
			{
				return this._logicalCallID != null;
			}
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x001219BF File Offset: 0x0011FBBF
		public object Clone()
		{
			return new CallContextRemotingData
			{
				LogicalCallID = this.LogicalCallID
			};
		}

		// Token: 0x04002AD1 RID: 10961
		private string _logicalCallID;
	}
}
