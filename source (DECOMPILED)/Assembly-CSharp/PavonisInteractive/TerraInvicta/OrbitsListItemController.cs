using System;
using System.Linq;
using System.Text;
using ModelShark;
using PavonisInteractive.TerraInvicta.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020008CD RID: 2253
	public class OrbitsListItemController : MonoBehaviour
	{
		// Token: 0x06005626 RID: 22054 RVA: 0x002753BB File Offset: 0x002735BB
		public void Init(TIOrbitState orbit)
		{
			this.orbit = orbit;
		}

		// Token: 0x06005627 RID: 22055 RVA: 0x002753C4 File Offset: 0x002735C4
		public void UpdateListItem()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.orbit.irradiated)
			{
				stringBuilder.Append(TemplateManager.global.irradiatedInlineSpritePath);
			}
			stringBuilder.Append(this.orbit.displayName);
			if (this.orbit.destroyedAssets > 0)
			{
				stringBuilder.Append(TemplateManager.global.spaceDebrisInlineSpritePath);
			}
			this.orbitName.SetText(stringBuilder.ToString());
			if (this.interfaceOrbit != null)
			{
				if (this.orbit.interfaceOrbit)
				{
					this.interfaceOrbit.sprite = this.orbit.barycenter.icon;
					this.interfaceOrbit.enabled = true;
				}
				else
				{
					this.interfaceOrbit.enabled = false;
				}
			}
			if (this.orbit.amat_ugpy > 0f)
			{
				string text = TIUtilities.FormatBigOrSmallNumber(this.orbit.antimatterPerMonth_dekatonnes, 1, 3, 0, true, false);
				this.amatProduction.SetText(text);
			}
			else
			{
				this.amatProduction.SetText("-");
			}
			this.orbitAltitude.SetText(this.orbit.altitude_km.ToString("N0"));
			TMP_Text tmp_Text = this.habCapacity;
			string text2 = "UI.Space.Stations";
			object[] array = new object[2];
			array[0] = this.orbit.stationsInOrbit.Where<TIHabState>((TIHabState z) => z.VisibleToFaction(GameControl.control.activePlayer)).Count<TIHabState>().ToString("N0");
			array[1] = this.orbit.stationCapacity.ToString("N0");
			tmp_Text.SetText(Loc.T(text2, array));
			if (this.orbit.localGravity_gs >= 1E-06)
			{
				this.accel_g_kps.SetText(FleetsScreenController.accelerationStr(this.orbit.localGravity_gs, false, false, true));
			}
			else
			{
				this.accel_g_kps.SetText(Loc.T("UI.Space.Negligible"));
			}
			this.orbitTip.SetDelegate("BodyText", () => TIOrbitState.OrbitTooltip(this.orbit));
		}

		// Token: 0x06005628 RID: 22056 RVA: 0x002755D1 File Offset: 0x002737D1
		public void OnOrbitButtonPressed()
		{
			SoundEffectController.PlaySelectSound(this.orbit);
			TIUtilities.GotoGameState(this.orbit, true, true, true, true, false, -1f);
		}

		// Token: 0x04003D2E RID: 15662
		private TIOrbitState orbit;

		// Token: 0x04003D2F RID: 15663
		public TMP_Text orbitName;

		// Token: 0x04003D30 RID: 15664
		public TMP_Text orbitAltitude;

		// Token: 0x04003D31 RID: 15665
		public TMP_Text amatProduction;

		// Token: 0x04003D32 RID: 15666
		public TMP_Text habCapacity;

		// Token: 0x04003D33 RID: 15667
		public Image interfaceOrbit;

		// Token: 0x04003D34 RID: 15668
		public TMP_Text accel_g_kps;

		// Token: 0x04003D35 RID: 15669
		public TooltipTrigger orbitTip;
	}
}
