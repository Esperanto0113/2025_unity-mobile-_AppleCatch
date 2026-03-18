using UnityEngine;

public class ItemGnerator : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;
    public GameObject bananaPrefab;

    public float spawnTime = 1.0f;
    private float timer = 0.0f;
    int chance = 2;
    float speed = -0.03f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= spawnTime){
            GameObject item;
            int dice = Random.Range(1, 11);
            timer = 0.0f;

            if (dice > chance && dice != 7)
            {
                item = Instantiate(applePrefab);
            }
            else if (dice == 7)
            {
                item = Instantiate(bananaPrefab);
            }
            else
            {
                item = Instantiate(bombPrefab);
            }
            float x = Random.Range(-1, 2);
            float z = Random.Range(-1, 2);
            item.transform.position = new Vector3(x, 4 , z);
            item.GetComponent<ItemController>().dropSpeed = speed;
        }
    }

    public void SetParamters(float spawn, float speed, int chance){
        spawnTime = spawn;
        this.speed = speed;
        this.chance = chance;
    }
}
