using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200055D RID: 1373
	[ComVisible(true)]
	[Serializable]
	public class CodeConnectAccess
	{
		// Token: 0x06003DB5 RID: 15797 RVA: 0x000DD9A4 File Offset: 0x000DBBA4
		[MonoTODO("(2.0) validations incomplete")]
		public CodeConnectAccess(string allowScheme, int allowPort)
		{
			if (allowScheme == null || allowScheme.Length == 0)
			{
				throw new ArgumentOutOfRangeException("allowScheme");
			}
			if (allowPort < 0 || allowPort > 65535)
			{
				throw new ArgumentOutOfRangeException("allowPort");
			}
			this._scheme = allowScheme;
			this._port = allowPort;
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x000DD9F2 File Offset: 0x000DBBF2
		public int Port
		{
			get
			{
				return this._port;
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x000DD9FA File Offset: 0x000DBBFA
		public string Scheme
		{
			get
			{
				return this._scheme;
			}
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x000DDA04 File Offset: 0x000DBC04
		public override bool Equals(object o)
		{
			CodeConnectAccess codeConnectAccess = o as CodeConnectAccess;
			return codeConnectAccess != null && this._scheme == codeConnectAccess._scheme && this._port == codeConnectAccess._port;
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x000DDA40 File Offset: 0x000DBC40
		public override int GetHashCode()
		{
			return this._scheme.GetHashCode() ^ this._port;
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x000DDA54 File Offset: 0x000DBC54
		public static CodeConnectAccess CreateAnySchemeAccess(int allowPort)
		{
			return new CodeConnectAccess(CodeConnectAccess.AnyScheme, allowPort);
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x000DDA61 File Offset: 0x000DBC61
		public static CodeConnectAccess CreateOriginSchemeAccess(int allowPort)
		{
			return new CodeConnectAccess(CodeConnectAccess.OriginScheme, allowPort);
		}

		// Token: 0x04001FA9 RID: 8105
		public static readonly string AnyScheme = "*";

		// Token: 0x04001FAA RID: 8106
		public static readonly int DefaultPort = -3;

		// Token: 0x04001FAB RID: 8107
		public static readonly int OriginPort = -4;

		// Token: 0x04001FAC RID: 8108
		public static readonly string OriginScheme = "$origin";

		// Token: 0x04001FAD RID: 8109
		private string _scheme;

		// Token: 0x04001FAE RID: 8110
		private int _port;
	}
}
