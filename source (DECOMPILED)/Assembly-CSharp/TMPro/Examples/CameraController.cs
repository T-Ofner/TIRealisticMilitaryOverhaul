using System;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020004F9 RID: 1273
	[Obsolete]
	public class CameraController : MonoBehaviour
	{
		// Token: 0x06001F81 RID: 8065 RVA: 0x000A35C0 File Offset: 0x000A17C0
		private void Awake()
		{
			if (QualitySettings.vSyncCount > 0)
			{
				Application.targetFrameRate = 60;
			}
			else
			{
				Application.targetFrameRate = -1;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
			{
				Input.simulateMouseWithTouches = false;
			}
			this.cameraTransform = base.transform;
			this.previousSmoothing = this.MovementSmoothing;
			this.mainCamera = Camera.main;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000A361E File Offset: 0x000A181E
		private void Start()
		{
			if (this.CameraTarget == null)
			{
				this.dummyTarget = new GameObject("Camera Target").transform;
				this.CameraTarget = this.dummyTarget;
			}
		}

		// Token: 0x06001F83 RID: 8067 RVA: 0x000A3650 File Offset: 0x000A1850
		private void LateUpdate()
		{
			this.GetPlayerInput();
			if (this.CameraTarget != null)
			{
				if (this.CameraMode == CameraController.CameraModes.Isometric)
				{
					this.desiredPosition = this.CameraTarget.position + Quaternion.Euler(this.ElevationAngle, this.OrbitalAngle, 0f) * new Vector3(0f, 0f, -this.FollowDistance);
				}
				else if (this.CameraMode == CameraController.CameraModes.Follow)
				{
					this.desiredPosition = this.CameraTarget.position + this.CameraTarget.TransformDirection(Quaternion.Euler(this.ElevationAngle, this.OrbitalAngle, 0f) * new Vector3(0f, 0f, -this.FollowDistance));
				}
				if (this.MovementSmoothing)
				{
					this.cameraTransform.position = Vector3.SmoothDamp(this.cameraTransform.position, this.desiredPosition, ref this.currentVelocity, this.MovementSmoothingValue * Time.fixedDeltaTime);
				}
				else
				{
					this.cameraTransform.position = this.desiredPosition;
				}
				if (this.RotationSmoothing)
				{
					this.cameraTransform.rotation = Quaternion.Lerp(this.cameraTransform.rotation, Quaternion.LookRotation(this.CameraTarget.position - this.cameraTransform.position), this.RotationSmoothingValue * Time.deltaTime);
					return;
				}
				this.cameraTransform.LookAt(this.CameraTarget);
			}
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000A37D0 File Offset: 0x000A19D0
		private void GetPlayerInput()
		{
			this.moveVector = Vector3.zero;
			this.mouseWheel = Input.GetAxis("Mouse ScrollWheel");
			float num = (float)Input.touchCount;
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || num > 0f)
			{
				this.mouseWheel *= 10f;
				if (Input.GetKeyDown(KeyCode.I))
				{
					this.CameraMode = CameraController.CameraModes.Isometric;
				}
				if (Input.GetKeyDown(KeyCode.F))
				{
					this.CameraMode = CameraController.CameraModes.Follow;
				}
				if (Input.GetKeyDown(KeyCode.S))
				{
					this.MovementSmoothing = !this.MovementSmoothing;
				}
				if (Input.GetMouseButton(1))
				{
					this.mouseY = Input.GetAxis("Mouse Y");
					this.mouseX = Input.GetAxis("Mouse X");
					if (this.mouseY > 0.01f || this.mouseY < -0.01f)
					{
						this.ElevationAngle -= this.mouseY * this.MoveSensitivity;
						this.ElevationAngle = Mathf.Clamp(this.ElevationAngle, this.MinElevationAngle, this.MaxElevationAngle);
					}
					if (this.mouseX > 0.01f || this.mouseX < -0.01f)
					{
						this.OrbitalAngle += this.mouseX * this.MoveSensitivity;
						if (this.OrbitalAngle > 360f)
						{
							this.OrbitalAngle -= 360f;
						}
						if (this.OrbitalAngle < 0f)
						{
							this.OrbitalAngle += 360f;
						}
					}
				}
				if (num == 1f && Input.GetTouch(0).phase == TouchPhase.Moved)
				{
					Vector2 deltaPosition = Input.GetTouch(0).deltaPosition;
					if (deltaPosition.y > 0.01f || deltaPosition.y < -0.01f)
					{
						this.ElevationAngle -= deltaPosition.y * 0.1f;
						this.ElevationAngle = Mathf.Clamp(this.ElevationAngle, this.MinElevationAngle, this.MaxElevationAngle);
					}
					if (deltaPosition.x > 0.01f || deltaPosition.x < -0.01f)
					{
						this.OrbitalAngle += deltaPosition.x * 0.1f;
						if (this.OrbitalAngle > 360f)
						{
							this.OrbitalAngle -= 360f;
						}
						if (this.OrbitalAngle < 0f)
						{
							this.OrbitalAngle += 360f;
						}
					}
				}
				RaycastHit raycastHit;
				if (Input.GetMouseButton(0) && Physics.Raycast(this.mainCamera.ScreenPointToRay(Input.mousePosition), out raycastHit, 300f, 23552))
				{
					if (raycastHit.transform == this.CameraTarget)
					{
						this.OrbitalAngle = 0f;
					}
					else
					{
						this.CameraTarget = raycastHit.transform;
						this.OrbitalAngle = 0f;
						this.MovementSmoothing = this.previousSmoothing;
					}
				}
				if (Input.GetMouseButton(2))
				{
					if (this.dummyTarget == null)
					{
						this.dummyTarget = new GameObject("Camera Target").transform;
						this.dummyTarget.position = this.CameraTarget.position;
						this.dummyTarget.rotation = this.CameraTarget.rotation;
						this.CameraTarget = this.dummyTarget;
						this.previousSmoothing = this.MovementSmoothing;
						this.MovementSmoothing = false;
					}
					else if (this.dummyTarget != this.CameraTarget)
					{
						this.dummyTarget.position = this.CameraTarget.position;
						this.dummyTarget.rotation = this.CameraTarget.rotation;
						this.CameraTarget = this.dummyTarget;
						this.previousSmoothing = this.MovementSmoothing;
						this.MovementSmoothing = false;
					}
					this.mouseY = Input.GetAxis("Mouse Y");
					this.mouseX = Input.GetAxis("Mouse X");
					this.moveVector = this.cameraTransform.TransformDirection(this.mouseX, this.mouseY, 0f);
					this.dummyTarget.Translate(-this.moveVector, Space.World);
				}
			}
			if (num == 2f)
			{
				Touch touch = Input.GetTouch(0);
				Touch touch2 = Input.GetTouch(1);
				Vector2 vector = touch.position - touch.deltaPosition;
				Vector2 vector2 = touch2.position - touch2.deltaPosition;
				float magnitude = (vector - vector2).magnitude;
				float magnitude2 = (touch.position - touch2.position).magnitude;
				float num2 = magnitude - magnitude2;
				if (num2 > 0.01f || num2 < -0.01f)
				{
					this.FollowDistance += num2 * 0.25f;
					this.FollowDistance = Mathf.Clamp(this.FollowDistance, this.MinFollowDistance, this.MaxFollowDistance);
				}
			}
			if (this.mouseWheel < -0.01f || this.mouseWheel > 0.01f)
			{
				this.FollowDistance -= this.mouseWheel * 5f;
				this.FollowDistance = Mathf.Clamp(this.FollowDistance, this.MinFollowDistance, this.MaxFollowDistance);
			}
		}

		// Token: 0x040017D9 RID: 6105
		private Transform cameraTransform;

		// Token: 0x040017DA RID: 6106
		private Transform dummyTarget;

		// Token: 0x040017DB RID: 6107
		public Transform CameraTarget;

		// Token: 0x040017DC RID: 6108
		public float FollowDistance = 30f;

		// Token: 0x040017DD RID: 6109
		public float MaxFollowDistance = 100f;

		// Token: 0x040017DE RID: 6110
		public float MinFollowDistance = 2f;

		// Token: 0x040017DF RID: 6111
		public float ElevationAngle = 30f;

		// Token: 0x040017E0 RID: 6112
		public float MaxElevationAngle = 85f;

		// Token: 0x040017E1 RID: 6113
		public float MinElevationAngle;

		// Token: 0x040017E2 RID: 6114
		public float OrbitalAngle;

		// Token: 0x040017E3 RID: 6115
		public CameraController.CameraModes CameraMode;

		// Token: 0x040017E4 RID: 6116
		public bool MovementSmoothing = true;

		// Token: 0x040017E5 RID: 6117
		public bool RotationSmoothing;

		// Token: 0x040017E6 RID: 6118
		private bool previousSmoothing;

		// Token: 0x040017E7 RID: 6119
		public float MovementSmoothingValue = 25f;

		// Token: 0x040017E8 RID: 6120
		public float RotationSmoothingValue = 5f;

		// Token: 0x040017E9 RID: 6121
		public float MoveSensitivity = 2f;

		// Token: 0x040017EA RID: 6122
		private Vector3 currentVelocity = Vector3.zero;

		// Token: 0x040017EB RID: 6123
		private Vector3 desiredPosition;

		// Token: 0x040017EC RID: 6124
		private float mouseX;

		// Token: 0x040017ED RID: 6125
		private float mouseY;

		// Token: 0x040017EE RID: 6126
		private Vector3 moveVector;

		// Token: 0x040017EF RID: 6127
		private float mouseWheel;

		// Token: 0x040017F0 RID: 6128
		private Camera mainCamera;

		// Token: 0x040017F1 RID: 6129
		private const string event_SmoothingValue = "Slider - Smoothing Value";

		// Token: 0x040017F2 RID: 6130
		private const string event_FollowDistance = "Slider - Camera Zoom";

		// Token: 0x02000C69 RID: 3177
		public enum CameraModes
		{
			// Token: 0x04004DCE RID: 19918
			Follow,
			// Token: 0x04004DCF RID: 19919
			Isometric,
			// Token: 0x04004DD0 RID: 19920
			Free
		}
	}
}
