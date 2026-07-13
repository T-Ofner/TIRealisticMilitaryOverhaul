using System;
using Unity;

namespace System.Security.AccessControl
{
	// Token: 0x02000608 RID: 1544
	public abstract class QualifiedAce : KnownAce
	{
		// Token: 0x06004398 RID: 17304 RVA: 0x000ED6CB File Offset: 0x000EB8CB
		internal QualifiedAce(AceType type, AceFlags flags, byte[] opaque)
			: base(type, flags)
		{
			this.SetOpaque(opaque);
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x000ED6DC File Offset: 0x000EB8DC
		internal QualifiedAce(byte[] binaryForm, int offset)
			: base(binaryForm, offset)
		{
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x000ED6E8 File Offset: 0x000EB8E8
		public AceQualifier AceQualifier
		{
			get
			{
				switch (base.AceType)
				{
				case AceType.AccessAllowed:
				case AceType.AccessAllowedCompound:
				case AceType.AccessAllowedObject:
				case AceType.AccessAllowedCallback:
				case AceType.AccessAllowedCallbackObject:
					return AceQualifier.AccessAllowed;
				case AceType.AccessDenied:
				case AceType.AccessDeniedObject:
				case AceType.AccessDeniedCallback:
				case AceType.AccessDeniedCallbackObject:
					return AceQualifier.AccessDenied;
				case AceType.SystemAudit:
				case AceType.SystemAuditObject:
				case AceType.SystemAuditCallback:
				case AceType.SystemAuditCallbackObject:
					return AceQualifier.SystemAudit;
				case AceType.SystemAlarm:
				case AceType.SystemAlarmObject:
				case AceType.SystemAlarmCallback:
				case AceType.SystemAlarmCallbackObject:
					return AceQualifier.SystemAlarm;
				default:
					throw new ArgumentException("Unrecognised ACE type: " + base.AceType);
				}
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x0600439B RID: 17307 RVA: 0x000ED76C File Offset: 0x000EB96C
		public bool IsCallback
		{
			get
			{
				return base.AceType == AceType.AccessAllowedCallback || base.AceType == AceType.AccessAllowedCallbackObject || base.AceType == AceType.AccessDeniedCallback || base.AceType == AceType.AccessDeniedCallbackObject || base.AceType == AceType.SystemAlarmCallback || base.AceType == AceType.SystemAlarmCallbackObject || base.AceType == AceType.SystemAuditCallback || base.AceType == AceType.SystemAuditCallbackObject;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x000ED7CB File Offset: 0x000EB9CB
		public int OpaqueLength
		{
			get
			{
				if (this.opaque == null)
				{
					return 0;
				}
				return this.opaque.Length;
			}
		}

		// Token: 0x0600439D RID: 17309 RVA: 0x000ED7DF File Offset: 0x000EB9DF
		public byte[] GetOpaque()
		{
			if (this.opaque == null)
			{
				return null;
			}
			return (byte[])this.opaque.Clone();
		}

		// Token: 0x0600439E RID: 17310 RVA: 0x000ED7FB File Offset: 0x000EB9FB
		public void SetOpaque(byte[] opaque)
		{
			if (opaque == null)
			{
				this.opaque = null;
				return;
			}
			this.opaque = (byte[])opaque.Clone();
		}

		// Token: 0x0600439F RID: 17311 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal QualifiedAce()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040021EB RID: 8683
		private byte[] opaque;
	}
}
