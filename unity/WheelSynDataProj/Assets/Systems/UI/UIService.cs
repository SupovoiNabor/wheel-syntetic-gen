using UnityEngine;
using UnityEngine.UIElements;

namespace Systems.UI
{
    public class UIService : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private RenderTexture _gameViewTexture;
        [SerializeField] private Camera _gameCamera;
    
        private VisualElement _gameViewElement;
    
        private void OnEnable()
        {
            var root = _uiDocument.rootVisualElement;

            // Wait for layout to be ready before querying
            root.RegisterCallback<GeometryChangedEvent>(OnLayoutReady);
        }

        private void OnLayoutReady(GeometryChangedEvent evt)
        {
            var root = _uiDocument.rootVisualElement;
            root.UnregisterCallback<GeometryChangedEvent>(OnLayoutReady);

            _gameViewElement = root.Q<VisualElement>("game-view");

            // Apply render texture as background
            _gameViewElement.style.backgroundImage = 
                Background.FromRenderTexture(_gameViewTexture);

            // Match render texture resolution to actual element size on screen
            ResizeRenderTexture();

            // Keep it synced if window resizes
            _gameViewElement.RegisterCallback<GeometryChangedEvent>(_ => ResizeRenderTexture());
        }

        private void ResizeRenderTexture()
        {
            if (_gameViewElement == null) return;

            int width  = Mathf.RoundToInt(_gameViewElement.resolvedStyle.width);
            int height = Mathf.RoundToInt(_gameViewElement.resolvedStyle.height);

            if (width <= 0 || height <= 0) return;

            // Resize render texture to exactly match UI element pixel size
            if (_gameViewTexture.width != width || _gameViewTexture.height != height)
            {
                _gameViewTexture.Release();
                _gameViewTexture.width  = width;
                _gameViewTexture.height = height;
                _gameViewTexture.Create();

                // Reassign after resize — required after Release/Create cycle
                _gameCamera.targetTexture = _gameViewTexture;
                _gameViewElement.style.backgroundImage = 
                    Background.FromRenderTexture(_gameViewTexture);
            }
        }
    }
}
