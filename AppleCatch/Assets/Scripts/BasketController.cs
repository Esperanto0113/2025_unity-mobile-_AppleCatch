using UnityEngine;
using UnityEngine.InputSystem;

public class BasketController : MonoBehaviour
{
    public AudioClip appleSound;
    public AudioClip bombSound;
    public AudioClip bananaSound;

    AudioSource audioScr;
    GameObject manager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        audioScr = GetComponent<AudioSource>();
        manager = GameObject.Find("GameManager");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTouch(InputAction.CallbackContext context){
        if(manager.GetComponent<GameManager>().time != 0){
            if(context.performed){
                Vector2 touchPos = Pointer.current.position.ReadValue();
                Ray ray = Camera.main.ScreenPointToRay(touchPos);
                if(Physics.Raycast(ray, out RaycastHit hit)){
                    float x = Mathf.RoundToInt(hit.point.x);
                    float z = Mathf.RoundToInt(hit.point.z);
                    transform.position = new Vector3(x, 0, z);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Apple")
        {
            audioScr.PlayOneShot(appleSound);
            manager.GetComponent<GameManager>().GetApple();
        }
        else if (other.gameObject.tag == "Bomb")
        {
            audioScr.PlayOneShot(bombSound);
            manager.GetComponent<GameManager>().GetBomb();
        }
        else if(other.gameObject.tag == "Banana")
        {
            audioScr.PlayOneShot(bananaSound);
            manager.GetComponent<GameManager>().GetBanana();
        }
        Destroy(other.gameObject);
        manager.GetComponent<GameManager>().BonusTime();
    }
}
