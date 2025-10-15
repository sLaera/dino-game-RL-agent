using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AnimatedSprite : MonoBehaviour
{
    public Sprite[] sprites;
    private SpriteRenderer spriteRenderer;
    private int frame=0;
    private GameManager _gameManager;

    private void Awake()
    {
        _gameManager = GetComponentInParent<GameManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void OnEnable()
    {
        Invoke(nameof(Animate), 0f);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void Animate()
    {
        if (Input.GetButton("Down")){
            frame++;
            if ( frame >= 4 || frame<2) {
                frame = 2;
            }

            if (frame >= 2 && frame < 4) {
                spriteRenderer.sprite = sprites[frame];
            }

            Invoke(nameof(Animate), 1f / _gameManager.GameSpeed); 
        }else{
            frame++;
            if (frame >= 2 || frame<0) {
                frame = 0;
            }

            if (frame >= 0 && frame < 2) {
                spriteRenderer.sprite = sprites[frame];
            }

            Invoke(nameof(Animate), 1f / _gameManager.GameSpeed);
        }
    }

}
