using UnityEngine;
using Utility;
using BTs;
using MotorBehaviours;

[CreateAssetMenu(fileName = "UT_BugBuster", menuName = "Utility/UT_BugBuster", order = 1)]
public class UT_BugBuster : UtilityActionSet
{
    public override void OnConstruction()
    {
    
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================
        
        
        Action exterminate = ScriptableObject.CreateInstance<BugBusterActions.BT_Exterminate>();
        exterminate.Name = "Exterminate";
       
        /* COMPLETE */
    
        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================
        
        
        // --- EXTERMINATE
        /* COMPLETE */
        
        // --- RECHARGE
        /* COMPLETE */
        
        
        // --- IDLE MODE
        Consideration iddleConsideration = new Consideration("idleUtility", Curves.Linear, "Idle constant");
           
        // =============================================
        // 3. BINDING ACTIONS TO CONSIDERATIONS/SCORERS
        // =============================================
        
        /* COMPLETE */
        
    
        // ==========================================
        // 4. INERTIA SETUP
        // ==========================================
       
        /* COMPLETE */
        
    } // OnConstruction ends here
    
    
} // UtilityActionSet ends here





