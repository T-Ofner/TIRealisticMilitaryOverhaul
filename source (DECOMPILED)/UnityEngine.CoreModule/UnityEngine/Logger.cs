using System;
using System.Globalization;

namespace UnityEngine
{
	// Token: 0x0200019E RID: 414
	public class Logger : ILogger, ILogHandler
	{
		// Token: 0x060011C8 RID: 4552 RVA: 0x00018CE2 File Offset: 0x00016EE2
		private Logger()
		{
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x00018CEC File Offset: 0x00016EEC
		public Logger(ILogHandler logHandler)
		{
			this.logHandler = logHandler;
			this.logEnabled = true;
			this.filterLogType = LogType.Log;
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x00018D0E File Offset: 0x00016F0E
		// (set) Token: 0x060011CB RID: 4555 RVA: 0x00018D16 File Offset: 0x00016F16
		public ILogHandler logHandler { get; set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x00018D1F File Offset: 0x00016F1F
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x00018D27 File Offset: 0x00016F27
		public bool logEnabled { get; set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x00018D30 File Offset: 0x00016F30
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x00018D38 File Offset: 0x00016F38
		public LogType filterLogType { get; set; }

		// Token: 0x060011D0 RID: 4560 RVA: 0x00018D44 File Offset: 0x00016F44
		public bool IsLogTypeAllowed(LogType logType)
		{
			bool logEnabled = this.logEnabled;
			if (logEnabled)
			{
				bool flag = logType == LogType.Exception;
				if (flag)
				{
					return true;
				}
				bool flag2 = this.filterLogType != LogType.Exception;
				if (flag2)
				{
					return logType <= this.filterLogType;
				}
			}
			return false;
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x00018D90 File Offset: 0x00016F90
		private static string GetString(object message)
		{
			bool flag = message == null;
			string text;
			if (flag)
			{
				text = "Null";
			}
			else
			{
				IFormattable formattable = message as IFormattable;
				bool flag2 = formattable != null;
				if (flag2)
				{
					text = formattable.ToString(null, CultureInfo.InvariantCulture);
				}
				else
				{
					text = message.ToString();
				}
			}
			return text;
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x00018DDC File Offset: 0x00016FDC
		public void Log(LogType logType, object message)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, null, "{0}", new object[] { Logger.GetString(message) });
			}
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x00018E18 File Offset: 0x00017018
		public void Log(LogType logType, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, context, "{0}", new object[] { Logger.GetString(message) });
			}
		}

		// Token: 0x060011D4 RID: 4564 RVA: 0x00018E54 File Offset: 0x00017054
		public void Log(LogType logType, string tag, object message)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, null, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011D5 RID: 4565 RVA: 0x00018E94 File Offset: 0x00017094
		public void Log(LogType logType, string tag, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, context, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011D6 RID: 4566 RVA: 0x00018ED4 File Offset: 0x000170D4
		public void Log(object message)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Log);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Log, null, "{0}", new object[] { Logger.GetString(message) });
			}
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x00018F10 File Offset: 0x00017110
		public void Log(string tag, object message)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Log);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Log, null, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x00018F50 File Offset: 0x00017150
		public void Log(string tag, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Log);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Log, context, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x00018F90 File Offset: 0x00017190
		public void LogWarning(string tag, object message)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Warning);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Warning, null, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x00018FD0 File Offset: 0x000171D0
		public void LogWarning(string tag, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Warning);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Warning, context, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011DB RID: 4571 RVA: 0x00019010 File Offset: 0x00017210
		public void LogError(string tag, object message)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Error);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Error, null, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011DC RID: 4572 RVA: 0x00019050 File Offset: 0x00017250
		public void LogError(string tag, object message, Object context)
		{
			bool flag = this.IsLogTypeAllowed(LogType.Error);
			if (flag)
			{
				this.logHandler.LogFormat(LogType.Error, context, "{0}: {1}", new object[]
				{
					tag,
					Logger.GetString(message)
				});
			}
		}

		// Token: 0x060011DD RID: 4573 RVA: 0x00019090 File Offset: 0x00017290
		public void LogException(Exception exception)
		{
			bool logEnabled = this.logEnabled;
			if (logEnabled)
			{
				this.logHandler.LogException(exception, null);
			}
		}

		// Token: 0x060011DE RID: 4574 RVA: 0x000190B8 File Offset: 0x000172B8
		public void LogException(Exception exception, Object context)
		{
			bool logEnabled = this.logEnabled;
			if (logEnabled)
			{
				this.logHandler.LogException(exception, context);
			}
		}

		// Token: 0x060011DF RID: 4575 RVA: 0x000190E0 File Offset: 0x000172E0
		public void LogFormat(LogType logType, string format, params object[] args)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, null, format, args);
			}
		}

		// Token: 0x060011E0 RID: 4576 RVA: 0x0001910C File Offset: 0x0001730C
		public void LogFormat(LogType logType, Object context, string format, params object[] args)
		{
			bool flag = this.IsLogTypeAllowed(logType);
			if (flag)
			{
				this.logHandler.LogFormat(logType, context, format, args);
			}
		}

		// Token: 0x040006A9 RID: 1705
		private const string kNoTagFormat = "{0}";

		// Token: 0x040006AA RID: 1706
		private const string kTagFormat = "{0}: {1}";
	}
}
