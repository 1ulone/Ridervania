using UnityEngine;

[CreateAssetMenu(fileName = "new stats data", menuName = "Data/Player/Stats")]
public class PlayerStatsData : ScriptableObject
{
    public string tag;

    public float movementSpeed = 10.0f;
    public float accelAmount = 8.0f;
    public float deccelAmount = 4.5f;
    public float jumpHeight = 4.0f;
    public float fallSpeed = 15.0f;
    public float maxFallSpeed = 24.0f;
    public float jumpHangTime = 0.55f;
    public float airHangMultiplier = 0.3f;
    public float coyoteTime = 0.2f;
    public float wallJumpTime = 0.5f;
    public float wallJumpLockTime = 0.045f;
    public float jumpInputBuffer = 0.5f;
    public float slideSpeed = 2.0f;
    public float airAccel = 0.5f;
    public float defaultGravity = 5.0f;
    public float hurtLength = 0.3f;
    public float poiseLength = 0.8f;
    public float knockMultiplier = 0.375f;
    public float rollMultiplier = 2.0f;
}
