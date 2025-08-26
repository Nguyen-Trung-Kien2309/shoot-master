using UnityEngine;
using UnityEngine.SceneManagement;

public class WarpGate : MonoBehaviour
{
    public bool isInGate;

    private void Awake()
    {
        gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (isInGate)
                return;
            isInGate = true;
            SceneManager.LoadScene("Game");
        }
    }
}
