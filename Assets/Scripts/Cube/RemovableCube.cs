using UnityEngine;

public class RemovableCube : MonoBehaviour
{
    public void Remove(GameObject player)
    {
        Destroy(gameObject);
    }
    /*
    public bool toolColliding = false;

    void OnCollisionEnter(Collision collision)
    {
        GameObject go = collision.gameObject;
        if (go.CompareTag("PlayerTool"))
        {
            toolColliding = true;
            console.Log("tool colliding");
            PlayerTool tool = go.GetComponent<Tool>();
            if (tool && tool.identity == "pickaxe")
            {
                console.Log("destroyed object.");
                Destroy();
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        GameObject go = collision.gameObject;
        if (go.CompareTag("PlayerTool"))
        {
            toolColliding = false;
        }
    }*/
}
