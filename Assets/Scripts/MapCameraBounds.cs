using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MapCameraBounds : MonoBehaviour
{
    [System.Serializable]
    public class MapArea
    {
        public string areaName;
        public Rect bounds;
    }

    public Transform player;
    public Vector3 followOffset = new Vector3(0f, 0f, -10f);
    public float defaultOrthographicSize = 6.8f;
    public MapArea[] areas;
    private Camera view;

    void Awake()
    {
        view = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 position = player.position + followOffset;
        float size = defaultOrthographicSize;
        float aspect = Mathf.Max(0.01f, view.aspect);

        if (areas != null)
        {
            foreach (MapArea area in areas)
            {
                if (area == null || !area.bounds.Contains((Vector2)player.position)) continue;
                Rect bounds = area.bounds;
                size = Mathf.Min(size, bounds.width / (2f * aspect), bounds.height / 2f);
                float halfWidth = size * aspect;
                position.x = Mathf.Clamp(position.x, bounds.xMin + halfWidth, bounds.xMax - halfWidth);
                position.y = Mathf.Clamp(position.y, bounds.yMin + size, bounds.yMax - size);
                break;
            }
        }

        view.orthographicSize = size;
        transform.position = position;
    }
}
