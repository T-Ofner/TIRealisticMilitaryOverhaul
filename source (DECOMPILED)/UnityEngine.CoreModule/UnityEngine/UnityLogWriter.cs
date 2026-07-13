using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200019F RID: 415
	[NativeHeader("Runtime/Export/Logging/UnityLogWriter.bindings.h")]
	internal class UnityLogWriter : TextWriter
	{
		// Token: 0x060011E1 RID: 4577 RVA: 0x00019138 File Offset: 0x00017338
		[ThreadAndSerializationSafe]
		public static void WriteStringToUnityLog(string s)
		{
			bool flag = s == null;
			if (!flag)
			{
				UnityLogWriter.WriteStringToUnityLogImpl(s);
			}
		}

		// Token: 0x060011E2 RID: 4578
		[FreeFunction(IsThreadSafe = true)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void WriteStringToUnityLogImpl(string s);

		// Token: 0x060011E3 RID: 4579 RVA: 0x00019157 File Offset: 0x00017357
		public static void Init()
		{
			Console.SetOut(new UnityLogWriter());
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x00019168 File Offset: 0x00017368
		public override Encoding Encoding
		{
			get
			{
				return Encoding.UTF8;
			}
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0001917F File Offset: 0x0001737F
		public override void Write(char value)
		{
			UnityLogWriter.WriteStringToUnityLog(value.ToString());
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x0001918F File Offset: 0x0001738F
		public override void Write(string s)
		{
			UnityLogWriter.WriteStringToUnityLog(s);
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00019199 File Offset: 0x00017399
		public override void Write(char[] buffer, int index, int count)
		{
			UnityLogWriter.WriteStringToUnityLogImpl(new string(buffer, index, count));
		}
	}
}
