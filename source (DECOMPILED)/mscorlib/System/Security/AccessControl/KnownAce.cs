using System;
using System.Globalization;
using System.Security.Principal;
using System.Text;
using Unity;

namespace System.Security.AccessControl
{
	// Token: 0x020005F3 RID: 1523
	public abstract class KnownAce : GenericAce
	{
		// Token: 0x060042D0 RID: 17104 RVA: 0x000EC00A File Offset: 0x000EA20A
		internal KnownAce(AceType type, AceFlags flags)
			: base(type, flags)
		{
		}

		// Token: 0x060042D1 RID: 17105 RVA: 0x000EC014 File Offset: 0x000EA214
		internal KnownAce(byte[] binaryForm, int offset)
			: base(binaryForm, offset)
		{
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x060042D2 RID: 17106 RVA: 0x000EC01E File Offset: 0x000EA21E
		// (set) Token: 0x060042D3 RID: 17107 RVA: 0x000EC026 File Offset: 0x000EA226
		public int AccessMask
		{
			get
			{
				return this.access_mask;
			}
			set
			{
				this.access_mask = value;
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060042D4 RID: 17108 RVA: 0x000EC02F File Offset: 0x000EA22F
		// (set) Token: 0x060042D5 RID: 17109 RVA: 0x000EC037 File Offset: 0x000EA237
		public SecurityIdentifier SecurityIdentifier
		{
			get
			{
				return this.identifier;
			}
			set
			{
				this.identifier = value;
			}
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x000EC040 File Offset: 0x000EA240
		internal static string GetSddlAccessRights(int accessMask)
		{
			string sddlAliasRights = KnownAce.GetSddlAliasRights(accessMask);
			if (!string.IsNullOrEmpty(sddlAliasRights))
			{
				return sddlAliasRights;
			}
			return string.Format(CultureInfo.InvariantCulture, "0x{0:x}", accessMask);
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x000EC074 File Offset: 0x000EA274
		private static string GetSddlAliasRights(int accessMask)
		{
			SddlAccessRight[] array = SddlAccessRight.Decompose(accessMask);
			if (array == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SddlAccessRight sddlAccessRight in array)
			{
				stringBuilder.Append(sddlAccessRight.Name);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal KnownAce()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x040021C5 RID: 8645
		private int access_mask;

		// Token: 0x040021C6 RID: 8646
		private SecurityIdentifier identifier;
	}
}
