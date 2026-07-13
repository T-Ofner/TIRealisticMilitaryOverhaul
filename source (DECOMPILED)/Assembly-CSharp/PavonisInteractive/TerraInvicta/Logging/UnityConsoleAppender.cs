using System;
using log4net.Appender;
using log4net.Core;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta.Logging
{
	// Token: 0x02000913 RID: 2323
	public class UnityConsoleAppender : AppenderSkeleton
	{
		// Token: 0x060058B3 RID: 22707 RVA: 0x0028A1C0 File Offset: 0x002883C0
		protected override void Append(LoggingEvent loggingEvent)
		{
			if (loggingEvent.Level < Level.Warn)
			{
				Debug.Log(loggingEvent.RenderedMessage);
				return;
			}
			if (loggingEvent.Level > Level.Warn)
			{
				Debug.LogError(loggingEvent.RenderedMessage);
				return;
			}
			Debug.LogWarning(loggingEvent.RenderedMessage);
		}
	}
}
