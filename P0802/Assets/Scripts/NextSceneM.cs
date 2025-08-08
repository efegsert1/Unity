using UnityEngine;
using UnityEngine.SceneManagement;

public class NextSceneM : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene("SampleScene");
        }

        //esc키를 누른다면
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            //exe파일 종료
            Application.Quit();
        }
    }
}
