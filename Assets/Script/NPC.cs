using System.Collections;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public PlayerController playerControllerScript;
    public GameObject openDialogueBox;
    public GameObject finalCutscene;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            openDialogueBox.SetActive(true);
            playerControllerScript.canMove = false;
            playerControllerScript.playerSpeed = 0;
            playerControllerScript.playerRb.linearVelocity = new Vector2(0,playerControllerScript.playerRb.linearVelocity.y);
            StartCoroutine(StartCutscene());
        }
    }

    IEnumerator StartCutscene()
    {
        yield return new WaitForSeconds(5f);
        openDialogueBox.SetActive(false);
        finalCutscene.SetActive(true);
    }
}
