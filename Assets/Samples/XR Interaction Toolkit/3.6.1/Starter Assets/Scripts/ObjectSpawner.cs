using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject ballPrefab;

    void Update()
    {
        // Créer une balle avec B
        if (Keyboard.current != null &&
            Keyboard.current.bKey.wasPressedThisFrame)
        {
            Instantiate(
                ballPrefab,
                new Vector3(0, 3, 0),
                Quaternion.identity
            );
        }

        // Supprimer une balle avec X
        if (Keyboard.current != null &&
            Keyboard.current.xKey.wasPressedThisFrame)
        {
            GameObject ball = GameObject.Find("PhysicsBall(Clone)");

            if (ball != null)
            {
                Destroy(ball);
            }
        }
    }
}