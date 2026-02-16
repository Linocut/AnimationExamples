using UnityEngine;

public class TurnOnObject : MonoBehaviour
{
  
    public GameObject objectToTurnOn;

    public void TurnOn()
    {
        if (objectToTurnOn != null)
        {
            objectToTurnOn.SetActive(true);
        }
    }
    public void TurnOff()
    {
        if (objectToTurnOn != null)
        {
            objectToTurnOn.SetActive(false);
        }
    }

}
