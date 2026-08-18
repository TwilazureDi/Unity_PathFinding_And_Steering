using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlagBase : MonoBehaviour
{

    [SerializeField] private PF_NodeV2 _actualNode;
    [SerializeField] float _radius;
    [SerializeField] NPCTypes _npcType;
    
    void Start()
    {
        StartCoroutine(GetTheLastNode());
    }


    IEnumerator GetTheLastNode()
    {
        yield return new WaitForSeconds(.5f);
        Collider[] hit = Physics.OverlapSphere(transform.position, _radius);
        foreach (Collider colliders in hit)
        {
            PF_NodeV2 node = colliders.GetComponent<PF_NodeV2>();
            if (node != null && !node.isBlocked)
            {
                _actualNode = node;
                ConnectManager();
                this.enabled = false;
            }
        }
    }

    private void ConnectManager()
    {
        switch(_npcType)
        {
            case NPCTypes.lizards:
                GameManager.Instance.lizardBaseNode = _actualNode;
                break;

            case NPCTypes.mouses:
                GameManager.Instance.mouseBaseNode = _actualNode;
                break;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}
