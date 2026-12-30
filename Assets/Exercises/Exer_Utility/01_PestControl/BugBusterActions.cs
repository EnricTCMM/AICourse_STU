using UnityEngine;
using BTs;
using MotorBehaviours;
public class BugBusterActions : MonoBehaviour
{
    
    public class BT_Exterminate : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(

                new ACTION_FindInstanceWithinRadius(
                    "detectionRadius",
                    "bugTag",
                    "theBug"
                ),

                new ACTION_FireLaser("theBug", "laserDuration"),
                new ACTION_StopMovement("theBug"),

                new ACTION_EnableScript<MB_ConstantRotation>(),

                new ACTION_Arrive(
                    "theBug",
                    "arrivalTolerance",
                    "slowdownRadius"
                ),

                new ACTION_WaitForSeconds("1.5f"), 
                new ACTION_Destroy("theBug") ,
         
                new ACTION_DisableScript<MB_ConstantRotation>()
        
            
            ); // sequence ends here 
        } // on construction ends here

        public override void OnAbort()
        {
            // Arrive being an ACTION has its own OnAbort method.
            GetComponent<MB_ConstantRotation>().enabled = false;
            GetComponent<LineRenderer>().enabled = false;
        }
    }
    
    public class BT_Recharge : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                // go to the recharging station
                new ACTION_Arrive("rechargingStation", "0.5f", "5f"),
                // once there, pulsate
                new ACTION_EnableScript<Pulsate>(),
                // recharge
                new LambdaAction(() =>
                {
                    if (blackboard.Get<float>("battery") > 99) 
                        return Status.SUCCEEDED;
                    else
                    {
                        ((BugBusterBLACKBOARD)blackboard).RechargeBattery();
                        return Status.RUNNING;
                    }
                }),
         
                // and stop pulsating
                new ACTION_DisableScript<Pulsate>()
            );
        }
        public override void OnAbort()
        {
            GetComponent<Pulsate>().enabled = false;
        }
    }

    public class BT_IdleMode : BehaviourTree
    {
        public override void OnConstruction()
        {
            root = new Sequence(
                new LambdaAction(() =>
                {
                    blackboard.Put("isIdle", true);
                    return Status.SUCCEEDED;
                }),
                new ACTION_RunForever()
            );
        }

        public override void OnAbort()
        {
            blackboard.Put("isIdle", false);
        }
   
    }
}
