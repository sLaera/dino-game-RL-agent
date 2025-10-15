using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class Ground : MonoBehaviour
{
    private MeshRenderer meshRenderer;
    private GameManager _gameManager;
    
    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        _gameManager = GetComponentInParent<GameManager>();
    }

    private void Update()
    {
        float speed = _gameManager.GameSpeed / transform.localScale.x;
        meshRenderer.material.mainTextureOffset += speed * Time.deltaTime * Vector2.right;
    }

}
