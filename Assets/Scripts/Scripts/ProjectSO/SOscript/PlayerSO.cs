using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSO", menuName = "Scriptable Objects/PlayerSO")]
public class PlayerSO : ScriptableObject
{
    [Header("Movement Info")]
    public float moveSpeed = 10.0f;
    public float jumpForce = 10.0f;

    [Header("Jumping Info")]
    public float holdJumpMaximumScale = 1.2f;
    public float holdJumpMinimumScale = 0.5f;
    public int jumpTimesCounts = 1;
    public float InstantFallForce = 10.0f;
    public float ScaleOverTime = 2.0f;
    public float airTimeNoActionTimeout = 0.5f;
    public float DoubleJumpBoost = 1.1f;


    [Header("Optimized Performance")]
    public bool CoyoteTime_Enabled = true;
    public float coyoteTime = 0.2f;
    public float sidePushForce = 0.5f;
    public float detectDistance = 1.5f;
    public float GravityScale = 7.5f;
    public float gravityScaleBoost = 1.25f;
    public float maximumLinearVelocityY = 5.0f;
    public float minimumLinearVelocityY = -5.0f;


}
