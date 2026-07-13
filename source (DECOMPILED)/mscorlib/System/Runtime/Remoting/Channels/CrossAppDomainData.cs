using System;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x0200079B RID: 1947
	[Serializable]
	internal class CrossAppDomainData
	{
		// Token: 0x06004FAB RID: 20395 RVA: 0x0011ED9A File Offset: 0x0011CF9A
		internal CrossAppDomainData(int domainId)
		{
			this._ContextID = 0;
			this._DomainID = domainId;
			this._processGuid = RemotingConfiguration.ProcessId;
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06004FAC RID: 20396 RVA: 0x0011EDC0 File Offset: 0x0011CFC0
		internal int DomainID
		{
			get
			{
				return this._DomainID;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06004FAD RID: 20397 RVA: 0x0011EDC8 File Offset: 0x0011CFC8
		internal string ProcessID
		{
			get
			{
				return this._processGuid;
			}
		}

		// Token: 0x04002A56 RID: 10838
		private object _ContextID;

		// Token: 0x04002A57 RID: 10839
		private int _DomainID;

		// Token: 0x04002A58 RID: 10840
		private string _processGuid;
	}
}
