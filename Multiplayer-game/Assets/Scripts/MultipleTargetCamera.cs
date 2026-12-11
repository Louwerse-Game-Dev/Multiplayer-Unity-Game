using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class MultipleTargetCamera : MonoBehaviour
{
    public List<GameObject> targets;

    public Vector3 offset;
    public float smoothTime = .5f;

    // Zoom is the orthographic size of the camera: a larger size shows more of the world.
    // So minZoom (zoomed out the most) is the largest size and maxZoom (zoomed in the most) the smallest.
    public float minZoom = 7f;
    public float maxZoom = 4.6f;
    // Extra orthographic size on top of what is needed, so the players do not stand exactly on the edge.
    public float zoomMargin = 1.5f;

    private Bounds bounds;
    private Vector3 velocity;
    private Camera cam;

    // Awake (not Start) so cam is set as soon as this object is activated, before the first LateUpdate.
    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    // Same as update, but happens after the normal update method. Move camera after everything else moved.
    void LateUpdate()
    {
        if (targets.Count == 0) return;

        bounds = new Bounds(targets[0].transform.position, Vector3.zero);
        for (int i = 0; i < targets.Count; i++) {
            bounds.Encapsulate(targets[i].transform.position);
        }

        Move();
        Zoom();
    }

    void Move()
    {
        Vector3 centerPoint = GetCenterPoint();

        Vector3 newPosition = centerPoint + offset;

        transform.position = Vector3.SmoothDamp(transform.position, newPosition, ref velocity, smoothTime);
    }

    Vector3 GetCenterPoint()
    {
        if (targets.Count == 1) {
            return targets[0].transform.position;
        }

        return bounds.center;
    }

    void Zoom()
    {
        // Screen instead of cam.aspect: this script also runs while the Camera component is turned off (split screen).
        float aspect = (float)Screen.width / Screen.height;
        float newZoom = CameraZoomRule.RequiredSize(bounds.size.x, bounds.size.y, aspect, zoomMargin, maxZoom, minZoom);

        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, newZoom, Time.deltaTime);
    }
}
