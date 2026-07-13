using System;

namespace UnityEngine
{
	// Token: 0x0200019C RID: 412
	public interface ILogger : ILogHandler
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x060011B2 RID: 4530
		// (set) Token: 0x060011B3 RID: 4531
		ILogHandler logHandler { get; set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x060011B4 RID: 4532
		// (set) Token: 0x060011B5 RID: 4533
		bool logEnabled { get; set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x060011B6 RID: 4534
		// (set) Token: 0x060011B7 RID: 4535
		LogType filterLogType { get; set; }

		// Token: 0x060011B8 RID: 4536
		bool IsLogTypeAllowed(LogType logType);

		// Token: 0x060011B9 RID: 4537
		void Log(LogType logType, object message);

		// Token: 0x060011BA RID: 4538
		void Log(LogType logType, object message, Object context);

		// Token: 0x060011BB RID: 4539
		void Log(LogType logType, string tag, object message);

		// Token: 0x060011BC RID: 4540
		void Log(LogType logType, string tag, object message, Object context);

		// Token: 0x060011BD RID: 4541
		void Log(object message);

		// Token: 0x060011BE RID: 4542
		void Log(string tag, object message);

		// Token: 0x060011BF RID: 4543
		void Log(string tag, object message, Object context);

		// Token: 0x060011C0 RID: 4544
		void LogWarning(string tag, object message);

		// Token: 0x060011C1 RID: 4545
		void LogWarning(string tag, object message, Object context);

		// Token: 0x060011C2 RID: 4546
		void LogError(string tag, object message);

		// Token: 0x060011C3 RID: 4547
		void LogError(string tag, object message, Object context);

		// Token: 0x060011C4 RID: 4548
		void LogFormat(LogType logType, string format, params object[] args);

		// Token: 0x060011C5 RID: 4549
		void LogException(Exception exception);
	}
}
