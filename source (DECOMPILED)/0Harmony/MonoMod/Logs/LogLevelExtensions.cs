using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Logs
{
	// Token: 0x020007FC RID: 2044
	internal static class LogLevelExtensions
	{
		// Token: 0x060026C4 RID: 9924 RVA: 0x00086E64 File Offset: 0x00085064
		[NullableContext(1)]
		public static string FastToString(this LogLevel level, [Nullable(2)] IFormatProvider provider = null)
		{
			string text;
			switch (level)
			{
			case LogLevel.Spam:
				text = "Spam";
				break;
			case LogLevel.Trace:
				text = "Trace";
				break;
			case LogLevel.Info:
				text = "Info";
				break;
			case LogLevel.Warning:
				text = "Warning";
				break;
			case LogLevel.Error:
				text = "Error";
				break;
			case LogLevel.Assert:
				text = "Assert";
				break;
			default:
			{
				int num = (int)level;
				text = num.ToString(provider);
				break;
			}
			}
			return text;
		}

		// Token: 0x0400395B RID: 14683
		public const LogLevel MaxLevel = LogLevel.Assert;
	}
}
