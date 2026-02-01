using System.Collections.Generic;
using UnityEngine;


public class CollectablesManager : Singleton<CollectablesManager>
{
    // -------------------------------------------------------------------------
    // Public Variables:
    // -----------------
    //   BuffChance
    //   DebuffChance
    //   AvailableBuffs
    //   AvailableDebuffs
    //   SpawnedBuffs     --  COMMENTED OUT
    //   SpawnedDebuffs   --  COMMENTED OUT
    // -------------------------------------------------------------------------

    #region .  Public Variables  .

    [Range(0, 100)]
    public float BuffChance;

    [Range(0, 100)]
    public float DebuffChance;

    public List<Collectable> AvailableBuffs;
    public List<Collectable> AvailableDebuffs;
    //public List<Collectable> SpawnedBuffs;
    //public List<Collectable> SpawnedDebuffs;

    #endregion



    // -------------------------------------------------------------------------
    // Public Methods:
    // ---------------
    //   ClearAllCollectables()  --  COMMENTED OUT
    //   SpawnCollectable()
    // -------------------------------------------------------------------------

    #region .  ClearAllCollectables()  --  COMMENTED OUT  .
    //// --------------------------------------------------------------
    ////  Method.......:  ClearAllCollectables()
    ////  Description..:  
    ////  Parameters...:  None
    ////  Returns......:  Nothing
    //// --------------------------------------------------------------
    //public void ClearAllCollectables()
    //{
    //    foreach (Collectable collectable in SpawnedBuffs)
    //    {
    //        Destroy(collectable);
    //    }

    //    foreach (Collectable collectable in SpawnedDebuffs)
    //    {
    //        Destroy(collectable);
    //    }

    //    SpawnedBuffs  .Clear();
    //    SpawnedDebuffs.Clear();

    //}   // ClearAllCollectables
    #endregion


    #region .  SpawnCollectable()  .
    // -------------------------------------------------------------------------
    //  Method.......:  SpawnCollectable()
    //  Description..:  
    //  Parameters...:  None
    //  Returns......:  Nothing
    // -------------------------------------------------------------------------
    public Collectable SpawnCollectable(bool isBuff)
    {
        List<Collectable> availableCollectables = isBuff ? this.AvailableBuffs
                                                         : this.AvailableDebuffs;

        int index = UnityEngine.Random.Range(0, availableCollectables.Count);

        if (index >= 0 && index < availableCollectables.Count)
        {
            Collectable prefab         = availableCollectables[index];
            Collectable newCollectable = Instantiate(prefab, this.transform.position, Quaternion.identity) as Collectable;

            //if (isBuff)
            //{
            //    SpawnedBuffs.Add(newCollectable);
            //}
            //else
            //{
            //    SpawnedDebuffs.Add(newCollectable);
            //}

            return newCollectable;
        }

        return null;

    }   // SpawnCollectable()
    #endregion


}   // class CollectablesManager
