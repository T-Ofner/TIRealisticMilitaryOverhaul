using System;
using System.ComponentModel;
using UnityEngine.Networking.PlayerConnection;

namespace UnityEngine.Diagnostics
{
	// Token: 0x0200040B RID: 1035
	public static class PlayerConnection
	{
		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060023F4 RID: 9204 RVA: 0x0003BEC8 File Offset: 0x0003A0C8
		[Obsolete("Use UnityEngine.Networking.PlayerConnection.PlayerConnection.instance.isConnected instead.")]
		public static bool connected
		{
			get
			{
				return PlayerConnection.instance.isConnected;
			}
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x00004097 File Offset: 0x00002297
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("PlayerConnection.SendFile is no longer supported.", true)]
		public static void SendFile(string remoteFilePath, byte[] data)
		{
		}
	}
}
