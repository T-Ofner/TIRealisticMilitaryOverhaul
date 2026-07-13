using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.18.0]
	/// </summary>
	// Token: 0x02000024 RID: 36
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public class CopyAttribute : Attribute
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00007230 File Offset: 0x00005430
		public CopyAttribute()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00007238 File Offset: 0x00005438
		public CopyAttribute(string Alias)
		{
			this.Alias = Alias;
		}

		// Token: 0x04000079 RID: 121
		public string Alias;
	}
}
