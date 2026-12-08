using UnityEngine;
using UnityEngine.InputSystem;

public class TestRagdoll : MonoBehaviour
{
    public RagdollManager ragdollToTest;

    public void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            ragdollToTest.ToggleRagdoll();
        }
    }


}
