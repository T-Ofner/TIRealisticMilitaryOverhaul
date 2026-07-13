using System;
using System.Diagnostics;
using UnityEngine;

namespace ModestTree
{
	// Token: 0x02000006 RID: 6
	public static class Log
	{
		// Token: 0x06000051 RID: 81 RVA: 0x00002C04 File Offset: 0x00000E04
		[Conditional("UNITY_EDITOR")]
		public static void Debug(string message, params object[] args)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002C06 File Offset: 0x00000E06
		public static void Info(string message, params object[] args)
		{
			global::UnityEngine.Debug.Log(string.Format(message, args));
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002C14 File Offset: 0x00000E14
		public static void Warn(string message, params object[] args)
		{
			global::UnityEngine.Debug.LogWarning(string.Format(message, args));
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002C22 File Offset: 0x00000E22
		public static void Trace(string message, params object[] args)
		{
			global::UnityEngine.Debug.Log(string.Format(message, args));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002C30 File Offset: 0x00000E30
		public static void ErrorException(Exception e)
		{
			global::UnityEngine.Debug.LogException(e);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002C38 File Offset: 0x00000E38
		public static void ErrorException(string message, Exception e)
		{
			global::UnityEngine.Debug.LogError(message);
			global::UnityEngine.Debug.LogException(e);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002C46 File Offset: 0x00000E46
		public static void Error(string message, params object[] args)
		{
			global::UnityEngine.Debug.LogError(string.Format(message, args));
		}
	}
}
