using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Unity;

namespace System
{
	// Token: 0x020001FF RID: 511
	[ComVisible(false)]
	[Serializable]
	public sealed class ActivationContext : IDisposable, ISerializable
	{
		// Token: 0x060017C8 RID: 6088 RVA: 0x0005D05A File Offset: 0x0005B25A
		private ActivationContext(ApplicationIdentity identity)
		{
			this._appid = identity;
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0005D06C File Offset: 0x0005B26C
		~ActivationContext()
		{
			this.Dispose(false);
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060017CA RID: 6090 RVA: 0x0005D09C File Offset: 0x0005B29C
		public ActivationContext.ContextForm Form
		{
			get
			{
				return this._form;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060017CB RID: 6091 RVA: 0x0005D0A4 File Offset: 0x0005B2A4
		public ApplicationIdentity Identity
		{
			get
			{
				return this._appid;
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0005D0AC File Offset: 0x0005B2AC
		[MonoTODO("Missing validation")]
		public static ActivationContext CreatePartialActivationContext(ApplicationIdentity identity)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			return new ActivationContext(identity);
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0005D0C2 File Offset: 0x0005B2C2
		[MonoTODO("Missing validation")]
		public static ActivationContext CreatePartialActivationContext(ApplicationIdentity identity, string[] manifestPaths)
		{
			if (identity == null)
			{
				throw new ArgumentNullException("identity");
			}
			if (manifestPaths == null)
			{
				throw new ArgumentNullException("manifestPaths");
			}
			return new ActivationContext(identity);
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0005D0E6 File Offset: 0x0005B2E6
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0005D0F5 File Offset: 0x0005B2F5
		private void Dispose(bool disposing)
		{
			if (this._disposed)
			{
				this._disposed = true;
			}
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0005D108 File Offset: 0x0005B308
		[MonoTODO("Missing serialization support")]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ActivationContext()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060017D2 RID: 6098 RVA: 0x00032521 File Offset: 0x00030721
		public byte[] ApplicationManifestBytes
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060017D3 RID: 6099 RVA: 0x00032521 File Offset: 0x00030721
		public byte[] DeploymentManifestBytes
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x04000C5B RID: 3163
		private ApplicationIdentity _appid;

		// Token: 0x04000C5C RID: 3164
		private ActivationContext.ContextForm _form;

		// Token: 0x04000C5D RID: 3165
		private bool _disposed;

		// Token: 0x02000200 RID: 512
		public enum ContextForm
		{
			// Token: 0x04000C5F RID: 3167
			Loose,
			// Token: 0x04000C60 RID: 3168
			StoreBounded
		}
	}
}
