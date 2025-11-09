using UnityEngine;

public class MountainMoveScript : MonoBehaviour
{
    public float scrollSpeed = 2f; // Speed of scrolling
    private Vector3 startPosition;
    private float totalWidth; // Total width of the parent element's children

    void Start()
    {
        startPosition = transform.position;

        // Calculate the total width by summing up the widths of all child sprites
        foreach (Transform child in transform)
        {
            totalWidth += child.GetComponent<SpriteRenderer>().bounds.size.x;
        }
    }

    void Update()
    {
        // Scroll the parent position
        float newPosition = Mathf.Repeat(Time.time * scrollSpeed, totalWidth);
        transform.position = startPosition + Vector3.left * newPosition;
    }
}
