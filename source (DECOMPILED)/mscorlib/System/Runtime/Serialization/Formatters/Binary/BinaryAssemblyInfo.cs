using System;
using System.Reflection;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000708 RID: 1800
	internal sealed class BinaryAssemblyInfo
	{
		// Token: 0x06004B69 RID: 19305 RVA: 0x0010D24A File Offset: 0x0010B44A
		internal BinaryAssemblyInfo(string assemblyString)
		{
			this.assemblyString = assemblyString;
		}

		// Token: 0x06004B6A RID: 19306 RVA: 0x0010D259 File Offset: 0x0010B459
		internal BinaryAssemblyInfo(string assemblyString, Assembly assembly)
		{
			this.assemblyString = assemblyString;
			this.assembly = assembly;
		}

		// Token: 0x06004B6B RID: 19307 RVA: 0x0010D270 File Offset: 0x0010B470
		internal Assembly GetAssembly()
		{
			if (this.assembly == null)
			{
				this.assembly = FormatterServices.LoadAssemblyFromStringNoThrow(this.assemblyString);
				if (this.assembly == null)
				{
					throw new SerializationException(Environment.GetResourceString("Unable to find assembly '{0}'.", new object[] { this.assemblyString }));
				}
			}
			return this.assembly;
		}

		// Token: 0x04002751 RID: 10065
		internal string assemblyString;

		// Token: 0x04002752 RID: 10066
		private Assembly assembly;
	}
}
