using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private PlayerBomb playerBomb;

    private bool isAttackInputLocked;

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameState.Playing)
        {
            isAttackInputLocked = true;
            return;
        }

        // UI창에서 Space를 누르고 있을 때 Playing 상태로 돌아와도 공격하지 않게 잠금
        if (isAttackInputLocked)
        {
            if (Keyboard.current.spaceKey.isPressed)
                return;

            isAttackInputLocked = false;
        }
            

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            weaponManager.OnFirePressed();
        }

        if (Keyboard.current.spaceKey.isPressed)
        {
            weaponManager.OnFireHeld();
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            weaponManager.OnFireReleased();
        }

        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame ||
            Keyboard.current.rightCtrlKey.wasPressedThisFrame)
        {
            playerBomb.UseBomb();
        }
    }
}
