using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class gunManager : MonoBehaviour
{
    [SerializeField] private Transform player1, player2;
    [SerializeField] private Transform gun1, gun2;
    [SerializeField] private float angleOffset = 0f;
    [SerializeField] private bool flipWhenLeft = true;
    // Start is called before the first frame update
    private void LateUpdate()
    {
        Vector2 dir = player2.position - player1.position;
        if (dir.sqrMagnitude < 0.0001f)
        {
            return;
        }
        Aim(gun1, dir);
        Aim(gun2, -dir);
    }
    private void Aim(Transform gun, Vector2 dir)
{
    Transform parent = gun.parent;
    Vector2 localDir = dir;
    float parentSign = 1f;

    if (parent != null)
    {
        
        localDir = parent.InverseTransformVector(dir);
        Matrix4x4 m = parent.localToWorldMatrix;
        parentSign = Mathf.Sign(m.m00 * m.m11 - m.m01 * m.m10); // -1 if mirrored
    }

    float worldFlip = (flipWhenLeft && dir.x < -0.001f) ? -1f : 1f;
    float flipY = worldFlip * parentSign;

    float angle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg;
    gun.localRotation = Quaternion.Euler(0f, 0f, angle + angleOffset * flipY);

    Vector3 scale = gun.localScale;
    scale.y = Mathf.Abs(scale.y) * flipY;
    gun.localScale = scale;
}

    // Update is called once per frame
    void Update()
    {
        
    }
}
