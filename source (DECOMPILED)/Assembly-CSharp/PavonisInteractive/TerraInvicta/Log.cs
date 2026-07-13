using System;
using System.IO;
using System.Linq;
using log4net;
using log4net.Config;
using log4net.Core;
using log4net.Util;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x02000901 RID: 2305
	public static class Log
	{
		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06005804 RID: 22532 RVA: 0x002846F5 File Offset: 0x002828F5
		// (set) Token: 0x06005805 RID: 22533 RVA: 0x002846FC File Offset: 0x002828FC
		public static ILog logger { get; private set; } = new Log.NullLogger();

		// Token: 0x06005807 RID: 22535 RVA: 0x00284710 File Offset: 0x00282910
		internal static void Initialize()
		{
			if (Log.initialized)
			{
				return;
			}
			global::UnityEngine.Debug.Log("Initializing Logging");
			string text = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Logs");
			string text2 = Path.Combine(text, "TerraInvicta.log");
			Directory.CreateDirectory(text);
			GlobalContext.Properties["MainLogPath"] = text2;
			XmlConfigurator.ConfigureAndWatch(new FileInfo(Application.streamingAssetsPath + "/Config/log4net.xml"));
			if (!LogManager.GetRepository().Configured)
			{
				foreach (LogLog logLog in LogManager.GetRepository().ConfigurationMessages.Cast<LogLog>())
				{
					global::UnityEngine.Debug.LogError(logLog.Message);
					if (logLog.Exception != null)
					{
						global::UnityEngine.Debug.LogException(logLog.Exception);
					}
				}
			}
			global::UnityEngine.Debug.Log("Log Config Loaded");
			Log.logger = LogManager.GetLogger("Main");
			if (Log.logger != null)
			{
				Log.initialized = true;
				Log.logger.Info("Logger ready");
				return;
			}
			global::UnityEngine.Debug.Log("Failed to initialize logger");
		}

		// Token: 0x06005808 RID: 22536 RVA: 0x0028482C File Offset: 0x00282A2C
		public static void Fatal(string message, params object[] args)
		{
			if (Log.logger.IsFatalEnabled)
			{
				Log.logger.FatalFormat(message, args);
			}
		}

		// Token: 0x06005809 RID: 22537 RVA: 0x00284846 File Offset: 0x00282A46
		public static void Error(string message, params object[] args)
		{
			if (Log.logger.IsErrorEnabled)
			{
				Log.logger.ErrorFormat(message, args);
			}
		}

		// Token: 0x0600580A RID: 22538 RVA: 0x00284860 File Offset: 0x00282A60
		public static void Warn(string message, params object[] args)
		{
			if (Log.logger.IsWarnEnabled)
			{
				Log.logger.WarnFormat(message, args);
			}
		}

		// Token: 0x0600580B RID: 22539 RVA: 0x0028487A File Offset: 0x00282A7A
		public static void Info(string message, params object[] args)
		{
			if (Log.logger.IsInfoEnabled)
			{
				Log.logger.InfoFormat(message, args);
			}
		}

		// Token: 0x0600580C RID: 22540 RVA: 0x00284894 File Offset: 0x00282A94
		public static void Debug(string message, params object[] args)
		{
			if (Log.logger.IsDebugEnabled)
			{
				Log.logger.DebugFormat(message, args);
			}
		}

		// Token: 0x0600580D RID: 22541 RVA: 0x002848B0 File Offset: 0x00282AB0
		public static void Time(string name, Action action, bool verboseLog = true, bool finalLog = true)
		{
			float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
			action();
			float realtimeSinceStartup2 = global::UnityEngine.Time.realtimeSinceStartup;
			if (verboseLog || finalLog)
			{
				Log.Time(name, realtimeSinceStartup2 - realtimeSinceStartup, verboseLog, finalLog);
			}
		}

		// Token: 0x0600580E RID: 22542 RVA: 0x002848E0 File Offset: 0x00282AE0
		private static void Time(string name, float time, bool verboseLog, bool finalLog)
		{
			string text = "s";
			if (time < 1f)
			{
				text = "ms";
				time *= 1000f;
			}
			if (verboseLog)
			{
				Log.Info("{0}: {1:F3}{2}", new object[] { name, time, text });
			}
			if (finalLog)
			{
				Log.clockLog = Log.clockLog + string.Format("{0}: {1:F3}{2}", name, time, text) + "\n";
			}
		}

		// Token: 0x04003FC2 RID: 16322
		private static bool initialized;

		// Token: 0x04003FC3 RID: 16323
		public static string clockLog;

		// Token: 0x020011D3 RID: 4563
		private class NullLogger : ILog, ILoggerWrapper
		{
			// Token: 0x1700128E RID: 4750
			// (get) Token: 0x060087D7 RID: 34775 RVA: 0x0032A9FC File Offset: 0x00328BFC
			public bool IsDebugEnabled
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700128F RID: 4751
			// (get) Token: 0x060087D8 RID: 34776 RVA: 0x0032A9FF File Offset: 0x00328BFF
			public bool IsInfoEnabled
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001290 RID: 4752
			// (get) Token: 0x060087D9 RID: 34777 RVA: 0x0032AA02 File Offset: 0x00328C02
			public bool IsWarnEnabled
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001291 RID: 4753
			// (get) Token: 0x060087DA RID: 34778 RVA: 0x0032AA05 File Offset: 0x00328C05
			public bool IsErrorEnabled
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001292 RID: 4754
			// (get) Token: 0x060087DB RID: 34779 RVA: 0x0032AA08 File Offset: 0x00328C08
			public bool IsFatalEnabled
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17001293 RID: 4755
			// (get) Token: 0x060087DC RID: 34780 RVA: 0x0032AA0B File Offset: 0x00328C0B
			public global::log4net.Core.ILogger Logger
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060087DD RID: 34781 RVA: 0x0032AA0E File Offset: 0x00328C0E
			public void Debug(object message)
			{
			}

			// Token: 0x060087DE RID: 34782 RVA: 0x0032AA10 File Offset: 0x00328C10
			public void Debug(object message, Exception exception)
			{
			}

			// Token: 0x060087DF RID: 34783 RVA: 0x0032AA12 File Offset: 0x00328C12
			public void DebugFormat(string format, params object[] args)
			{
			}

			// Token: 0x060087E0 RID: 34784 RVA: 0x0032AA14 File Offset: 0x00328C14
			public void DebugFormat(string format, object arg0)
			{
			}

			// Token: 0x060087E1 RID: 34785 RVA: 0x0032AA16 File Offset: 0x00328C16
			public void DebugFormat(string format, object arg0, object arg1)
			{
			}

			// Token: 0x060087E2 RID: 34786 RVA: 0x0032AA18 File Offset: 0x00328C18
			public void DebugFormat(string format, object arg0, object arg1, object arg2)
			{
			}

			// Token: 0x060087E3 RID: 34787 RVA: 0x0032AA1A File Offset: 0x00328C1A
			public void DebugFormat(IFormatProvider provider, string format, params object[] args)
			{
			}

			// Token: 0x060087E4 RID: 34788 RVA: 0x0032AA1C File Offset: 0x00328C1C
			public void Error(object message)
			{
			}

			// Token: 0x060087E5 RID: 34789 RVA: 0x0032AA1E File Offset: 0x00328C1E
			public void Error(object message, Exception exception)
			{
			}

			// Token: 0x060087E6 RID: 34790 RVA: 0x0032AA20 File Offset: 0x00328C20
			public void ErrorFormat(string format, params object[] args)
			{
			}

			// Token: 0x060087E7 RID: 34791 RVA: 0x0032AA22 File Offset: 0x00328C22
			public void ErrorFormat(string format, object arg0)
			{
			}

			// Token: 0x060087E8 RID: 34792 RVA: 0x0032AA24 File Offset: 0x00328C24
			public void ErrorFormat(string format, object arg0, object arg1)
			{
			}

			// Token: 0x060087E9 RID: 34793 RVA: 0x0032AA26 File Offset: 0x00328C26
			public void ErrorFormat(string format, object arg0, object arg1, object arg2)
			{
			}

			// Token: 0x060087EA RID: 34794 RVA: 0x0032AA28 File Offset: 0x00328C28
			public void ErrorFormat(IFormatProvider provider, string format, params object[] args)
			{
			}

			// Token: 0x060087EB RID: 34795 RVA: 0x0032AA2A File Offset: 0x00328C2A
			public void Fatal(object message)
			{
			}

			// Token: 0x060087EC RID: 34796 RVA: 0x0032AA2C File Offset: 0x00328C2C
			public void Fatal(object message, Exception exception)
			{
			}

			// Token: 0x060087ED RID: 34797 RVA: 0x0032AA2E File Offset: 0x00328C2E
			public void FatalFormat(string format, params object[] args)
			{
			}

			// Token: 0x060087EE RID: 34798 RVA: 0x0032AA30 File Offset: 0x00328C30
			public void FatalFormat(string format, object arg0)
			{
			}

			// Token: 0x060087EF RID: 34799 RVA: 0x0032AA32 File Offset: 0x00328C32
			public void FatalFormat(string format, object arg0, object arg1)
			{
			}

			// Token: 0x060087F0 RID: 34800 RVA: 0x0032AA34 File Offset: 0x00328C34
			public void FatalFormat(string format, object arg0, object arg1, object arg2)
			{
			}

			// Token: 0x060087F1 RID: 34801 RVA: 0x0032AA36 File Offset: 0x00328C36
			public void FatalFormat(IFormatProvider provider, string format, params object[] args)
			{
			}

			// Token: 0x060087F2 RID: 34802 RVA: 0x0032AA38 File Offset: 0x00328C38
			public void Info(object message)
			{
			}

			// Token: 0x060087F3 RID: 34803 RVA: 0x0032AA3A File Offset: 0x00328C3A
			public void Info(object message, Exception exception)
			{
			}

			// Token: 0x060087F4 RID: 34804 RVA: 0x0032AA3C File Offset: 0x00328C3C
			public void InfoFormat(string format, params object[] args)
			{
			}

			// Token: 0x060087F5 RID: 34805 RVA: 0x0032AA3E File Offset: 0x00328C3E
			public void InfoFormat(string format, object arg0)
			{
			}

			// Token: 0x060087F6 RID: 34806 RVA: 0x0032AA40 File Offset: 0x00328C40
			public void InfoFormat(string format, object arg0, object arg1)
			{
			}

			// Token: 0x060087F7 RID: 34807 RVA: 0x0032AA42 File Offset: 0x00328C42
			public void InfoFormat(string format, object arg0, object arg1, object arg2)
			{
			}

			// Token: 0x060087F8 RID: 34808 RVA: 0x0032AA44 File Offset: 0x00328C44
			public void InfoFormat(IFormatProvider provider, string format, params object[] args)
			{
			}

			// Token: 0x060087F9 RID: 34809 RVA: 0x0032AA46 File Offset: 0x00328C46
			public void Warn(object message)
			{
			}

			// Token: 0x060087FA RID: 34810 RVA: 0x0032AA48 File Offset: 0x00328C48
			public void Warn(object message, Exception exception)
			{
			}

			// Token: 0x060087FB RID: 34811 RVA: 0x0032AA4A File Offset: 0x00328C4A
			public void WarnFormat(string format, params object[] args)
			{
			}

			// Token: 0x060087FC RID: 34812 RVA: 0x0032AA4C File Offset: 0x00328C4C
			public void WarnFormat(string format, object arg0)
			{
			}

			// Token: 0x060087FD RID: 34813 RVA: 0x0032AA4E File Offset: 0x00328C4E
			public void WarnFormat(string format, object arg0, object arg1)
			{
			}

			// Token: 0x060087FE RID: 34814 RVA: 0x0032AA50 File Offset: 0x00328C50
			public void WarnFormat(string format, object arg0, object arg1, object arg2)
			{
			}

			// Token: 0x060087FF RID: 34815 RVA: 0x0032AA52 File Offset: 0x00328C52
			public void WarnFormat(IFormatProvider provider, string format, params object[] args)
			{
			}
		}
	}
}
