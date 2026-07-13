using System;

namespace UnityEngine
{
	// Token: 0x02000201 RID: 513
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false)]
	public class UnityAPICompatibilityVersionAttribute : Attribute
	{
		// Token: 0x060015EA RID: 5610 RVA: 0x000237AA File Offset: 0x000219AA
		[Obsolete("This overload of the attribute has been deprecated. Use the constructor that takes the version and a boolean", true)]
		public UnityAPICompatibilityVersionAttribute(string version)
		{
			this._version = version;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000237BC File Offset: 0x000219BC
		public UnityAPICompatibilityVersionAttribute(string version, bool checkOnlyUnityVersion)
		{
			bool flag = !checkOnlyUnityVersion;
			if (flag)
			{
				throw new ArgumentException("You must pass 'true' to checkOnlyUnityVersion parameter.");
			}
			this._version = version;
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000237EB File Offset: 0x000219EB
		public UnityAPICompatibilityVersionAttribute(string version, string[] configurationAssembliesHashes)
		{
			this._version = version;
			this._configurationAssembliesHashes = configurationAssembliesHashes;
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00023804 File Offset: 0x00021A04
		public string version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x0002381C File Offset: 0x00021A1C
		internal string[] configurationAssembliesHashes
		{
			get
			{
				return this._configurationAssembliesHashes;
			}
		}

		// Token: 0x04000776 RID: 1910
		private string _version;

		// Token: 0x04000777 RID: 1911
		private string[] _configurationAssembliesHashes;
	}
}
