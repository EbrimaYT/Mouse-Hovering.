using UnityEngine;

public class Collision : MonoBehaviour
{
    /**

    FOR UNITY6 >>>> BEFORE USING THIS CODE MAKE SURE THE INPUT SYSTEM UNDER PLAYER SETTINGS IS SET TO "BOTH" <<<
    
    **/

    //circle prefab will be the base shape/sprite for both circles in our screen
    [SerializeField]
    GameObject circlePrefab;

    //our two circles, each will have their own radius
    GameObject circle1;
    GameObject circle2;
    public float radius1;
    public float radius2;

    void Start()
    {
        //instantiate both circles in the scene
        circle1 = Instantiate(circlePrefab);
        circle2 = Instantiate(circlePrefab);

        //scale the circles according to their radius
        circle1.transform.localScale = Vector3.one * radius1 * 2;
        circle2.transform.localScale = Vector3.one * radius2 * 2;
    }

    // Update is called once per frame
    void Update()
    {
        //one of the circles will follow your mouse
        Vector3 pos = Input.mousePosition;
        pos.z = 4f;
        circle2.transform.position = Camera.main.ScreenToWorldPoint(pos);

        //run the collision detection function
        CheckCollision();
    }

    void CheckCollision()
    {
        Vector2 deltaPosition = circle2.transform.position - circle1.transform.position;
        float distance = deltaPosition. magnitude;
        float rSum = radius1 + radius2;
        if (distance < rSum)
        {

            Debug.Log("collide");

            circle2.GetComponent<SpriteRenderer>().color = Color.green;
        }
        else
        {
        circle2.GetComponent<SpriteRenderer>().color = Color.white;
      
        //do this part in class
        }
    }
}
