using UnityEngine;
using Utility;
using BTs;

[CreateAssetMenu(fileName = "UT_GoblinSleepy", menuName = "Utility/UT_GoblinSleepy", order = 1)]
public class UT_GoblinSleepy : UtilityActionSet
{
    public override void OnConstruction()
    {
        // ==========================================
        // 1. ACTION INSTANTIATION & NAMING
        // ==========================================


        Action sleep = ScriptableObject.CreateInstance<GoblinActions.Sleep>();
        sleep.Name = "SLEEP";
        Action eat = ScriptableObject.CreateInstance<GoblinActions.Eat>();
        eat.Name = "EAT";
        Action steal = ScriptableObject.CreateInstance<GoblinActions.Steal>();
        steal.Name = "STEAL";


        // ==========================================
        // 2. CONSIDERATIONS & SCORERS
        // ==========================================


        // --- SLEEP (depends on ...)
        /* COMPLETE */
        
        // --- EAT (depends on ...)
        /* COMPLETE */
        
        // --- STEAL (depends on ...)
        /* COMPLETE */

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