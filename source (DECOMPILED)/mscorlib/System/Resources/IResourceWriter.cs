using System;
using System.Runtime.InteropServices;

namespace System.Resources
{
	// Token: 0x0200029F RID: 671
	[ComVisible(true)]
	public interface IResourceWriter : IDisposable
	{
		// Token: 0x06001EED RID: 7917
		void AddResource(string name, string value);

		// Token: 0x06001EEE RID: 7918
		void AddResource(string name, object value);

		// Token: 0x06001EEF RID: 7919
		void AddResource(string name, byte[] value);

		// Token: 0x06001EF0 RID: 7920
		void Close();

		// Token: 0x06001EF1 RID: 7921
		void Generate();
	}
}
