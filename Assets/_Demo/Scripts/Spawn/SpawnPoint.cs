using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public GameObject objectToSpawn;

    public GameObject CreateObject()
    {
        return Instantiate(objectToSpawn, transform.position, Quaternion.identity);
    }

}
