using System;
using System.Runtime.InteropServices;
using System.Security.Policy;

namespace System.Runtime.Hosting
{
	// Token: 0x020006B9 RID: 1721
	[ComVisible(true)]
	[Serializable]
	public sealed class ActivationArguments : EvidenceBase
	{
		// Token: 0x0600496F RID: 18799 RVA: 0x00107D30 File Offset: 0x00105F30
		public ActivationArguments(ActivationContext activationData)
		{
			if (activationData == null)
			{
				throw new ArgumentNullException("activationData");
			}
			this._context = activationData;
			this._identity = activationData.Identity;
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x00107D59 File Offset: 0x00105F59
		public ActivationArguments(ApplicationIdentity applicationIdentity)
		{
			if (applicationIdentity == null)
			{
				throw new ArgumentNullException("applicationIdentity");
			}
			this._identity = applicationIdentity;
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x00107D76 File Offset: 0x00105F76
		public ActivationArguments(ActivationContext activationContext, string[] activationData)
		{
			if (activationContext == null)
			{
				throw new ArgumentNullException("activationContext");
			}
			this._context = activationContext;
			this._identity = activationContext.Identity;
			this._data = activationData;
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x00107DA6 File Offset: 0x00105FA6
		public ActivationArguments(ApplicationIdentity applicationIdentity, string[] activationData)
		{
			if (applicationIdentity == null)
			{
				throw new ArgumentNullException("applicationIdentity");
			}
			this._identity = applicationIdentity;
			this._data = activationData;
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06004973 RID: 18803 RVA: 0x00107DCA File Offset: 0x00105FCA
		public ActivationContext ActivationContext
		{
			get
			{
				return this._context;
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06004974 RID: 18804 RVA: 0x00107DD2 File Offset: 0x00105FD2
		public string[] ActivationData
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06004975 RID: 18805 RVA: 0x00107DDA File Offset: 0x00105FDA
		public ApplicationIdentity ApplicationIdentity
		{
			get
			{
				return this._identity;
			}
		}

		// Token: 0x0400267F RID: 9855
		private ActivationContext _context;

		// Token: 0x04002680 RID: 9856
		private ApplicationIdentity _identity;

		// Token: 0x04002681 RID: 9857
		private string[] _data;
	}
}
