using UnityEngine;

// Frees run-time meshes and materials together with the object that uses them.
public sealed class Disposable:MonoBehaviour {
 Object[] owned;
 public void Own(params Object[] items){owned=items;}
 void OnDestroy(){if(owned!=null)foreach(var o in owned)if(o)Destroy(o);}
}
