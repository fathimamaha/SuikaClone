using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
  [SerializeField] private GameObject[] prefabs = new GameObject[6];
  public static SceneController Instance { get; private set; }

  private int minIndex = 0;
  private int nextIndex = 0;

  private GameObject fallingObject;
  private GameObject nextObject;
  public float spawnDelay = 0.5f;
  private bool ObjectHasSettled;
  private MouseFall mouseFall;
  private bool isWaiting = false;
  private bool gameOver = false;
  [SerializeField] private TMP_Text gamOverText;

  void Start()
  {
    Instance = this;

    nextIndex = 0;
    // displayNext();
  }

  void Update()
  {

    if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
    {
      RestartGame();
    }

    if (gameOver)
    {
      gamOverText.text = "GAME OVER";
      Time.timeScale = 0f;

    }
    else
    {
      gamOverText.text = "";
    }

    if (!isWaiting && fallingObject == null)
    {
      spawnPrefabNow();
      return;
    }

    checkIfFallingObjectSettled();

  }
  private void spawnPrefabNow()
  {
    fallingObject = Instantiate(prefabs[nextIndex]) as GameObject;
    if (!fallingObject.TryGetComponent(out MouseFall mouseFall))
    {
      fallingObject.AddComponent<MouseFall>();
    }
    minIndex = Mathf.Max(Mathf.Min(nextIndex + 1, 4), minIndex);
    // nextIndex = 10;
    nextIndex = Mathf.Max(
    Random.Range(0, minIndex + 1),
    Random.Range(0, minIndex + 1));
    NextImageRenderer.Instance.SetTier(nextIndex);
  }


  private void checkIfFallingObjectSettled()
  {

    if (fallingObject != null && fallingObject.TryGetComponent(out MouseFall mouseFall))
    {
      mouseFall = fallingObject.GetComponent<MouseFall>();
      MergeCollider collider = fallingObject.GetComponent<MergeCollider>();
      Rigidbody2D rb = fallingObject.GetComponent<Rigidbody2D>();

      if (mouseFall.gravity)
      {
        Destroy(mouseFall);
        fallingObject = null;
        StartCoroutine(waitToSpawn());
      }

    }

  }

  private IEnumerator waitToSpawn()
  {
    isWaiting = true;
    yield return new WaitForSeconds(spawnDelay);
    isWaiting = false;
  }



  public void setGameOver()
  {
    gameOver = true;
  }

  public void RestartGame()
  {
    // Reset timeScale in case the game was paused on Game Over
    Time.timeScale = 1f;

    // Reload the currently active scene
    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
  }

}





