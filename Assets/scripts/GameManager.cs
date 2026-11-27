using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    //[SerializeField]
    //AnimationController ac;
    //public bool gameOver;
    //public GameObject losePanel;

    //// Start is called before the first frame update
    //void Start()
    //{

    //}

    //// Update is called once per frame
    //void Update()
    //{

    //}

    //void GameOver()
    //{
    //    gameOver = true;
    //    ac.ClickBin();
    //    losePanel.SetActive(true); 
    //}

    //public void PlayAgain()
    //{
    //    SceneManager.LoadScene("SampleScene");
    //}

    //public void Quit()
    //{
    //    SceneManager.LoadScene("Main Menu");
    //}

    [SerializeField]
    private float _timeToWaitBeforeExit;

    [SerializeField]
    private SceneController _sceneController;

    public void OnPlayerDied()
    {
        Invoke(nameof(EndGame), _timeToWaitBeforeExit);
    }

    private void EndGame()
    {
        _sceneController.LoadScene("Main Menu");
    }
}
