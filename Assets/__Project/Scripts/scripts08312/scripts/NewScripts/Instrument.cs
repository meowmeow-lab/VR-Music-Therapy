using UnityEngine;

public abstract class Instrument : MonoBehaviour,Ihitable
{
    public string GetTargetID() => name;

  
    public virtual void OnHit()
    {
        Debug.Log("Hit " + name );
    }

  
 
}
