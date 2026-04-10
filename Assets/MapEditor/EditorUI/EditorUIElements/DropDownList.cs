using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DropDownList : MonoBehaviour, IActionHandler
{
    public GameObject back;
    public Transform listOfActions;

    public Vector2 direction;
    private float cellSize;
    private int cellCount;


    private void Awake()
    {
        direction.Normalize();

        var rectTransform = GetComponent<RectTransform>();
        cellSize = rectTransform.rect.height;
        cellCount = listOfActions.childCount;
    }

    private void OnDrawGizmosSelected()
    {
        float limit = cellSize * (cellCount - 1.5f);
        Gizmos.color = Color.blue;
        Vector3 center = transform.position + (Vector3)direction * limit;
        Vector3 offset = new Vector3(direction.y, direction.x) * 50;
        Gizmos.DrawLine(center, transform.position);
        Gizmos.DrawLine(center + offset, center - offset);
    }

    void IActionHandler.ActionButton()
    {
        LevelBuilder.PlayFromLevelEditor();
    }

    void IActionHandler.ActionSwiper(Vector2 normalizedVec)
    {
        if (normalizedVec.y >= 1)
        {
            Debug.Log($"Swiped: { normalizedVec } \n" +
                      $"List has been dropped.");
            listOfActions.gameObject.SetActive(true);
            back.SetActive(true);
        }
        else
        {
            Debug.Log($"Swiped: { normalizedVec } \n" +
                      $"List has not been dropped. Requares y >= 1.");
        }
    }

    public void ChosenAction()
    {
        listOfActions.gameObject.SetActive(false);
        back.SetActive(false);
    }
}
