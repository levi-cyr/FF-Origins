using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
    public GameObject introGameObj;
    [Header("Configuração da cena")]
    [SerializeField] string sceneName;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    public void StartIntro()
    {
        introGameObj.SetActive(true);
        //SceneManager.LoadScene(sceneName);
    }

    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
