using System;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private float leftEdge;
    private GameManager _gameManager;

    private void Start()
    {
        leftEdge = _gameManager.Player.transform.position.x - 6f;
    }

    private void Awake()
    {
        _gameManager = GetComponentInParent<GameManager>();
    }

    private void Update()
    {
        transform.position += _gameManager.GameSpeed * Time.deltaTime * Vector3.left;

        if (transform.position.x < leftEdge) {
            Destroy(gameObject);
        }
    }

}
