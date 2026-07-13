using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005DB RID: 1499
	public sealed class CompoundAce : KnownAce
	{
		// Token: 0x06004204 RID: 16900 RVA: 0x000EA747 File Offset: 0x000E8947
		public CompoundAce(AceFlags flags, int accessMask, CompoundAceType compoundAceType, SecurityIdentifier sid)
			: base(AceType.AccessAllowedCompound, flags)
		{
			this.compound_ace_type = compoundAceType;
			base.AccessMask = accessMask;
			base.SecurityIdentifier = sid;
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06004205 RID: 16901 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public override int BinaryLength
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06004206 RID: 16902 RVA: 0x000EA767 File Offset: 0x000E8967
		// (set) Token: 0x06004207 RID: 16903 RVA: 0x000EA76F File Offset: 0x000E896F
		public CompoundAceType CompoundAceType
		{
			get
			{
				return this.compound_ace_type;
			}
			set
			{
				this.compound_ace_type = value;
			}
		}

		// Token: 0x06004208 RID: 16904 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public override void GetBinaryForm(byte[] binaryForm, int offset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004209 RID: 16905 RVA: 0x0002126B File Offset: 0x0001F46B
		internal override string GetSddlForm()
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002174 RID: 8564
		private CompoundAceType compound_ace_type;
	}
}
