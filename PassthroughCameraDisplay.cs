using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PassthroughCameraSamples;

public class PassthroughCameraDisplay : MonoBehaviour
{
    public WebCamTextureManager webcamManager;
    public Renderer quadRenderer;
    public string textureName;
    public float quadDistance = 1.0f;

    [Header("UI Text for Intrinsics")]
    public TextMeshProUGUI intrinsicsText; // Drag a TextMeshPro UI element here

    private Texture2D picture;
    private Canvas uiCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        quadRenderer.gameObject.SetActive(false);
        SetupUI();
    }

    void SetupUI()
    {
        // If no text component is assigned, create one programmatically
        if (intrinsicsText == null)
        {
            // Find or create a Canvas
            uiCanvas = FindObjectOfType<Canvas>();
            if (uiCanvas == null)
            {
                GameObject canvasGO = new GameObject("IntrinsicsCanvas");
                uiCanvas = canvasGO.AddComponent<Canvas>();
                uiCanvas.renderMode = RenderMode.WorldSpace;
                canvasGO.AddComponent<CanvasScaler>();
                canvasGO.AddComponent<GraphicRaycaster>();
            }

            // Create text object
            GameObject textGO = new GameObject("IntrinsicsText");
            textGO.transform.SetParent(uiCanvas.transform, false);

            intrinsicsText = textGO.AddComponent<TextMeshProUGUI>();
            intrinsicsText.text = "Camera Intrinsics will appear here";
            intrinsicsText.fontSize = 14;
            intrinsicsText.color = Color.white;
            intrinsicsText.alignment = TextAlignmentOptions.TopLeft;

            // Position the text
            RectTransform rectTransform = textGO.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 1);
            rectTransform.anchorMax = new Vector2(0, 1);
            rectTransform.pivot = new Vector2(0, 1);
            rectTransform.anchoredPosition = new Vector2(10, -10);
            rectTransform.sizeDelta = new Vector2(400, 200);
        }

        // Initially hide the text
        if (intrinsicsText != null)
            intrinsicsText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (webcamManager.WebCamTexture != null)
        {
            if (OVRInput.GetDown(OVRInput.Button.One))
            {
                TakePicture();
                PlaceQuad();
                DisplayIntrinsics();
            }
        }
    }

    public void TakePicture()
    {
        quadRenderer.gameObject.SetActive(true);
        int width = webcamManager.WebCamTexture.width;
        int height = webcamManager.WebCamTexture.height;

        if (picture == null)
        {
            picture = new Texture2D(width, height);
        }

        Color32[] pixels = new Color32[width * height];
        webcamManager.WebCamTexture.GetPixels32(pixels);
        picture.SetPixels32(pixels);
        picture.Apply();
        quadRenderer.material.SetTexture(textureName, picture);
    }

    public void PlaceQuad()
    {
        Transform quadTransform = quadRenderer.transform;
        Pose cameraPose = PassthroughCameraUtils.GetCameraPoseInWorld(PassthroughCameraSamples.PassthroughCameraEye.Left);
        Vector2Int resolution = PassthroughCameraUtils.GetCameraIntrinsics(PassthroughCameraSamples.PassthroughCameraEye.Left).Resolution;

        quadTransform.position = cameraPose.position + cameraPose.forward * quadDistance;
        quadTransform.rotation = cameraPose.rotation;

        Ray leftSide = PassthroughCameraUtils.ScreenPointToRayInCamera(PassthroughCameraSamples.PassthroughCameraEye.Left, new Vector2Int(0, resolution.y / 2));
        Ray rightSide = PassthroughCameraUtils.ScreenPointToRayInCamera(PassthroughCameraSamples.PassthroughCameraEye.Left, new Vector2Int(resolution.x, resolution.y / 2));

        float horizontalFov = Vector3.Angle(leftSide.direction, rightSide.direction);
        float quadScale = 2 * quadDistance * Mathf.Tan((horizontalFov * Mathf.Deg2Rad) / 2);
        float ratio = (float)picture.height / (float)picture.width;

        quadTransform.localScale = new Vector3(quadScale, quadScale * ratio, 1);
    }

    public void DisplayIntrinsics()
    {
        if (intrinsicsText == null) return;

        // Get the camera intrinsics
        var intrinsics = PassthroughCameraUtils.GetCameraIntrinsics(PassthroughCameraSamples.PassthroughCameraEye.Left);

        // Format the intrinsics data as text
        string intrinsicsInfo = $"<b>Camera Intrinsics (Left Eye)</b>\n\n" +
                               $"<b>Focal Length:</b>\n" +
                               $"  X: {intrinsics.FocalLength.x:F2} px\n" +
                               $"  Y: {intrinsics.FocalLength.y:F2} px\n\n" +
                               $"<b>Principal Point:</b>\n" +
                               $"  X: {intrinsics.PrincipalPoint.x:F2} px\n" +
                               $"  Y: {intrinsics.PrincipalPoint.y:F2} px\n\n" +
                               $"<b>Resolution:</b>\n" +
                               $"  Width: {intrinsics.Resolution.x} px\n" +
                               $"  Height: {intrinsics.Resolution.y} px\n\n" +
                               $"<b>Skew:</b> {intrinsics.Skew:F4}";

        intrinsicsText.text = intrinsicsInfo;
        intrinsicsText.gameObject.SetActive(true);

        // Position the text near the quad if using world space canvas
        if (uiCanvas != null && uiCanvas.renderMode == RenderMode.WorldSpace)
        {
            PositionTextNearQuad();
        }
    }

    private void PositionTextNearQuad()
    {
        if (uiCanvas == null || intrinsicsText == null) return;

        // Position the canvas near the Passthrough Camera Quad
        Transform quadTransform = quadRenderer.transform;
        uiCanvas.transform.position = quadTransform.position + quadTransform.right * (quadTransform.localScale.x * 0.6f);
        uiCanvas.transform.rotation = quadTransform.rotation;

        // Scale the canvas appropriately for the Passthrough Camera Quad
        uiCanvas.transform.localScale = Vector3.one * 0.001f; // Adjust this value as needed
    }

    // Optional: Method to hide the intrinsics text
    public void HideIntrinsics()
    {
        if (intrinsicsText != null)
            intrinsicsText.gameObject.SetActive(false);
    }
}