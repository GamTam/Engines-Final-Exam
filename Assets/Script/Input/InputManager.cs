using UnityEngine;

public static class InputManager
{
	public static Controls Controls { get; private set; }
	public static ControlType ControlMode { get; private set; }

	public enum ControlType
	{
		Player,
		UI
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	static void ClearStatics()
	{
		ControlMode = ControlType.Player;
		Controls = null;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Initialize()
	{
		Controls = new Controls();
		Controls.Enable();
	}

	public static void SetControlMode(ControlType controlType)
	{
		ControlMode = controlType;

		Controls.UI.Disable();
		Controls.Player.Disable();

		switch (controlType)
		{
			case ControlType.Player:
				Controls.Player.Enable();
				break;

			case ControlType.UI:
				Controls.UI.Enable();
				break;
		}

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}
}
