using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    enum BGType { object3D, sprite2D }
    [SerializeField] BGType type;
    [SerializeField] GameObject background;

    [SerializeField] float spriteHeight = 4.5f;

    Transform bgt;
    SpriteRenderer bgs;

    private void Awake()
    {
        if (type == BGType.object3D)
        {
            bgt = background.transform;
        }
        if (type == BGType.sprite2D)
        {
            bgt = background.transform;
            bgs = background.GetComponent<SpriteRenderer>();
        }

    }

    void Update()
    {
        float layer = LevelGrid.Layer;
        float offsetY = (int)(LevelGrid.MapOffset.y / (1 + layer));
        float pillarsOffset = LevelGrid.PillarsOffset * (1 + layer);

        float z = ((float)Level.current.height / 2 + offsetY) * pillarsOffset - pillarsOffset / 2;

        float x = Level.current.width * pillarsOffset;
        float y = Level.current.height * pillarsOffset;

        if (type == BGType.object3D)
        {
            bgt.position = new Vector3(0, -100, z);
            bgt.localScale = new Vector3(x, 1, y);
        }

        if (type == BGType.sprite2D)
        {
            bgt.position = new Vector3(0, spriteHeight, z);            
            bgs.size = new Vector2(x, y);
        }
    }

    private void OnEnable()
    {
        background.SetActive(true);
    }

    private void OnDisable()
    {
        if (background != null)
            background.SetActive(false);
    }
}
