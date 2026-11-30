using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class Tool : MonoBehaviour
{
    public float toolReach = 1.4f;
    public float cooldownTime = 2f;
    public GameObject crosshair;
    public Image crosshairImage;
    bool removeCoolingDown = false;
    InputAction clickAction;
    void Start()
    {
        clickAction = InputSystem.actions.FindAction("Attack");
        crosshairImage = crosshair.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3 (0.5f, 0.5f, 0));
        RaycastHit hitData;
        bool clicking = clickAction.IsPressed();
        if (removeCoolingDown == false && Physics.Raycast(ray.origin, ray.direction, out hitData, toolReach))
        {
            crosshairImage.color = Color.green;
            GameObject hitObject = hitData.transform.gameObject;
            if (clicking)
            {
                RemovableCube removableCube = hitObject.GetComponent<RemovableCube>();
                if (removableCube)
                {
                    removableCube.Remove(transform.gameObject);
                    removeCoolingDown = true;
                    StartCoroutine(removeCooldown());
                }
                else
                {
                    Debug.Log("no removable cube component");
                }                
            }
        }
        else
        {
            if (removeCoolingDown)
            {
                crosshairImage.color = Color.blue;
            }
            else if (clicking)
            {
                crosshairImage.color = Color.red;
            }
            else
            {
                crosshairImage.color = Color.white;
            }
            
        }
    }

    IEnumerator removeCooldown()
    {
        yield return new WaitForSeconds(cooldownTime);
        removeCoolingDown = false;
    }
}
