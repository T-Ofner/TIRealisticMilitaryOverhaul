using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200057E RID: 1406
	[ComVisible(true)]
	public class TrustManagerContext
	{
		// Token: 0x06003F07 RID: 16135 RVA: 0x000E1E4A File Offset: 0x000E004A
		public TrustManagerContext()
			: this(TrustManagerUIContext.Run)
		{
		}

		// Token: 0x06003F08 RID: 16136 RVA: 0x000E1E53 File Offset: 0x000E0053
		public TrustManagerContext(TrustManagerUIContext uiContext)
		{
			this._ignorePersistedDecision = false;
			this._noPrompt = false;
			this._keepAlive = false;
			this._persist = false;
			this._ui = uiContext;
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x000E1E7E File Offset: 0x000E007E
		// (set) Token: 0x06003F0A RID: 16138 RVA: 0x000E1E86 File Offset: 0x000E0086
		public virtual bool IgnorePersistedDecision
		{
			get
			{
				return this._ignorePersistedDecision;
			}
			set
			{
				this._ignorePersistedDecision = value;
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x000E1E8F File Offset: 0x000E008F
		// (set) Token: 0x06003F0C RID: 16140 RVA: 0x000E1E97 File Offset: 0x000E0097
		public virtual bool KeepAlive
		{
			get
			{
				return this._keepAlive;
			}
			set
			{
				this._keepAlive = value;
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x000E1EA0 File Offset: 0x000E00A0
		// (set) Token: 0x06003F0E RID: 16142 RVA: 0x000E1EA8 File Offset: 0x000E00A8
		public virtual bool NoPrompt
		{
			get
			{
				return this._noPrompt;
			}
			set
			{
				this._noPrompt = value;
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x000E1EB1 File Offset: 0x000E00B1
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x000E1EB9 File Offset: 0x000E00B9
		public virtual bool Persist
		{
			get
			{
				return this._persist;
			}
			set
			{
				this._persist = value;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06003F11 RID: 16145 RVA: 0x000E1EC2 File Offset: 0x000E00C2
		// (set) Token: 0x06003F12 RID: 16146 RVA: 0x000E1ECA File Offset: 0x000E00CA
		public virtual ApplicationIdentity PreviousApplicationIdentity
		{
			get
			{
				return this._previousId;
			}
			set
			{
				this._previousId = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06003F13 RID: 16147 RVA: 0x000E1ED3 File Offset: 0x000E00D3
		// (set) Token: 0x06003F14 RID: 16148 RVA: 0x000E1EDB File Offset: 0x000E00DB
		public virtual TrustManagerUIContext UIContext
		{
			get
			{
				return this._ui;
			}
			set
			{
				this._ui = value;
			}
		}

		// Token: 0x04002009 RID: 8201
		private bool _ignorePersistedDecision;

		// Token: 0x0400200A RID: 8202
		private bool _noPrompt;

		// Token: 0x0400200B RID: 8203
		private bool _keepAlive;

		// Token: 0x0400200C RID: 8204
		private bool _persist;

		// Token: 0x0400200D RID: 8205
		private ApplicationIdentity _previousId;

		// Token: 0x0400200E RID: 8206
		private TrustManagerUIContext _ui;
	}
}
