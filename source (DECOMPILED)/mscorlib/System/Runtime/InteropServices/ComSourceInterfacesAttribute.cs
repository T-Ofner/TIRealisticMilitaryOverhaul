using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008B5 RID: 2229
	[ComVisible(true)]
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	public sealed class ComSourceInterfacesAttribute : Attribute
	{
		// Token: 0x060054F8 RID: 21752 RVA: 0x0012875E File Offset: 0x0012695E
		public ComSourceInterfacesAttribute(string sourceInterfaces)
		{
			this._val = sourceInterfaces;
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x0012876D File Offset: 0x0012696D
		public ComSourceInterfacesAttribute(Type sourceInterface)
		{
			this._val = sourceInterface.FullName;
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x00128781 File Offset: 0x00126981
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2)
		{
			this._val = sourceInterface1.FullName + "\0" + sourceInterface2.FullName;
		}

		// Token: 0x060054FB RID: 21755 RVA: 0x001287A8 File Offset: 0x001269A8
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2, Type sourceInterface3)
		{
			this._val = string.Concat(new string[] { sourceInterface1.FullName, "\0", sourceInterface2.FullName, "\0", sourceInterface3.FullName });
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x001287F8 File Offset: 0x001269F8
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2, Type sourceInterface3, Type sourceInterface4)
		{
			this._val = string.Concat(new string[] { sourceInterface1.FullName, "\0", sourceInterface2.FullName, "\0", sourceInterface3.FullName, "\0", sourceInterface4.FullName });
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x060054FD RID: 21757 RVA: 0x00128859 File Offset: 0x00126A59
		public string Value
		{
			get
			{
				return this._val;
			}
		}

		// Token: 0x04002C0F RID: 11279
		internal string _val;
	}
}
