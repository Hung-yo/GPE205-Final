using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

public class MapClickCalculation : MonoBehaviour, IPointerClickHandler
{
    public UIAudioManager uiAudioManager;
    public Camera mapCamera;
    public RawImage mapRender;
    public TMPro.TextMeshProUGUI coordsOutputText;

    void Start()
    {
        mapRender.raycastTarget = true;
    }
    private void RaycastFromMap(float u, float v)
    {
        Ray ray = mapCamera.ViewportPointToRay(new Vector3(u, v, 0));

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            StartCoroutine(ShowCalculatingCoords(hit.point, 3, 0.3f));
        }
    }

    private System.Collections.IEnumerator ShowCalculatingCoords(Vector3 point, int repeats, float interval)
    {
        uiAudioManager.PlayCalculatingCoordsAudio();
        string[] states = new string[] { "Calculating.", "Calculating..", "Calculating..." };
        for (int r = 0; r < repeats; r++)
        {
            foreach (var s in states)
            {
                coordsOutputText.text = s;
                yield return new WaitForSeconds(interval);
            }
        }
        coordsOutputText.text = $"Coordinates: {Mathf.RoundToInt(point.x)}, {Mathf.RoundToInt(point.z)}";
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        RectTransform rectTransform = mapRender.rectTransform;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint
        );

        // Convert to 0–1 UV space
        Rect rect = rectTransform.rect;
        float u = (localPoint.x - rect.x) / rect.width;
        float v = (localPoint.y - rect.y) / rect.height;

        Debug.Log($"Coords obtained: {u}, {v}");

        RaycastFromMap(u, v);
    }
}