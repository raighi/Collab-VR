using UnityEngine;

using Unity.Netcode;


public class NetworkedXRGrabInteractable : NetworkBehaviour {

   protected NetworkObject networkObject ;

   private Color catchableColor = Color.cyan ;

   private Color caughtColor = Color.yellow ;

   private Color initialColor ;


   protected Rigidbody rb ;

   protected Renderer colorRenderer ;


   protected bool caught = false ;


   public virtual new void Start () {

       networkObject = (NetworkObject)GameObject.FindFirstObjectByType (typeof(NetworkObject)) ;

       colorRenderer = GetComponentInChildren <Renderer> () ;

       initialColor = colorRenderer.material.color ;

       rb = GetComponent<Rigidbody> () ;

   }


   void Update () {

          

   }


   public virtual void LocalCatch () {

       print ("LocalCatch") ;

       if (! caught) {

           if (! HasAuthority) {

               networkObject.RequestOwnership () ;

           }

           Catch () ;

       }

  }


   public virtual void Catch () {

       print ("Catch") ;

       rb.isKinematic = true ;

       caught = true ;

       ShowCaughtRPC () ;

   }


   [Rpc(SendTo.Everyone)] public void ShowCaughtRPC () {

       print ("ShowCaught") ;

       colorRenderer.material.color = caughtColor ;

  }


   public virtual void LocalRelease () {

       print ("LocalRelease") ;

       Release () ;

  }


   public virtual void Release () {

       print ("Release") ;

       rb.isKinematic = false ;

       caught = false ;

       ShowReleasedRPC () ;

   }


   [Rpc(SendTo.Everyone)] public void ShowReleasedRPC () {

       print ("ShowReleased") ;

       colorRenderer.material.color = catchableColor ;

  }


   public void LocalShowCatchable () {

       print ("LocalShowCatchable") ;

       ShowCatchableRPC () ;

   }

      

   [Rpc(SendTo.Everyone)] public void ShowCatchableRPC () {

       colorRenderer.material.color = catchableColor ;

   }

      

    public void LocalHideCatchable () {

       print ("LocalHideCatchable") ;

       HideCatchableRPC () ;

   }


   [Rpc(SendTo.Everyone)] public void HideCatchableRPC () {

   	colorRenderer.material.color = initialColor ;

   }


}