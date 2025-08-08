using System.IO.IsolatedStorage;
using UnityEngine.SceneManagement;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //리지드바디 변수 선언
    Rigidbody2D rig;

    //점프하는 힘 변수 선언 및 초기화
    float jumpForce = 400.0f;

    //바닥에 있을 때만 점프 가능
    //bool isGround = true;

    //점프 횟수 저장
    int jumpCount = 0;

    //최대 점프 가능 횟수
    int maxJumpCount = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        //문법 : 컴포넌트 가져오는 방법
        //변수 = GetComponent<컴포넌트이름>();
        rig = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        //스페이스바키를 눌렀을 때
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            //AddForce : 물리적인 힘을 가한다.
            //위 방향 * 얼만큼 뛸건지(힘)
            rig.AddForce(transform.up * jumpForce);
            jumpCount++; //스페이스 바를 누를 때 마다 1씩 증가
            //isGround = false;
        }
    }

    //바닥에 닿았는지 감지하는 함수(충돌을 감지하는 함수)
    private void OnCollisionEnter(Collision collision)
    {
        //만약에 땅이라고 간주되는 물체에 닿았다면
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpCount = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Goal"))
        {
            //씬을 전환
            //SceneManager.LoadScene("넘어가고 싶은 씬 이름")
            SceneManager.LoadScene("NextScene");
        }
    }




}
