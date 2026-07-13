using System;
using Shapes;
using UnityEngine;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x020007F8 RID: 2040
	public class CombatGrid : MonoBehaviour
	{
		// Token: 0x060049D2 RID: 18898 RVA: 0x001EE28A File Offset: 0x001EC48A
		private void Awake()
		{
			this.mainCamera = Camera.main;
			this.gridLines = base.transform.GetComponentsInChildren<Line>();
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x001EE2A8 File Offset: 0x001EC4A8
		private void Start()
		{
			this.plane = new Plane(Vector3.up, Vector3.zero);
			this.gridCollider = base.GetComponent<Collider>();
		}

		// Token: 0x060049D4 RID: 18900 RVA: 0x001EE2CC File Offset: 0x001EC4CC
		private void Update()
		{
			Plane plane = new Plane(this.mainCamera.transform.forward, this.mainCamera.transform.position);
			for (int i = 0; i < this.gridLines.Length; i++)
			{
				float num = plane.GetDistanceToPoint(plane.ClosestPointOnPlane(this.mainCamera.transform.position));
				num = Mathf.Clamp(num, 1f, 20f);
				this.gridLines[i].Thickness = num * 0.8f * 1.5f;
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060049D5 RID: 18901 RVA: 0x001EE360 File Offset: 0x001EC560
		public Vector3 cursorPosition
		{
			get
			{
				Vector3 vector = Vector3.zero;
				Ray ray = this.mainCamera.ScreenPointToRay(Input.mousePosition);
				this.gridCollider.enabled = true;
				RaycastHit raycastHit;
				if (this.gridCollider.Raycast(ray, out raycastHit, float.PositiveInfinity))
				{
					vector = raycastHit.point;
				}
				this.gridCollider.enabled = false;
				return vector;
			}
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x001EE3BC File Offset: 0x001EC5BC
		public Vector3 CursorPositionRelativeToPlaneAt(Vector3 position, Vector3 normal, Vector3 mousePixelCoord)
		{
			this.plane.SetNormalAndPosition(normal, position);
			Utilities.DebugDrawPlane(position, normal, Color.magenta, 10f);
			Ray ray = this.mainCamera.ScreenPointToRay(mousePixelCoord);
			float num;
			if (this.plane.Raycast(ray, out num))
			{
				return ray.GetPoint(num);
			}
			return Vector3.zero;
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x001EE414 File Offset: 0x001EC614
		public void GetDistanceToPointOfIntersection(Ray ray, out float distance)
		{
			this.plane.Raycast(ray, out distance);
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x001EE424 File Offset: 0x001EC624
		public void ToggleGrid()
		{
			base.gameObject.SetActive(!base.gameObject.activeSelf);
		}

		// Token: 0x04002A93 RID: 10899
		private Collider gridCollider;

		// Token: 0x04002A94 RID: 10900
		private Plane plane;

		// Token: 0x04002A95 RID: 10901
		private Camera mainCamera;

		// Token: 0x04002A96 RID: 10902
		private Line[] gridLines;
	}
}
