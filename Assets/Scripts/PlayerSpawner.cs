using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public Transform player;

    private void Start()
    {
        if(player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        if (player == null) return;

        SpawnPoint target = null;
        foreach(SpawnPoint sp in FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None))
        {
            if(sp.id == SceneDoor.NextSpawnId) { target = sp; break; }
            if (sp.isDefault && target == null) target = sp;
        }
        if (target == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        player.SetPositionAndRotation(target.transform.position, target.transform.rotation);

        if (cc != null) cc.enabled = true;
    }
}
