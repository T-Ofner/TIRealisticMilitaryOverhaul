using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta.SpaceCombat.UI
{
	// Token: 0x020009FA RID: 2554
	public class BattleLogEntry : MonoBehaviour
	{
		// Token: 0x0600623C RID: 25148 RVA: 0x002DC328 File Offset: 0x002DA528
		public void Init(BattleLogEntry.BattleLogEntry_Data data)
		{
			this.timeStampText.SetText(data.timeStampText);
			this.battleLogText.SetText(data.battleLogText);
			this.battleLogTypeImage.sprite = GameControl.assetLoader.LoadAsset<Sprite>(data.imageTypeName);
			this.kiaIcon.enabled = data.enableKIAIcon;
			this.logType = data.logType;
		}

		// Token: 0x0600623D RID: 25149 RVA: 0x002DC38F File Offset: 0x002DA58F
		public BattleLogController.BattleLogType GetLogType()
		{
			return this.logType;
		}

		// Token: 0x04004501 RID: 17665
		public TMP_Text timeStampText;

		// Token: 0x04004502 RID: 17666
		public TMP_Text battleLogText;

		// Token: 0x04004503 RID: 17667
		public Image battleLogTypeImage;

		// Token: 0x04004504 RID: 17668
		public Image kiaIcon;

		// Token: 0x04004505 RID: 17669
		private BattleLogController.BattleLogType logType;

		// Token: 0x02001374 RID: 4980
		public class BattleLogEntry_Data
		{
			// Token: 0x040070F1 RID: 28913
			public int timeStampSeconds;

			// Token: 0x040070F2 RID: 28914
			public string timeStampText;

			// Token: 0x040070F3 RID: 28915
			public string battleLogText;

			// Token: 0x040070F4 RID: 28916
			public string imageTypeName;

			// Token: 0x040070F5 RID: 28917
			public bool enableKIAIcon;

			// Token: 0x040070F6 RID: 28918
			public BattleLogController.BattleLogType logType;

			// Token: 0x040070F7 RID: 28919
			public bool showInList;
		}
	}
}
