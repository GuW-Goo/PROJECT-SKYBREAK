
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitFlash : MonoBehaviour, IHitFlashReceiver
{
    [Header("Hit Flash Settings")]
    [SerializeField] private float flashDuration = 0.15f;
    [SerializeField] private int flashCount = 2;

    private class RendererData
    {
        public Renderer renderer;
        public int materialIndex;

        public int colorProperty;
        public int textureProperty;

        public Color originalColor;
        public Texture originalTexture;

        public MaterialPropertyBlock propertyBlock;
    }

    private List<RendererData> rendererDataList = new List<RendererData>();
    private Coroutine flashCoroutine;

    private void Awake()
    {
        InitializeRenderers();
    }

    // Renderer 탐색 및 초기화
    private void InitializeRenderers()
    {
        rendererDataList.Clear();

        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        HashSet<Renderer> registeredRenderers = new HashSet<Renderer>();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null)
                continue;

            if (registeredRenderers.Add(renderer))
                AddRenderer(renderer);
        }

        Debug.Log($"[HitFlash] 등록된 Material 수: {rendererDataList.Count}");
    }

    // Material 정보 저장
    private void AddRenderer(Renderer renderer)
    {
        Material[] materials = renderer.sharedMaterials;

        for (int i = 0; i < materials.Length; i++)
        {
            Material mat = materials[i];

            if (mat == null)
                continue;

            // Built-in Standard / URP 셰이더 대응
            int colorProperty;
            int textureProperty;

            if (mat.HasProperty("_BaseColor"))
            {
                colorProperty = Shader.PropertyToID("_BaseColor");
                textureProperty = Shader.PropertyToID("_BaseMap");
            }
            else if (mat.HasProperty("_Color"))
            {
                colorProperty = Shader.PropertyToID("_Color");
                textureProperty = Shader.PropertyToID("_MainTex");
            }
            else
            {
                Debug.LogWarning($"[HitFlash] 색상 속성 없음: {mat.name}");
                continue;
            }

            RendererData data = new RendererData();

            data.renderer = renderer;
            data.materialIndex = i;

            data.colorProperty = colorProperty;
            data.textureProperty = mat.HasProperty(
                textureProperty == Shader.PropertyToID("_BaseMap")
                    ? "_BaseMap"
                    : "_MainTex"
            ) ? textureProperty : -1;

            data.originalColor = mat.GetColor(colorProperty);

            if (data.textureProperty != -1)
                data.originalTexture = mat.GetTexture(data.textureProperty);

            data.propertyBlock = new MaterialPropertyBlock();

            rendererDataList.Add(data);
        }
    }

    // 피격 효과 실행
    public void PlayHitFlash()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            RestoreColor();
        }

        flashCoroutine = StartCoroutine(HitFlashRoutine());
    }

    private IEnumerator HitFlashRoutine()
    {
        if (flashCount <= 0 || flashDuration <= 0f)
        {
            RestoreColor();
            flashCoroutine = null;
            yield break;
        }

        float interval = flashDuration / (flashCount * 2);

        for (int i = 0; i < flashCount; i++)
        {
            SetFlash();

            yield return new WaitForSeconds(interval);

            RestoreColor();

            yield return new WaitForSeconds(interval);
        }

        RestoreColor();
        flashCoroutine = null;
    }

    // 흰색 적용
    private void SetFlash()
    {
        foreach (RendererData data in rendererDataList)
        {
            if (data.renderer == null)
                continue;

            data.renderer.GetPropertyBlock(
                data.propertyBlock,
                data.materialIndex
            );

            // 색상을 흰색으로 변경
            data.propertyBlock.SetColor(
                data.colorProperty,
                Color.white
            );

            // 텍스처도 흰색으로 변경
            if (data.textureProperty != -1)
            {
                data.propertyBlock.SetTexture(
                    data.textureProperty,
                    Texture2D.whiteTexture
                );
            }

            data.renderer.SetPropertyBlock(
                data.propertyBlock,
                data.materialIndex
            );
        }
    }

    // 기존 색상 및 텍스처 복구
    private void RestoreColor()
    {
        foreach (RendererData data in rendererDataList)
        {
            if (data.renderer == null)
                continue;

            data.renderer.GetPropertyBlock(
                data.propertyBlock,
                data.materialIndex
            );

            data.propertyBlock.SetColor(
                data.colorProperty,
                data.originalColor
            );

            if (data.textureProperty != -1)
            {
                data.propertyBlock.SetTexture(
                    data.textureProperty,
                    data.originalTexture
                );
            }

            data.renderer.SetPropertyBlock(
                data.propertyBlock,
                data.materialIndex
            );
        }
    }

    private void OnDisable()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }

        RestoreColor();
    }
}
