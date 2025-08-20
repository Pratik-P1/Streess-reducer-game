using UnityEngine;

public class GameLayer : MonoBehaviour
{
    [SerializeField] LayerMask SolidObjectLayer;
    [SerializeField] LayerMask Interactable;
    [SerializeField] LayerMask portalLayer;

    public static GameLayer i { get; set; }

    private void Awake()
    {
        i = this;
    }

    public LayerMask SolidLayer
    {
        get => SolidObjectLayer;
    }
    public LayerMask PortalLayer 
    {
        get => portalLayer;
    }

}
