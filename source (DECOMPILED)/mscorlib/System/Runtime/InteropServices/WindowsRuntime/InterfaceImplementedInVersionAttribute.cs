using System;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x0200095A RID: 2394
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, Inherited = false, AllowMultiple = true)]
	public sealed class InterfaceImplementedInVersionAttribute : Attribute
	{
		// Token: 0x0600592E RID: 22830 RVA: 0x0012AE86 File Offset: 0x00129086
		public InterfaceImplementedInVersionAttribute(Type interfaceType, byte majorVersion, byte minorVersion, byte buildVersion, byte revisionVersion)
		{
			this.m_interfaceType = interfaceType;
			this.m_majorVersion = majorVersion;
			this.m_minorVersion = minorVersion;
			this.m_buildVersion = buildVersion;
			this.m_revisionVersion = revisionVersion;
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x0600592F RID: 22831 RVA: 0x0012AEB3 File Offset: 0x001290B3
		public Type InterfaceType
		{
			get
			{
				return this.m_interfaceType;
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06005930 RID: 22832 RVA: 0x0012AEBB File Offset: 0x001290BB
		public byte MajorVersion
		{
			get
			{
				return this.m_majorVersion;
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06005931 RID: 22833 RVA: 0x0012AEC3 File Offset: 0x001290C3
		public byte MinorVersion
		{
			get
			{
				return this.m_minorVersion;
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06005932 RID: 22834 RVA: 0x0012AECB File Offset: 0x001290CB
		public byte BuildVersion
		{
			get
			{
				return this.m_buildVersion;
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06005933 RID: 22835 RVA: 0x0012AED3 File Offset: 0x001290D3
		public byte RevisionVersion
		{
			get
			{
				return this.m_revisionVersion;
			}
		}

		// Token: 0x04002E07 RID: 11783
		private Type m_interfaceType;

		// Token: 0x04002E08 RID: 11784
		private byte m_majorVersion;

		// Token: 0x04002E09 RID: 11785
		private byte m_minorVersion;

		// Token: 0x04002E0A RID: 11786
		private byte m_buildVersion;

		// Token: 0x04002E0B RID: 11787
		private byte m_revisionVersion;
	}
}
