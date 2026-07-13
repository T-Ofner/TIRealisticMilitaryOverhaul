using System;

namespace UnityEngine
{
	// Token: 0x0200019D RID: 413
	public interface ILogHandler
	{
		// Token: 0x060011C6 RID: 4550
		void LogFormat(LogType logType, Object context, string format, params object[] args);

		// Token: 0x060011C7 RID: 4551
		void LogException(Exception exception, Object context);
	}
}
